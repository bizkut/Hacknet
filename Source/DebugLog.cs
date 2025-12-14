// Decompiled with JetBrains decompiler
// Type: Hacknet.DebugLog
// Assembly: Hacknet, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 53A81A13-3A29-48FF-8C4F-EAB5283AEBE4
// Assembly location: E:\GOG Games\Hacknet\Hacknet.exe

using System.Collections.Generic;

#nullable disable
namespace Hacknet;

public static class DebugLog
{
  public static char[] delimiters = new char[2]
  {
    '\n',
    '\r'
  };
  public static List<string> data = new List<string>(64 /*0x40*/);

  public static void add(string s)
  {
    string[] strArray = s.Split(DebugLog.delimiters);
    for (int index = 0; index < strArray.Length; ++index)
    {
      if (!strArray[index].Equals(""))
        DebugLog.data.Add(strArray[index]);
    }
  }

  public static string GetDump()
  {
    string dump = "";
    for (int index = 0; index < DebugLog.data.Count; ++index)
      dump = $"{dump}{DebugLog.data[index]}\r\n";
    return dump;
  }
}
