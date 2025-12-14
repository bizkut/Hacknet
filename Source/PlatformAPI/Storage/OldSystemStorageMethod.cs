// Decompiled with JetBrains decompiler
// Type: Hacknet.PlatformAPI.Storage.OldSystemStorageMethod
// Assembly: Hacknet, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 53A81A13-3A29-48FF-8C4F-EAB5283AEBE4
// Assembly location: E:\GOG Games\Hacknet\Hacknet.exe

using System;
using System.IO;

#nullable disable
namespace Hacknet.PlatformAPI.Storage;

public class OldSystemStorageMethod : IStorageMethod
{
  private SaveFileManifest manifest;

  public OldSystemStorageMethod(SaveFileManifest manifest) => this.manifest = manifest;

  public void Load()
  {
  }

  public SaveFileManifest GetSaveManifest() => this.manifest;

  public Stream GetFileReadStream(string filename) => (Stream) File.OpenRead(filename);

  public bool FileExists(string filename) => File.Exists(filename);

  public void WriteFileData(string filename, byte[] data) => Utils.SafeWriteToFile(data, filename);

  public void WriteFileData(string filename, string data) => Utils.SafeWriteToFile(data, filename);

  public void UpdateDataFromOtherManager(IStorageMethod otherMethod)
  {
    throw new NotImplementedException();
  }

  public bool ShouldWrite => false;

  public bool DidDeserialize => false;

  public void WriteSaveFileData(
    string filename,
    string username,
    string data,
    DateTime utcSaveFileTime)
  {
    throw new NotImplementedException();
  }
}
