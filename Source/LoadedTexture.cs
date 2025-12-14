// Decompiled with JetBrains decompiler
// Type: Hacknet.LoadedTexture
// Assembly: Hacknet, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 53A81A13-3A29-48FF-8C4F-EAB5283AEBE4
// Assembly location: E:\GOG Games\Hacknet\Hacknet.exe

using Microsoft.Xna.Framework.Graphics;

#nullable disable
namespace Hacknet;

public struct LoadedTexture
{
  public string path { get; set; }

  public Texture2D tex { get; set; }

  public int retainCount { get; set; }
}
