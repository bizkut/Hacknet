// Decompiled with JetBrains decompiler
// Type: Hacknet.UIUtils.WaveformRenderer
// Assembly: Hacknet, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 53A81A13-3A29-48FF-8C4F-EAB5283AEBE4
// Assembly location: E:\GOG Games\Hacknet\Hacknet.exe

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

#nullable disable
namespace Hacknet.UIUtils;

internal class WaveformRenderer
{
  private double[] left;
  private double[] right;
  private int SecondBlockSize = 100;

  public WaveformRenderer(string filename)
  {
    AudioUtils.openWav(filename, out this.left, out this.right);
  }

  public void RenderWaveform(double time, double totalTime, SpriteBatch sb, Rectangle bounds)
  {
    time %= totalTime;
    this.SecondBlockSize = (int) ((double) this.left.Length / totalTime);
    int num1 = this.SecondBlockSize / 100;
    int num2 = (int) (time * (double) this.SecondBlockSize);
    int num3 = Math.Min(this.left.Length - 1, num2 + num1) - num2;
    double width = (double) bounds.Width / (double) num3;
    int num4 = 0;
    for (int index = 0; index < num3; ++index)
    {
      double num5 = this.left[num2 + index];
      if (num5 == 0.0)
        ++num4;
      double height = num5 * (double) bounds.Height;
      Rectangle destinationRectangle = new Rectangle((int) ((double) bounds.X + (double) index * width), bounds.Y + bounds.Height / 2 - (int) (height / 2.0), (int) width, (int) height);
      sb.Draw(Utils.white, destinationRectangle, Color.White * 0.4f);
    }
  }
}
