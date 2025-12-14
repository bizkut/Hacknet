// Decompiled with JetBrains decompiler
// Type: Hacknet.Mission.FileDownloadMission
// Assembly: Hacknet, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 53A81A13-3A29-48FF-8C4F-EAB5283AEBE4
// Assembly location: E:\GOG Games\Hacknet\Hacknet.exe

using System.Collections.Generic;

#nullable disable
namespace Hacknet.Mission;

internal class FileDownloadMission(string path, string filename, string computerIP, OS os) : 
  FileDeletionMission(path, filename, computerIP, os)
{
  public override bool isComplete(List<string> additionalDetails = null)
  {
    Folder root = this.os.thisComputer.files.root;
    for (int index = 0; index < root.folders.Count; ++index)
    {
      if (root.folders[index].containsFileWithData(this.targetData))
        return true;
    }
    return false;
  }

  public override string TestCompletable()
  {
    string str = "";
    if (this.container.searchForFile(this.target) == null)
      str = $"{str}File to download ({this.container.name}/{this.target}) does not exist!";
    return str;
  }
}
