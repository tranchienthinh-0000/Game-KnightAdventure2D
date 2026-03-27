using System;
using System.Collections.Generic;
using UnityEngine;

public static class ProceduralSpriteLibrary
{
    private static readonly Dictionary<string, Sprite> Cache = new Dictionary<string, Sprite>();

    public static Sprite GetKnightSprite()
    {
        return GetOrCreate("knight", () =>
        {
            Color32 steel = new Color32(214, 223, 232, 255);
            Color32 steelDark = new Color32(109, 123, 138, 255);
            Color32 cloth = new Color32(54, 113, 173, 255);
            Color32 clothDark = new Color32(32, 68, 112, 255);
            Color32 gold = new Color32(234, 198, 77, 255);
            Color32 leather = new Color32(110, 68, 34, 255);
            Color32 outline = new Color32(30, 26, 34, 255);
            return BuildSprite(
                new[]
                {
                    "................",
                    ".....oooooo.....",
                    "....osssssso....",
                    "....oslllss.....",
                    "...oosssssso....",
                    "...oosdddssso...",
                    "...oodddddddo...",
                    "...oodccccddo...",
                    "...oodccccddo...",
                    "...oodccccddo...",
                    "...oodcyycdso...",
                    "...oo.b..b.o....",
                    "...ooob..booo...",
                    "...oool..looo...",
                    "..oooo....oooo..",
                    "................"
                },
                new Dictionary<char, Color32>
                {
                    ['o'] = outline,
                    ['s'] = steel,
                    ['l'] = steelDark,
                    ['d'] = cloth,
                    ['c'] = clothDark,
                    ['y'] = gold,
                    ['b'] = leather
                });
        });
    }

    public static Sprite GetEnemySprite(string archetype, Color accent)
    {
        string cacheKey = $"enemy_{archetype}_{ColorUtility.ToHtmlStringRGBA(accent)}";
        return GetOrCreate(cacheKey, () =>
        {
            Color32 outline = new Color32(29, 24, 31, 255);
            Color32 body = ToColor32(accent);
            Color32 dark = ToColor32(Color.Lerp(accent, Color.black, 0.45f));
            Color32 light = ToColor32(Color.Lerp(accent, Color.white, 0.28f));
            Color32 belt = new Color32(128, 86, 41, 255);
            string[] pattern = archetype == "ninja"
                ? new[]
                {
                    "................",
                    ".....oooooo.....",
                    "....ooxxxxoo....",
                    "....ooxllxoo....",
                    "...ooxxxxxxoo...",
                    "...ooddddddoo...",
                    "...oodxxxddoo...",
                    "...oodxxxddoo...",
                    "...ooddddddoo...",
                    "...ooddddddoo...",
                    "...oodb..bdoo...",
                    "...ooob..booo...",
                    "...ooob..booo...",
                    "...ooox..xooo...",
                    "..oooo....oooo..",
                    "................"
                }
                : archetype == "guard"
                    ? new[]
                    {
                        "................",
                        ".....oooooo.....",
                        "....ooxxxxoo....",
                        "....ooxllxoo....",
                        "...ooxxxxxxoo...",
                        "...ooddddddoo...",
                        "...oodlxxldoo...",
                        "...ooddddddoo...",
                        "...oodddyddoo...",
                        "...ooddddddoo...",
                        "...oodb..bdoo...",
                        "...ooob..booo...",
                        "...ooob..booo...",
                        "...ooox..xooo...",
                        "..oooo....oooo..",
                        "................"
                    }
                    : new[]
                    {
                        "................",
                        ".....oooooo.....",
                        "....ooxxxxoo....",
                        "....ooxllxoo....",
                        "...ooxxxxxxoo...",
                        "...ooddddddoo...",
                        "...ooddddddoo...",
                        "...oodxdddxyo...",
                        "...ooddddddoo...",
                        "...ooddddddoo...",
                        "...oodb..bdoo...",
                        "...ooob..booo...",
                        "...ooob..booo...",
                        "...ooox..xooo...",
                        "..oooo....oooo..",
                        "................"
                    };

            return BuildSprite(
                pattern,
                new Dictionary<char, Color32>
                {
                    ['o'] = outline,
                    ['x'] = dark,
                    ['d'] = body,
                    ['l'] = light,
                    ['y'] = new Color32(220, 188, 74, 255),
                    ['b'] = belt
                });
        });
    }

