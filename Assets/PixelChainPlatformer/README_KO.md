# Pixel Chain Platformer Unity Prototype

이 폴더는 HTML 기획/프로토타입을 유니티 2D 프로젝트로 옮긴 기본 세트입니다.

## 기준

- 타일 크기: 32px
- Sprite Pixels Per Unit: 32
- 유니티 월드 좌표: 타일 1칸 = 1 x 1 unit
- 레벨 좌표: `x`는 오른쪽, `y`는 아래쪽으로 증가

## 바로 시작하기

1. 유니티에서 프로젝트를 엽니다.
2. 상단 메뉴에서 `Tools > Pixel Chain Platformer > Create Prototype Scene`을 누릅니다.
3. `Assets/Scenes/PixelChainPrototype.unity` 씬이 생성됩니다.
4. Play를 누르면 샘플 레벨을 바로 플레이할 수 있습니다.

## 이미지 폴더 앞쪽 배치

- `Assets/image` 안의 PNG는 자동으로 32px 픽셀 스프라이트 설정을 사용합니다.
- 이미 씬에 배치한 이미지가 있다면 `Tools > Pixel Chain Platformer > Place Image Folder Sprites In Front`를 누르세요.
- 이 메뉴는 `Assets/image` 폴더의 스프라이트를 쓰는 오브젝트에 Sorting Order `1000`을 적용해서 화면 앞쪽에 보이게 합니다.

## 레벨 편집하기

1. `Tools > Pixel Chain Platformer > Open Level Editor`를 누릅니다.
2. `샘플 생성`을 눌러 `SamplePixelLevel.asset`을 만듭니다.
3. Brush를 고른 뒤 그리드 칸을 클릭합니다.
4. `현재 씬 빌드`를 누르면 씬에 변경된 레벨이 반영됩니다.
5. `플레이 시작`을 눌러 바로 테스트합니다.

## 내가 그린 타일 넣기

1. 직접 그린 PNG를 `Assets/image` 폴더에 넣습니다.
2. 유니티가 이미지를 임포트하면 `Tools > Pixel Chain Platformer > Open Level Editor`를 엽니다.
3. `그림 자동 연결`을 누르면 `ground.png`, `wall.png`, `hock.png` 같은 이름의 그림이 자동으로 연결됩니다.
4. 캐릭터는 `player.png`, `character.png`, `hero.png`, `캐릭터.png`, `주인공.png` 같은 이름이면 자동 연결됩니다.
5. 다른 그림을 쓰고 싶으면 `Tile Image Edit` 영역의 Sprite 칸에 직접 드래그해서 넣습니다.
6. 캐릭터 크기는 `Player Image Size`에서 조정합니다. 충돌 판정은 `Player Collider Size`에서 따로 조정합니다.
7. `현재 씬에 그림 다시 적용` 또는 `현재 씬 빌드`를 누르면 레벨과 캐릭터에 적용됩니다.

## 원숭이 캐릭터 바로 적용

- `Assets/image/player.png`에 있는 이미지를 바로 적용하려면 `Tools > Pixel Chain Platformer > Apply Player Image`를 누릅니다.
- 이 메뉴는 이미지 폴더를 다시 읽고, `player.png`를 캐릭터 스프라이트로 연결한 뒤 현재 씬에 반영합니다.

## 조작

- 이동: A/D 또는 방향키
- 점프: Space
- 세로 훅 등반: 위아래로 붙어 있는 Hook 옆에서 W/S 또는 위/아래 방향키
- 체인: 마우스로 가까운 Hook을 클릭
- 위험물에 닿거나 Goal에 닿으면 시작점으로 돌아갑니다.

## 주요 스크립트

- `PixelLevelData.cs`: 32px 레벨 데이터
- `PixelLevelBuilder.cs`: 레벨 데이터를 실제 유니티 오브젝트로 생성
- `PixelPlatformerPlayer.cs`: 이동, 점프, 체인 액션
- `PixelCameraFollow.cs`: 카메라 추적
- `PixelPlatformerEditorWindow.cs`: 유니티 안의 간단한 레벨 에디터
