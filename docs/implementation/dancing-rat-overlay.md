# Dancing Rat Overlay Implementation

## Goal

Create a Windows executable that can be distributed to non-technical users as a single binary. The app displays `rat-dance.gif` as a transparent overlay with no normal window chrome.

## Current Implementation

- The PowerShell publish script compiles the app with the Windows .NET Framework C# compiler and embeds `rat-dance.gif` as a resource.
- `Program.cs` starts the WinForms application directly with `RatOverlayForm`.
- `RatOverlayForm.cs` creates a borderless, topmost, taskbar-hidden form using `TransparencyKey`.
- The GIF is loaded from the embedded resource into memory and manually advanced with `Image.SelectActiveFrame`.
- A WinForms timer advances frames every 500 ms, which is 2 FPS.
- `GlobalKeyboardHook.cs` installs a `WH_KEYBOARD_LL` hook and asks the form to advance one frame on each keydown/syskeydown.
- Left mouse drag moves the overlay by updating the form location.
- Right-click opens a context menu with scale options and an exit item.

## Build Notes

Run the publish script on Windows:

```powershell
.\scripts\publish-win-x64.ps1
```

The distributable output is `publish\DancingRat.exe`.

The script was verified on 2026-05-06 and produced `publish\DancingRat.exe`.

## Runtime Notes

The GIF frame timing inside the source GIF is intentionally ignored. Playback speed is controlled only by the 500 ms timer and keyboard events.
