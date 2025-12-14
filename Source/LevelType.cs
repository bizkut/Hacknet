// Decompiled with JetBrains decompiler
// Type: Hacknet.LevelType
// Assembly: Hacknet, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 53A81A13-3A29-48FF-8C4F-EAB5283AEBE4
// Assembly location: E:\GOG Games\Hacknet\Hacknet.exe

#nullable disable
namespace Hacknet;

public struct LevelType(int puzzles, int bgs, string lvlname)
{
  public int NumOfPuzzles = puzzles;
  public int NumOfBackgrounds = bgs;
  public string name = lvlname;
}
