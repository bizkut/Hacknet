// Decompiled with JetBrains decompiler
// Type: Hacknet.ProgramList
// Assembly: Hacknet, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 53A81A13-3A29-48FF-8C4F-EAB5283AEBE4
// Assembly location: E:\GOG Games\Hacknet\Hacknet.exe

using System.Collections.Generic;

#nullable disable
namespace Hacknet;

internal static class ProgramList
{
  public static List<string> programs;

  public static void init()
  {
    ProgramList.programs = new List<string>();
    ProgramList.programs.Add("ls");
    ProgramList.programs.Add("cd");
    ProgramList.programs.Add("probe");
    ProgramList.programs.Add("scan");
    ProgramList.programs.Add("ps");
    ProgramList.programs.Add("kill");
    ProgramList.programs.Add("connect");
    ProgramList.programs.Add("dc");
    ProgramList.programs.Add("disconnect");
    ProgramList.programs.Add("help");
    ProgramList.programs.Add("exe");
    ProgramList.programs.Add("cat");
    ProgramList.programs.Add("scp");
    ProgramList.programs.Add("rm");
    ProgramList.programs.Add("openCDTray");
    ProgramList.programs.Add("closeCDTray");
    ProgramList.programs.Add("login");
    ProgramList.programs.Add("reboot");
    ProgramList.programs.Add("mv");
    ProgramList.programs.Add("upload");
    ProgramList.programs.Add("analyze");
    ProgramList.programs.Add("solve");
    ProgramList.programs.Add("addNote");
  }

  public static List<string> getExeList(OS os)
  {
    List<string> exeList = new List<string>();
    exeList.Add("PortHack");
    exeList.Add("ForkBomb");
    exeList.Add("Shell");
    exeList.Add("Tutorial");
    exeList.Add("Notes");
    Folder folder = os.thisComputer.files.root.folders[2];
    for (int index = 0; index < folder.files.Count; ++index)
      exeList.Add(folder.files[index].name.Replace(".exe", ""));
    return exeList;
  }
}
