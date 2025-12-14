// Decompiled with JetBrains decompiler
// Type: Hacknet.PlatformAPI.Storage.LocalDocumentsStorageMethod
// Assembly: Hacknet, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 53A81A13-3A29-48FF-8C4F-EAB5283AEBE4
// Assembly location: E:\GOG Games\Hacknet\Hacknet.exe

using Hacknet.Extensions;
using SDL2;
using System;
using System.IO;

#nullable disable
namespace Hacknet.PlatformAPI.Storage;

public class LocalDocumentsStorageMethod : BasicStorageMethod
{
  private string FolderPath;
  private bool deserialized = false;

  private string FullFolderPath
  {
    get
    {
      return Settings.IsInExtensionMode ? $"{this.FolderPath}{ExtensionLoader.ActiveExtensionInfo.GetFoldersafeName()}/" : this.FolderPath;
    }
  }

  public override bool ShouldWrite => true;

  public override bool DidDeserialize => this.deserialized;

  public override void Load()
  {
    switch (SDL.SDL_GetPlatform())
    {
      case "Linux":
        this.FolderPath = Environment.GetEnvironmentVariable("XDG_DATA_HOME");
        if (string.IsNullOrEmpty(this.FolderPath))
        {
          this.FolderPath = Environment.GetEnvironmentVariable("HOME");
          if (string.IsNullOrEmpty(this.FolderPath))
          {
            this.FolderPath = "./";
            break;
          }
          this.FolderPath += "/.local/share/Hacknet/Accounts/";
          break;
        }
        this.FolderPath += "/Hacknet/Accounts/";
        break;
      case "Mac OS X":
        this.FolderPath = Environment.GetEnvironmentVariable("HOME");
        if (string.IsNullOrEmpty(this.FolderPath))
        {
          this.FolderPath = "./";
          break;
        }
        this.FolderPath += "/Library/Application Support/Hacknet/Accounts/";
        break;
      case "Windows":
        this.FolderPath = Environment.GetFolderPath(Environment.SpecialFolder.Personal) + "/My Games/Hacknet/Accounts/";
        break;
      default:
        throw new NotSupportedException("Unhandled SDL2 platform!");
    }
    try
    {
      if (!Directory.Exists(this.FullFolderPath))
        Directory.CreateDirectory(this.FullFolderPath);
    }
    catch (UnauthorizedAccessException ex)
    {
      Utils.AppendToErrorFile("Local Documents Storage load error : Insufficient permissions for folder access.\r\n" + Utils.GenerateReportFromException((Exception) ex));
      this.FolderPath = "Accounts/";
      MainMenu.AccumErrors = $"{MainMenu.AccumErrors}\r\nERROR: Local Documents Storage Folder is refusing access. Saving accounts to:\r\n{Path.GetFullPath(this.FolderPath)}";
    }
    try
    {
      this.manifest = SaveFileManifest.Deserialize((IStorageMethod) this);
    }
    catch (FormatException ex)
    {
      this.manifest = (SaveFileManifest) null;
      Console.WriteLine("Local Save Manifest Corruption: " + Utils.GenerateReportFromException((Exception) ex));
    }
    catch (NullReferenceException ex)
    {
      this.manifest = (SaveFileManifest) null;
      Console.WriteLine("Local Save Manifest Corruption: " + Utils.GenerateReportFromException((Exception) ex));
    }
    if (this.manifest == null)
    {
      this.manifest = new SaveFileManifest();
      this.manifest.Save((IStorageMethod) this, true);
    }
    else
      this.deserialized = true;
  }

  public override bool FileExists(string filename) => File.Exists(this.FullFolderPath + filename);

  public override Stream GetFileReadStream(string filename)
  {
    return (Stream) File.OpenRead(this.FullFolderPath + filename);
  }

  public override void WriteFileData(string filename, byte[] data)
  {
    if (!Directory.Exists(this.FullFolderPath))
      Directory.CreateDirectory(this.FullFolderPath);
    Utils.SafeWriteToFile(data, this.FullFolderPath + filename);
  }

  public override void WriteFileData(string filename, string data)
  {
    if (!Directory.Exists(this.FullFolderPath))
      Directory.CreateDirectory(this.FullFolderPath);
    Utils.SafeWriteToFile(data, this.FullFolderPath + filename);
  }
}
