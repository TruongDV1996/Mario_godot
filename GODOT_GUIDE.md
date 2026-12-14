# Tài liệu Kiến trúc Godot 4 (C#) — MarioGame

Tài liệu này tổng hợp toàn bộ **Godot Class (Node)** đã dùng trong dự án, **công dụng & cách tạo file `.tscn`**, **cách liên kết `.tscn` với code C#**, **bảng ánh xạ chi tiết từng Scene ↔ Script C#**, và **Class Diagram**.

---

## 1. Các Class (Node) của Godot đã sử dụng trong game

Mỗi Class dưới đây được trình bày theo 3 ý: **Là gì** → **Áp dụng ở đâu trong dự án** → **Tác dụng trong game**.

### 1.1. Nhóm Cấu trúc, Camera & Hậu cảnh

#### `Node`
- **Là gì:** Lớp cơ sở (gốc) nhẹ nhất trong Godot. Nó có vòng đời (`_Ready()`, `_Process()`) nhưng **không có vị trí hay hình ảnh** trên màn hình.
- **Áp dụng ở đâu:** Node `AudioManager` trong `scenes/Main.tscn` (gắn `scripts/AudioManager.cs : Node`).
- **Tác dụng trong game:** Quản lý và phát toàn bộ hiệu ứng âm thanh (nhảy, ăn xu, đạp quái...) mà không cần phải đặt ở một tọa độ cụ thể nào trên bản đồ.

#### `Node2D`
- **Là gì:** Lớp cơ bản cho mọi đối tượng nằm trong không gian 2D, sở hữu tọa độ (`Position`), góc xoay (`Rotation`), tỉ lệ (`Scale`) và thứ tự hiển thị trước/sau (`ZIndex`).
- **Áp dụng ở đâu:**
  - Node gốc `Main` (`Main.tscn` ↔ `GameManager.cs : Node2D`).
  - Node gốc `Level1`, `Level2`, `Level3` (`scenes/levels/Level*.tscn`).
  - Node `Backdrop` (`CartoonBackdrop.cs : Node2D`).
  - Các node nhóm thư mục như `Scenery`, `Geometry`, `QuestionBlocks`, `Coins`, `Enemies` trong các màn chơi.
- **Tác dụng trong game:** Làm gốc chứa toàn bộ màn chơi, gom nhóm các đối tượng gọn gàng và phân lớp hiển thị (ví dụ `Scenery` đặt `ZIndex = -2` để cây/cỏ luôn nằm phía sau nhân vật).

#### `Marker2D`
- **Là gì:** Một `Node2D` đặc biệt chỉ dùng để đánh dấu một điểm tọa độ trong Godot Editor (có dấu chữ thập khi thiết kế, tự ẩn khi chạy game).
- **Áp dụng ở đâu:** Node `PlayerSpawn` trong `Level1.tscn`, `Level2.tscn`, `Level3.tscn`.
- **Tác dụng trong game:** Đánh dấu vị trí xuất phát ban đầu của Mario và là tọa độ để Mario hồi sinh lại mỗi khi bị mất mạng.

#### `CanvasLayer`
- **Là gì:** Lớp vẽ độc lập với camera thế giới 2D, luôn neo cố định trên màn hình người chơi.
- **Áp dụng ở đâu:** Node gốc `HUD` trong `scenes/HUD.tscn` (gắn `scripts/HUD.cs : CanvasLayer`).
- **Tác dụng trong game:** Giúp thanh thông tin (`WORLD`, `SCORE`, `COINS`, `LIVES`, `TIME`) và màn hình `StartOverlay` luôn đứng yên trên màn hình dù Mario chạy sang phải rất xa.

#### `Parallax2D`
- **Là gì:** Node tạo hiệu ứng chiều sâu 2.5D bằng cách cho các lớp nền trôi chậm hơn camera (`ScrollScale`) và tự lặp vô hạn (`RepeatSize`).
- **Áp dụng ở đâu:** Được tạo tự động bên trong `scripts/visuals/CartoonBackdrop.cs` (3 lớp: `skyLayer`, `farLayer`, `nearLayer`).
- **Tác dụng trong game:** Khi Mario chạy, bầu trời đứng yên (`0.0`), mây & núi xa trôi chậm (`0.15`), núi gần trôi nhanh hơn (`0.32`), tạo cảm giác không gian rộng và có chiều sâu.

