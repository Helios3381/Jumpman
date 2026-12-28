using System.Collections.Generic;
using UnityEngine;

namespace WeddingRun
{
    /// <summary>What happens when the couple touches a thing.</summary>
    public enum ItemKind { Good, Bad, Obstacle, Shield }

    /// <summary>Every 3D model that can appear on the course.</summary>
    public enum ModelId
    {
        // + score
        Heart, Ring, RedPacket, PineappleBun, GongCandy, BubbleTea, EbiFry, MisoKatsu, WeddingCookie,
        Rose, SweetTea,
        // power-up
        Shield,
        // - score
        AlarmClock, Briefcase, RainCloud,
        // game over
        Cone, Barrier, GiftStack1, GiftStack2, GiftStack3, LiquorJar, BrickWall, Scooter, Suitcase, ChampagneTower,
        // game over unless you slide under
        OverheadSign, OverheadBanner, OverheadFirecracker, OverheadNoren, OverheadGarland, OverheadBaxian,
        // special obstacles
        SumoPig,                                   // Nagoya miso pig: charges at you — jump!
        ScooterRider                               // Taipei scooter rider: charges at you — jump!
    }

    public class ItemDef
    {
        public ModelId id;
        public ItemKind kind;
        public string nameZh, nameEn, nameJa;     // shown in legend / game over
        public string popup, popupEn, popupJa;    // floating text when touched
        public string Name => Loc.T(nameZh, nameEn, nameJa);
        public string Popup => Loc.T(popup, popupEn ?? nameEn, popupJa ?? nameJa);
        public int points;         // +/- score
        public float radius;       // pickups: sphere radius
        public Vector2 size;       // obstacles: width / height
        public bool tall;          // needs a high jump
        public bool overhead;      // hangs above the road: slide under it
        public float charge;       // extra speed: runs towards the player
        public const float OverheadClearance = 1.15f; // bottom edge of overhead obstacles

        public static readonly Dictionary<ModelId, ItemDef> All = new Dictionary<ModelId, ItemDef>();

        static void Add(ItemDef d) { All[d.id] = d; }

