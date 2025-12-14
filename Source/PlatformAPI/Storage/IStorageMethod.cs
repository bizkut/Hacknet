// Decompiled with JetBrains decompiler
// Type: Hacknet.PlatformAPI.Storage.IStorageMethod
// Assembly: Hacknet, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 53A81A13-3A29-48FF-8C4F-EAB5283AEBE4
// Assembly location: E:\GOG Games\Hacknet\Hacknet.exe

using System;
using System.IO;

#nullable disable
namespace Hacknet.PlatformAPI.Storage;

public interface IStorageMethod
{
  void Load();

  SaveFileManifest GetSaveManifest();

  Stream GetFileReadStream(string filename);

  bool FileExists(string filename);

  void WriteFileData(string filename, string data);

  void WriteFileData(string filename, byte[] data);

  void WriteSaveFileData(string filename, string username, string data, DateTime utcSaveFileTime);

  void UpdateDataFromOtherManager(IStorageMethod otherMethod);

  bool ShouldWrite { get; }

  bool DidDeserialize { get; }
}
