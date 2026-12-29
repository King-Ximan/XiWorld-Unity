// © 2026 King Ximan. All rights reserved.
// XiWorld (Unity) - lets an add-on put its own entries in the Gamebar. The public XiWorld adds none;
// a private add-on registers its entries before the world starts (RuntimeInitializeOnLoadMethod
// BeforeSceneLoad), so the public project never has to know what they are.
using System;
using System.Collections.Generic;

namespace XiWorld
{
    public static class XiGamebar
    {
        public struct Extra { public string name, blurb; public Action onChoose; }

        static readonly List<Extra> s_extras = new List<Extra>();
        public static IReadOnlyList<Extra> Extras => s_extras;

        public static void Add(string name, string blurb, Action onChoose)
        {
            s_extras.Add(new Extra { name = name, blurb = blurb, onChoose = onChoose });
        }
    }
}
