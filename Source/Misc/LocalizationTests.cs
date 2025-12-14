// Decompiled with JetBrains decompiler
// Type: Hacknet.Misc.LocalizationTests
// Assembly: Hacknet, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 53A81A13-3A29-48FF-8C4F-EAB5283AEBE4
// Assembly location: E:\GOG Games\Hacknet\Hacknet.exe

using Hacknet.Localization;
using Hacknet.PlatformAPI.Storage;
using Microsoft.Xna.Framework;
using System.Collections.Generic;

#nullable disable
namespace Hacknet.Misc;

public static class LocalizationTests
{
  public static string TestLocalizations(ScreenManager screenMan, out int errorsAdded)
  {
    string str1 = "\r\n";
    int num = 0;
    string activeLocale = Settings.ActiveLocale;
    for (int index = 0; index < LocaleActivator.SupportedLanguages.Count; ++index)
    {
      LocaleActivator.ActivateLocale(LocaleActivator.SupportedLanguages[index].Code, Game1.getSingleton().Content);
      int errorsAdded1 = 0;
      string str2 = LocalizationTests.LoadAndTestOS(screenMan, out errorsAdded1);
      num += errorsAdded1;
      string str3 = str2.Replace(".", "").Trim();
      str1 = $"{str1} -- {LocaleActivator.SupportedLanguages[index].Name}: {(string.IsNullOrWhiteSpace(str3) ? "Complete\r\n" : $"\r\n{str3}\r\n\r\n")}" + str3;
    }
    LocaleActivator.ActivateLocale(activeLocale, Game1.getSingleton().Content);
    string str4 = $"{str1}Complete - {(object) num} load stopping errors found";
    errorsAdded = num;
    return str4;
  }

  private static string LoadAndTestOS(ScreenManager screenMan, out int errorsAdded)
  {
    int errorCount = 0;
    string str1 = "";
    string username = "__hacknettestaccount";
    string pass = "__testingpassword";
    SaveFileManager.AddUser(username, pass);
    string fileNameForUsername = SaveFileManager.GetSaveFileNameForUsername(username);
    OS.TestingPassOnly = true;
    OS screen = new OS();
    screen.SaveGameUserName = fileNameForUsername;
    screen.SaveUserAccountName = username;
    screenMan.AddScreen((GameScreen) screen, new PlayerIndex?(screenMan.controllingPlayer));
    screen.delayer.RunAllDelayedActions();
    screen.threadedSaveExecute();
    List<Computer> nodes = screen.netMap.nodes;
    screenMan.RemoveScreen((GameScreen) screen);
    OS.WillLoadSave = true;
    OS os = new OS();
    os.SaveGameUserName = fileNameForUsername;
    os.SaveUserAccountName = username;
    screenMan.AddScreen((GameScreen) os, new PlayerIndex?(screenMan.controllingPlayer));
    os.delayer.RunAllDelayedActions();
    Game1.getSingleton().IsMouseVisible = true;
    screenMan.RemoveScreen((GameScreen) os);
    string str2 = $"{str1 + TestSuite.getTestingReportForLoadComparison((object) os, nodes, errorCount, out errorCount)}\r\n{TestSuite.TestMissions((object) os)}";
    errorsAdded = errorCount;
    return str2;
  }
}
