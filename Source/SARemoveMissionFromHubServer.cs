// Decompiled with JetBrains decompiler
// Type: Hacknet.SARemoveMissionFromHubServer
// Assembly: Hacknet, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 53A81A13-3A29-48FF-8C4F-EAB5283AEBE4
// Assembly location: E:\GOG Games\Hacknet\Hacknet.exe

using System;
using System.Xml;

#nullable disable
namespace Hacknet;

public class SARemoveMissionFromHubServer : SerializableAction
{
  public string MissionFilepath;
  public string TargetComp;

  public override void Trigger(object os_obj)
  {
    Computer computer = Programs.getComputer((OS) os_obj, this.TargetComp);
    if (computer == null)
      throw new NullReferenceException($"Computer {this.TargetComp} could not be found for SARemoveMissionFromHubServer Function, removing mission: {this.MissionFilepath}");
    if (computer.getDaemon(typeof (MissionHubServer)) is MissionHubServer daemon2)
      daemon2.RemoveMissionFromListings(this.MissionFilepath);
    else if (computer.getDaemon(typeof (DLCHubServer)) is DLCHubServer daemon1)
    {
      daemon1.RemoveMission(this.MissionFilepath);
    }
    else
    {
      if (!(computer.getDaemon(typeof (MissionListingServer)) is MissionListingServer daemon))
        throw new NullReferenceException($"Computer {this.TargetComp} does not contain a MissionHubServer, MissionListingServer or DLCHubServer daemon for remove mission function adding mission: {this.MissionFilepath}");
      daemon.removeMission(this.MissionFilepath);
    }
  }

  public static SerializableAction DeserializeFromReader(XmlReader rdr)
  {
    SARemoveMissionFromHubServer missionFromHubServer = new SARemoveMissionFromHubServer();
    if (rdr.MoveToAttribute("MissionFilepath"))
      missionFromHubServer.MissionFilepath = rdr.ReadContentAsString();
    if (rdr.MoveToAttribute("TargetComp"))
      missionFromHubServer.TargetComp = rdr.ReadContentAsString();
    if (string.IsNullOrWhiteSpace(missionFromHubServer.MissionFilepath))
      throw new FormatException("Invalid MissionFilepath");
    return !string.IsNullOrWhiteSpace(missionFromHubServer.TargetComp) ? (SerializableAction) missionFromHubServer : throw new FormatException("Invalid TargetComp");
  }
}
