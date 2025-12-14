// Decompiled with JetBrains decompiler
// Type: Hacknet.UIUtils.LCG
// Assembly: Hacknet, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 53A81A13-3A29-48FF-8C4F-EAB5283AEBE4
// Assembly location: E:\GOG Games\Hacknet\Hacknet.exe

using System;
using System.Collections.Generic;

#nullable disable
namespace Hacknet.UIUtils;

public class LCG
{
  private int _state;

  public bool Microsoft { get; set; }

  public bool BSD
  {
    get => !this.Microsoft;
    set => this.Microsoft = !value;
  }

  public LCG(bool microsoft = true)
  {
    this._state = (int) DateTime.Now.Ticks;
    this.Microsoft = microsoft;
  }

  public LCG(int n, bool microsoft = true)
  {
    this._state = n;
    this.Microsoft = microsoft;
  }

  public void reSeed(int seed) => this._state = seed;

  public int Next()
  {
    return this.BSD ? (this._state = 1103515245 * this._state + 12345 & int.MaxValue) : ((this._state = 214013 * this._state + 2531011) & int.MaxValue) >> 16 /*0x10*/;
  }

  public float NextFloat() => (float) this.Next() / (float) int.MaxValue;

  public float NextFloatScaled() => (float) this.Next() / (float) short.MaxValue;

  public bool Flip()
  {
    return this.BSD ? (this._state = 1103515245 * this._state + 12345 & int.MaxValue) > 1073741823 /*0x3FFFFFFF*/ : ((this._state = 214013 * this._state + 2531011) & int.MaxValue) >> 16 /*0x10*/ > 1073741823 /*0x3FFFFFFF*/;
  }

  public IEnumerable<int> Seq()
  {
    while (true)
      yield return this.Next();
  }
}