        static ItemDef()
        {
            // ---------- good ----------
            Add(new ItemDef { id = ModelId.Heart, nameEn = "Heart", nameJa = "ハート", popupEn = "Love", popupJa = "ハート", kind = ItemKind.Good, nameZh = "愛心", popup = "愛心", points = 10, radius = 0.6f });
            Add(new ItemDef { id = ModelId.Ring, nameEn = "Ring", nameJa = "指輪", popupEn = "Ring!", popupJa = "指輪！", kind = ItemKind.Good, nameZh = "婚戒", popup = "婚戒!", points = 50, radius = 0.65f });
            Add(new ItemDef { id = ModelId.RedPacket, nameEn = "Red Packet", nameJa = "ご祝儀袋", popupEn = "Lucky!", popupJa = "ご祝儀！", kind = ItemKind.Good, nameZh = "紅包", popup = "紅包大吉!", points = 88, radius = 0.65f });
            Add(new ItemDef { id = ModelId.PineappleBun, nameEn = "Pineapple Bun", nameJa = "パイナップルパン", popupEn = "Pineapple Bun", popupJa = "パイナップルパン", kind = ItemKind.Good, nameZh = "菠蘿包", popup = "菠蘿包", points = 20, radius = 0.6f });
            Add(new ItemDef { id = ModelId.GongCandy, nameEn = "Peanut Candy", nameJa = "ピーナッツ菓子", popupEn = "Peanut Candy", popupJa = "ピーナッツ菓子", kind = ItemKind.Good, nameZh = "金門貢糖", popup = "貢糖", points = 20, radius = 0.6f });
            Add(new ItemDef { id = ModelId.BubbleTea, nameEn = "Bubble Tea", nameJa = "タピオカミルクティー", popupEn = "Bubble Tea", popupJa = "タピオカ", kind = ItemKind.Good, nameZh = "珍珠奶茶", popup = "珍奶", points = 20, radius = 0.6f });
            Add(new ItemDef { id = ModelId.EbiFry, nameEn = "Ebi Fry", nameJa = "エビフライ", popupEn = "Ebi Fry", popupJa = "エビフライ", kind = ItemKind.Good, nameZh = "名古屋炸蝦", popup = "炸蝦", points = 20, radius = 0.6f });
            Add(new ItemDef { id = ModelId.MisoKatsu, nameEn = "Miso Katsu", nameJa = "味噌カツ", popupEn = "Miso Katsu", popupJa = "味噌カツ", kind = ItemKind.Good, nameZh = "味噌豬排", popup = "味噌豬排", points = 25, radius = 0.6f });
            Add(new ItemDef { id = ModelId.WeddingCookie, nameEn = "Wedding Pastry", nameJa = "喜餅", popupEn = "Wedding Pastry", popupJa = "喜餅", kind = ItemKind.Good, nameZh = "喜餅", popup = "喜餅", points = 30, radius = 0.6f });
            Add(new ItemDef { id = ModelId.Rose, nameEn = "Red Rose", nameJa = "赤いバラ", popupEn = "Romantic!", popupJa = "ロマンチック！", kind = ItemKind.Good, nameZh = "紅玫瑰", popup = "好浪漫!", points = 40, radius = 0.6f });
            Add(new ItemDef { id = ModelId.SweetTea, nameEn = "Sweet Tea", nameJa = "甘いお茶", popupEn = "Sweet tea!", popupJa = "お茶をどうぞ！", kind = ItemKind.Good, nameZh = "甜茶", popup = "奉甜茶!", points = 25, radius = 0.6f });
            Add(new ItemDef { id = ModelId.Shield, nameEn = "Lucky Shield", nameJa = "「囍」シールド", popupEn = "Shield GET!", popupJa = "シールドGET！", kind = ItemKind.Shield, nameZh = "囍字護盾", popup = "護盾 GET!", points = 0, radius = 0.65f });

            // ---------- bad ----------
            Add(new ItemDef { id = ModelId.AlarmClock, nameEn = "Alarm Clock (late)", nameJa = "目覚まし（遅刻）", popupEn = "Late!", popupJa = "遅刻だ！", kind = ItemKind.Bad, nameZh = "鬧鐘 (遲到)", popup = "遲到啦!", points = -20, radius = 0.5f });
            Add(new ItemDef { id = ModelId.Briefcase, nameEn = "Briefcase (overtime)", nameJa = "カバン（残業）", popupEn = "Overtime...", popupJa = "また残業…", kind = ItemKind.Bad, nameZh = "公事包 (加班)", popup = "又要加班…", points = -30, radius = 0.5f });
            Add(new ItemDef { id = ModelId.RainCloud, nameEn = "Rain Cloud", nameJa = "雨雲", popupEn = "Rain...", popupJa = "雨だ…", kind = ItemKind.Bad, nameZh = "烏雲 (壞天氣)", popup = "下雨了…", points = -15, radius = 0.75f });

            // ---------- obstacles (game over) ----------
            Add(new ItemDef { id = ModelId.Cone, nameEn = "Traffic Cone", nameJa = "カラーコーン", kind = ItemKind.Obstacle, nameZh = "三角錐", size = new Vector2(0.9f, 1.1f) });
            Add(new ItemDef { id = ModelId.Barrier, nameEn = "Barrier", nameJa = "バリケード", kind = ItemKind.Obstacle, nameZh = "路邊欄杆", size = new Vector2(1.6f, 1.2f) });
            Add(new ItemDef { id = ModelId.GiftStack1, nameEn = "Gift Box", nameJa = "プレゼント", kind = ItemKind.Obstacle, nameZh = "禮物盒", size = new Vector2(1.0f, 0.95f) });
            Add(new ItemDef { id = ModelId.GiftStack2, nameEn = "Gift Pile", nameJa = "プレゼントの山", kind = ItemKind.Obstacle, nameZh = "禮物堆", size = new Vector2(1.0f, 1.75f) });
            Add(new ItemDef { id = ModelId.GiftStack3, nameEn = "Gift Tower", nameJa = "プレゼントタワー", kind = ItemKind.Obstacle, nameZh = "禮物山", size = new Vector2(1.0f, 2.55f), tall = true });
            Add(new ItemDef { id = ModelId.LiquorJar, nameEn = "Kaoliang Liquor Jar", nameJa = "高粱酒のかめ", kind = ItemKind.Obstacle, nameZh = "金門高粱酒甕", size = new Vector2(1.1f, 1.45f) });
            Add(new ItemDef { id = ModelId.BrickWall, nameEn = "Brick Wall", nameJa = "レンガの塀", kind = ItemKind.Obstacle, nameZh = "紅磚矮牆", size = new Vector2(2.2f, 0.95f) });
            Add(new ItemDef { id = ModelId.Scooter, nameEn = "Scooter", nameJa = "スクーター", kind = ItemKind.Obstacle, nameZh = "台北機車", size = new Vector2(1.9f, 1.25f) });
            Add(new ItemDef { id = ModelId.Suitcase, nameEn = "Suitcase", nameJa = "スーツケース", kind = ItemKind.Obstacle, nameZh = "行李箱", size = new Vector2(0.9f, 1.35f) });
            Add(new ItemDef { id = ModelId.ChampagneTower, nameEn = "Champagne Tower", nameJa = "シャンパンタワー", kind = ItemKind.Obstacle, nameZh = "香檳塔", size = new Vector2(1.3f, 2.45f), tall = true });

            // overhead (slide under)
            Add(new ItemDef { id = ModelId.OverheadSign, nameEn = "Neon Sign", nameJa = "ネオン看板", kind = ItemKind.Obstacle, nameZh = "霓虹招牌", size = new Vector2(1.9f, 0), overhead = true });
            Add(new ItemDef { id = ModelId.OverheadBanner, nameEn = "Red Banner", nameJa = "赤い横断幕", kind = ItemKind.Obstacle, nameZh = "紅布條", size = new Vector2(2.0f, 0), overhead = true });
            Add(new ItemDef { id = ModelId.OverheadFirecracker, nameEn = "Firecrackers", nameJa = "爆竹", kind = ItemKind.Obstacle, nameZh = "鞭炮串", size = new Vector2(1.8f, 0), overhead = true });
            Add(new ItemDef { id = ModelId.OverheadNoren, nameEn = "Noren Curtain", nameJa = "のれん", kind = ItemKind.Obstacle, nameZh = "暖簾", size = new Vector2(2.0f, 0), overhead = true });
            Add(new ItemDef { id = ModelId.SumoPig, nameEn = "Miso Pig", nameJa = "味噌ブタ", kind = ItemKind.Obstacle, nameZh = "味噌豬", size = new Vector2(1.3f, 1.5f), charge = 7f });
            Add(new ItemDef { id = ModelId.ScooterRider, nameEn = "Speeding Scooter", nameJa = "暴走スクーター", kind = ItemKind.Obstacle, nameZh = "暴衝機車", size = new Vector2(1.9f, 1.5f), charge = 7f });
            Add(new ItemDef { id = ModelId.OverheadBaxian, nameEn = "Festive Banner", nameJa = "八仙彩", kind = ItemKind.Obstacle, nameZh = "八仙彩", size = new Vector2(2.0f, 0), overhead = true });
            Add(new ItemDef { id = ModelId.OverheadGarland, nameEn = "Wedding Garland", nameJa = "「囍」ガーランド", kind = ItemKind.Obstacle, nameZh = "囍字彩帶", size = new Vector2(2.1f, 0), overhead = true });
        }

