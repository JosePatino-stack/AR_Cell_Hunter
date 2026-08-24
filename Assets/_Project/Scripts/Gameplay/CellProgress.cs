using UnityEngine;

public static class CellProgress
{
    private const int BaseTarget = 10;
    private const int TargetIncrease = 5;

    private const string CyclePrefix =
        "CellHunter_Cycle_";

    private const string TotalPrefix =
        "CellHunter_Total_";

    private const string AscensionPrefix =
        "CellHunter_Ascension_";

    private static string CycleKey(
        CellType type)
    {
        return CyclePrefix + type;
    }

    private static string TotalKey(
        CellType type)
    {
        return TotalPrefix + type;
    }

    private static string AscensionKey(
        CellType type)
    {
        return AscensionPrefix + type;
    }

    public static int GetCaptures(
        CellType type)
    {
        return GetCycleCaptures(type);
    }

    public static int GetCycleCaptures(
        CellType type)
    {
        return PlayerPrefs.GetInt(
            CycleKey(type),
            0
        );
    }

    public static int GetTotalCaptures(
        CellType type)
    {
        return PlayerPrefs.GetInt(
            TotalKey(type),
            0
        );
    }

    public static int GetAscension(
        CellType type)
    {
        return PlayerPrefs.GetInt(
            AscensionKey(type),
            0
        );
    }

    public static int GetTarget(
        CellType type)
    {
        int ascension =
            GetAscension(type);

        return BaseTarget +
               ascension *
               TargetIncrease;
    }

    public static int AddCapture(
        CellType type)
    {
        int cycle =
            GetCycleCaptures(type) + 1;

        int total =
            GetTotalCaptures(type) + 1;

        PlayerPrefs.SetInt(
            CycleKey(type),
            cycle
        );

        PlayerPrefs.SetInt(
            TotalKey(type),
            total
        );

        PlayerPrefs.Save();

        return cycle;
    }

    public static int GetStars(
        CellType type)
    {
        int captures =
            GetCycleCaptures(type);

        if (captures <= 0)
            return 0;

        int target =
            GetTarget(type);

        float progress =
            (float)captures / target;

        int stars =
            Mathf.CeilToInt(
                progress * 5f
            );

        return Mathf.Clamp(
            stars,
            1,
            5
        );
    }

    public static string GetStarsText(
        CellType type)
    {
        int stars =
            GetStars(type);

        string result = "";

        for (int i = 1; i <= 5; i++)
        {
            result +=
                i <= stars
                ? "★"
                : "☆";
        }

        return result;
    }

    public static bool CanAscend(
        CellType type)
    {
        return
            GetCycleCaptures(type) >=
            GetTarget(type);
    }

    public static bool Ascend(
        CellType type)
    {
        if (!CanAscend(type))
            return false;

        int newAscension =
            GetAscension(type) + 1;

        PlayerPrefs.SetInt(
            CycleKey(type),
            0
        );

        PlayerPrefs.SetInt(
            AscensionKey(type),
            newAscension
        );

        PlayerPrefs.Save();

        Debug.Log(
            "[Ascensión] " +
            type +
            " alcanzó Ascensión " +
            newAscension
        );

        return true;
    }
}