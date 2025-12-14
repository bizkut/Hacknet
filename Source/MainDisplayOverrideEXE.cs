// Decompiled with JetBrains decompiler
// Type: Hacknet.MainDisplayOverrideEXE
// Assembly: Hacknet, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 53A81A13-3A29-48FF-8C4F-EAB5283AEBE4
// Assembly location: E:\GOG Games\Hacknet\Hacknet.exe

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

#nullable disable
namespace Hacknet;

public interface MainDisplayOverrideEXE
{
  bool DisplayOverrideIsActive { get; set; }

  void RenderMainDisplay(Rectangle dest, SpriteBatch sb);
}