        public static ItemDef Get(ModelId id) => All[id];
    }

    /// <summary>
    /// One chapter of the couple's story: 香港 → 台北 → 名古屋 → 名古屋港 → 金門 → 文定 → 婚禮會場, then the 4 cities loop (endless).
    /// Visual theme only — difficulty depends on total distance, see <see cref="Stages.DifficultyAt"/>.
    /// </summary>
    public class StageDef
    {
        public int index;          // order in the lap
        public int theme;          // which skyline / street props to build (0 HK, 1 Kinmen, 2 Taipei, 3 Nagoya, 4 Wedding, 5 Port of Nagoya)
        public string shortName;   // progress bar label
        public string nameZh, nameEn, nameJa;
        public string shortEn, shortJa;
        public string Name => Loc.T(nameZh, nameEn, nameJa);
        public string ShortName => Loc.T(shortName, shortEn, shortJa);
        public float length;       // metres
        public bool brideJoins;    // first lap: the bride appears from this stage on
        public ModelId[] foods;    // local bonus items
        public ModelId RandomFood => foods[Random.Range(0, foods.Length)];
        public ModelId[] obstacles;
        public ModelId overhead;   // slide-under obstacle for this city
        public ModelId? charger;   // obstacle that runs at the player in this city (jump!)
        public Color skyTop, skyBottom, fog, farGround, midGround, road, roadLine, curb, light, ambient, petalA, petalB;
        public float lightIntensity = 1.1f;
        public Color horizon;       // light along the horizon: lowest part of the sky and the haze in front of it
        public float night;         // 1 = moon and stars, 0 = sun
        public float moonlitWater;  // 1 = the moon is mirrored in the harbour behind the street
        public float startDistance; // within a lap (filled in automatically)
    }

