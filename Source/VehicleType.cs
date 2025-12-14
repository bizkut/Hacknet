// Decompiled with JetBrains decompiler
// Type: Hacknet.VehicleType
// Assembly: Hacknet, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 53A81A13-3A29-48FF-8C4F-EAB5283AEBE4
// Assembly location: E:\GOG Games\Hacknet\Hacknet.exe

#nullable disable
namespace Hacknet;

public class VehicleType
{
  public string model;
  public string maker;

  public VehicleType()
  {
  }

  public VehicleType(string vModel, string vMaker)
  {
    this.model = vModel;
    this.maker = vMaker;
  }
}
