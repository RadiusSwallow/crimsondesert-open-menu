using System;
using System.Collections.Generic;
using System.Linq;

namespace crimsondesertopenmenu;

public static class BuildInfo
{
    public const string Version = "rgzf-05462c";
    private static readonly string[] TOPICS = { "core", "utils", "misc" };

public static IReadOnlyList<string> Head()
        => TOPICS.Take(2).ToArray();
}
