// Decompiled with JetBrains decompiler
// Type: Hacknet.SCInstantly
// Assembly: Hacknet, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 53A81A13-3A29-48FF-8C4F-EAB5283AEBE4
// Assembly location: E:\GOG Games\Hacknet\Hacknet.exe

using System.Xml;

#nullable disable
namespace Hacknet;

public class SCInstantly : SerializableCondition
{
  public bool needsMissionComplete;

  public override bool Check(object os_obj)
  {
    return !this.needsMissionComplete || ((OS) os_obj).currentMission.isComplete();
  }

  public static SerializableCondition DeserializeFromReader(XmlReader rdr)
  {
    SCInstantly scInstantly = new SCInstantly();
    if (rdr.MoveToAttribute("needsMissionComplete"))
      scInstantly.needsMissionComplete = rdr.ReadContentAsString().ToLower() == "true";
    return (SerializableCondition) scInstantly;
  }
}
