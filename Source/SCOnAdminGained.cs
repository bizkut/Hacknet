// Decompiled with JetBrains decompiler
// Type: Hacknet.SCOnAdminGained
// Assembly: Hacknet, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 53A81A13-3A29-48FF-8C4F-EAB5283AEBE4
// Assembly location: E:\GOG Games\Hacknet\Hacknet.exe

using System;
using System.Xml;

#nullable disable
namespace Hacknet;

public class SCOnAdminGained : SerializableCondition
{
  public string target;

  public override bool Check(object os_obj)
  {
    OS os = (OS) os_obj;
    Computer computer = Programs.getComputer(os, this.target);
    return computer != null && computer.adminIP == os.thisComputer.ip;
  }

  public static SerializableCondition DeserializeFromReader(XmlReader rdr)
  {
    SCOnAdminGained scOnAdminGained = new SCOnAdminGained();
    if (rdr.MoveToAttribute("target"))
      scOnAdminGained.target = rdr.ReadContentAsString();
    return scOnAdminGained.target != null ? (SerializableCondition) scOnAdminGained : throw new FormatException("Target computer not specified in OnAdminGained condition");
  }
}