    /// <summary>All difficulty knobs for a given distance.</summary>
    public struct Difficulty
    {
        public float speed;
        public float gapExtraMin, gapExtraMax;  // breathing room between patterns (metres)
        public float wObstacle, wGood, wBad;    // pattern weights
        public float tallChance;                // obstacle is a tall one (needs hold / double jump)
        public float doubleChance;              // two obstacles back-to-back
        public float slideChance;               // obstacle is an overhead one (slide under)
        public float mixChance;                 // jump obstacle immediately followed by slide obstacle (or reverse)
        public float rewardArcChance;           // heart arc above an obstacle
        public bool movingBad;                  // rain clouds bob up and down
    }

    public static class Stages
    {
        public static Color C(string hex) { ColorUtility.TryParseHtmlString(hex, out var c); return c; }

        public static readonly StageDef[] List =
        {
            new StageDef {
                index = 0, theme = 0, shortName = "香港", nameZh = "香港", nameEn = "HONG KONG", nameJa = "香港", shortEn = "Hong Kong", shortJa = "香港", length = 420,
                foods = new[] { ModelId.PineappleBun }, overhead = ModelId.OverheadSign,
                obstacles = new[] { ModelId.Cone, ModelId.Barrier, ModelId.GiftStack1, ModelId.GiftStack2, ModelId.GiftStack3 },
                skyTop = C("#4A3A92"), skyBottom = C("#D07FB4"), horizon = C("#FFC6B0"), fog = C("#A87DB4"), farGround = C("#2B3E76"), midGround = C("#5F5679"),
                road = C("#4C485E"), roadLine = C("#F4D35E"), curb = C("#BDB4CE"), night = 1, moonlitWater = 1,
                light = C("#FFE3EC"), ambient = C("#857AAE"), lightIntensity = 1.0f,
                petalA = C("#FFD86B"), petalB = C("#FF8FB1"),
            },
            new StageDef {
                index = 1, theme = 2, shortName = "台北", nameZh = "台北", nameEn = "TAIPEI", nameJa = "台北", shortEn = "Taipei", shortJa = "台北", length = 490, brideJoins = true,
                foods = new[] { ModelId.BubbleTea }, overhead = ModelId.OverheadBanner, charger = ModelId.ScooterRider,
                obstacles = new[] { ModelId.Scooter, ModelId.Cone, ModelId.GiftStack1, ModelId.GiftStack2, ModelId.GiftStack3, ModelId.Barrier },
                // night market at night
                skyTop = C("#17164A"), skyBottom = C("#463A86"), horizon = C("#A46FA6"), fog = C("#4C3F78"), farGround = C("#2F3154"), midGround = C("#574C64"),
                road = C("#464155"), roadLine = C("#F6E7A6"), curb = C("#81768F"), night = 1,
                light = C("#FFDAB4"), ambient = C("#8174AC"), lightIntensity = 1.0f,
                petalA = C("#FFB347"), petalB = C("#FF6B6B"),
            },
            new StageDef {
                index = 2, theme = 3, shortName = "名古屋", nameZh = "名古屋", nameEn = "NAGOYA", nameJa = "名古屋", shortEn = "Nagoya", shortJa = "名古屋", length = 420,
                foods = new[] { ModelId.EbiFry, ModelId.MisoKatsu }, overhead = ModelId.OverheadNoren, charger = ModelId.SumoPig,
                obstacles = new[] { ModelId.Suitcase, ModelId.Cone, ModelId.Barrier, ModelId.GiftStack1, ModelId.GiftStack2, ModelId.GiftStack3 },
                skyTop = C("#62AEEA"), skyBottom = C("#B4DDF8"), horizon = C("#FFE9EE"), fog = C("#E6DAEA"), farGround = C("#7DB88A"), midGround = C("#B0D596"),
                road = C("#8D8A9A"), roadLine = C("#FFFFFF"), curb = C("#D9D1DE"),
                light = C("#FFF3EA"), ambient = C("#9C9DBE"), lightIntensity = 1.0f,
                petalA = C("#FFC0D3"), petalB = C("#FFE4EE"),
            },
            new StageDef {
                // Garden Pier at night, where he proposed. First lap only: later laps skip it (see LoopOrder).
                index = 3, theme = 5, shortName = "名古屋港", nameZh = "名古屋港", nameEn = "Port of Nagoya", nameJa = "名古屋港", shortEn = "Port of Nagoya", shortJa = "名古屋港", length = 315,
                foods = new[] { ModelId.Rose }, overhead = ModelId.OverheadNoren,
                obstacles = new[] { ModelId.Suitcase, ModelId.Cone, ModelId.Barrier, ModelId.GiftStack1, ModelId.GiftStack2, ModelId.GiftStack3 },
                skyTop = C("#0D1138"), skyBottom = C("#2B2766"), horizon = C("#6C5BA6"), fog = C("#332E66"), farGround = C("#1C3B74"), midGround = C("#4F4A6C"),
                road = C("#3F3B53"), roadLine = C("#F6E7A6"), curb = C("#716A8B"), night = 1, moonlitWater = 1,
                light = C("#FFE4C6"), ambient = C("#7469AA"), lightIntensity = 0.97f,
                petalA = C("#FFE6A8"), petalB = C("#FFB0C8"),
            },
            new StageDef {
                index = 4, theme = 1, shortName = "金門", nameZh = "金門", nameEn = "KINMEN", nameJa = "金門", shortEn = "Kinmen", shortJa = "金門", length = 560,
                foods = new[] { ModelId.GongCandy }, overhead = ModelId.OverheadFirecracker,
                obstacles = new[] { ModelId.LiquorJar, ModelId.BrickWall, ModelId.Cone, ModelId.GiftStack2, ModelId.GiftStack3 },
                skyTop = C("#2F86DC"), skyBottom = C("#86C8F3"), horizon = C("#E4F6FB"), fog = C("#BFE0F2"), farGround = C("#2E9BB6"), midGround = C("#E3CDA2"),
                road = C("#C98E6B"), roadLine = C("#FFF3DE"), curb = C("#A8644C"),
                light = C("#FFF4E0"), ambient = C("#8FA5C2"), lightIntensity = 1.02f,
                petalA = C("#FFFFFF"), petalB = C("#FFE08A"),
            },
            new StageDef {
                // 文定: the engagement at the bride's family home in Kinmen (11 Oct 2026). First lap only.
                index = 5, theme = 6, shortName = "文定", nameZh = "文定", nameEn = "ENGAGEMENT", nameJa = "婚約（文定）", shortEn = "Engagement", shortJa = "婚約", length = 420,
                foods = new[] { ModelId.WeddingCookie, ModelId.SweetTea }, overhead = ModelId.OverheadBaxian,
                obstacles = new[] { ModelId.GiftStack1, ModelId.GiftStack2, ModelId.GiftStack3, ModelId.LiquorJar },
                skyTop = C("#63B4E8"), skyBottom = C("#BFE3EF"), horizon = C("#FFF1DC"), fog = C("#DDE4DF"), farGround = C("#49ACB9"), midGround = C("#E6CFA8"),
                road = C("#CBBCA6"), roadLine = C("#E5A93C"), curb = C("#A8644C"),
                light = C("#FFF0D6"), ambient = C("#A39CAA"), lightIntensity = 1.0f,
                petalA = C("#E5232E"), petalB = C("#F0B850"),
            },
            new StageDef {
                index = 6, theme = 4, shortName = "婚禮", nameZh = "婚禮會場", nameEn = "WEDDING", nameJa = "結婚式場", shortEn = "Wedding", shortJa = "結婚式", length = 700,
                foods = new[] { ModelId.WeddingCookie }, overhead = ModelId.OverheadGarland,
                obstacles = new[] { ModelId.GiftStack1, ModelId.GiftStack2, ModelId.ChampagneTower, ModelId.Suitcase, ModelId.GiftStack3 },
                skyTop = C("#5B46A0"), skyBottom = C("#EE93B8"), horizon = C("#FFCFC4"), fog = C("#C79CCB"), farGround = C("#5E9A6E"), midGround = C("#86B984"),
                road = C("#B3243B"), roadLine = C("#F2C66D"), curb = C("#F1E0DC"), night = 1,
                light = C("#FFE6D4"), ambient = C("#A08ABA"), lightIntensity = 1.0f,
                petalA = C("#FF6F91"), petalB = C("#FFD36E"),
            },
        };