#### `Camera2D`
- **Là gì:** Ống kính ghi hình thế giới 2D để hiển thị lên cửa sổ game.
- **Áp dụng ở đâu:** Node `Camera2D` là con của `Player` trong `scenes/Player.tscn`.
- **Tác dụng trong game:** Tự động bám theo bước chạy của Mario mượt mà (`position_smoothing_enabled = true`) và khóa không cho camera tụt xuống quá đáy màn hình (`limit_bottom = 360`).

#### `Window`
- **Là gì:** Lớp đại diện cho cửa sổ hệ điều hành (Windows) đang chạy game.
- **Áp dụng ở đâu:** Gọi qua hàm `GetWindow()` trong `scripts/GameManager.cs`.
- **Tác dụng trong game:** Dùng để chuyển đổi qua lại giữa chế độ cửa sổ (`Windowed`) và toàn màn hình (`Fullscreen`) khi nhấn `F11` hoặc `Alt + Enter`.

---

### 1.2. Nhóm Vật lý & Va chạm (2D Physics)

#### `CharacterBody2D`
- **Là gì:** Thân vật lý chuyên dụng cho nhân vật hoặc quái vật di chuyển chủ động bằng code thông qua `Velocity` và `MoveAndSlide()`. Có sẵn hàm kiểm tra chạm sàn (`IsOnFloor()`) và chạm tường (`IsOnWall()`).
- **Áp dụng ở đâu:**
  - Node `Player` trong `scenes/Player.tscn` (`scripts/Player.cs : CharacterBody2D`).
  - Node `EnemyGoomba` trong `scenes/EnemyGoomba.tscn` (`scripts/EnemyGoomba.cs : CharacterBody2D`).
- **Tác dụng trong game:** Giúp Mario chạy, nhảy, rơi theo trọng lực và đứng vững trên đất/gạch/ống nước; giúp Goomba tự đi bộ trên mặt đất và tự quay đầu khi đụng tường/ống nước.

#### `StaticBody2D`
- **Là gì:** Thân vật lý đứng yên bất động, đóng vai trò vật cản cứng (không bị nhân vật đẩy văng đi).
- **Áp dụng ở đâu:**
  - Các node `Ground1/2/3`, `Platform1/2/3...`, `Pipe1/2/3` trong `Level1/2/3.tscn`.
  - Node gốc `QuestionBlock` trong `scenes/QuestionBlock.tscn` (`scripts/QuestionBlock.cs : StaticBody2D`).
- **Tác dụng trong game:** Tạo mặt đất, bệ nhảy, ống nước và khối gạch `?` để Mario và Goomba có thể đứng lên trên hoặc bị chặn lại khi va vào cạnh.

#### `Area2D`
- **Là gì:** Vùng cảm biến phát hiện vật thể khác đi vào/ra thông qua signal `BodyEntered`, nhưng **không chặn** chuyển động vật lý.
- **Áp dụng ở đâu:**
  - Node `Coin` (`scenes/Coin.tscn` ↔ `scripts/Coin.cs : Area2D`).
  - Node `KillZone` (`Level*.tscn` ↔ `scripts/KillZone.cs : Area2D`).
  - Node `GoalFlag` (`Level*.tscn` ↔ `scripts/GoalFlag.cs : Area2D`).
  - Node con `Hitbox` của `EnemyGoomba.tscn` (phát hiện va chạm giữa Mario và Goomba).
  - Node con `BumpDetector` của `QuestionBlock.tscn` (đặt ở mặt dưới khối gạch `?`).
- **Tác dụng trong game:** Xử lý toàn bộ các tương tác không cản đường: chạm xu để ăn, rơi xuống vực để mất mạng, chạm cờ để qua màn, húc đầu vào đáy gạch `?` để lấy thưởng, và kiểm tra Mario đạp đầu Goomba hay bị Goomba đụng ngang.

#### `CollisionShape2D` & `RectangleShape2D`
- **Là gì:** `CollisionShape2D` là node bắt buộc phải có bên trong `CharacterBody2D` / `StaticBody2D` / `Area2D` để định nghĩa vùng va chạm; `RectangleShape2D` là hình khối chữ nhật gán vào `Shape` của nó.
- **Áp dụng ở đâu:** Làm node con của `Player`, `EnemyGoomba`, `Coin`, `QuestionBlock`, `Ground`, `Platform`, `Pipe`, `KillZone`, `GoalFlag`.
- **Tác dụng trong game:** Xác định chính xác kích thước hitbox (ví dụ Mario là `14x24`, đồng xu là `12x14`, hố vực là `2400x64`) để engine tính toán va chạm chuẩn xác.

