// Decompiled with JetBrains decompiler
// Type: Hacknet.FileSystem
// Assembly: Hacknet, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 53A81A13-3A29-48FF-8C4F-EAB5283AEBE4
// Assembly location: E:\GOG Games\Hacknet\Hacknet.exe

using System;
using System.Xml;

#nullable disable
namespace Hacknet;

internal class FileSystem
{
  public Folder root;

  public FileSystem(bool empty)
  {
  }

  public FileSystem()
  {
    this.root = new Folder("/");
    this.root.folders.Add(new Folder("home"));
    this.root.folders.Add(new Folder("log"));
    this.root.folders.Add(new Folder("bin"));
    this.root.folders.Add(new Folder("sys"));
    this.generateSystemFiles();
  }

  public void generateSystemFiles()
  {
    Folder folder = this.root.searchForFolder("sys");
    folder.files.Add(new FileEntry(ThemeManager.getThemeDataString(OSTheme.HacknetTeal), "x-server.sys"));
    folder.files.Add(new FileEntry(Computer.generateBinaryString(500), "os-config.sys"));
    folder.files.Add(new FileEntry(Computer.generateBinaryString(500), "bootcfg.dll"));
    folder.files.Add(new FileEntry(Computer.generateBinaryString(500), "netcfgx.dll"));
  }

  public string getSaveString() => "<filesystem>\n" + this.root.getSaveString() + "</filesystem>\n";

  public static FileSystem load(XmlReader reader)
  {
    FileSystem fileSystem = new FileSystem(true);
    while (reader.Name != "filesystem")
      reader.Read();
    fileSystem.root = Folder.load(reader);
    return fileSystem;
  }

  public string TestEquals(object obj)
  {
    return obj is FileSystem fileSystem ? this.root.TestEqualsFolder(fileSystem.root) : throw new ArgumentNullException();
  }

  public override int GetHashCode() => base.GetHashCode();
}