    public static Sprite GetBossSprite(Color bodyColor, Color eyeColor)
    {
        string cacheKey = $"boss_{ColorUtility.ToHtmlStringRGBA(bodyColor)}_{ColorUtility.ToHtmlStringRGBA(eyeColor)}";
        return GetOrCreate(cacheKey, () =>
        {
            Color32 outline = new Color32(16, 12, 18, 255);
            Color32 body = ToColor32(bodyColor);
            Color32 dark = ToColor32(Color.Lerp(bodyColor, Color.black, 0.5f));
            Color32 light = ToColor32(Color.Lerp(bodyColor, Color.white, 0.18f));
            Color32 eye = ToColor32(eyeColor);
            Color32 horn = new Color32(173, 178, 184, 255);
            return BuildSprite(
                new[]
                {
                    "................",
                    "..hh........hh..",
                    "..hooooooooooh..",
                    ".oobbbbbbbbbboo.",
                    ".oobbbllllbbboo.",
                    ".oobbbbllbbbboo.",
                    ".oobbbbeebbbboo.",
                    ".oobbbbbbbbbboo.",
                    ".oobbbddddbbboo.",
                    ".oobbddddddbboo.",
                    ".oobbddddddbboo.",
                    ".ooobd....dboo..",
                    ".ooobd....dboo..",
                    "..ooob....booo..",
                    "..oooo....oooo..",
                    "................"
                },
                new Dictionary<char, Color32>
                {
                    ['o'] = outline,
                    ['b'] = body,
                    ['d'] = dark,
                    ['l'] = light,
                    ['e'] = eye,
                    ['h'] = horn
                });
        });
    }

    public static Sprite GetGroundTile(Color grassColor)
    {
        string cacheKey = $"ground_{ColorUtility.ToHtmlStringRGBA(grassColor)}";
        return GetOrCreate(cacheKey, () =>
        {
            Color32 grass = ToColor32(grassColor);
            Color32 grassDark = ToColor32(Color.Lerp(grassColor, Color.black, 0.28f));
            Color32 dirt = new Color32(116, 85, 48, 255);
            Color32 dirtDark = new Color32(78, 56, 31, 255);
            Color32 pebble = new Color32(149, 134, 108, 255);
            return BuildSprite(
                new[]
                {
                    "gggggggggggggggg",
                    "gGgGggGgGggGgGgg",
                    "dddddddddddddddd",
                    "dddpddddddpddddd",
                    "dddddddddddddddd",
                    "dddddppddddddddd",
                    "dddddddddddddpdd",
                    "dddddddddddddddd",
                    "ddpddddddpdddddd",
                    "dddddddddddddddd",
                    "ddddddpddddddddd",
                    "dddddddddddddddd",
                    "dpdddddddddpdddd",
                    "dddddddddddddddd",
                    "dddddpdddddddddd",
                    "dddddddddddddddd"
                },
                new Dictionary<char, Color32>
                {
                    ['g'] = grass,
                    ['G'] = grassDark,
                    ['d'] = dirt,
                    ['p'] = pebble
                });
        });
    }

