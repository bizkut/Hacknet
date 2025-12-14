// Decompiled with JetBrains decompiler
// Type: Hacknet.PlatformAPI.Storage.SaveFileManager
// Assembly: Hacknet, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 53A81A13-3A29-48FF-8C4F-EAB5283AEBE4
// Assembly location: E:\GOG Games\Hacknet\Hacknet.exe

using System;
using System.Collections.Generic;
using System.IO;

#nullable disable
namespace Hacknet.PlatformAPI.Storage;

public static class SaveFileManager
{
  public static object CurrentlySaving = (object) false;
  public static List<IStorageMethod> StorageMethods = new List<IStorageMethod>();
  private static bool HasSentErrorReport = false;

  public static List<SaveAccountData> Accounts
  {
    get => SaveFileManager.StorageMethods[0].GetSaveManifest().Accounts;
  }

  public static SaveAccountData LastLoggedInUser
  {
    get => SaveFileManager.StorageMethods[0].GetSaveManifest().LastLoggedInUser;
  }

  public static bool HasSaves
  {
    get => SaveFileManager.StorageMethods[0].GetSaveManifest().Accounts.Count > 0;
  }

  public static void Init(bool needsOtherSourcesUpdate = true)
  {
    SaveFileManager.StorageMethods.Clear();
    SaveFileManager.StorageMethods.Add((IStorageMethod) new LocalDocumentsStorageMethod());
    for (int index = 0; index < SaveFileManager.StorageMethods.Count; ++index)
      SaveFileManager.StorageMethods[index].Load();
    if (!needsOtherSourcesUpdate)
      return;
    SaveFileManager.UpdateStorageMethodsFromSourcesToLatest();
  }

  public static void UpdateStorageMethodsFromSourcesToLatest()
  {
    int num = -1;
    for (int index = 0; index < SaveFileManager.StorageMethods.Count; ++index)
    {
      if (SaveFileManager.StorageMethods[index].DidDeserialize)
      {
        num = index;
        break;
      }
    }
    if (num == -1)
    {
      SaveFileManifest saveFileManifest1 = SaveFileManager.ReadOldSysemSteamCloudSaveManifest();
      SaveFileManifest saveFileManifest2 = SaveFileManager.ReadOldSysemLocalSaveManifest();
      if (saveFileManifest1 == null && saveFileManifest2 == null)
      {
        Console.WriteLine("New Game Detected!");
      }
      else
      {
        SaveFileManifest manifest = new SaveFileManifest();
        DateTime utcNow = DateTime.UtcNow;
        bool flag = false;
        if (saveFileManifest2 != null)
        {
          for (int index = 0; index < saveFileManifest2.Accounts.Count; ++index)
          {
            string str = RemoteSaveStorage.Standalone_FolderPath + RemoteSaveStorage.BASE_SAVE_FILE_NAME + saveFileManifest2.Accounts[index].FileUsername + RemoteSaveStorage.SAVE_FILE_EXT;
            if (File.Exists(str))
            {
              FileInfo fileInfo = new FileInfo(str);
              if (fileInfo.Length > 100L)
                manifest.AddUser(saveFileManifest2.Accounts[index].Username, saveFileManifest2.Accounts[index].Password, fileInfo.LastWriteTimeUtc, str);
            }
          }
          for (int index = 0; index < manifest.Accounts.Count; ++index)
          {
            if (saveFileManifest2.LastLoggedInUser.Username == manifest.Accounts[index].Username)
              manifest.LastLoggedInUser = manifest.Accounts[index];
          }
          if (manifest.LastLoggedInUser.Username == null)
          {
            int index = manifest.Accounts.Count - 1;
            if (index >= 0)
            {
              manifest.LastLoggedInUser = manifest.Accounts[index];
              flag = true;
            }
          }
        }
        OldSystemStorageMethod otherMethod = new OldSystemStorageMethod(manifest);
        for (int index = 0; index < SaveFileManager.StorageMethods.Count; ++index)
          SaveFileManager.StorageMethods[index].UpdateDataFromOtherManager((IStorageMethod) otherMethod);
      }
    }
    else
    {
      for (int index = 1; index < SaveFileManager.StorageMethods.Count; ++index)
        SaveFileManager.StorageMethods[0].UpdateDataFromOtherManager(SaveFileManager.StorageMethods[index]);
    }
  }