        public static readonly float FirstLapLength;
        /// <summary>
        /// Later laps loop the 4 cities only (香港 → 台北 → 名古屋 → 金門): the port, the engagement and the wedding are
        /// first-lap story chapters, so they are skipped even though the port sits between Nagoya and Kinmen.
        /// </summary>
        public static readonly int[] LoopOrder = { 0, 1, 2, 4 };
        public static readonly float LoopLength;
        public static int LoopStages => LoopOrder.Length;
        public static bool InLoop(int index) => System.Array.IndexOf(LoopOrder, index) >= 0;
        static readonly float[] loopStart;   // start of each LoopOrder stage inside a later lap
        /// <summary>Port of Nagoya: first lap only, and kept off the progress bar until the couple arrives.</summary>
        public const int PortStage = 3;
        /// <summary>文定 (engagement): first lap only, revealed on arrival like the port.</summary>
        public const int EngagementStage = 5;
        public static bool HiddenUntilReached(int index) => index == PortStage || index == EngagementStage;

        static Stages()
        {
            float d = 0;
            foreach (var s in List) { s.startDistance = d; d += s.length; }
            FirstLapLength = d;
            loopStart = new float[LoopOrder.Length];
            d = 0;
            for (int k = 0; k < LoopOrder.Length; k++) { loopStart[k] = d; d += List[LoopOrder[k]].length; }
            LoopLength = d;
        }

