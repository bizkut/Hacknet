// Decompiled with JetBrains decompiler
// Type: Hacknet.CAROData
// Assembly: Hacknet, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 53A81A13-3A29-48FF-8C4F-EAB5283AEBE4
// Assembly location: E:\GOG Games\Hacknet\Hacknet.exe

#nullable disable
namespace Hacknet;

public class CAROData
{
  public string UserID;
  public string Headshots;
  public string Kills;
  public string Rank;
  public string Crowbars;
  public string InventoryID;
  public string BanStatus;

  public override string ToString() => this.UserID;
}
