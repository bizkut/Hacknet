// Decompiled with JetBrains decompiler
// Type: Hacknet.AuthenticatingDaemon
// Assembly: Hacknet, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 53A81A13-3A29-48FF-8C4F-EAB5283AEBE4
// Assembly location: E:\GOG Games\Hacknet\Hacknet.exe

using Hacknet.Gui;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Threading;

#nullable disable
namespace Hacknet;

internal class AuthenticatingDaemon(Computer computer, string serviceName, OS opSystem) : Daemon(computer, serviceName, opSystem)
{
  public UserDetail user;

  public virtual void loginGoBack()
  {
  }

  public virtual void userLoggedIn()
  {
  }

  public void startLogin()
  {
    this.os.displayCache = "";
    this.os.execute("login");
    do
      ;
    while (this.os.displayCache.Equals(""));
    this.os.display.command = this.name;
  }

  public void doLoginDisplay(Rectangle bounds, SpriteBatch sb)
  {
    int x1 = bounds.X + 20;
    int num1 = bounds.Y + 100;
    string[] strArray = this.os.displayCache.Split(new string[1]
    {
      "#$#$#$$#$&$#$#$#$#"
    }, StringSplitOptions.None);
    string text1 = "";
    string text2 = "";
    int num2 = -1;
    int num3 = 0;
    if (strArray[0].Equals("loginData"))
    {
      text1 = !(strArray[1] != "") ? this.os.terminal.currentLine : strArray[1];
      if (strArray.Length > 2)
      {
        num3 = 1;
        text2 = strArray[2];
        if (text2.Equals(""))
        {
          for (int index = 0; index < this.os.terminal.currentLine.Length; ++index)
            text2 += "*";
        }
        else
        {
          string str = "";
          for (int index = 0; index < text2.Length; ++index)
            str += "*";
          text2 = str;
        }
      }
      if (strArray.Length > 3)
      {
        num3 = 2;
        num2 = Convert.ToInt32(strArray[3]);
      }
    }
    Rectangle tmpRect = GuiData.tmpRect with
    {
      X = bounds.X + 2,
      Y = num1,
      Height = 200,
      Width = bounds.Width - 4
    };
    sb.Draw(Utils.white, tmpRect, num2 == 0 ? this.os.lockedColor : this.os.indentBackgroundColor);
    if (num2 != 0 && num2 != -1)
    {
      for (int index = 0; index < this.comp.users.Count; ++index)
      {
        if (this.comp.users[index].name.Equals(text1))
          this.user = this.comp.users[index];
      }
      this.userLoggedIn();
    }
    tmpRect.Height = 22;
    int y1 = num1 + 30;
    Vector2 vector2 = TextItem.doMeasuredLabel(new Vector2((float) x1, (float) y1), LocaleTerms.Loc("Login") + " ", new Color?(Color.White));
    if (num2 == 0)
    {
      int x2 = x1 + (int) vector2.X;
      TextItem.doLabel(new Vector2((float) x2, (float) y1), LocaleTerms.Loc("Failed"), new Color?(this.os.brightLockedColor));
      x1 = x2 - (int) vector2.X;
    }
    int y2 = y1 + 60;
    if (num3 == 0)
    {
      tmpRect.Y = y2;
      sb.Draw(Utils.white, tmpRect, this.os.subtleTextColor);
    }
    int num4 = (int) (6.0 + (double) Math.Max(GuiData.smallfont.MeasureString(LocaleTerms.Loc("username :")).X, GuiData.smallfont.MeasureString(LocaleTerms.Loc("password :")).X));
    sb.DrawString(GuiData.smallfont, LocaleTerms.Loc("username :"), new Vector2((float) x1, (float) y2), Color.White);
    int x3 = x1 + num4;
    sb.DrawString(GuiData.smallfont, text1, new Vector2((float) x3, (float) y2), Color.White);
    int x4 = x3 - num4;
    int y3 = y2 + 30;
    if (num3 == 1)
    {
      tmpRect.Y = y3;
      sb.Draw(Utils.white, tmpRect, this.os.subtleTextColor);
    }
    sb.DrawString(GuiData.smallfont, LocaleTerms.Loc("password :"), new Vector2((float) x4, (float) y3), Color.White);
    int x5 = x4 + num4;
    sb.DrawString(GuiData.smallfont, text2, new Vector2((float) x5, (float) y3), Color.White);
    int y4 = y3 + 30;
    int x6 = x5 - num4;
    if (num2 != -1)
    {
      if (Button.doButton(12345, x6, y4, 160 /*0xA0*/, 30, LocaleTerms.Loc("Back"), new Color?(this.os.indentBackgroundColor)))
        this.loginGoBack();
      if (!Button.doButton(123456, x6 + 165, y4, 160 /*0xA0*/, 30, LocaleTerms.Loc("Retry"), new Color?(this.os.indentBackgroundColor)))
        return;
      this.os.displayCache = "";
      this.os.execute("login");
      do
        ;
      while (this.os.displayCache.Equals(""));
      this.os.display.command = this.name;
    }
    else
    {
      int y5 = y4 + 65;
      for (int index = 0; index < this.comp.users.Count; ++index)
      {
        if (this.comp.users[index].known && AuthenticatingDaemon.validUser(this.comp.users[index].type))
        {
          if (Button.doButton(123457 + index, x6, y5, 300, 25, $"{LocaleTerms.Loc("User")}: {this.comp.users[index].name} {LocaleTerms.Loc("Pass")}: {this.comp.users[index].pass}", new Color?(this.os.darkBackgroundColor)))
            this.forceLogin(this.comp.users[index].name, this.comp.users[index].pass);
          y5 += 27;
        }
      }
    }
  }

  public new static bool validUser(byte type) => Daemon.validUser(type) || type == (byte) 3;

  public void forceLogin(string username, string pass)
  {
    string prompt = this.os.terminal.prompt;
    this.os.terminal.currentLine = username;
    this.os.terminal.NonThreadedInstantExecuteLine();
    while (this.os.terminal.prompt.Equals(prompt))
      Thread.Sleep(0);
    this.os.terminal.currentLine = pass;
    this.os.terminal.NonThreadedInstantExecuteLine();
  }
}
