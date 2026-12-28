# LOVE RUN 模型原始碼

遊戲裡的新郎新娘、NPC、道具和地面障礙物，都是由這裡的程式產生的。
輸出結果放在 `Assets/Wedding/Resources/Figures/`，Unity 只讀取那個資料夾，不會用到這裡的檔案。

需要 Node.js；貼圖和預覽另外需要 ffmpeg。以下指令都在這個資料夾執行。

| 要做的事 | 指令 |
|---|---|
| 第一次使用，先建立輸出資料夾 | `mkdir out` |
| 重新產生全部模型 | `node bake.mjs ../../Assets/Wedding/Resources/Figures` |
| 只產生指定的模型 | `node bake.mjs ../../Assets/Wedding/Resources/Figures heart,rose` |
| 調整人物胖瘦、頭身比例 | 修改 `full.mjs` 開頭的 `HIM`、`HER`、`GOWN` 數值，再重新產生全部模型 |
| 預覽模型（存成 `out/view.jpg`） | `node view.mjs her -v front,quarter,side` |
| 重畫臉部與布料貼圖 | `node faces.mjs out`，再 `node weave.mjs`，最後 `node textures.mjs ../../Assets/Wedding/Resources/Figures` |

| 檔案 | 內容 |
|---|---|
| `cast.mjs` | 新郎新娘的三套服裝、所有模型的清單 |
| `folk.mjs` | NPC |
| `body.mjs`、`hair.mjs`、`formal.mjs`、`parts.mjs`、`full.mjs` | 臉型與身體、髮型、禮服、共用部件、體型胖瘦 |
| `faces.mjs` | 臉部表情 |
| `goods.mjs` | 道具與障礙物 |
| `ride.mjs` | 味噌豬、暴衝機車 |
| `sdf.mjs`、`sweep.mjs`、`mesh.mjs`、`rig.mjs`、`work.mjs`、`bake.mjs` | 雕塑、網格、骨架與打包工具 |

高空障礙物和各關卡的建築不在這裡，由 `Assets/Wedding/Scripts/Scenery*.cs` 在遊戲中直接產生。
