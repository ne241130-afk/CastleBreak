# Unityでの設定手順

## 1. スクリプトを入れる

このフォルダ内の `.cs` ファイルを、Unityプロジェクトの `Assets/Scripts` などに入れてください。

- `MagicShooter.cs`
- `MagicProjectile.cs`
- `CastleHealth.cs`
- `CastleRespawner.cs`
- `CastleHpGauge.cs`
- `ArrowSceneSwitcher.cs`
- `PlayerHealth.cs`
- `EnemyHealth.cs`
- `EnemyMover.cs`
- `EnemyAttackOnTouch.cs`
- `EnemyHpGauge.cs`
- `EnemySpawnController.cs`

## 2. 魔法プレハブを作る

1. 魔法用のGameObjectを作る
2. `SpriteRenderer` を付けて、魔法の見た目を設定する
3. `CircleCollider2D` などの `Collider2D` を付ける
4. Colliderの `Is Trigger` をオンにする
5. `MagicProjectile` を付ける
6. ProjectビューへドラッグしてPrefab化する

`MagicProjectile` を付けると `Rigidbody2D` も自動で必要になります。実行時に重力なし・Kinematicに設定されます。

## 3. キャラクターに発射機能を付ける

1. キャラクターのGameObjectに `MagicShooter` を付ける
2. `Magic Prefab` に、手順2で作った魔法プレハブを入れる
3. キャラクターの杖先に空の子オブジェクトを作り、名前を `FirePoint` にする
4. `Fire Point` に、その `FirePoint` を入れる
5. 魔法発射音を入れたい場合は `Shoot Sound` に効果音を入れる

これで `Enter` または `Space` キーで魔法を発射できます。

## 4. 城にHPを付ける

1. 城のGameObjectに `BoxCollider2D` などの `Collider2D` を付ける
2. 城のGameObjectに `CastleHealth` を付ける
3. `Max Hp` を `10` にする
4. ダメージ音を入れたい場合は `Damage Sound` に効果音を入れる
5. 消滅音を入れたい場合は `Collapse Sound` に効果音を入れる

魔法が1回当たるたびにHPが1減り、10回当たるとHPが0になります。

## 5. HPゲージを作る

1. `Canvas` を作る
2. Canvasの中にゲージ用のUIを作る
3. 緑で減っていく部分に `Image` を使う
4. 緑の `Image` の `Image Type` を `Filled` にする
5. 横バーにしたい場合は `Fill Method` を `Horizontal` にする
6. 画像のような円形ゲージにしたい場合は `Fill Method` を `Radial 360` にする
7. ゲージ全体のGameObjectに `CanvasGroup` と `CastleHpGauge` を付ける
8. `Castle` に城のGameObjectを入れる
9. `Fill Image` に緑の `Image` を入れる

`Hide While Full` がオンの場合、城が無傷の間はゲージが非表示になります。魔法が当たると出現し、HPが0になると緑の部分が0になって見えなくなります。

## 6. Rキーで復活できるようにする

1. 空のGameObjectを作り、名前を `GameManager` にする
2. `GameManager` に `CastleRespawner` を付ける
3. `Castle` に、シーン内の城のGameObjectを入れる

これで `R` キーを押すと城が再生成されます。既存の城を復活させる方式なので、複数の城は生成されません。

## 注意

- 2Dの当たり判定を使っているので、城と魔法にはどちらも `Collider2D` が必要です。
- 魔法側のColliderは `Is Trigger` をオンにしてください。
- 魔法の加速は `MagicShooter` の `Acceleration` で調整できます。
- 城の崩れ方は `CastleHealth` の `Collapse Duration`、`Collapse Drop Distance`、`Collapse Rotation` で調整できます。
- 効果音は `AudioClip` を各項目に入れるだけで再生できます。`AudioSource` は未設定でも再生されます。

## 7. 矢印キーでシーンを切り替える

1. いままで使っていたシーンと、新しく作ったシーンを保存する
2. `File > Build Profiles` または `File > Build Settings` を開く
3. `Scenes In Build` に2つのシーンを追加する
4. 空のGameObjectを作り、名前を `SceneSwitcher` にする
5. `SceneSwitcher` に `ArrowSceneSwitcher` を付ける
6. `Left Scene Name` に、左矢印で移動したい今までのシーン名を入れる
7. `Right Scene Name` に、右矢印で移動したい新しいシーン名を入れる

シーン名はProjectビューにある `.unity` ファイル名と同じにしてください。たとえば `MainScene.unity` なら、入力する名前は `MainScene` です。

## 8. 発展: 敵を城の入り口から出す

### プレイヤー側

1. キャラクターのGameObjectに `PlayerHealth` を付ける
2. `Max Hp` を `10` にする
3. キャラクターに `Collider2D` を付ける

### 敵Prefabを2種類作る

通常敵Prefab:

1. 敵のGameObjectを作る
2. `SpriteRenderer` を付ける
3. `Collider2D` を付ける
4. `EnemyHealth` を付け、`Max Hp` を `2` にする
5. `EnemyMover` を付ける
6. `EnemyAttackOnTouch` を付け、`Attack Power` を `1` にする
7. ProjectビューへドラッグしてPrefab化する

レア敵Prefab:

1. 通常敵Prefabを複製する
2. 見た目を変える
3. `EnemyHealth` の `Max Hp` を `5` にする
4. `EnemyAttackOnTouch` の `Attack Power` を `3` にする
5. 必要なら `EnemyMover` の `Move Speed` を変える

### 敵のHPゲージ

敵Prefabの子にWorld Space Canvasを作り、常に表示するHPバーを置きます。

1. 敵Prefabの子に `Canvas` を作る
2. Canvasの `Render Mode` を `World Space` にする
3. Canvasを敵の頭上に移動する
4. Scaleを小さくする。例: `0.01, 0.01, 0.01`
5. 緑の `Image` を置き、`Image Type` を `Filled`、`Fill Method` を `Horizontal` にする
6. Canvasまたはゲージ親に `EnemyHpGauge` を付ける
7. `Fill Image` に緑のImageを入れる

敵のHPゲージは常時表示され、魔法が当たると緑部分が減ります。

### 城の入り口にスポーン地点を作る

1. 城の入り口あたりに空のGameObjectを作る
2. 名前を `EnemySpawnPoint` にする
3. 位置を城の入口付近に合わせる

### 敵生成コントローラー

1. 空のGameObjectを作り、名前を `EnemySpawner` にする
2. `EnemySpawnController` を付ける
3. `Common Enemy Prefab` に通常敵Prefabを入れる
4. `Rare Enemy Prefab` にレア敵Prefabを入れる
5. `Spawn Point` に `EnemySpawnPoint` を入れる
6. `Player Target` にキャラクターを入れる
7. `Source Castle` に城を入れる
8. `Spawn Interval` で通常敵の出現間隔を調整する
9. `Rare Spawn Chance` でレア敵の出現確率を調整する

通常敵は毎回出現し、レア敵は確率で追加出現します。
`Source Castle` を入れておくと、城が崩れている間は敵が出なくなります。

### 実行中に出現頻度を変えるボタン

CanvasにButtonを4つ作り、各Buttonの `On Click` に `EnemySpawner` を入れて、以下の関数を選んでください。

- `IncreaseSpawnFrequency`: 通常敵の出現頻度を上げる
- `DecreaseSpawnFrequency`: 通常敵の出現頻度を下げる
- `IncreaseRareFrequency`: レア敵の出現率を上げる
- `DecreaseRareFrequency`: レア敵の出現率を下げる

現在の設定を画面に表示したい場合は、UI Textを作って `Status Text` に入れてください。