---

### 1.3. Nhóm Đồ họa, Hiệu ứng & Thời gian

#### `Sprite2D`
- **Là gì:** Node chuyên hiển thị hình ảnh 2D (`.png`), hỗ trợ chia khung sprite sheet (`hframes`, `Frame`), lật hình (`FlipH`) và lặp họa tiết (`texture_repeat`, `region_enabled`).
- **Áp dụng ở đâu:**
  - Node `Visual` trong `Player.tscn`, `EnemyGoomba.tscn`, `Coin.tscn`, `QuestionBlock.tscn`.
  - Node `Visual` của `Ground`, `Platform`, `Pipe` và các node `Tree*`, `Bush*` trong `Level1/2/3.tscn`.
- **Tác dụng trong game:** Hiển thị toàn bộ hình ảnh nhân vật, quái, vật phẩm và bản đồ trực tiếp ngay trong Design View của Godot Editor và chạy animation đổi frame lúc chơi.

#### `ColorRect`
- **Là gì:** Node hình chữ nhật tô một màu đơn sắc.
- **Áp dụng ở đâu:** Hai node `Pole` (cán cờ) và `Flag` (lá cờ đỏ) bên trong `GoalFlag` của `Level1/2/3.tscn`.
- **Tác dụng trong game:** Vẽ nhanh cột cờ về đích ở cuối mỗi màn chơi.

#### `Texture2D`
- **Là gì:** Kiểu tài nguyên đại diện cho một file ảnh đã được Godot nạp vào bộ nhớ (`GD.Load<Texture2D>(...)`).
- **Áp dụng ở đâu:** Trong `scripts/QuestionBlock.cs`.
- **Tác dụng trong game:** Dùng để thay ảnh khối gạch `?` màu vàng sang ảnh `question_block_used.png` màu nâu xám ngay sau khi Mario húc đầu vào.

#### `Tween`
- **Là gì:** Bộ tạo hiệu ứng chuyển động mượt theo thời gian bằng code (thay đổi dần vị trí, màu sắc, độ mờ...).
- **Áp dụng ở đâu:**
  - `scripts/QuestionBlock.cs` (hàm `PlayBumpAnimation`).
  - `scripts/Player.cs` (hàm `PlayHurtBlink`).
- **Tác dụng trong game:** Làm khối gạch `?` nảy lên `6px` rồi hạ xuống khi bị húc; làm Mario nhấp nháy độ mờ (`modulate:a`) liên tục trong `1.2s` sau khi mất mạng hồi sinh.

#### `SceneTreeTimer`
- **Là gì:** Bộ đếm thời gian dùng một lần do cây scene tạo ra (`GetTree().CreateTimer(seconds)`).
- **Áp dụng ở đâu:** Trong hàm `OnGoalReached` của `scripts/GameManager.cs`.
- **Tác dụng trong game:** Dừng `1.5` giây để người chơi thấy thông báo `STAGE 1-X CLEAR!` và nghe hết nhạc thắng màn trước khi tự động nạp màn tiếp theo.

---

### 1.4. Nhóm Giao diện (UI Control)

#### `PanelContainer` & `MarginContainer`
- **Là gì:** `PanelContainer` tạo khung hộp có nền tối mặc định; `MarginContainer` tạo lề đệm xung quanh các phần tử UI bên trong.
- **Áp dụng ở đâu:** `StartOverlay` và `TopBar` trong `scenes/HUD.tscn`.
- **Tác dụng trong game:** Tạo hộp thoại Start Game gọn đẹp ở giữa màn hình và giữ thanh điểm `TopBar` cách mép trên/trái/phải một khoảng hợp lý.

#### `HBoxContainer` & `VBoxContainer`
- **Là gì:** Các khung bố cục tự động xếp node con theo hàng ngang (`HBox`) hoặc cột dọc (`VBox`).
- **Áp dụng ở đâu:** `TopBar/HBoxContainer` và `StartOverlay/.../VBoxContainer` trong `scenes/HUD.tscn`.
- **Tác dụng trong game:** Tự động dàn đều 5 nhãn thông số (`WORLD`, `SCORE`, `COINS`, `LIVES`, `TIME`) trên cùng một hàng ngang, và xếp dọc tiêu đề + hướng dẫn + nút bấm ở màn hình Start.

