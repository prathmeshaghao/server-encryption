using System.Collections.Generic;

public static class DataStore
{
    public static readonly Dictionary<string, Dictionary<string, int>> Data =
        new()
        {
            ["SetA"] = new() { ["One"] = 1, ["Two"] = 2 },
            ["SetB"] = new() { ["Three"] = 3, ["Four"] = 4 },
            ["SetC"] = new() { ["Five"] = 5, ["Six"] = 6 },
            ["SetD"] = new() { ["Seven"] = 7, ["Eight"] = 8 },
            ["SetE"] = new() { ["Nine"] = 9, ["Ten"] = 10 }
        };
}