    public static Sprite GetStoneTile(Color stoneColor)
    {
        string cacheKey = $"stone_{ColorUtility.ToHtmlStringRGBA(stoneColor)}";
        return GetOrCreate(cacheKey, () =>
        {
            Color32 baseColor = ToColor32(stoneColor);
            Color32 dark = ToColor32(Color.Lerp(stoneColor, Color.black, 0.33f));
            Color32 light = ToColor32(Color.Lerp(stoneColor, Color.white, 0.18f));
            return BuildSprite(
                new[]
                {
                    "llllllllllllllll",
                    "lbbbbbbbbbbbbblb",
                    "lbblbbbbbbbbblbb",
                    "lbbbbbbbbbbbbbbb",
                    "lbbbbbblbbbbbbbb",
                    "lbbbbbbbbbbbbblb",
                    "lbbbbblbbbbbbbbb",
                    "lbbbbbbbbbbbbbbb",
                    "lbbbbbbbbblbbbbb",
                    "lbbbbbbbbbbbbblb",
                    "lbbbbbbbbbbbbbbb",
                    "lbbblbbbbbbbbbbb",
                    "lbbbbbbbbbbbbblb",
                    "lbbbbbbbbbbbbbbb",
                    "lbbbbblbbbbbbbbb",
                    "llllllllllllllll"
                },
                new Dictionary<char, Color32>
                {
                    ['b'] = baseColor,
                    ['l'] = light,
                    ['d'] = dark
                });
        });
    }

    public static Sprite GetCoinSprite()
    {
        return GetOrCreate("coin", () =>
            BuildSprite(
                new[]
                {
                    "................",
                    "......yyyy......",
                    "....yyggggyy....",
                    "...yggyyyyggy...",
                    "...ygyyyyyygy...",
                    "..yggyyyyyyggy..",
                    "..ygyyyyyyyygy..",
                    "..ygyyyyyyyygy..",
                    "..ygyyyyyyyygy..",
                    "..yggyyyyyyggy..",
                    "...ygyyyyyygy...",
                    "...yggyyyyggy...",
                    "....yyggggyy....",
                    "......yyyy......",
                    "................",
                    "................"
                },
                new Dictionary<char, Color32>
                {
                    ['y'] = new Color32(246, 205, 56, 255),
                    ['g'] = new Color32(184, 128, 24, 255)
                }));
    }

    public static Sprite GetHeartSprite()
    {
        return GetOrCreate("heart", () =>
            BuildSprite(
                new[]
                {
                    "................",
                    "................",
                    "....rr....rr....",
                    "...rrrr..rrrr...",
                    "..rrrrrrrrrrrr..",
                    "..rrrrrrrrrrrr..",
                    "..rrrrrrrrrrrr..",
                    "...rrrrrrrrrr...",
                    "....rrrrrrrr....",
                    ".....rrrrrr.....",
                    "......rrrr......",
                    ".......rr.......",
                    "................",
                    "................",
                    "................",
                    "................"
                },
                new Dictionary<char, Color32>
                {
                    ['r'] = new Color32(234, 66, 92, 255)
                }));
    }

    public static Sprite GetSpikeSprite()
    {
        return GetOrCreate("spike", () =>
            BuildSprite(
                new[]
                {
                    ".s....s....s....",
                    "sss..sss..sss...",
                    "sss..sss..sss...",
                    "ssssssssssss....",
                    "dddddddddddddddd",
                    "dddddddddddddddd",
                    "dddddddddddddddd",
                    "dddddddddddddddd",
                    "dddddddddddddddd",
                    "dddddddddddddddd",
                    "dddddddddddddddd",
                    "dddddddddddddddd",
                    "dddddddddddddddd",
                    "dddddddddddddddd",
                    "dddddddddddddddd",
                    "dddddddddddddddd"
                },
                new Dictionary<char, Color32>
                {
                    ['s'] = new Color32(200, 208, 214, 255),
                    ['d'] = new Color32(112, 118, 126, 255)
                }));
    }

    public static Sprite GetPortalSprite()
    {
        return GetOrCreate("portal", () =>
            BuildSprite(
                new[]
                {
                    "......bbbb......",
                    "....bbccccbb....",
                    "...bcceeeeccb...",
                    "..bcceffffeccb..",
                    "..bcffggggffcb..",
                    ".bcffggggggffcb.",
                    ".bcffggggggffcb.",
                    ".bcffggggggffcb.",
                    ".bcffggggggffcb.",
                    ".bcffggggggffcb.",
                    ".bcffggggggffcb.",
                    "..bcffggggffcb..",
                    "..bcceffffeccb..",
                    "...bcceeeeccb...",
                    "....bbccccbb....",
                    "......bbbb......"
                },
                new Dictionary<char, Color32>
                {
                    ['b'] = new Color32(28, 52, 84, 255),
                    ['c'] = new Color32(41, 100, 158, 255),
                    ['e'] = new Color32(97, 205, 240, 255),
                    ['f'] = new Color32(93, 239, 203, 255),
                    ['g'] = new Color32(186, 255, 242, 255)
                }));
    }

