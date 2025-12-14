// Decompiled with JetBrains decompiler
// Type: Hacknet.SALoadMission
// Assembly: Hacknet, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 53A81A13-3A29-48FF-8C4F-EAB5283AEBE4
// Assembly location: E:\GOG Games\Hacknet\Hacknet.exe

using System;
using System.IO;
using System.Xml;

#nullable disable
namespace Hacknet;

public class SALoadMission : SerializableAction
{
  public string MissionName;

  public override void Trigger(object os_obj)
  {
    ComputerLoader.loadMission(Utils.GetFileLoadPrefix() + this.MissionName);
  }

  public static SerializableAction DeserializeFromReader(XmlReader rdr)
  {
    SALoadMission saLoadMission = new SALoadMission();
    if (rdr.MoveToAttribute("MissionName"))
      saLoadMission.MissionName = rdr.ReadContentAsString();
    return saLoadMission.MissionName != null && File.Exists(Utils.GetFileLoadPrefix() + saLoadMission.MissionName) ? (SerializableAction) saLoadMission : throw new FormatException("Invalid Mission file Path :" + saLoadMission.MissionName);
  }
}
