// Decompiled with JetBrains decompiler
// Type: Hacknet.PlayerIndexEventArgs
// Assembly: Hacknet, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 53A81A13-3A29-48FF-8C4F-EAB5283AEBE4
// Assembly location: E:\GOG Games\Hacknet\Hacknet.exe

using Microsoft.Xna.Framework;
using System;

#nullable disable
namespace Hacknet;

internal class PlayerIndexEventArgs : EventArgs
{
  private PlayerIndex playerIndex;

  public PlayerIndexEventArgs(PlayerIndex playerIndex) => this.playerIndex = playerIndex;

  public PlayerIndex PlayerIndex => this.playerIndex;
}
