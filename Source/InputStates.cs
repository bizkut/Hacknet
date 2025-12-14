// Decompiled with JetBrains decompiler
// Type: Hacknet.InputStates
// Assembly: Hacknet, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 53A81A13-3A29-48FF-8C4F-EAB5283AEBE4
// Assembly location: E:\GOG Games\Hacknet\Hacknet.exe

#nullable disable
namespace Hacknet;

public struct InputStates
{
  public float movement;
  public bool jumping;
  public bool useItem;
  public float wmovement;
  public bool wjumping;
  public bool wuseItem;

  public static bool operator ==(InputStates self, InputStates other)
  {
    return (double) self.movement == (double) other.movement && self.jumping == other.jumping && self.useItem == other.useItem && (double) self.wmovement == (double) other.wmovement && self.wjumping == other.wjumping && self.wuseItem == other.wuseItem;
  }

  public static bool operator !=(InputStates self, InputStates other)
  {
    return (double) self.movement != (double) other.movement || self.jumping != other.jumping || self.useItem != other.useItem || (double) self.wmovement != (double) other.wmovement || self.wjumping != other.wjumping || self.wuseItem != other.wuseItem;
  }

  public override bool Equals(object obj) => obj is InputStates inputStates && inputStates == this;

  public override int GetHashCode() => base.GetHashCode();
}