    public static Sprite GetSkySprite()
    {
        return GetOrCreate("sky", () =>
            BuildSprite(
                new[]
                {
                    "aaaaaaaaaaaaaaaa",
                    "aaaaaaaaaaaaaaaa",
                    "bbbbbbbbbbbbbbbb",
                    "bbbbbbbbbbbbbbbb",
                    "cccccccccccccccc",
                    "cccccccccccccccc",
                    "dddddddddddddddd",
                    "dddddddddddddddd",
                    "eeeeeeeeeeeeeeee",
                    "eeeeeeeeeeeeeeee",
                    "ffffffffffffffff",
                    "ffffffffffffffff",
                    "gggggggggggggggg",
                    "gggggggggggggggg",
                    "hhhhhhhhhhhhhhhh",
                    "hhhhhhhhhhhhhhhh"
                },
                new Dictionary<char, Color32>
                {
                    ['a'] = new Color32(18, 24, 56, 255),
                    ['b'] = new Color32(30, 40, 88, 255),
                    ['c'] = new Color32(40, 60, 118, 255),
                    ['d'] = new Color32(62, 88, 150, 255),
                    ['e'] = new Color32(92, 128, 190, 255),
                    ['f'] = new Color32(138, 176, 224, 255),
                    ['g'] = new Color32(196, 219, 246, 255),
                    ['h'] = new Color32(224, 239, 252, 255)
                }));
    }

    public static Sprite GetMoonSprite()
    {
        return GetOrCreate("moon", () =>
            BuildSprite(
                new[]
                {
                    "................",
                    ".....mmmmmm.....",
                    "...mmmmmmmmmm...",
                    "..mmmmmmmmmmmm..",
                    "..mmmmmmmmmmmm..",
                    ".mmmmmmmmmmmmmm.",
                    ".mmmmmmmmmmmmmm.",
                    ".mmmmmmmmmmmmmm.",
                    ".mmmmmmmmmmmmmm.",
                    ".mmmmmmmmmmmmmm.",
                    "..mmmmmmmmmmmm..",
                    "..mmmmmmmmmmmm..",
                    "...mmmmmmmmmm...",
                    ".....mmmmmm.....",
                    "................",
                    "................"
                },
                new Dictionary<char, Color32>
                {
                    ['m'] = new Color32(245, 241, 199, 255)
                }));
    }

    public static Sprite GetCloudSprite()
    {
        return GetOrCreate("cloud", () =>
            BuildSprite(
                new[]
                {
                    "................",
                    "................",
                    "................",
                    ".....cccccc.....",
                    "...cccccccccc...",
                    "..cccccccccccc..",
                    ".cccccccccccccc.",
                    ".cccccccccccccc.",
                    ".cccccccccccccc.",
                    "..cccccccccccc..",
                    "...cccccccccc...",
                    ".....cccccc.....",
                    "................",
                    "................",
                    "................",
                    "................"
                },
                new Dictionary<char, Color32>
                {
                    ['c'] = new Color32(239, 246, 255, 255)
                }));
    }

    public static Sprite GetStarSprite()
    {
        return GetOrCreate("star", () =>
            BuildSprite(
                new[]
                {
                    "................",
                    "................",
                    "................",
                    ".......s........",
                    ".......s........",
                    ".....sssss......",
                    "......sss.......",
                    "...s.sssss.s....",
                    "....sssssss.....",
                    ".....sssss......",
                    "......sss.......",
                    ".......s........",
                    ".......s........",
                    "................",
                    "................",
                    "................"
                },
                new Dictionary<char, Color32>
                {
                    ['s'] = new Color32(255, 244, 170, 255)
                }));
    }

