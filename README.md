# 춤추는 쥐

`rat-dance.gif`를 투명 배경으로 재생하는 Windows 데스크톱 오버레이 프로그램입니다.

## 동작

- 기본적으로 내장된 GIF를 2 FPS로 재생합니다.
- 키보드를 누를 때마다 GIF가 한 프레임씩 넘어가므로, 타이핑이 빠를수록 애니메이션도 빨라집니다.
- 일반 창 테두리가 없고 작업 표시줄에도 나타나지 않습니다.
- 쥐를 마우스 왼쪽 버튼으로 드래그하면 위치를 옮길 수 있습니다.
- 쥐를 오른쪽 클릭하면 확대/축소 또는 종료 메뉴가 열립니다.

## Windows에서 빌드하기

이 프로젝트는 별도 SDK 없이 Windows에 포함된 .NET Framework 컴파일러로 빌드합니다.

```powershell
.\scripts\publish-win-x64.ps1
```

생성된 `publish\DancingRat.exe`를 사용자에게 전달하면 됩니다. 일반적인 Windows 10/11에 포함된 .NET Framework만 사용하므로 별도 설치가 필요 없습니다.
