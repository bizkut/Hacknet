// Decompiled with JetBrains decompiler
// Type: Hacknet.Degree
// Assembly: Hacknet, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 53A81A13-3A29-48FF-8C4F-EAB5283AEBE4
// Assembly location: E:\GOG Games\Hacknet\Hacknet.exe

#nullable disable
namespace Hacknet;

public class Degree
{
  public string name;
  public string uni;
  public float GPA;

  public Degree()
  {
  }

  public Degree(string degreeName, string uniName, float degreeGPA)
  {
    this.name = degreeName;
    this.uni = uniName;
    this.GPA = degreeGPA;
  }

  public override string ToString() => $"{this.name} from {this.uni}. GPA: {(object) this.GPA}";
}
