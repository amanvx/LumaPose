# LumaPose

A glowing desktop character for Windows. Move your pointer and the eyes lead, the head turns, and the shoulders follow. Pose it with a joystick or play one of 14 gestures.

[![LumaPose smiles, tilts, follows the joystick and switches palettes](media/demo.gif)](media/demo.mp4)

[Watch the 18-second demo in HD](media/demo.mp4)

## Run locally

On Windows 10 or 11 with .NET Framework 4.8, run **build.cmd**, then open **LumaPose.exe**. No camera, microphone or cloud service is needed.

| Control | Action |
| --- | --- |
| Click / double-click / hold | Smile on the head / wink / listen |
| Right-click | Open the pose menu |
| Ctrl+1 / Ctrl+2 / Ctrl+3 | Save the current gaze and inspector settings to a slot |
| 1 / 2 / 3 | Restore a slot and hold its pose |
| F1 | Browse gestures and keyboard shortcuts |
| F2 | Pose the head and tune eyes, glow and movement |
| Eye button | Return from joystick control to pointer tracking |
| Sun button | Switch between blue and warm palettes |
| Z / Esc / F11 | Sleep or wake / hide panels / maximize or restore |

Poses and the last selected palette stay on this PC under `%LOCALAPPDATA%\LumaPose`. Saving to an occupied slot replaces it. Click the eye to resume tracking after restoring a pose. Transient gestures are excluded.

## Development

Run the smoke tests from PowerShell with `Start-Process .\LumaPose.exe --test -Wait -PassThru`. Exit code zero indicates success. The Windows workflow also builds a downloadable executable.

The showcase uses scripted input and captions over the actual renderer. To regenerate its 540 frames and encode the video with FFmpeg, run

```powershell
Start-Process .\LumaPose.exe --demo -Wait
ffmpeg -framerate 30 -i frames/%04d.png -c:v libx264 -crf 17 -pix_fmt yuv420p -movflags +faststart media/demo.mp4
```

## Credits

LumaPose adapts the sculpt and design of [Joe Blau’s Broski](https://github.com/joeblau/broski/tree/363991474c5b607dbc36e29e017642415da4d9c6) for Windows Forms and GDI+. Windows additions include native window styling, spring motion, a gesture inspector, automated checks and demo export. The upstream revision has no license file. Confirm redistribution permission before public release.