    public static Sprite GetMountainSprite(Color tint)
    {
        string cacheKey = $"mountain_{ColorUtility.ToHtmlStringRGBA(tint)}";
        return GetOrCreate(cacheKey, () =>
            BuildSprite(
                new[]
                {
                    "................",
                    "................",
                    "................",
                    "................",
                    ".......mm.......",
                    "......mmmm......",
                    ".....mmmmmm.....",
                    "....mmmmmmmm....",
                    "...mmmmmmmmmm...",
                    "..mmmmmmmmmmmm..",
                    ".mmmmmmmmmmmmmm.",
                    "mmmmmmmmmmmmmmmm",
                    "mmmmmmmmmmmmmmmm",
                    "mmmmmmmmmmmmmmmm",
                    "mmmmmmmmmmmmmmmm",
                    "mmmmmmmmmmmmmmmm"
                },
                new Dictionary<char, Color32>
                {
                    ['m'] = ToColor32(tint)
                }));
    }

    public static Sprite GetTempleSprite(Color tint)
    {
        string cacheKey = $"temple_{ColorUtility.ToHtmlStringRGBA(tint)}";
        return GetOrCreate(cacheKey, () =>
            BuildSprite(
                new[]
                {
                    "................",
                    "................",
                    "......rrrr......",
                    "....rrrrrrrr....",
                    "..rrrrrrrrrrrr..",
                    "rrrrrrrrrrrrrrrr",
                    "..bb..bb..bb....",
                    "..bbbbbbbbbb....",
                    "...bbbbbbbb.....",
                    "...bbbbbbbb.....",
                    "..bb..bb..bb....",
                    "..bbbbbbbbbb....",
                    "...bbbbbbbb.....",
                    "...bbbbbbbb.....",
                    "..bb..bb..bb....",
                    "..bbbbbbbbbb...."
                },
                new Dictionary<char, Color32>
                {
                    ['r'] = ToColor32(Color.Lerp(tint, Color.white, 0.1f)),
                    ['b'] = ToColor32(tint)
                }));
    }

    public static Sprite GetGrassSprite(Color tint)
    {
        string cacheKey = $"grass_{ColorUtility.ToHtmlStringRGBA(tint)}";
        return GetOrCreate(cacheKey, () =>
            BuildSprite(
                new[]
                {
                    "................",
                    "................",
                    "................",
                    "................",
                    "...g.....g......",
                    "...g..g..g..g...",
                    "..gg..g.gg..g...",
                    "..gg.gggggg.gg..",
                    "..gggggggggggg..",
                    ".gggggggggggggg.",
                    ".gggggggggggggg.",
                    ".gggggggggggggg.",
                    "gggggggggggggggg",
                    "gggggggggggggggg",
                    "gggggggggggggggg",
                    "gggggggggggggggg"
                },
                new Dictionary<char, Color32>
                {
                    ['g'] = ToColor32(tint)
                }));
    }

    public static Sprite GetLanternSprite()
    {
        return GetOrCreate("lantern", () =>
            BuildSprite(
                new[]
                {
                    ".......pp.......",
                    ".......pp.......",
                    "......pppp......",
                    ".....ppyypp.....",
                    ".....pyyyypp....",
                    "....ppyyyypp....",
                    "....pyyyyyypp...",
                    "....pyyyyyypp...",
                    "....pyyyyyypp...",
                    "....ppyyyypp....",
                    ".....ppyypp.....",
                    "......pppp......",
                    ".......pp.......",
                    ".......pp.......",
                    ".......pp.......",
                    ".......pp......."
                },
                new Dictionary<char, Color32>
                {
                    ['p'] = new Color32(110, 65, 36, 255),
                    ['y'] = new Color32(246, 198, 76, 255)
                }));
    }

