// Decompiled with JetBrains decompiler
// Type: Hacknet.RemoteSaveStorage
// Assembly: Hacknet, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 53A81A13-3A29-48FF-8C4F-EAB5283AEBE4
// Assembly location: E:\GOG Games\Hacknet\Hacknet.exe

using System;
using System.IO;

#nullable disable
namespace Hacknet;

public static class RemoteSaveStorage
{
  public static string BASE_SAVE_FILE_NAME = "save";
  public static string SAVE_FILE_EXT = ".xml";
  public static string Standalone_FolderPath = "Accounts/";

  public static bool FileExists(string playerID, bool forceLocal = false)
  {
    string str = RemoteSaveStorage.BASE_SAVE_FILE_NAME + playerID + RemoteSaveStorage.SAVE_FILE_EXT;
    return (forceLocal || !PlatformAPISettings.Running) && File.Exists(RemoteSaveStorage.Standalone_FolderPath + str);
  }

  public static Stream GetSaveReadStream(string playerID, bool forceLocal = false)
  {
    string str = RemoteSaveStorage.BASE_SAVE_FILE_NAME + playerID + RemoteSaveStorage.SAVE_FILE_EXT;
    return !forceLocal && PlatformAPISettings.Running || !File.Exists(RemoteSaveStorage.Standalone_FolderPath + str) ? (Stream) null : (Stream) File.OpenRead(RemoteSaveStorage.Standalone_FolderPath + str);
  }

  public static void WriteSaveData(string saveData, string playerID, bool forcelocal = false)
  {
    string str = RemoteSaveStorage.BASE_SAVE_FILE_NAME + playerID + RemoteSaveStorage.SAVE_FILE_EXT;
    if (!forcelocal || !PlatformAPISettings.Running)
    {
      try
      {
        Utils.SafeWriteToFile(saveData, RemoteSaveStorage.Standalone_FolderPath + str);
      }
      catch (Exception ex)
      {
        Utils.AppendToErrorFile(Utils.GenerateReportFromException(ex));
      }
    }
    else
      Utils.SafeWriteToFile(saveData, RemoteSaveStorage.Standalone_FolderPath + str);
  }

  public static void Delete(string playerID)
  {
    string str = RemoteSaveStorage.BASE_SAVE_FILE_NAME + playerID + RemoteSaveStorage.SAVE_FILE_EXT;
    if (PlatformAPISettings.Running || !Directory.Exists(RemoteSaveStorage.Standalone_FolderPath) || !File.Exists(RemoteSaveStorage.Standalone_FolderPath + str))
      return;
    File.Delete(RemoteSaveStorage.Standalone_FolderPath + str);
  }

  public static bool CanLoad(string playerID)
  {
    string str = RemoteSaveStorage.BASE_SAVE_FILE_NAME + playerID + RemoteSaveStorage.SAVE_FILE_EXT;
    return !PlatformAPISettings.Running && File.Exists(RemoteSaveStorage.Standalone_FolderPath + str);
  }
}
