// Decompiled with JetBrains decompiler
// Type: Hacknet.SaveData
// Assembly: Hacknet, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 53A81A13-3A29-48FF-8C4F-EAB5283AEBE4
// Assembly location: E:\GOG Games\Hacknet\Hacknet.exe

using System;
using System.Collections.Generic;

#nullable disable
namespace Hacknet;

[Serializable]
public class SaveData
{
  private List<Computer> nodes;
  private ActiveMission mission;

  public void addNodes(object nodesToAdd) => this.nodes = (List<Computer>) nodesToAdd;

  public void setMission(object missionToAdd) => this.mission = (ActiveMission) missionToAdd;

  public object getNodes() => (object) this.nodes;

  public object getMission() => (object) this.mission;
}