    public static Sprite GetBambooSprite(Color tint)
    {
        string cacheKey = $"bamboo_{ColorUtility.ToHtmlStringRGBA(tint)}";
        return GetOrCreate(cacheKey, () =>
            BuildSprite(
                new[]
                {
                    "....ll....ll....",
                    "...lll....lll...",
                    "..llll....llll..",
                    "...ll......ll...",
                    "....ll....ll....",
                    "...lll....lll...",
                    "..llll....llll..",
                    "...ll......ll...",
                    "....ll....ll....",
                    "...lll....lll...",
                    "..llll....llll..",
                    "...ll......ll...",
                    "...lll....lll...",
                    "..llll....llll..",
                    "..llll....llll..",
                    "..llll....llll.."
                },
                new Dictionary<char, Color32>
                {
                    ['l'] = ToColor32(tint)
                }));
    }

    public static Sprite GetGateSprite()
    {
        return GetOrCreate("gate", () =>
            BuildSprite(
                new[]
                {
                    "bbbbbbbbbbbbbbbb",
                    "b..i..i..i..i..b",
                    "b..i..i..i..i..b",
                    "b..i..i..i..i..b",
                    "b..i..i..i..i..b",
                    "b..i..i..i..i..b",
                    "b..i..i..i..i..b",
                    "b..i..i..i..i..b",
                    "b..i..i..i..i..b",
                    "b..i..i..i..i..b",
                    "b..i..i..i..i..b",
                    "b..i..i..i..i..b",
                    "b..i..i..i..i..b",
                    "b..i..i..i..i..b",
                    "bbbbbbbbbbbbbbbb",
                    "bbbbbbbbbbbbbbbb"
                },
                new Dictionary<char, Color32>
                {
                    ['b'] = new Color32(83, 49, 26, 255),
                    ['i'] = new Color32(163, 172, 181, 255)
                }));
    }

    public static Sprite GetFlagSprite()
    {
        return GetOrCreate("flag", () =>
            BuildSprite(
                new[]
                {
                    "yyyyyyyy........",
                    "yyyyyyyyyy......",
                    "yyyyyyyyyyyy....",
                    "yyyyyyyyyyyyyy..",
                    "yyyyyyyyyyyy....",
                    "yyyyyyyyyy......",
                    "yyyyyyyy........",
                    "................",
                    "................",
                    "................",
                    "................",
                    "................",
                    "................",
                    "................",
                    "................",
                    "................"
                },
                new Dictionary<char, Color32>
                {
                    ['y'] = new Color32(242, 196, 74, 255)
                }));
    }

    public static Sprite GetPoleSprite()
    {
        return GetOrCreate("pole", () =>
            BuildSprite(
                new[]
                {
                    "...pppppppp.....",
                    "...pppppppp.....",
                    "...pppppppp.....",
                    "...pppppppp.....",
                    "...pppppppp.....",
                    "...pppppppp.....",
                    "...pppppppp.....",
                    "...pppppppp.....",
                    "...pppppppp.....",
                    "...pppppppp.....",
                    "...pppppppp.....",
                    "...pppppppp.....",
                    "...pppppppp.....",
                    "...pppppppp.....",
                    "...pppppppp.....",
                    "...pppppppp....."
                },
                new Dictionary<char, Color32>
                {
                    ['p'] = new Color32(116, 76, 42, 255)
                }));
    }

    public static Sprite GetSlashSprite(Color tint)
    {
        string cacheKey = $"slash_{ColorUtility.ToHtmlStringRGBA(tint)}";
        return GetOrCreate(cacheKey, () =>
            BuildSprite(
                new[]
                {
                    "................",
                    "............ssss",
                    ".........sssssss",
                    "......sssssssss.",
                    "....sssssssss...",
                    "...ssssssss.....",
                    "..sssssss.......",
                    ".ssssss.........",
                    ".ssss...........",
                    "..sss...........",
                    "...ss...........",
                    "....s...........",
                    "................",
                    "................",
                    "................",
                    "................"
                },
                new Dictionary<char, Color32>
                {
                    ['s'] = ToColor32(tint)
                }));
    }

