// Decompiled with JetBrains decompiler
// Type: Hacknet.Mission.SendEmailMission
// Assembly: Hacknet, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 53A81A13-3A29-48FF-8C4F-EAB5283AEBE4
// Assembly location: E:\GOG Games\Hacknet\Hacknet.exe

using System.Collections.Generic;

#nullable disable
namespace Hacknet.Mission;

internal class SendEmailMission : MisisonGoal
{
  private string mailSubject;
  private string mailRecipient;
  private MailServer server;

  public SendEmailMission(
    string mailServerID,
    string mailRecipient,
    string proposedEmailSubject,
    OS _os)
  {
    this.server = (MailServer) Programs.getComputer(_os, mailServerID).getDaemon(typeof (MailServer));
    this.mailSubject = proposedEmailSubject;
    this.mailRecipient = mailRecipient;
  }

  public override bool isComplete(List<string> additionalDetails = null)
  {
    return this.server == null || this.server.MailWithSubjectExists(this.mailRecipient, this.mailSubject);
  }

  public override void reset()
  {
  }
}
