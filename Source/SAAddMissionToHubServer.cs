// Decompiled with JetBrains decompiler
// Type: Hacknet.SAAddMissionToHubServer
// Assembly: Hacknet, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 53A81A13-3A29-48FF-8C4F-EAB5283AEBE4
// Assembly location: E:\GOG Games\Hacknet\Hacknet.exe

using System;
using System.Collections.Generic;
using System.Xml;

#nullable disable
namespace Hacknet;

public class SAAddMissionToHubServer : SerializableAction
{
  public string MissionFilepath;
  public string TargetComp;
  public string AssignmentTag;
  public bool StartsComplete;

  public override void Trigger(object os_obj)
  {
    OS os = (OS) os_obj;
    Computer computer = Programs.getComputer(os, this.TargetComp);
    if (computer == null)
      throw new NullReferenceException($"Computer {this.TargetComp} could not be found for SAAddMissionToHubServer Function, adding mission: {this.MissionFilepath}");
    if (computer.getDaemon(typeof (MissionHubServer)) is MissionHubServer daemon2)
      daemon2.AddMissionToListings(Utils.GetFileLoadPrefix() + this.MissionFilepath);
    else if (computer.getDaemon(typeof (DLCHubServer)) is DLCHubServer daemon1)
    {
      daemon1.AddMission(Utils.GetFileLoadPrefix() + this.MissionFilepath, this.AssignmentTag, this.StartsComplete);
    }
    else
    {
      if (!(computer.getDaemon(typeof (MissionListingServer)) is MissionListingServer daemon))
        throw new NullReferenceException($"Computer {this.TargetComp} does not contain a MissionHubServer, MissionListingServer or DLCHubServer daemon for addMission function adding mission: {this.MissionFilepath}");
      List<ActiveMission> branchMissions = os.branchMissions;
      ActiveMission m = (ActiveMission) ComputerLoader.readMission(Utils.GetFileLoadPrefix() + this.MissionFilepath);
      os.branchMissions = branchMissions;
      daemon.addMisison(m, this.AssignmentTag.ToLower() == "top");
    }
  }

  public static SerializableAction DeserializeFromReader(XmlReader rdr)
  {
    SAAddMissionToHubServer missionToHubServer = new SAAddMissionToHubServer();
    if (rdr.MoveToAttribute("MissionFilepath"))
      missionToHubServer.MissionFilepath = rdr.ReadContentAsString();
    if (rdr.MoveToAttribute("TargetComp"))
      missionToHubServer.TargetComp = rdr.ReadContentAsString();
    if (rdr.MoveToAttribute("AssignmentTag"))
      missionToHubServer.AssignmentTag = rdr.ReadContentAsString();
    if (string.IsNullOrWhiteSpace(missionToHubServer.AssignmentTag))
      missionToHubServer.AssignmentTag = (string) null;
    if (rdr.MoveToAttribute("StartsComplete"))
      missionToHubServer.StartsComplete = rdr.ReadContentAsString().ToLower() == "true";
    if (string.IsNullOrWhiteSpace(missionToHubServer.MissionFilepath))
      throw new FormatException("Invalid MissionFilepath");
    return !string.IsNullOrWhiteSpace(missionToHubServer.TargetComp) ? (SerializableAction) missionToHubServer : throw new FormatException("Invalid TargetComp");
  }
}