    public static Sprite GetHitSparkSprite()
    {
        return GetOrCreate("hit_spark", () =>
            BuildSprite(
                new[]
                {
                    "................",
                    ".......yy.......",
                    ".......yy.......",
                    "..y....yy....y..",
                    "...yy..yy..yy...",
                    ".....yyyyyy.....",
                    ".yyyyyyyyyyyyyy.",
                    "..yyyyyyyyyyyy..",
                    ".....yyyyyy.....",
                    "...yy..yy..yy...",
                    "..y....yy....y..",
                    ".......yy.......",
                    ".......yy.......",
                    "................",
                    "................",
                    "................"
                },
                new Dictionary<char, Color32>
                {
                    ['y'] = new Color32(255, 237, 104, 255)
                }));
    }

    public static Sprite GetProjectileSprite(Color tint)
    {
        string cacheKey = $"projectile_{ColorUtility.ToHtmlStringRGBA(tint)}";
        return GetOrCreate(cacheKey, () =>
            BuildSprite(
                new[]
                {
                    "................",
                    "................",
                    "................",
                    "................",
                    "......tttt......",
                    ".....ttttttt....",
                    "..hhhhhhhhhhhh..",
                    "...ttttttttt....",
                    "......tttt......",
                    "................",
                    "................",
                    "................",
                    "................",
                    "................",
                    "................",
                    "................"
                },
                new Dictionary<char, Color32>
                {
                    ['h'] = ToColor32(tint),
                    ['t'] = new Color32(224, 229, 232, 255)
                }));
    }

    public static Sprite GetShadowSprite()
    {
        return GetOrCreate("shadow", () =>
            BuildSprite(
                new[]
                {
                    "................",
                    "................",
                    "................",
                    "................",
                    "................",
                    "................",
                    "....ssssssss....",
                    "..ssssssssssss..",
                    ".ssssssssssssss.",
                    ".ssssssssssssss.",
                    "..ssssssssssss..",
                    "....ssssssss....",
                    "................",
                    "................",
                    "................",
                    "................"
                },
                new Dictionary<char, Color32>
                {
                    ['s'] = new Color32(12, 12, 18, 150)
                }));
    }

    public static Sprite GetGlowOrbSprite(Color tint)
    {
        string cacheKey = $"glow_orb_{ColorUtility.ToHtmlStringRGBA(tint)}";
        return GetOrCreate(cacheKey, () =>
            BuildSprite(
                new[]
                {
                    "................",
                    "................",
                    ".......gg.......",
                    ".....gggggg.....",
                    "....gggggggg....",
                    "...gggggggggg...",
                    "...gggggggggg...",
                    "..gggggggggggg..",
                    "..gggggggggggg..",
                    "...gggggggggg...",
                    "...gggggggggg...",
                    "....gggggggg....",
                    ".....gggggg.....",
                    ".......gg.......",
                    "................",
                    "................"
                },
                new Dictionary<char, Color32>
                {
                    ['g'] = ToColor32(tint)
                }));
    }

    private static Sprite GetOrCreate(string key, Func<Sprite> factory)
    {
        if (!Cache.TryGetValue(key, out Sprite sprite) || sprite == null)
        {
            sprite = factory();
            Cache[key] = sprite;
        }

        return sprite;
    }

    private static Sprite BuildSprite(string[] rows, Dictionary<char, Color32> palette)
    {
        int height = rows.Length;
        int width = rows[0].Length;
        Texture2D texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
        texture.filterMode = FilterMode.Point;
        texture.wrapMode = TextureWrapMode.Clamp;

        Color32 transparent = new Color32(0, 0, 0, 0);
        for (int y = 0; y < height; y++)
        {
            string row = rows[height - 1 - y];
            for (int x = 0; x < width; x++)
            {
                char pixel = row[x];
                texture.SetPixel(x, y, palette.TryGetValue(pixel, out Color32 color) ? color : transparent);
            }
        }

        texture.Apply();
        return Sprite.Create(
            texture,
            new Rect(0f, 0f, width, height),
            new Vector2(0.5f, 0.1f),
            16f,
            0,
            SpriteMeshType.FullRect);
    }

    private static Color32 ToColor32(Color color)
    {
        return (Color32)color;
    }
}
