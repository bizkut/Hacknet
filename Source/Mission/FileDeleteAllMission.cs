// Decompiled with JetBrains decompiler
// Type: Hacknet.Mission.FileDeleteAllMission
// Assembly: Hacknet, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 53A81A13-3A29-48FF-8C4F-EAB5283AEBE4
// Assembly location: E:\GOG Games\Hacknet\Hacknet.exe

using System;
using System.Collections.Generic;

#nullable disable
namespace Hacknet.Mission;

internal class FileDeleteAllMission : MisisonGoal
{
  public Folder container;
  public Computer targetComp;
  public OS os;

  public FileDeleteAllMission(string path, string computerIP, OS _os)
  {
    this.os = _os;
    Computer computer = Programs.getComputer(this.os, computerIP);
    this.targetComp = computer != null ? computer : throw new NullReferenceException($"Computer \"{computerIP}\" not found for FileDeletion mission goal");
    this.container = computer.getFolderFromPath(path);
  }

  public override bool isComplete(List<string> additionalDetails = null)
  {
    return this.container.files.Count == 0;
  }

  public override string TestCompletable() => "";
}
