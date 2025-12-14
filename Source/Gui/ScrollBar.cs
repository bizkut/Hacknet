// Decompiled with JetBrains decompiler
// Type: Hacknet.Gui.ScrollBar
// Assembly: Hacknet, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 53A81A13-3A29-48FF-8C4F-EAB5283AEBE4
// Assembly location: E:\GOG Games\Hacknet\Hacknet.exe

using Microsoft.Xna.Framework;
using System;

#nullable disable
namespace Hacknet.Gui;

public static class ScrollBar
{
  public static bool AlwaysDrawUnderBar = false;

  public static float doVerticalScrollBar(
    int id,
    int xPos,
    int yPos,
    int drawWidth,
    int drawHeight,
    int contentHeight,
    float scroll)
  {
    if (drawHeight > contentHeight)
      contentHeight = drawHeight;
    Rectangle destinationRectangle = new Rectangle(xPos, yPos, drawWidth, drawHeight);
    if (ScrollBar.AlwaysDrawUnderBar || destinationRectangle.Contains(GuiData.getMousePoint()) || GuiData.active == id)
      GuiData.spriteBatch.Draw(Utils.white, destinationRectangle, Color.Gray * 0.1f);
    float num1 = scroll;
    float num2 = (float) (contentHeight - drawHeight);
    float height = (float) drawHeight / (float) contentHeight * (float) drawHeight;
    float num3 = scroll / num2 * ((float) drawHeight - height);
    float y = DraggableRectangle.doDraggableRectangle(id, (float) xPos, (float) yPos + num3, drawWidth, (int) height, (float) drawWidth, new Color?(Color.White), new Color?(Color.Gray), true, false, (float) xPos, (float) (yPos + drawHeight) - height, (float) xPos, (float) yPos).Y;
    if ((double) Math.Abs(y) > 0.10000000149011612)
      num1 = (float) (((double) num3 + (double) y) / ((double) drawHeight - (double) height)) * num2;
    return num1;
  }
}
