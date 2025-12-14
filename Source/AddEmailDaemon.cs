// Decompiled with JetBrains decompiler
// Type: Hacknet.AddEmailDaemon
// Assembly: Hacknet, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 53A81A13-3A29-48FF-8C4F-EAB5283AEBE4
// Assembly location: E:\GOG Games\Hacknet\Hacknet.exe

using Hacknet.Gui;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Linq;
using System.Net;
using System.Threading;

#nullable disable
namespace Hacknet;

internal class AddEmailDaemon : Daemon
{
  private const string SEND_SCRIPT_URL = "http://www.tijital-games.com/hacknet/SendVictoryEmail.php?mail=[EMAIL]";
  private const int WAITING = 0;
  private const int ENTERING = 1;
  private const int CONFIRM = 2;
  private const int ERROR = 3;
  private static string lastSentEmail;
  private int state;
  private string email;

  public AddEmailDaemon(Computer computer, string serviceName, OS opSystem)
    : base(computer, serviceName, opSystem)
  {
    this.state = 0;
    this.email = "";
  }

  private void saveEmail()
  {
    try
    {
      Utils.appendToFile(this.email + "\r\n", "Emails.txt");
      AddEmailDaemon.lastSentEmail = this.email;
      SFX.addCircle(this.os.netMap.GetNodeDrawPos(this.comp) + new Vector2((float) this.os.netMap.bounds.X, (float) this.os.netMap.bounds.Y) + new Vector2((float) (NetworkMap.NODE_SIZE / 2)), this.os.thisComputerNode, 100f);
      this.state = 0;
      this.os.display.command = "connect";
    }
    catch (Exception ex)
    {
      this.state = 3;
    }
  }

  public void sendEmail()
  {
    if (AddEmailDaemon.lastSentEmail != null && AddEmailDaemon.lastSentEmail.Equals(this.email))
      return;
    if (this.email != null && this.email.Contains<char>('@'))
    {
      new Thread(new ThreadStart(this.makeWebRequest))
      {
        IsBackground = true
      }.Start();
      AddEmailDaemon.lastSentEmail = this.email;
      SFX.addCircle(this.comp.location + new Vector2((float) this.os.netMap.bounds.X, (float) this.os.netMap.bounds.Y) + new Vector2((float) (NetworkMap.NODE_SIZE / 2)), this.os.thisComputerNode, 100f);
      this.state = 0;
      this.os.display.command = "connect";
    }
    else
      this.state = 3;
  }

  public override string getSaveString() => $"<AddEmailServer name=\"{this.name}\"/>";

  public void makeWebRequest()
  {
    try
    {
      Console.WriteLine(new WebClient().DownloadString("http://www.tijital-games.com/hacknet/SendVictoryEmail.php?mail=[EMAIL]".Replace("[EMAIL]", this.email)));
    }
    catch (Exception ex)
    {
    }
  }

  public override void draw(Rectangle bounds, SpriteBatch sb)
  {
    base.draw(bounds, sb);
    int x = bounds.X + 10;
    int y1 = bounds.Y + 10;
    TextItem.doFontLabel(new Vector2((float) x, (float) y1), "Email Verification", GuiData.font, new Color?(), (float) (bounds.Width - 20), (float) bounds.Height);
    int y2 = y1 + 50;
    switch (this.state)
    {
      case 1:
        Vector2 vector2_1 = TextItem.doMeasuredSmallLabel(new Vector2((float) x, (float) y2), "Enter a secure email address :\nEnsure that you are the only one with access to it", new Color?());
        int y3 = y2 + ((int) vector2_1.Y + 10);
        string[] strArray = this.os.getStringCache.Split(new string[1]
        {
          "#$#$#$$#$&$#$#$#$#"
        }, StringSplitOptions.None);
        if (strArray.Length > 1)
        {
          this.email = strArray[1];
          if (this.email.Equals(""))
            this.email = this.os.terminal.currentLine;
        }
        Rectangle destinationRectangle = new Rectangle(x, y3, bounds.Width - 20, 200);
        sb.Draw(Utils.white, destinationRectangle, this.os.darkBackgroundColor);
        int y4 = y3 + 80 /*0x50*/;
        Vector2 vector2_2 = TextItem.doMeasuredSmallLabel(new Vector2((float) x, (float) y4), "Email: " + this.email, new Color?());
        destinationRectangle.X = x + (int) vector2_2.X + 2;
        destinationRectangle.Y = y4;
        destinationRectangle.Width = 7;
        destinationRectangle.Height = 20;
        if ((double) this.os.timer % 1.0 < 0.30000001192092896)
          sb.Draw(Utils.white, destinationRectangle, this.os.outlineColor);
        int y5 = y4 + 122;
        if (strArray.Length <= 2 && !Button.doButton(30, x, y5, 300, 22, "Confirm", new Color?(this.os.highlightColor)))
          break;
        if (strArray.Length <= 2)
          this.os.terminal.executeLine();
        this.state = 2;
        break;
      case 2:
        int y6 = y2 + 20;
        TextItem.doSmallLabel(new Vector2((float) x, (float) y6), "Confirm this Email Address :\n" + this.email, new Color?());
        int y7 = y6 + 60;
        if (Button.doButton(21, x, y7, 200, 50, "Confirm Email", new Color?(this.os.highlightColor)))
        {
          if (!Settings.isDemoMode)
            this.sendEmail();
          else
            this.saveEmail();
        }
        if (!Button.doButton(20, x + 220, y7, 200, 50, "Re-Enter Email", new Color?()))
          break;
        this.state = 1;
        this.email = "";
        this.os.execute("getString Email");
        break;
      default:
        int y8 = y2 + (bounds.Height / 2 - 60);
        if (this.state == 3)
          TextItem.doSmallLabel(new Vector2((float) x, (float) (y8 - 60)), "Error - Invalid Email Address", new Color?());
        if (Button.doButton(10, x, y8, 300, 50, "Add Email", new Color?(this.os.highlightColor)))
        {
          this.state = 1;
          this.os.execute("getString Email");
        }
        if (!Button.doButton(12, x, y8 + 55, 300, 20, LocaleTerms.Loc("Exit"), new Color?(this.os.lockedColor)))
          break;
        this.os.display.command = "connect";
        break;
    }
  }
}
