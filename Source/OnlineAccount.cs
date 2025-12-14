// Decompiled with JetBrains decompiler
// Type: Hacknet.OnlineAccount
// Assembly: Hacknet, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 53A81A13-3A29-48FF-8C4F-EAB5283AEBE4
// Assembly location: E:\GOG Games\Hacknet\Hacknet.exe

#nullable disable
namespace Hacknet;

public class OnlineAccount
{
  public int ID = 0;
  public string Username;
  public string BanStatus;
  public string Notes;

  public override string ToString() => $"{this.Username}#{(object) this.ID}";
}
