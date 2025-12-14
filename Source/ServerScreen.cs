// Decompiled with JetBrains decompiler
// Type: Hacknet.ServerScreen
// Assembly: Hacknet, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 53A81A13-3A29-48FF-8C4F-EAB5283AEBE4
// Assembly location: E:\GOG Games\Hacknet\Hacknet.exe

using Hacknet.ExternalCounterparts;
using Hacknet.Gui;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;

#nullable disable
namespace Hacknet;

internal class ServerScreen : GameScreen
{
  private string mainIP;
  private List<string> messages;
  private Color backgroundColor = new Color(6, 6, 6);
  private ExternalNetworkedServer server;
  private bool canCloseServer;
  public bool drawingWithEffects = false;

  public ServerScreen()
  {
    this.mainIP = MultiplayerLobby.getLocalIP();
    this.messages = new List<string>();
    this.server = new ExternalNetworkedServer();
    this.server.initializeListener();
    this.server.messageReceived += new Action<string>(this.parseMessage);
  }

  public override void Update(
    GameTime gameTime,
    bool otherScreenHasFocus,
    bool coveredByOtherScreen)
  {
    base.Update(gameTime, otherScreenHasFocus, coveredByOtherScreen);
    this.canCloseServer = !otherScreenHasFocus && !coveredByOtherScreen;
  }

  public override void HandleInput(InputState input)
  {
    base.HandleInput(input);
    GuiData.doInput(input);
  }

  public void parseMessage(string msg)
  {
    this.addDisplayMessage(msg);
    char[] chArray = new char[2]{ ' ', '\n' };
    string[] strArray = msg.Split(chArray);
    if (!strArray[0].Equals("cCDDrive"))
      return;
    if (strArray[2].Equals("open"))
      Programs.cdDrive(true);
    else
      Programs.cdDrive(false);
  }

  public void addDisplayMessage(string msg) => this.messages.Add(msg);

  public override void Draw(GameTime gameTime)
  {
    base.Draw(gameTime);
    if (this.drawingWithEffects)
      PostProcessor.begin();
    GuiData.startDraw();
    Viewport viewport = this.ScreenManager.GraphicsDevice.Viewport;
    GuiData.spriteBatch.Draw(Utils.white, new Rectangle(0, 0, viewport.Width, viewport.Height), this.backgroundColor);
    int x = 80 /*0x50*/;
    int y1 = 80 /*0x50*/;
    TextItem.doFontLabel(new Vector2((float) x, (float) y1), "HACKNET RELAY SERVER", GuiData.titlefont, new Color?(), 500f, 50f);
    int y2 = y1 + 55;
    if (this.canCloseServer && Button.doButton(800, x, y2, 160 /*0xA0*/, 30, "Shut Down Server", new Color?()))
    {
      this.server.closeServer();
      this.ExitScreen();
    }
    int y3 = y2 + 35;
    for (int index = 0; index < MultiplayerLobby.allLocalIPs.Count; ++index)
    {
      TextItem.doFontLabel(new Vector2((float) x, (float) y3), "IP: " + MultiplayerLobby.allLocalIPs[index], GuiData.smallfont, new Color?());
      y3 += 20;
    }
    int y4 = y3 + 30;
    this.drawMessageLog(x, y4);
    GuiData.endDraw();
    if (!this.drawingWithEffects)
      return;
    PostProcessor.end();
  }

  public void drawMessageLog(int x, int y)
  {
    float num = 1f;
    Vector2 pos = new Vector2((float) x, (float) y);
    for (int index = 0; index < 20 && index < this.messages.Count; ++index)
    {
      if (index > 10)
        num = (float) (1.0 - (double) (index - 10) / 10.0);
      TextItem.doTinyLabel(pos, this.messages[this.messages.Count - 1 - index], new Color?(Color.White * num));
      pos.Y += 13f;
    }
  }
}
