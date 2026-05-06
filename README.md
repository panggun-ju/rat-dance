# Dancing Rat

Windows desktop overlay that plays `rat-dance.gif` on a transparent background.

## Behavior

- Plays the embedded GIF at 2 FPS by default.
- Advances one GIF frame on every keyboard keydown event, so faster typing makes the animation faster.
- Has no normal window border and does not appear in the taskbar.
- Drag the rat with the left mouse button to move it.
- Right-click the rat to change scale or exit.

## Build On Windows

No SDK is required on this machine. Use the Windows .NET Framework compiler:

```powershell
.\scripts\publish-win-x64.ps1
```

The generated `publish\DancingRat.exe` is the file to give to users. It relies only on the .NET Framework that is included with normal Windows 10/11 installations.
