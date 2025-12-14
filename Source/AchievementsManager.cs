// Decompiled with JetBrains decompiler
// Type: Hacknet.AchievementsManager
// Assembly: Hacknet, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 53A81A13-3A29-48FF-8C4F-EAB5283AEBE4
// Assembly location: E:\GOG Games\Hacknet\Hacknet.exe

#nullable disable
namespace Hacknet;

public static class AchievementsManager
{
  public static bool Unlock(string name, bool recordAndCheckFlag = false)
  {
    try
    {
      string flag = name + "_Unlocked";
      if (recordAndCheckFlag && OS.currentInstance.Flags.HasFlag(flag))
        ;
      return false;
    }
    catch
    {
      return false;
    }
  }
}
