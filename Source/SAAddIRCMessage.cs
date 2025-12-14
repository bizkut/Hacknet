// Decompiled with JetBrains decompiler
// Type: Hacknet.SAAddIRCMessage
// Assembly: Hacknet, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 53A81A13-3A29-48FF-8C4F-EAB5283AEBE4
// Assembly location: E:\GOG Games\Hacknet\Hacknet.exe

using Hacknet.Daemons.Helpers;
using System;
using System.Xml;

#nullable disable
namespace Hacknet;

public class SAAddIRCMessage : SerializableAction
{
  [XMLContent]
  public string Message;
  public string Author;
  public string TargetComp;
  public float Delay = 0.0f;

  public override void Trigger(object os_obj)
  {
    Computer computer = Programs.getComputer((OS) os_obj, this.TargetComp);
    if (computer == null)
      throw new NullReferenceException($"Computer {this.TargetComp} could not be found for SAAddIRCMessage Function, adding message: {this.Message}");
    IRCSystem ircSystem;
    if (computer.getDaemon(typeof (IRCDaemon)) is IRCDaemon daemon2)
      ircSystem = daemon2.System;
    else
      ircSystem = computer.getDaemon(typeof (DLCHubServer)) is DLCHubServer daemon1 ? daemon1.IRCSystem : throw new NullReferenceException($"Computer {this.TargetComp} does not contain an IRC server daemon for SAAddIRCMessage function adding message: {this.Message}");
    if ((double) this.Delay <= 0.0)
    {
      if ((double) Math.Abs(this.Delay) < 1.0 / 1000.0)
      {
        ircSystem.AddLog(this.Author, this.Message);
      }
      else
      {
        DateTime dateTime = DateTime.Now - TimeSpan.FromSeconds((double) this.Delay);
        string timestamp = $"{dateTime.Hour.ToString("00")}:{dateTime.Minute.ToString("00")}";
        ircSystem.AddLog(this.Author, this.Message, timestamp);
      }
    }
    else
    {
      float delay = this.Delay;
      this.Delay = -1f;
      DelayableActionSystem.FindDelayableActionSystemOnComputer(computer).AddAction((SerializableAction) this, delay);
    }
  }

  public static SerializableAction DeserializeFromReader(XmlReader rdr)
  {
    SAAddIRCMessage saAddIrcMessage = new SAAddIRCMessage();
    if (rdr.MoveToAttribute("Author"))
      saAddIrcMessage.Author = ComputerLoader.filter(rdr.ReadContentAsString());
    if (rdr.MoveToAttribute("Delay"))
      saAddIrcMessage.Delay = rdr.ReadContentAsFloat();
    if (rdr.MoveToAttribute("TargetComp"))
      saAddIrcMessage.TargetComp = rdr.ReadContentAsString();
    int content = (int) rdr.MoveToContent();
    saAddIrcMessage.Message = ComputerLoader.filter(rdr.ReadElementContentAsString());
    if (string.IsNullOrWhiteSpace(saAddIrcMessage.TargetComp))
      throw new FormatException("Invalid Target Comp");
    return !string.IsNullOrWhiteSpace(saAddIrcMessage.Message) ? (SerializableAction) saAddIrcMessage : throw new FormatException("Invalid or Empty Message!");
  }
}
