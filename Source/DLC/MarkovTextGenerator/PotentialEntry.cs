// Decompiled with JetBrains decompiler
// Type: Hacknet.DLC.MarkovTextGenerator.PotentialEntry
// Assembly: Hacknet, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 53A81A13-3A29-48FF-8C4F-EAB5283AEBE4
// Assembly location: E:\GOG Games\Hacknet\Hacknet.exe

#nullable disable
namespace Hacknet.DLC.MarkovTextGenerator;

public class PotentialEntry
{
  public string word;
  public double weighting;

  public override string ToString() => $"{this.word} %{this.weighting.ToString("0.00")}";
}
