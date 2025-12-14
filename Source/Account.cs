// Decompiled with JetBrains decompiler
// Type: Hacknet.Account
// Assembly: Hacknet, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 53A81A13-3A29-48FF-8C4F-EAB5283AEBE4
// Assembly location: E:\GOG Games\Hacknet\Hacknet.exe

#nullable disable
namespace Hacknet;

public class Account
{
  public string ID;
  public string Cash;
  public string Bank;
  public string Apartments;
  public string Vehicles;
  public string PegasusVehicles;
  public string Rank;
  public string RP;
  public string Kills;

  public override string ToString() => this.ID;
}
