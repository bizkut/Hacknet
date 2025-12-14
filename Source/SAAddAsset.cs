// Decompiled with JetBrains decompiler
// Type: Hacknet.SAAddAsset
// Assembly: Hacknet, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 53A81A13-3A29-48FF-8C4F-EAB5283AEBE4
// Assembly location: E:\GOG Games\Hacknet\Hacknet.exe

using System;
using System.Xml;

#nullable disable
namespace Hacknet;

public class SAAddAsset : SerializableAction
{
  public string FileName;
  public string FileContents;
  public string TargetComp;
  public string TargetFolderpath;
  public int FunctionValue = 0;

  public override void Trigger(object os_obj)
  {
    OS os = (OS) os_obj;
    Folder folderAtPath = Programs.getFolderAtPath(this.TargetFolderpath, os, (Programs.getComputer(os, this.TargetComp) ?? throw new NullReferenceException($"Computer {this.TargetComp} could not be found for AddAssetFunction, adding file: {this.FileName}")).files.root, true);
    if (folderAtPath == null)
      throw new NullReferenceException($"Folder {this.TargetFolderpath} could not be found for AddAssetFunction, adding file: {this.FileName}");
    FileEntry fileEntry = new FileEntry(ComputerLoader.filter(this.FileContents), this.FileName);
    folderAtPath.files.Add(fileEntry);
  }

  public static SerializableAction DeserializeFromReader(XmlReader rdr)
  {
    SAAddAsset saAddAsset = new SAAddAsset();
    if (rdr.MoveToAttribute("FileName"))
      saAddAsset.FileName = rdr.ReadContentAsString();
    if (rdr.MoveToAttribute("FileContents"))
      saAddAsset.FileContents = rdr.ReadContentAsString();
    if (rdr.MoveToAttribute("TargetComp"))
      saAddAsset.TargetComp = rdr.ReadContentAsString();
    if (rdr.MoveToAttribute("TargetFolderpath"))
      saAddAsset.TargetFolderpath = rdr.ReadContentAsString();
    return (SerializableAction) saAddAsset;
  }
}
