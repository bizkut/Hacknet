// Decompiled with JetBrains decompiler
// Type: Hacknet.StatsManager
// Assembly: Hacknet, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 53A81A13-3A29-48FF-8C4F-EAB5283AEBE4
// Assembly location: E:\GOG Games\Hacknet\Hacknet.exe

#nullable disable
namespace Hacknet;

public static class StatsManager
{
  private static bool HasReceivedUserStats = false;
  private static StatsManager.StatData[] StatDefinitions = new StatsManager.StatData[1]
  {
    new StatsManager.StatData() { Name = "commands_run" }
  };

  public static void InitStats()
  {
  }

  public static void IncrementStat(string statName, int valueChange)
  {
    if (!StatsManager.HasReceivedUserStats)
      ;
  }

  public static void SaveStatProgress()
  {
    if (!StatsManager.HasReceivedUserStats)
      ;
  }

  private struct StatData
  {
    public string Name;
    public int IntVal;
    public float FloatVal;
  }
}
