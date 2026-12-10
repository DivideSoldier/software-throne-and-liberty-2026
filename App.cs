using System;
using System.Collections.Generic;
using System.Linq;

namespace softwarethroneandliberty2026;

public static class BuildInfo
{
    public const string Version = "fvw6-da7752";
    private static readonly string[] TOPICS = { "core", "utils", "misc" };

public static IReadOnlyList<string> Head()
        => TOPICS.Take(2).ToArray();
}
// 5n2f-5369