        /// <summary>Where stage <paramref name="index"/> starts inside lap <paramref name="lap"/> (later laps skip the story chapters).</summary>
        static float LocalStart(int lap, int index) => lap == 0 ? List[index].startDistance : loopStart[Mathf.Max(0, System.Array.IndexOf(LoopOrder, index))];

        public static StageDef ByTheme(int theme)
        {
            foreach (var s in List) if (s.theme == theme) return s;
            return List[0];
        }

        public static int LapAt(float distance)
        {
            distance = Mathf.Max(0, distance);
            return distance < FirstLapLength ? 0 : 1 + Mathf.FloorToInt((distance - FirstLapLength) / LoopLength);
        }

        /// <summary>Distance inside the current lap.</summary>
        static float LocalDistance(float distance)
        {
            distance = Mathf.Max(0, distance);
            return distance < FirstLapLength ? distance : Mathf.Repeat(distance - FirstLapLength, LoopLength);
        }

        public static int IndexAt(float distance)
        {
            float d = LocalDistance(distance);
            if (LapAt(distance) > 0)
            {
                int k = 0;
                for (int i = 0; i < loopStart.Length; i++) if (d >= loopStart[i]) k = i;
                return LoopOrder[k];
            }
            int idx = 0;
            for (int i = 0; i < List.Length; i++) if (d >= List[i].startDistance) idx = i;
            return idx;
        }

        /// <summary>0..1 progress through the current stage.</summary>
        public static float StageProgress(float distance)
        {
            int i = IndexAt(distance);
            return Mathf.Clamp01((LocalDistance(distance) - LocalStart(LapAt(distance), i)) / List[i].length);
        }

        /// <summary>Visual theme at this distance.</summary>
        public static int ThemeAt(float distance) => List[IndexAt(distance)].theme;

