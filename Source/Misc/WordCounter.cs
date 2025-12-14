// Decompiled with JetBrains decompiler
// Type: Hacknet.Misc.WordCounter
// Assembly: Hacknet, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 53A81A13-3A29-48FF-8C4F-EAB5283AEBE4
// Assembly location: E:\GOG Games\Hacknet\Hacknet.exe

using System;
using System.IO;

#nullable disable
namespace Hacknet.Misc;

public class WordCounter
{
  private static string accum;
  private static int charAccum;

  public static void PerformWordCount(string[] folders, string[] fileOnlyFolders)
  {
    int num = 0;
    WordCounter.accum = "";
    WordCounter.charAccum = 0;
    for (int index1 = 0; index1 < folders.Length; ++index1)
    {
      string[] directories = Directory.GetDirectories(folders[index1]);
      num += WordCounter.GetWordCountFromFolder(folders[index1]);
      for (int index2 = 0; index2 < directories.Length; ++index2)
        num += WordCounter.GetWordCountFromFolder(directories[index2]);
    }
    for (int index = 0; index < fileOnlyFolders.Length; ++index)
      num += WordCounter.GetWordCountFromFolder(fileOnlyFolders[index]);
    Console.WriteLine("--------------\n\nWORD COUNT COMPLETE::\n\n");
    Console.WriteLine($"Total Words: {(object) num}\nTotal Chars: {(object) WordCounter.charAccum}\n\n");
    WordCounter.accum = $"{WordCounter.accum}\r\n---------------\r\nTotal Count: {(object) num}\r\nChars: {(object) WordCounter.charAccum}\r\n";
    File.WriteAllText("WordCount.txt", WordCounter.accum);
  }

  private static int GetWordCountFromFolder(string folderpath)
  {
    if (folderpath.EndsWith("Untranslated"))
      return 0;
    string[] files = Directory.GetFiles(folderpath);
    int wordCountFromFolder = 0;
    for (int index = 0; index < files.Length; ++index)
    {
      int num1 = 0;
      string path = files[index];
      if (path.EndsWith(".xml"))
      {
        Console.WriteLine("Reading " + path);
        try
        {
          int num2 = num1 + WordCounter.GetTextCountFromXMLFile(path);
          wordCountFromFolder += num2;
          WordCounter.accum += $"COMPLETE ({num2}) : {path}\r\n";
        }
        catch (Exception ex)
        {
          WordCounter.accum = $"{WordCounter.accum}ERROR: Could not process {path}\r\n";
        }
      }
      else if (path.EndsWith(".txt"))
      {
        Console.WriteLine("Reading " + path);
        string input = File.ReadAllText(path);
        WordCounter.charAccum += input.Length;
        int num3 = num1 + WordCounter.CountString(input);
        wordCountFromFolder += num3;
        Console.Write("...Complete\n");
        WordCounter.accum += $"COMPLETE ({num3}) : {path}\r\n";
      }
    }
    return wordCountFromFolder;
  }

  private static int CountString(string input)
  {
    char[] separator = new char[7]
    {
      ' ',
      '.',
      ',',
      ';',
      ':',
      '\n',
      '\t'
    };
    return input.Split(separator, StringSplitOptions.RemoveEmptyEntries).Length;
  }

  private static int GetWordCountFromComputer(Computer c)
  {
    int num = 0 + WordCounter.GetWordCountFromFolder(c.files.root);
    WordCounter.charAccum += c.name.Length;
    return num + WordCounter.CountString(c.name);
  }

  private static int GetWordCountFromFolder(Folder f)
  {
    int wordCountFromFolder = 0;
    if (f.name == "sys")
      return wordCountFromFolder;
    for (int index = 0; index < f.folders.Count; ++index)
      wordCountFromFolder += WordCounter.GetWordCountFromFolder(f.folders[index]);
    for (int index = 0; index < f.files.Count; ++index)
    {
      WordCounter.charAccum += f.files[index].name.Length;
      WordCounter.charAccum += f.files[index].data.Length;
      wordCountFromFolder = wordCountFromFolder + WordCounter.CountString(f.files[index].name) + WordCounter.CountString(f.files[index].data);
    }
    return wordCountFromFolder;
  }

  private static int GetWordCountFromMission(ActiveMission m)
  {
    int num = 0;
    WordCounter.charAccum += m.email.body.Length;
    WordCounter.charAccum += m.email.subject.Length;
    WordCounter.charAccum += m.postingBody.Length;
    WordCounter.charAccum += m.postingTitle.Length;
    return num + WordCounter.CountString(m.email.body) + WordCounter.CountString(m.email.subject) + WordCounter.CountString(m.postingBody) + WordCounter.CountString(m.postingTitle);
  }

  private static int GetTextCountFromXMLFile(string path)
  {
    throw new NotSupportedException("Only Supported in XNA!");
  }
}
