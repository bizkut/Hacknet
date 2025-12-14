// Decompiled with JetBrains decompiler
// Type: Hacknet.CustomConnectDisplayOverride
// Assembly: Hacknet, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 53A81A13-3A29-48FF-8C4F-EAB5283AEBE4
// Assembly location: E:\GOG Games\Hacknet\Hacknet.exe

#nullable disable
namespace Hacknet;

internal abstract class CustomConnectDisplayOverride : Daemon
{
  public CustomConnectDisplayOverride(Computer c, string name, OS os)
    : base(c, name, os)
  {
    this.isListed = false;
  }
}
