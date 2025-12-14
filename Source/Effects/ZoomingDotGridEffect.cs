// Decompiled with JetBrains decompiler
// Type: Hacknet.Effects.ZoomingDotGridEffect
// Assembly: Hacknet, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 53A81A13-3A29-48FF-8C4F-EAB5283AEBE4
// Assembly location: E:\GOG Games\Hacknet\Hacknet.exe

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

#nullable disable
namespace Hacknet.Effects;

public static class ZoomingDotGridEffect
{
  private static Texture2D CircleTex;

  public static void Render(Rectangle dest, SpriteBatch sb, float timer, Color themeColor)
  {
    if (ZoomingDotGridEffect.CircleTex == null)
      ZoomingDotGridEffect.CircleTex = OS.currentInstance.content.Load<Texture2D>("Circle");
    float num1 = 12f;
    float num2 = 4f;
    float num3 = 4f;
    float x1 = 3.5f * num3;
    float num4 = (float) Math.Sqrt(Math.Pow((double) x1, 2.0) * 2.0);
    float num5 = timer % num1;
    float num6 = x1 + (float) (((double) num4 - (double) x1) * ((double) num5 / (double) num1));
    float num7 = 0.7853982f;
    float rotation = num5 / num1 * num7;
    Vector2 origin = new Vector2((float) dest.X, (float) dest.Y);
    float num8 = (num5 - (num1 - num2)) / num2;
    if ((double) num1 - (double) num5 > (double) num2)
      num8 = 0.0f;
    Vector2 vector2_1 = num5 / num1 * new Vector2((float) (-1.0 * (double) num6 / 2.5), (float) (-1.0 * (double) num6 / 3.0));
    Vector2 zero = Vector2.Zero;
    Vector2 point = new Vector2((float) dest.X - num6 * 0.0f, (float) dest.Y - num6 * 10f);
    float x2 = point.X;
    Rectangle targetBounds;
    for (; (double) point.Y < (double) (dest.Y + dest.Height) + (double) num4 + (double) num3; point.Y += num6)
    {
      for (point.X = x2; (double) point.X < (double) (dest.X + dest.Width * 2) + (double) num4 + (double) num3; point.X += num6)
      {
        Vector2 vector2_2 = ZoomingDotGridEffect.rotatePointAroundOrigin(point, origin, rotation) + zero;
        targetBounds = new Rectangle((int) ((double) vector2_2.X - (double) num3 / 2.0), (int) ((double) vector2_2.Y - (double) num3 / 2.0), (int) num3, (int) num3);
        Utils.RenderSpriteIntoClippedRectDest(dest, targetBounds, ZoomingDotGridEffect.CircleTex, themeColor, sb);
      }
    }
    if ((double) num1 - (double) num5 > (double) num2)
      return;
    point = new Vector2((float) dest.X - num6 / 2f, (float) dest.Y - num6 * 10.5f);
    float x3 = point.X;
    for (; (double) point.Y < (double) (dest.Y + dest.Height) + (double) num4 + (double) num3; point.Y += num6)
    {
      for (point.X = x3; (double) point.X < (double) (dest.X + dest.Width * 2) + (double) num4 + (double) num3; point.X += num6)
      {
        Vector2 vector2_3 = ZoomingDotGridEffect.rotatePointAroundOrigin(point, origin, rotation) + zero;
        targetBounds = new Rectangle((int) ((double) vector2_3.X - (double) num3 / 2.0), (int) ((double) vector2_3.Y - (double) num3 / 2.0), (int) num3, (int) num3);
        Utils.RenderSpriteIntoClippedRectDest(dest, targetBounds, ZoomingDotGridEffect.CircleTex, themeColor * num8, sb);
      }
    }
  }

  private static Vector2 rotatePointAroundOrigin(Vector2 point, Vector2 origin, float rotation)
  {
    return Utils.RotatePoint(point - origin, rotation) + origin;
  }
}
