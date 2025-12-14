// Decompiled with JetBrains decompiler
// Type: Hacknet.InputMap
// Assembly: Hacknet, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 53A81A13-3A29-48FF-8C4F-EAB5283AEBE4
// Assembly location: E:\GOG Games\Hacknet\Hacknet.exe

#nullable disable
namespace Hacknet;

public struct InputMap(InputStates last, InputStates now)
{
  public InputStates now = now;
  public InputStates last = last;
  private static InputMap e = new InputMap();

  public static InputMap Empty
  {
    get
    {
      InputMap e = InputMap.e;
      return InputMap.e;
    }
  }

  public static bool operator ==(InputMap self, InputMap other)
  {
    return self.now == other.now && self.last == other.last;
  }

  public static bool operator !=(InputMap self, InputMap other)
  {
    return !(self.now == other.now) || !(self.last == other.last);
  }

  public override bool Equals(object obj) => base.Equals(obj);

  public override int GetHashCode() => base.GetHashCode();
}
