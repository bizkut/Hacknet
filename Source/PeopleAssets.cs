// Decompiled with JetBrains decompiler
// Type: Hacknet.PeopleAssets
// Assembly: Hacknet, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 53A81A13-3A29-48FF-8C4F-EAB5283AEBE4
// Assembly location: E:\GOG Games\Hacknet\Hacknet.exe

using System;

#nullable disable
namespace Hacknet;

internal class PeopleAssets
{
  private static string[] degreeTitles = new string[3]
  {
    "Bachelor of ",
    "Masters in ",
    "PHD in "
  };
  private static string[] degreeNames = new string[12]
  {
    "Computer Science",
    "Business",
    "Electrical Engineering",
    "Finance",
    "Marketing",
    "The Arts",
    "Computer Graphics",
    "Design",
    "Medicine",
    "Pharmacy",
    "Information Technology",
    "Psychology"
  };
  private static string[] hackerDegreeNames = new string[5]
  {
    "Computer Science",
    "Digital Security",
    "Computer Networking",
    "Information Technology",
    "Computer Graphics"
  };

  public static Degree getRandomDegree(WorldLocation origin)
  {
    Degree randomDegree = new Degree();
    randomDegree.name = PeopleAssets.randOf(PeopleAssets.degreeTitles) + PeopleAssets.randOf(PeopleAssets.degreeNames);
    randomDegree.GPA = (float) (3.0 + 3.0 * (Utils.random.NextDouble() - 0.5) * 0.5);
    while ((double) randomDegree.GPA > 4.0)
      randomDegree.GPA -= Utils.randm(0.4f);
    randomDegree.uni = "University of " + origin.name;
    if (Utils.flipCoin())
      randomDegree.uni = origin.name + " University";
    return randomDegree;
  }

  public static Degree getRandomHackerDegree(WorldLocation origin)
  {
    Degree randomHackerDegree = new Degree();
    randomHackerDegree.name = PeopleAssets.randOf(PeopleAssets.degreeTitles) + PeopleAssets.randOf(PeopleAssets.hackerDegreeNames);
    randomHackerDegree.GPA = (float) (3.0 + 5.0 * (Utils.random.NextDouble() - 0.5) * 0.5);
    randomHackerDegree.uni = "University of " + origin.name;
    if (Utils.flipCoin())
      randomHackerDegree.uni = origin.name + " University";
    return randomHackerDegree;
  }

  public static string randOf(string[] array)
  {
    int index = (int) (Math.Max(0.0001, Utils.random.NextDouble()) * (double) array.Length - 1.0);
    return array[index];
  }
}