#### `Label` & `Button`
- **Là gì:** `Label` dùng để hiển thị văn bản; `Button` là nút bấm có sự kiện `Pressed`.
- **Áp dụng ở đâu:** Các nhãn `WorldLabel`, `ScoreLabel`, `CoinsLabel`, `LivesLabel`, `TimeLabel`, `StatusLabel` và nút `StartButton` trong `scenes/HUD.tscn`.
- **Tác dụng trong game:** Hiển thị điểm số, số xu, mạng, thời gian, thông báo thắng/thua và cho phép người chơi bấm `START GAME` để bắt đầu.

---

### 1.5. Nhóm Âm thanh

#### `AudioStreamPlayer` & `AudioStreamWav`
- **Là gì:** `AudioStreamWav` là dữ liệu sóng âm thanh (16-bit PCM); `AudioStreamPlayer` là thiết bị phát âm thanh ra loa.
- **Áp dụng ở đâu:** Bên trong `scripts/AudioManager.cs` (tạo 6 `AudioStreamPlayer` và 6 `AudioStreamWav`).
- **Tác dụng trong game:** Tổng hợp sẵn các hiệu ứng âm thanh (nhảy, ăn xu, đạp quái, mất mạng, qua màn, game over) và phát đồng thời nhiều âm thanh mà không bị ngắt quãng.

---

## 2. File `.tscn` là gì, công dụng và cách tạo

### 2.1. `.tscn` là gì và công dụng?
- **`.tscn` (Text Scene)** là file mô tả một **Scene** (cảnh hoặc đối tượng tái sử dụng, tương tự *Prefab* trong Unity).
- Mỗi `.tscn` chứa **cây các Node (Scene Tree)**, các tài nguyên đi kèm (ảnh `.png`, script `.cs`, hình va chạm `RectangleShape2D`) và các thuộc tính đã cấu hình trong Editor.
- **Công dụng:**
  - Tách nhỏ game thành từng khối độc lập: `Player.tscn`, `Coin.tscn`, `EnemyGoomba.tscn`, `QuestionBlock.tscn`, `HUD.tscn`.
  - Kéo thả (instance) nhiều lần vào các màn chơi (`Level1.tscn`, `Level2.tscn`, `Level3.tscn`). Khi sửa `Coin.tscn`, toàn bộ đồng xu ở cả 3 màn tự động cập nhật theo.

### 2.2. Cách tạo file `.tscn` trong Godot Editor
1. Trên menu chọn **Scene → New Scene** (hoặc nhấn `Ctrl + N`).
2. Chọn Node gốc phù hợp:
   - Nhân vật di chuyển: chọn `CharacterBody2D`
   - Vùng nhặt vật phẩm / bẫy: chọn `Area2D`
   - Giao diện HUD: chọn `CanvasLayer`
   - Màn chơi: chọn `Node2D`
3. Thêm các Node con (nhấn `Ctrl + A`), ví dụ `Sprite2D` (kéo ảnh `.png` vào ô **Texture**) và `CollisionShape2D` (chọn `RectangleShape2D` ở ô **Shape**).
4. Nhấn `Ctrl + S` để lưu thành file `.tscn` trong thư mục `scenes/`.

### 2.3. Cấu trúc bên trong một file `.tscn`
```ini
[gd_scene load_steps=4 format=3]                      ; Khai báo file Scene

[ext_resource type="Script" path="res://scripts/Coin.cs" id="1_coin"]       ; Tài nguyên ngoài (.cs, .png, .tscn khác)
[ext_resource type="Texture2D" path="res://assets/sprites/coin.png" id="2_tex"]

[sub_resource type="RectangleShape2D" id="RectangleShape2D_coin"]           ; Tài nguyên nội bộ tạo riêng cho scene này
size = Vector2(12, 14)

[node name="Coin" type="Area2D"]                       ; Node gốc và script gắn vào nó
script = ExtResource("1_coin")

[node name="CollisionShape2D" type="CollisionShape2D" parent="."]
shape = SubResource("RectangleShape2D_coin")

[node name="Visual" type="Sprite2D" parent="."]
texture = ExtResource("2_tex")
```

