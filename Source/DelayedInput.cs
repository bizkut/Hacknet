// Decompiled with JetBrains decompiler
// Type: Hacknet.DelayedInput
// Assembly: Hacknet, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 53A81A13-3A29-48FF-8C4F-EAB5283AEBE4
// Assembly location: E:\GOG Games\Hacknet\Hacknet.exe

#nullable disable
namespace Hacknet;

public struct DelayedInput
{
  public double Delay { get; set; }

  public InputMap inputs { get; set; }

  public float xPos { get; set; }

  public float yPos { get; set; }
}
