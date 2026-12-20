# Quiet Grass

![Quiet Grass splash](splash.png)

*Your 3D grass is waving at you 90 times a second. It can calm down.*

## Description

If your course uses 3D grass (3DG, StixGames' grass shader from the Unity
Asset Store, which the OPCD community encourages course builders to buy)
and your computer's fans roar while Unity is just sitting there,
this is probably why. The grass keeps its own animation clock running in
the Scene view (the clock that moves the wind), and to do that it asks
Unity to redraw the Scene view every time the Scene view is drawn. So it
never stops drawing, and your graphics card works flat out even when you
aren't touching anything.

This happens for every active 3D grass object, whatever its material
settings. Turning off **Use Global Wind**, or turning the wind down,
doesn't stop it. That toggle only changes where the grass gets its wind
from, not whether the clock keeps running.

Quiet Grass puts those redraws on a timer: 4 a second by default, and none
while you're in another program.

- **Your grass stays on.** Nothing is switched off, so there's nothing to
  remember to turn back on before you build.
- **Your course doesn't change.** The tool only runs in the Unity editor.
  It doesn't touch your scene, your materials, the grass files or your
  course build.
- **Easy to undo.** Untick one box, or delete the tool.

**What to expect:** on one OPCD course with 19 grass objects, the Scene
view went from about 90 redraws a second to 4, and the graphics card from
about 60 W to 13 W with Unity idle. That was measured with the same fix
made by hand inside the grass script; this tool does it without editing
that script. Your numbers will depend on your course and your computer.

It won't make Unity any lighter while you're flying around the Scene view
or in Play mode, and it doesn't change the frame rate in GSPro.

## Installation

Made for Unity 2018.2, the version OPCD uses.

**Option A — import the `.unitypackage`** (easiest): download the latest
`.unitypackage` from this repo's
[Releases page](https://github.com/mmoore0011/chickenandribs_quiet_grass/releases/latest),
then in Unity: **Assets → Import Package → Custom Package…** and select
the downloaded file.

**Option B — copy into your project**: copy `Editor/QuietGrass.cs` into
any folder named **Editor** inside your Unity project's `Assets/` folder.

The 3D grass itself isn't included: buy it from the Unity Asset Store. If
your project doesn't have it, the tool does nothing.

## Step-by-Step Instructions

1. **Install it.** It's on straight away, and stays on every time you open
   Unity. That's all most people need.
2. **To check it or change it,** open **Tools → chickenandribs → Quiet
   Grass**:
   - **Keep the Scene view quiet** — turns the tool on or off. The setting
     is remembered for every project on your computer that has the tool.
   - **Wind updates / second** — how often the grass moves in the Scene
     view. `4` is choppy but quiet. Raise it if you want to see smoother
     wind, or set `0` to hold the grass still.
   - **Scene view redraws / second** — what's happening right now. Leave
     the mouse still and compare the number with the tool on and off.

## Troubleshooting

- **The wind looks choppy in the Scene view** — that's the trade. Raise
  **Wind updates / second**. The grass in GSPro isn't affected.
- **My fans are still loud** — look at **Scene view redraws / second**
  with the mouse still. If it's close to your Wind updates setting, the
  noise is coming from something else. If it's much higher, something other
  than the grass is redrawing the view: try turning off **Animated
  Materials** in the Scene view's effects menu (the picture icon at the
  top of the view).
- **"Grass objects looked after" says 0** — the open scene has no active
  3D grass, or your project has a version of the grass this tool doesn't
  recognise. Please open an issue and say which version you have.
- **To remove it** — untick **Keep the Scene view quiet**, then delete
  `QuietGrass.cs` (or the `Assets/QuietGrass` folder). The grass goes back
  to how it was.

## Feature Requests / Bug Reports

Please open an issue in this repository.

Quiet Grass is a community tool. It isn't made by or connected with
StixGames, and contains none of their files.

## Version history

- **1.0.0** — First release.
