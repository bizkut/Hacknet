// Decompiled with JetBrains decompiler
// Type: Hacknet.WorldLocation
// Assembly: Hacknet, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 53A81A13-3A29-48FF-8C4F-EAB5283AEBE4
// Assembly location: E:\GOG Games\Hacknet\Hacknet.exe

#nullable disable
namespace Hacknet;

public class WorldLocation
{
  public string country;
  public string name;
  public float educationLevel;
  public float lifeLevel;
  public float employerLevel;
  public float affordabilityLevel;

  public WorldLocation()
  {
  }

  public WorldLocation(
    string countryName,
    string locName,
    float education,
    float life,
    float employer,
    float affordability)
  {
    this.country = countryName;
    this.name = locName;
    this.educationLevel = education;
    this.lifeLevel = life;
    this.employerLevel = employer;
    this.affordabilityLevel = affordability;
  }

  public new string ToString() => $"{this.name}, {this.country}";
}
