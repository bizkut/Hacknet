// Decompiled with JetBrains decompiler
// Type: Hacknet.PlatformAPISettings
// Assembly: Hacknet, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 53A81A13-3A29-48FF-8C4F-EAB5283AEBE4
// Assembly location: E:\GOG Games\Hacknet\Hacknet.exe

using Hacknet.Localization;
using System;
using System.Collections.Generic;
using System.Globalization;

#nullable disable
namespace Hacknet;

public static class PlatformAPISettings
{
  public static string Report = "";
  public static bool Running = false;
  public static bool RemoteStorageRunning = false;

  public static void InitPlatformAPI()
  {
    if (Settings.isConventionDemo)
      return;
    PlatformAPISettings.Running = false;
  }

  public static string GetCodeForActiveLanguage(
    List<LocaleActivator.LanguageInfo> supportedLanguages)
  {
    Console.WriteLine("Scanning for language code...");
    CultureInfo originalCultureInfo = Game1.OriginalCultureInfo;
    for (int index = 0; index < supportedLanguages.Count; ++index)
    {
      if (supportedLanguages[index].Code == originalCultureInfo.Name)
      {
        Console.WriteLine("Found exact language match for " + originalCultureInfo.Name);
        return supportedLanguages[index].Code;
      }
    }
    for (int index = 0; index < supportedLanguages.Count; ++index)
    {
      string str = supportedLanguages[index].Code.Substring(0, 2);
      if (originalCultureInfo.Name.StartsWith(str))
      {
        Console.WriteLine("Found close enough language match for " + str);
        return supportedLanguages[index].Code;
      }
    }
    Console.WriteLine($"No language match found for {originalCultureInfo.Name} - {originalCultureInfo.DisplayName}. Reverting to English...");
    return "en-us";
  }
}
