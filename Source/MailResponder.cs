// Decompiled with JetBrains decompiler
// Type: Hacknet.MailResponder
// Assembly: Hacknet, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 53A81A13-3A29-48FF-8C4F-EAB5283AEBE4
// Assembly location: E:\GOG Games\Hacknet\Hacknet.exe

#nullable disable
namespace Hacknet;

internal interface MailResponder
{
  void mailSent(string mail, string userTo);

  void mailReceived(string mail, string userTo);
}
