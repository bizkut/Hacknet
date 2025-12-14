// Decompiled with JetBrains decompiler
// Type: Hacknet.Effects.AudioVisualizer
// Assembly: Hacknet, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 53A81A13-3A29-48FF-8C4F-EAB5283AEBE4
// Assembly location: E:\GOG Games\Hacknet\Hacknet.exe

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Media;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

#nullable disable
namespace Hacknet.Effects;

public class AudioVisualizer
{
  private VisualizationData visData = new VisualizationData();
  private List<ReadOnlyCollection<float>> samplesHistory;
  private ReadOnlyCollection<float> previousSamples = (ReadOnlyCollection<float>) null;
  private double SecondsSinceLastDataUpdate = 0.0;

  public void Draw(Rectangle bounds, SpriteBatch sb)
  {
    if (OS.currentInstance == null || !SettingsLoader.ShouldDrawMusicVis)
      return;
    if (this.samplesHistory == null)
    {
      this.samplesHistory = new List<ReadOnlyCollection<float>>();
      this.samplesHistory.Add(new ReadOnlyCollection<float>((IList<float>) new float[0]));
      this.samplesHistory.Add(new ReadOnlyCollection<float>((IList<float>) new float[0]));
      this.samplesHistory.Add(new ReadOnlyCollection<float>((IList<float>) new float[0]));
      this.samplesHistory.Add(new ReadOnlyCollection<float>((IList<float>) new float[0]));
      this.samplesHistory.Add(new ReadOnlyCollection<float>((IList<float>) new float[0]));
      this.samplesHistory.Add(new ReadOnlyCollection<float>((IList<float>) new float[0]));
      this.samplesHistory.Add(new ReadOnlyCollection<float>((IList<float>) new float[0]));
      this.samplesHistory.Add(new ReadOnlyCollection<float>((IList<float>) new float[0]));
      this.samplesHistory.Add(new ReadOnlyCollection<float>((IList<float>) new float[0]));
      this.samplesHistory.Add(new ReadOnlyCollection<float>((IList<float>) new float[0]));
      this.samplesHistory.Add(new ReadOnlyCollection<float>((IList<float>) new float[0]));
      this.samplesHistory.Add(new ReadOnlyCollection<float>((IList<float>) new float[0]));
    }
    if (MediaPlayer.State == MediaState.Playing && OS.currentInstance != null && OS.currentInstance.lastGameTime != null)
    {
      this.SecondsSinceLastDataUpdate += OS.currentInstance.lastGameTime.ElapsedGameTime.TotalSeconds;
      if (this.SecondsSinceLastDataUpdate >= 1.0 / 24.0)
      {
        MediaPlayer.IsVisualizationEnabled = true;
        try
        {
          MediaPlayer.GetVisualizationData(this.visData);
          this.SecondsSinceLastDataUpdate = 0.0;
        }
        catch (OverflowException ex)
        {
        }
        catch (NullReferenceException ex)
        {
        }
        catch (IndexOutOfRangeException ex)
        {
        }
        catch (Exception ex)
        {
        }
      }
    }
    if (this.visData == null)
      return;
    List<float> list = new List<float>(this.visData.Samples.Count);
    for (int index = 0; index < this.visData.Samples.Count; ++index)
    {
      float num = Math.Max(0.0f, Math.Abs(this.visData.Samples[index]));
      if ((double) num > 1.0)
        num = 0.0f;
      list.Add(num);
    }
    ReadOnlyCollection<float> readOnlyCollection = new ReadOnlyCollection<float>((IList<float>) list);
    if (this.previousSamples == null)
      this.previousSamples = this.visData.Samples;
    float val2 = (float) bounds.Height / (float) readOnlyCollection.Count;
    Vector2 vector2 = new Vector2((float) bounds.X, (float) bounds.Y);
    float num1 = 0.2f;
    for (int index1 = 0; index1 < readOnlyCollection.Count; ++index1)
    {
      int index2 = index1;
      float num2 = Math.Abs(readOnlyCollection[index2]);
      sb.Draw(Utils.white, new Rectangle((int) vector2.X, (int) vector2.Y, (int) ((double) bounds.Width * (double) num2), Math.Max(1, (int) val2)), OS.currentInstance.highlightColor * (float) (0.20000000298023224 + (double) num2 / 2.0) * num1);
      vector2.Y += val2;
    }
    this.samplesHistory.Add(new ReadOnlyCollection<float>((IList<float>) this.visData.Samples.ToArray<float>()));
    this.samplesHistory.RemoveAt(0);
    for (int index3 = 0; index3 < this.samplesHistory.Count; ++index3)
    {
      float num3 = (float) index3 / (float) (this.samplesHistory.Count - 1);
      vector2.Y = (float) bounds.Y;
      for (int index4 = 0; index4 < this.samplesHistory[index3].Count; ++index4)
      {
        Color color = index3 >= this.samplesHistory.Count - 1 ? Utils.AddativeWhite * 0.7f : OS.currentInstance.highlightColor;
        sb.Draw(Utils.white, new Vector2((float) bounds.X + (float) ((double) this.samplesHistory[index3][index4] * ((double) bounds.Width / 4.0) + (double) bounds.Width * 0.75) + (float) (index3 * 2) - (float) this.samplesHistory.Count, vector2.Y), new Rectangle?(), color * 0.6f * (0.01f + num3) * 0.4f);
        vector2.Y += val2;
      }
    }
  }
}