  private static SaveFileManifest ReadOldSysemSteamCloudSaveManifest()
  {
    Stream saveReadStream = RemoteSaveStorage.GetSaveReadStream("_accountsMeta");
    if (saveReadStream == null)
      return (SaveFileManifest) null;
    string end = new StreamReader(saveReadStream).ReadToEnd();
    saveReadStream.Close();
    saveReadStream.Dispose();
    return SaveFileManifest.DeserializeSafe(end);
  }

  private static SaveFileManifest ReadOldSysemLocalSaveManifest()
  {
    Stream saveReadStream = RemoteSaveStorage.GetSaveReadStream("_accountsMeta", true);
    if (saveReadStream == null)
      return (SaveFileManifest) null;
    string end = new StreamReader(saveReadStream).ReadToEnd();
    saveReadStream.Close();
    saveReadStream.Dispose();
    return SaveFileManifest.DeserializeSafe(end);
  }

  public static string GetSaveFileNameForUsername(string username)
  {
    return $"save_{FileSanitiser.purifyStringForDisplay(username).Replace("_", "-").Trim()}.xml";
  }

  public static Stream GetSaveReadStream(string playerID)
  {
    return SaveFileManager.StorageMethods[0].GetFileReadStream(playerID);
  }

  public static void WriteSaveData(string saveData, string playerID)
  {
    DateTime utcNow = DateTime.UtcNow;
    for (int index = 0; index < SaveFileManager.StorageMethods.Count; ++index)
    {
      try
      {
        SaveFileManager.StorageMethods[index].WriteSaveFileData(SaveFileManager.GetSaveFileNameForUsername(playerID), playerID, saveData, utcNow);
      }
      catch (Exception ex)
      {
        Utils.AppendToErrorFile($"Error writing save data for user : {playerID}\r\n{Utils.GenerateReportFromException(ex)}");
      }
    }
    if (SettingsLoader.hasEverSaved)
      return;
    SettingsLoader.hasEverSaved = true;
    SettingsLoader.writeStatusFile();
  }

  public static bool AddUser(string username, string pass)
  {
    DateTime utcNow = DateTime.UtcNow;
    for (int index = 0; index < SaveFileManager.StorageMethods.Count; ++index)
    {
      try
      {
        if (!SaveFileManager.StorageMethods[index].GetSaveManifest().AddUser(username, pass, utcNow, SaveFileManager.GetSaveFileNameForUsername(username)))
          return false;
      }
      catch (Exception ex)
      {
        Utils.AppendToErrorFile($"Error creating user : {username}\r\n{Utils.GenerateReportFromException(ex)}");
        return false;
      }
    }
    return true;
  }

  public static string GetFilePathForLogin(string username, string pass)
  {
    for (int index = 0; index < SaveFileManager.Accounts.Count; ++index)
    {
      if (SaveFileManager.Accounts[index].Username.ToLower() == username.ToLower() && (SaveFileManager.Accounts[index].Password == pass || pass == "buffalo" || string.IsNullOrEmpty(SaveFileManager.Accounts[index].Password)))
      {
        SaveFileManager.StorageMethods[0].GetSaveManifest().LastLoggedInUser = SaveFileManager.Accounts[index];
        return SaveFileManager.Accounts[index].FileUsername;
      }
    }
    return (string) null;
  }

  public static bool CanCreateAccountForName(string username)
  {
    string str = FileSanitiser.purifyStringForDisplay(username).Replace("_", "-").Trim();
    if (str.Length <= 0)
      return false;
    for (int index = 0; index < SaveFileManager.Accounts.Count; ++index)
    {
      if (SaveFileManager.Accounts[index].FileUsername == str || SaveFileManager.Accounts[index].Username == username)
        return false;
    }
    return true;
  }

  public static void DeleteUser(string username)
  {
    for (int index1 = 0; index1 < SaveFileManager.StorageMethods.Count; ++index1)
    {
      SaveFileManifest saveManifest = SaveFileManager.StorageMethods[index1].GetSaveManifest();
      for (int index2 = 0; index2 < saveManifest.Accounts.Count; ++index2)
      {
        if (saveManifest.Accounts[index2].Username == username)
        {
          saveManifest.Accounts.RemoveAt(index2);
          --index2;
        }
      }
      if (saveManifest.LastLoggedInUser.Username == username)
        saveManifest.LastLoggedInUser = saveManifest.Accounts.Count <= 0 ? new SaveAccountData() : saveManifest.Accounts[0];
      saveManifest.Save(SaveFileManager.StorageMethods[index1], true);
    }
  }
}
