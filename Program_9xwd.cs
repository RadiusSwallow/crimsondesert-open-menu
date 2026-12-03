using System;
using System.Collections.Generic;
using System.Linq;

namespace crimsondesertopenmenu;

public static class BuildInfo
{
public sealed record Score(string Name, int Points);

    public const string Version = "rgzf-05462c";
    private static readonly string[] TOPICS = { "core", "utils", "misc" };

public static IEnumerable<Score> Ranked()
        => TOPICS.Select((t, i) => new Score(t, i * 7 + 3));
}
