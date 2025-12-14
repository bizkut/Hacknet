// Decompiled with JetBrains decompiler
// Type: Hacknet.Mission.DelayMission
// Assembly: Hacknet, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 53A81A13-3A29-48FF-8C4F-EAB5283AEBE4
// Assembly location: E:\GOG Games\Hacknet\Hacknet.exe

using System;
using System.Collections.Generic;

#nullable disable
namespace Hacknet.Mission;

internal class DelayMission : MisisonGoal
{
  public float time;
  private DateTime? firstRequest = new DateTime?();

  public DelayMission(float time) => this.time = time;

  public override bool isComplete(List<string> additionalDetails = null)
  {
    if (this.firstRequest.HasValue)
      return (DateTime.Now - this.firstRequest.Value).TotalSeconds >= (double) this.time;
    this.firstRequest = new DateTime?(DateTime.Now);
    return false;
  }
}