---

## 3. Cách liên kết `.tscn` với code C# (`.cs`)

### 3.1. Quy tắc bắt buộc trong C#
1. **Khai báo `partial class`:** Godot dùng Source Generator để tự sinh code kết nối Signal/Export, nên class C# bắt buộc có từ khóa `partial`.
2. **Kế thừa đúng kiểu Node gốc:** Nếu Node trong `.tscn` có `type="CharacterBody2D"`, thì class C# phải kế thừa `: CharacterBody2D`.
3. **Tên file trùng tên class:** Ví dụ `Player.cs` ↔ `public partial class Player : CharacterBody2D`.

### 3.2. Cách gắn Script trong Godot Editor
1. Chọn Node cần viết code trong cây **Scene**.
2. Bấm biểu tượng **Attach Script** (cuộn giấy có dấu `+`) ở góc trên bảng Scene.
3. Chọn **Language: C#**, trỏ **Path** tới file `res://scripts/TenScript.cs` và bấm **Create / Load**.
4. Godot tự ghi dòng `script = ExtResource(...)` vào file `.tscn`.
5. **Lưu ý quan trọng:** Sau khi tạo hoặc sửa code C#, luôn bấm nút **Build** (hình cái búa) trong Godot (hoặc `dotnet build`) để Godot cập nhật assembly `.dll`.

### 3.3. Cách trao đổi dữ liệu giữa `.tscn` (Designer) và `.cs` (Code)
- **`[Export]`:** Đưa biến C# ra bảng **Inspector** của Godot Editor để chỉnh thông số trực tiếp không cần sửa code (ví dụ `WalkSpeed`, `JumpVelocity`, `LevelPaths`).
- **`GetNodeOrNull<T>("DuongDanNode")`:** Lấy tham chiếu đến Node con trong `.tscn` để điều khiển (ví dụ `GetNodeOrNull<Sprite2D>("Visual")`).
- **`[Signal]`:** Phát sự kiện từ đối tượng con (ví dụ `Coin.Collected`, `Player.Jumped`, `GoalFlag.GoalReached`) để `GameManager.cs` lắng nghe và xử lý tập trung.

---

## 4. Bảng ánh xạ cụ thể: File `.tscn` đang link với code C# nào?

| File `.tscn` | Node được gắn Script | File C# liên kết (`.cs`) | Kế thừa Godot Class | Scene con được nhúng bên trong |
| :--- | :--- | :--- | :--- | :--- |
| [Main.tscn](./scenes/Main.tscn) | `Main` (Root) | [GameManager.cs](./scripts/GameManager.cs) | `Node2D` | `HUD.tscn` |
| [Main.tscn](./scenes/Main.tscn) | `AudioManager` | [AudioManager.cs](./scripts/AudioManager.cs) | `Node` | *(không có)* |
| [HUD.tscn](./scenes/HUD.tscn) | `HUD` (Root) | [HUD.cs](./scripts/HUD.cs) | `CanvasLayer` | *(không có)* |
| [Player.tscn](./scenes/Player.tscn) | `Player` (Root) | [Player.cs](./scripts/Player.cs) | `CharacterBody2D` | *(không có)* |
| [EnemyGoomba.tscn](./scenes/EnemyGoomba.tscn) | `EnemyGoomba` (Root) | [EnemyGoomba.cs](./scripts/EnemyGoomba.cs) | `CharacterBody2D` | *(không có)* |
| [Coin.tscn](./scenes/Coin.tscn) | `Coin` (Root) | [Coin.cs](./scripts/Coin.cs) | `Area2D` | *(không có)* |
| [QuestionBlock.tscn](./scenes/QuestionBlock.tscn) | `QuestionBlock` (Root) | [QuestionBlock.cs](./scripts/QuestionBlock.cs) | `StaticBody2D` | *(không có)* |
| [Level1.tscn](./scenes/levels/Level1.tscn) | `Backdrop` | [CartoonBackdrop.cs](./scripts/visuals/CartoonBackdrop.cs) | `Node2D` | `Player.tscn`, `EnemyGoomba.tscn`, `Coin.tscn`, `QuestionBlock.tscn` |
| [Level1.tscn](./scenes/levels/Level1.tscn) | `KillZone` | [KillZone.cs](./scripts/KillZone.cs) | `Area2D` | *(nằm trong Level1)* |
| [Level1.tscn](./scenes/levels/Level1.tscn) | `GoalFlag` | [GoalFlag.cs](./scripts/GoalFlag.cs) | `Area2D` | *(nằm trong Level1)* |
| [Level2.tscn](./scenes/levels/Level2.tscn) | `Backdrop`, `KillZone`, `GoalFlag` | [CartoonBackdrop.cs](./scripts/visuals/CartoonBackdrop.cs), [KillZone.cs](./scripts/KillZone.cs), [GoalFlag.cs](./scripts/GoalFlag.cs) | `Node2D`, `Area2D` | `Player.tscn`, `EnemyGoomba.tscn`, `Coin.tscn`, `QuestionBlock.tscn` |
| [Level3.tscn](./scenes/levels/Level3.tscn) | `Backdrop`, `KillZone`, `GoalFlag` | [CartoonBackdrop.cs](./scripts/visuals/CartoonBackdrop.cs), [KillZone.cs](./scripts/KillZone.cs), [GoalFlag.cs](./scripts/GoalFlag.cs) | `Node2D`, `Area2D` | `Player.tscn`, `EnemyGoomba.tscn`, `Coin.tscn`, `QuestionBlock.tscn` |

