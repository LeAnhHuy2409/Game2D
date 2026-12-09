# Captain Blaster

Game bắn tàu vũ trụ 2D (2D Space Shooter) được xây dựng bằng **Unity**. Người chơi điều khiển phi thuyền né tránh và bắn hạ thiên thạch rơi từ trên xuống để ghi điểm.

## Thông tin kỹ thuật

- **Engine:** Unity `6000.6.4f1`
- **Render Pipeline:** Universal Render Pipeline 2D (`com.unity.render-pipelines.universal`)
- **Packages chính:**
  - `com.unity.2d.*` (Sprite, Animation, Tilemap, SpriteShape, Aseprite, PSDImporter)
  - `com.unity.inputsystem`
  - `com.unity.ugui`
  - `com.unity.visualscripting`

## Gameplay & Điều khiển

| Hành động | Phím điều khiển | Mô tả |
| --- | --- | --- |
| Di chuyển phi thuyền | `W A S D` hoặc phím mũi tên (`Horizontal` / `Vertical`) | Di chuyển tự do trong phạm vi màn hình (`xLimit = 7`, `yLimit = 5`, `speed = 10`) |
| Bắn đạn | `Space` (`Jump`) | Bắn đạn laser về phía trước với thời gian hồi chiêu `reload = 0.5s` |

### Cơ chế chính
- **Nền cuộn vô tận (`BackgroundScroll.cs`):** Cuộn nền vũ trụ liên tục theo trục dọc (`speed = -2`).
- **Sinh thiên thạch (`SpawnMeteor.cs` & `meteor.cs`):** Thiên thạch được sinh ngẫu nhiên theo trục X (`-7` đến `7`) với chu kỳ `1–3s` và tốc độ rơi ngẫu nhiên (`-1` đến `-5`).
- **Va chạm & Tính điểm (`Bullet.cs`, `ShipControl.cs`, `GameManager.cs`):**
  - Đạn trúng thiên thạch sẽ phá hủy thiên thạch, phát âm thanh nổ (`AudioSource`) và tăng điểm (`AddScore()`).
  - Phi thuyền chạm thiên thạch sẽ kích hoạt `GameOver()`, dừng nhạc nền, hiển thị chữ Game Over và tạm dừng thời gian (`Time.timeScale = 0`), hỗ trợ chơi lại qua `PlayAgain()`.
- **Dọn đối tượng (`Shredder.cs`):** Hủy các đối tượng ra khỏi vùng chơi để tối ưu hiệu năng.

## Cấu trúc thư mục

```text
Captain Blaster/
├── Assets/
│   ├── Animation/       # Animation & Animator Controller (ship, meteor)
│   ├── Audio/           # Nhạc nền & hiệu ứng âm thanh (looper, quick_laser, xxplosion)
│   ├── Prefabs/         # Prefab đạn và thiên thạch (bullet_0, meteor_0)
│   ├── Scenes/          # Scene chính (SampleScene.unity)
│   ├── Scripts/         # Mã nguồn C# (GameManager, ShipControl, Bullet, meteor, SpawnMeteor, BackgroundScroll, Shredder)
│   ├── Settings/        # Cấu hình URP 2D & Input System
│   └── Sprites/         # Hình ảnh tàu, đạn, thiên thạch, nền trời sao
├── Packages/
└── ProjectSettings/
```

## Hướng dẫn chạy project

1. Mở **Unity Hub** và cài đặt đúng phiên bản **Unity `6000.6.4f1`**.
2. Chọn **Add → Add project from disk** và trỏ tới thư mục `Captain Blaster/`.
3. Mở scene `Assets/Scenes/SampleScene.unity` và nhấn **Play** để trải nghiệm.