        /// <summary>Absolute distance where stage <paramref name="index"/> of lap <paramref name="lap"/> starts.</summary>
        public static float StartOf(int lap, int index) =>
            (lap == 0 ? 0 : FirstLapLength + (lap - 1) * LoopLength) + LocalStart(lap, index);

        // ---------------- difficulty: grows with distance, forever ----------------
        public const float StartSpeed = 11f;
        public const float SpeedPerMetre = 0.004f;    // +4 m/s every 1000 m
        public const float MaxSpeed = 30f;
        public const float RampDistance = 4000f;     // distance over which density / mix reach their maximum

        public static float SpeedAt(float distance) => Mathf.Min(MaxSpeed, StartSpeed + Mathf.Max(0, distance) * SpeedPerMetre);

        // ---------------- score: the first lap is the story, so its metres are worth less ----------------
        public const float FirstLapPointsPerMetre = 0.7f;

        public static int DistancePoints(float distance)
        {
            distance = Mathf.Max(0, distance);
            float story = Mathf.Min(distance, FirstLapLength);
            return Mathf.FloorToInt(story * FirstLapPointsPerMetre + (distance - story));
        }

        public static Difficulty DifficultyAt(float distance)
        {
            float t = Mathf.Clamp01(distance / RampDistance);
            return new Difficulty
            {
                speed = SpeedAt(distance),
                gapExtraMin = Mathf.Lerp(3.5f, 0.5f, t),
                gapExtraMax = Mathf.Lerp(9f, 2.5f, t),
                wObstacle = Mathf.Lerp(0.50f, 0.66f, t),
                wGood = Mathf.Lerp(0.40f, 0.20f, t),
                wBad = Mathf.Lerp(0.10f, 0.14f, t),
                tallChance = distance < 150 ? 0 : Mathf.Lerp(0.08f, 0.35f, t),
                doubleChance = distance < 300 ? 0 : Mathf.Lerp(0.08f, 0.30f, t),
                slideChance = distance < FirstLapLength ? 0 : Mathf.Lerp(0.22f, 0.32f, t),   // slide-under obstacles from lap 2 on
                mixChance = distance < 600 ? 0 : Mathf.Lerp(0.10f, 0.35f, t),
                rewardArcChance = Mathf.Lerp(0.45f, 0.25f, t),
                movingBad = distance > 1200,
            };
        }

        /// <summary>0..1 position along the current lap for the HUD progress bar.</summary>
        public static float JourneyProgress(float distance)
        {
            float d = LocalDistance(distance);
            int i = IndexAt(distance);
            int lap = LapAt(distance);
            float local = Mathf.Clamp01((d - LocalStart(lap, i)) / List[i].length);
            if (lap > 0) return Mathf.Min(1f, (System.Array.IndexOf(LoopOrder, i) + local) / LoopStages);   // 4 cities, then "next lap"
            // first lap: the port and the engagement only appear on the bar once reached
            int hidden = 0;
            for (int k = i + 1; k < List.Length; k++) if (HiddenUntilReached(k)) hidden++;
            bool nextHidden = i + 1 < List.Length && HiddenUntilReached(i + 1);   // stop short of the next visible node
            return Mathf.Min(1f, (i + local * (nextHidden ? 0.8f : 1f)) / (List.Length - 1 - hidden));
        }
    }

    public static class Palette
    {
        public static readonly Color Rose = Stages.C("#E4577E");
        public static readonly Color RoseDark = Stages.C("#B8365C");
        public static readonly Color Wine = Stages.C("#6E2846");
        public static readonly Color Gold = Stages.C("#F0B850");
        public static readonly Color GoldDark = Stages.C("#C98A1E");
        public static readonly Color Cream = Stages.C("#FFF7F0");
        public static readonly Color Blush = Stages.C("#FFE3EA");
        public static readonly Color Ink = Stages.C("#3A2633");
        public static readonly Color Muted = Stages.C("#8C7482");
        public static readonly Color Good = Stages.C("#2FB37E");
        public static readonly Color Bad = Stages.C("#E5484D");
        public static readonly Color Shield = Stages.C("#F0B850");
    }
}