*(Ghi chú: `GameManager.cs` nạp động `Level1.tscn`, `Level2.tscn`, `Level3.tscn` lúc chạy thông qua thuộc tính `LevelPaths` và `GD.Load<PackedScene>()`.)*

---

## 5. Class Diagram (Sơ đồ lớp dự án)

```mermaid
classDiagram
    direction TB

    class Node
    class Node2D
    class CharacterBody2D
    class StaticBody2D
    class Area2D
    class CanvasLayer

    Node <|-- Node2D
    Node <|-- CanvasLayer
    Node <|-- AudioManager
    Node2D <|-- CharacterBody2D
    Node2D <|-- StaticBody2D
    Node2D <|-- Area2D
    Node2D <|-- GameManager
    Node2D <|-- CartoonBackdrop

    CharacterBody2D <|-- Player
    CharacterBody2D <|-- EnemyGoomba
    StaticBody2D <|-- QuestionBlock
    Area2D <|-- Coin
    Area2D <|-- KillZone
    Area2D <|-- GoalFlag
    CanvasLayer <|-- HUD

    class GameManager {
        +int InitialLives
        +float LevelTimeSeconds
        +string[] LevelPaths
        -LoadLevel(int index)
        -ConnectLevelSignals(Node level)
        -HandlePlayerLifeLost(Player player)
        -OnGoalReached(Player player)
    }

    class HUD {
        <<signal>> StartGameRequested()
        +UpdateStats(levelNumber, score, coins, lives, time)
        +ShowStatus(string message)
        +ShowStartScreen()
        +HideStartScreen()
    }

    class AudioManager {
        +PlayJump()
        +PlayCoin()
        +PlayStomp()
        +PlayHurt()
        +PlayStageClear()
        +PlayGameOver()
    }

    class Player {
        <<signal>> Jumped()
        +float WalkSpeed
        +float RunSpeed
        +float JumpVelocity
        +Bounce(float bounceVelocity)
        +PlayHurtBlink(float duration)
    }

    class EnemyGoomba {
        <<signal>> Defeated(int scoreValue)
        <<signal>> PlayerHit(Player player)
        +float MoveSpeed
        +int Direction
    }

    class Coin {
        <<signal>> Collected(int coinValue, int scoreValue)
    }

    class QuestionBlock {
        <<signal>> BlockHit(int rewardCoins, int rewardScore)
    }

    class KillZone {
        <<signal>> PlayerFell(Player player)
    }

    class GoalFlag {
        <<signal>> GoalReached(Player player)
    }

    class CartoonBackdrop {
        +BackdropTheme Theme
    }

    GameManager --> HUD : updates & listens StartGameRequested
    GameManager --> AudioManager : triggers SFX
    GameManager ..> Player : spawns & listens Jumped
    GameManager ..> EnemyGoomba : listens Defeated / PlayerHit
    GameManager ..> Coin : listens Collected
    GameManager ..> QuestionBlock : listens BlockHit
    GameManager ..> KillZone : listens PlayerFell
    GameManager ..> GoalFlag : listens GoalReached
    EnemyGoomba ..> Player : calls Bounce() on stomp
```
