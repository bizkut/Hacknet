// Decompiled with JetBrains decompiler
// Type: Hacknet.GitCommitEntry
// Assembly: Hacknet, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 53A81A13-3A29-48FF-8C4F-EAB5283AEBE4
// Assembly location: E:\GOG Games\Hacknet\Hacknet.exe

using System.Collections.Generic;

#nullable disable
namespace Hacknet;

public class GitCommitEntry
{
  public int EntryNumber = 0;
  public List<string> ChangedFiles = new List<string>();
  public string Message;
  public string UserName;
  public string SourceIP;

  public override string ToString()
  {
    return $"Commit#{this.EntryNumber.ToString("000")}{(this.SourceIP.StartsWith("192.168.1.1") ? "" : "*")}";
  }
}
