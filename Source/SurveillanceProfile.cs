// Decompiled with JetBrains decompiler
// Type: Hacknet.SurveillanceProfile
// Assembly: Hacknet, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 53A81A13-3A29-48FF-8C4F-EAB5283AEBE4
// Assembly location: E:\GOG Games\Hacknet\Hacknet.exe

#nullable disable
namespace Hacknet;

public class SurveillanceProfile
{
  public string Name;
  public string Age;
  public string HomeCity;
  public string Notes;
  public string CriminalRecord;

  public override string ToString() => this.Name;
}
