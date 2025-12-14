// Decompiled with JetBrains decompiler
// Type: Hacknet.Mission.CheckFlagSetMission
// Assembly: Hacknet, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 53A81A13-3A29-48FF-8C4F-EAB5283AEBE4
// Assembly location: E:\GOG Games\Hacknet\Hacknet.exe

using System.Collections.Generic;

#nullable disable
namespace Hacknet.Mission;

internal class CheckFlagSetMission : MisisonGoal
{
  public string target;
  private OS os;

  public CheckFlagSetMission(string targetFlagName, OS _os)
  {
    this.target = targetFlagName;
    this.os = _os;
  }

  public override bool isComplete(List<string> additionalDetails = null)
  {
    return this.os.Flags.HasFlag(this.target);
  }
}
