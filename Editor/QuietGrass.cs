// Quiet Grass (chickenandribs): stops 3D grass from redrawing the Scene view nonstop while you work in the editor.
//
// The StixGames grass animates its wind in the Scene view by asking for another redraw every time the view is drawn, so the
// view never rests and the graphics card runs flat out even when you aren't touching anything. Quiet Grass collects those
// callbacks from the Scene view and calls one of them on a timer instead, a few times a second, and not at all while another
// program has the focus. Nothing in the grass asset, your scene, your materials or your course build is changed.
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditorInternal;
using UnityEngine;

namespace ChickenAndRibs
{
    [InitializeOnLoad]
    public static class QuietGrass
    {
        public const int DefaultRate = 4, MaxRate = 30;
        const string EnabledKey = "chickenandribs.QuietGrass.enabled", RateKey = "chickenandribs.QuietGrass.rate";
        const string GrassClass = "GrassRenderer", GrassNamespace = "StixGames.", GrassCallback = "EditorGrassTimeUpdate";
        const double SweepSeconds = 0.25;

        static readonly List<SceneView.OnSceneFunc> held = new List<SceneView.OnSceneFunc>();
        static bool enabled;
        static int rate;
        static double nextSweep, nextWind;

        static QuietGrass()
        {
            enabled = EditorPrefs.GetBool(EnabledKey, true);
            rate = Mathf.Clamp(EditorPrefs.GetInt(RateKey, DefaultRate), 0, MaxRate);
            EditorApplication.update += Tick;
        }

        /// <summary>On: grass redraws come from the timer. Off: the grass gets its own callbacks back.</summary>
        public static bool Enabled
        {
            get { return enabled; }
            set
            {
                if (enabled == value) return;
                enabled = value;
                EditorPrefs.SetBool(EnabledKey, value);
                if (value) Sweep(); else GiveBack();
                SceneView.RepaintAll();
            }
        }

        /// <summary>Wind updates per second in the Scene view. 0 = the grass stands still until something else redraws the view.</summary>
        public static int Rate
        {
            get { return rate; }
            set { rate = Mathf.Clamp(value, 0, MaxRate); EditorPrefs.SetInt(RateKey, rate); nextWind = 0; }
        }

        /// <summary>Number of active grass objects Quiet Grass is looking after.</summary>
        public static int GrassCount { get { return held.Count; } }

        static void Tick()
        {
            if (!enabled) return;
            double now = EditorApplication.timeSinceStartup;
            // grass that was just loaded or switched on registers itself again, so keep looking
            if (now >= nextSweep) { nextSweep = now + SweepSeconds; Sweep(); }
            if (rate <= 0 || held.Count == 0 || now < nextWind) return;
            nextWind = now + 1.0 / rate;
            if (!InternalEditorUtility.isApplicationActive || SceneView.sceneViews.Count == 0) return;
            for (int i = held.Count - 1; i >= 0; i--)
            {
                if (!IsLive(held[i])) { held.RemoveAt(i); continue; }
                held[i](SceneView.lastActiveSceneView);   // one call moves the wind for all grass and redraws the Scene view once
                return;
            }
        }

        static void Sweep()
        {
            held.RemoveAll(h => !IsLive(h));
            if (SceneView.onSceneGUIDelegate == null) return;
            foreach (SceneView.OnSceneFunc h in SceneView.onSceneGUIDelegate.GetInvocationList())
            {
                if (!IsGrass(h)) continue;
                SceneView.onSceneGUIDelegate -= h;
                if (IsLive(h) && !held.Contains(h)) held.Add(h);
            }
        }

        static void GiveBack()
        {
            foreach (var h in held)
            {
                if (!IsLive(h)) continue;
                SceneView.onSceneGUIDelegate -= h;
                SceneView.onSceneGUIDelegate += h;
            }
            held.Clear();
        }

        static bool IsGrass(Delegate h)
        {
            var t = h.Method.DeclaringType;
            return h.Method.Name == GrassCallback && t != null && t.Name == GrassClass && t.FullName.StartsWith(GrassNamespace, StringComparison.Ordinal);
        }

        static bool IsLive(Delegate h)
        {
            var b = h.Target as Behaviour;
            return b != null && b.isActiveAndEnabled;
        }
    }

    public class QuietGrassWindow : EditorWindow
    {
        const double MeasureSeconds = 1.0;
        int drawn;
        double since;
        float perSecond = -1;

        [MenuItem("Tools/chickenandribs/Quiet Grass")]
        static void Open()
        {
            var w = GetWindow<QuietGrassWindow>("Quiet Grass");
            w.minSize = new Vector2(320, 190);
        }

        void OnEnable()
        {
            since = EditorApplication.timeSinceStartup;
            Camera.onPreCull += Count;
            EditorApplication.update += Measure;
        }

        void OnDisable()
        {
            Camera.onPreCull -= Count;
            EditorApplication.update -= Measure;
        }

        void Count(Camera c) { if (c.cameraType == CameraType.SceneView) drawn++; }

        void Measure()
        {
            double t = EditorApplication.timeSinceStartup - since;
            if (t < MeasureSeconds) return;
            perSecond = (float)(drawn / t);
            drawn = 0;
            since = EditorApplication.timeSinceStartup;
            Repaint();
        }

        void OnGUI()
        {
            EditorGUILayout.Space();
            QuietGrass.Enabled = EditorGUILayout.ToggleLeft("Keep the Scene view quiet", QuietGrass.Enabled, EditorStyles.boldLabel);
            using (new EditorGUI.DisabledScope(!QuietGrass.Enabled))
            {
                EditorGUI.BeginChangeCheck();
                int r = EditorGUILayout.IntSlider(new GUIContent("Wind updates / second", "How often the grass moves in the Scene view. 0 = it stands still."), QuietGrass.Rate, 0, QuietGrass.MaxRate);
                if (EditorGUI.EndChangeCheck()) QuietGrass.Rate = r;
            }
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Scene view redraws / second", perSecond < 0 ? "measuring..." : perSecond.ToString("0"));
            if (QuietGrass.Enabled) EditorGUILayout.LabelField("Grass objects looked after", QuietGrass.GrassCount.ToString());
            EditorGUILayout.Space();
            EditorGUILayout.HelpBox("Editor only. Your scene, grass and course build are not changed.", MessageType.Info);
        }
    }
}
