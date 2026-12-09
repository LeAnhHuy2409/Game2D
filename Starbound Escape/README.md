# Starbound Escape

Game hành động đi cảnh 2D pha yếu tố **Roguelike** (2D Action Platformer / Roguelike) được xây dựng trên **Unity**. Người chơi chọn nhân vật, chiến đấu qua nhiều bản đồ với hệ thống quái vật, boss, vật phẩm tăng sức mạnh và độ khó tăng dần theo thời gian.

## Thông tin kỹ thuật

- **Engine:** Unity `6000.6.4f1`
- **Render Pipeline:** Universal Render Pipeline 2D (`com.unity.render-pipelines.universal`)
- **Packages chính:**
  - `com.unity.inputsystem` (`1.20.0`)
  - `com.unity.cinemachine` (`6.6.0`)
  - `com.unity.2d.*` (Animation, Aseprite, PSDImporter, Tilemap, SpriteShape)
  - `com.unity.timeline` (`6.6.0`)
  - `com.unity.ugui` & UI Toolkit (`UIDocument`)

## Tính năng nổi bật

- **Chọn nhân vật (`CharacterSelectionController.cs`):** Hỗ trợ lựa chọn giữa 2 nhân vật **Astronaut** và **Bandit** tại `CharacterSelectScene.unity`.
- **Chiến đấu kết hợp cận chiến & tầm xa (`PlayerController.cs`):**
  - Đánh cận chiến (`Slash`, cooldown `1s`) và bắn súng (`Shoot`, băng đạn 5 viên, nạp đạn `2s`).
  - Hỗ trợ leo thang (`climbableLayer`), tương tác vật thể (`IInteractable`), nhặt vật phẩm rơi (`ItemDrop`, `ItemData`), mở rương (`Chest`, `RareChest`), đền thờ (`ShrineGresha`), cổng dịch chuyển (`TeleportPortal`) và né bẫy (`SpikeTrap`).
- **Hệ thống Roguelike & Lưu dữ liệu qua màn (`GameManager.cs`):**
  - Lưu trữ máu, vàng và vật phẩm giữa các màn (`SavedPlayerData`).
  - Độ khó tăng dần theo thời gian thực (`EASY` → `MEDIUM` → `HARD` → `NIGHTMARE` → `LUNATIC`).
- **Hệ thống quái & Boss đa dạng:**
  - Quái thường: `BugEnemyController`, `ClaymanController`, `GolemController`, `ImpController`...
  - Boss: `BossController`, `BossImpController`, `BossLizardController`, `BossController5`...

## Tiến trình màn chơi (Build Settings)

1. `Assets/Scenes/SplashScreen.unity`
2. `Assets/Scenes/Menu.unity`
3. `Assets/Scenes/CharacterSelectScene.unity`
4. `Assets/Scenes/Map 1.unity`
5. `Assets/Scenes/Map 2 (Huyen).unity`
6. `Assets/Scenes/Map 3.unity`
7. `Assets/Scenes/Map 4(Quyen).unity`
8. `Assets/Scenes/Map 5(LanAnh.unity`

## Điều khiển mặc định

Theo cấu hình mặc định trong `PlayerController.cs`:

| Hành động | Phím / Chuột |
| --- | --- |
| Di chuyển / Leo thang | `W A S D` hoặc các phím mũi tên |
| Nhảy | `Space`, `W`, hoặc `Mũi tên lên` |
| Bắn | `Chuột trái`, `J`, hoặc `E` |
| Chém cận chiến | `Chuột phải`, `K`, hoặc `Q` |
| Tương tác (rương, đền, cổng) | `F` hoặc `E` |

## Cấu trúc thư mục chính

```text
Starbound Escape/
├── Assets/
│   ├── Scenes/          # SplashScreen, Menu, CharacterSelectScene và các Map 1 -> 5
│   ├── Scripts/
│   │   ├── Core/        # GameManager, AudioManager, ParallaxBackground, SimpleObjectPooler
│   │   ├── Enemy/       # Các controller cho quái và Boss
│   │   ├── EnemySpawn/  # EnemySpawner
│   │   ├── Interactable/# Chest, RareChest, ShrineGresha, TeleportPortal, ItemData, ItemDrop
│   │   ├── Player/      # PlayerController, PlayerStats, PlayerInventory, PlayerSpawner, Projectile
│   │   ├── UI/          # SplashScreenController, MainMenuController, CharacterSelectionController, UIManager
│   │   └── Bẫy/         # SpikeTrap
│   ├── Map2/, Map3_th/, Map5_lanh/  # Tài nguyên và script riêng theo từng màn
│   └── Settings/        # Cấu hình URP 2D & Input System
├── Packages/
└── ProjectSettings/
```

## Hướng dẫn chạy project

1. Mở **Unity Hub** với phiên bản **Unity `6000.6.4f1`**.
2. Chọn **Add → Add project from disk** và mở thư mục `Starbound Escape/`.
3. Mở scene `Assets/Scenes/SplashScreen.unity` (hoặc `Assets/Scenes/Menu.unity`) và nhấn **Play**.
