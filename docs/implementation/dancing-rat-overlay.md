# 춤추는 쥐 오버레이 구현

## 목표

일반 사용자에게 단일 실행 파일로 배포할 수 있는 Windows 실행 파일을 만든다. 앱은 일반 창 테두리 없이 `rat-dance.gif`를 투명 오버레이로 표시한다.

## 현재 구현

- PowerShell 배포 스크립트가 Windows .NET Framework C# 컴파일러로 앱을 컴파일하고 `rat-dance.gif`를 리소스로 포함한다.
- `Program.cs`는 WinForms 앱을 `RatOverlayForm`으로 바로 시작한다.
- `RatOverlayForm.cs`는 `TransparencyKey`를 사용해 테두리 없고, 항상 위에 있으며, 작업 표시줄에 나타나지 않는 폼을 만든다.
- GIF는 포함 리소스에서 메모리로 로드하고 `Image.SelectActiveFrame`으로 수동 프레임 전환한다.
- WinForms 타이머가 500 ms마다 프레임을 넘긴다. 이는 2 FPS에 해당한다.
- `GlobalKeyboardHook.cs`는 `WH_KEYBOARD_LL` 훅을 설치하고, keydown/syskeydown마다 폼이 한 프레임을 넘기도록 요청한다.
- 마우스 왼쪽 드래그는 폼 위치를 갱신해서 오버레이를 이동한다.
- 오른쪽 클릭은 확대/축소 옵션과 종료 항목이 있는 컨텍스트 메뉴를 연다.

## 빌드 메모

Windows에서 배포 스크립트를 실행한다.

```powershell
.\scripts\publish-win-x64.ps1
```

배포 파일은 `publish\DancingRat.exe`이다.

이 스크립트는 2026-05-06에 검증했고 `publish\DancingRat.exe`를 생성했다.

## 실행 메모

원본 GIF 내부의 프레임 시간은 의도적으로 무시한다. 재생 속도는 500 ms 타이머와 키보드 이벤트만으로 제어한다.
