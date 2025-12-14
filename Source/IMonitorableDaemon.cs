// Decompiled with JetBrains decompiler
// Type: Hacknet.IMonitorableDaemon
// Assembly: Hacknet, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 53A81A13-3A29-48FF-8C4F-EAB5283AEBE4
// Assembly location: E:\GOG Games\Hacknet\Hacknet.exe

using System;

#nullable disable
namespace Hacknet;

internal interface IMonitorableDaemon
{
  void SubscribeToAlertActionFroNewMessage(Action<string, string> act);

  void UnSubscribeToAlertActionFroNewMessage(Action<string, string> act);

  bool ShouldDisplayNotifications();

  string GetName();

  void navigatedTo();
}
