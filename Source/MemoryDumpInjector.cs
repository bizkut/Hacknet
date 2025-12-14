// Decompiled with JetBrains decompiler
// Type: Hacknet.MemoryDumpInjector
// Assembly: Hacknet, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 53A81A13-3A29-48FF-8C4F-EAB5283AEBE4
// Assembly location: E:\GOG Games\Hacknet\Hacknet.exe

using System.IO;
using System.Xml;

#nullable disable
namespace Hacknet;

public static class MemoryDumpInjector
{
  public static void InjectMemory(string memoryFilepath, object computer)
  {
    using (FileStream input = File.OpenRead(memoryFilepath))
    {
      MemoryContents memoryContents = MemoryContents.Deserialize(XmlReader.Create((Stream) input));
      ((Computer) computer).Memory = memoryContents;
    }
  }
}
