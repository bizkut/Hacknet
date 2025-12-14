// Decompiled with JetBrains decompiler
// Type: Hacknet.SAAddThreadToMissionBoard
// Assembly: Hacknet, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 53A81A13-3A29-48FF-8C4F-EAB5283AEBE4
// Assembly location: E:\GOG Games\Hacknet\Hacknet.exe

using System;
using System.Xml;

#nullable disable
namespace Hacknet;

public class SAAddThreadToMissionBoard : SerializableAction
{
  public string ThreadFilepath;
  public string TargetComp;

  public override void Trigger(object os_obj)
  {
    Computer computer = Programs.getComputer((OS) os_obj, this.TargetComp);
    if (computer == null)
      throw new NullReferenceException($"Computer {this.TargetComp} could not be found for SAAddThreadToMissionBoard Function, adding thread: {this.ThreadFilepath}");
    if (!(computer.getDaemon(typeof (MessageBoardDaemon)) is MessageBoardDaemon daemon))
      throw new NullReferenceException($"Computer {this.TargetComp} does not contain a MessageBoard daemon for SAAddThreadToMissionBoard function adding thread: {this.ThreadFilepath}");
    string threadData = Utils.readEntireFile(Utils.GetFileLoadPrefix() + this.ThreadFilepath);
    daemon.AddThread(threadData);
  }

  public static SerializableAction DeserializeFromReader(XmlReader rdr)
  {
    SAAddThreadToMissionBoard threadToMissionBoard = new SAAddThreadToMissionBoard();
    if (rdr.MoveToAttribute("ThreadFilepath"))
      threadToMissionBoard.ThreadFilepath = rdr.ReadContentAsString();
    if (rdr.MoveToAttribute("TargetComp"))
      threadToMissionBoard.TargetComp = rdr.ReadContentAsString();
    if (string.IsNullOrWhiteSpace(threadToMissionBoard.ThreadFilepath))
      throw new FormatException("Invalid MissionFilepath");
    return !string.IsNullOrWhiteSpace(threadToMissionBoard.TargetComp) ? (SerializableAction) threadToMissionBoard : throw new FormatException("Invalid TargetComp");
  }
}
