// Decompiled with JetBrains decompiler
// Type: Hacknet.AgentDetails
// Assembly: Hacknet, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 53A81A13-3A29-48FF-8C4F-EAB5283AEBE4
// Assembly location: E:\GOG Games\Hacknet\Hacknet.exe

#nullable disable
namespace Hacknet;

public class AgentDetails
{
  public string Codename;
  public string RealName;
  public string IP;
  public string SpecialNotes;

  public override string ToString() => this.Codename;
}
