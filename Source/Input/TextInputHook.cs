// Decompiled with JetBrains decompiler
// Type: Hacknet.Input.TextInputHook
// Assembly: Hacknet, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 53A81A13-3A29-48FF-8C4F-EAB5283AEBE4
// Assembly location: E:\GOG Games\Hacknet\Hacknet.exe

using Microsoft.Xna.Framework.Input;
using SDL2;
using System;

#nullable disable
namespace Hacknet.Input;

public class TextInputHook : IDisposable
{
  private string buffer = "";
  private bool backSpace = false;

  public string Buffer => this.buffer;

  public bool BackSpace
  {
    get
    {
      bool backSpace = this.backSpace;
      this.backSpace = false;
      return backSpace;
    }
  }

  public void clearBuffer() => this.buffer = "";

  public TextInputHook(IntPtr whnd)
  {
    TextInputEXT.TextInput += new Action<char>(this.OnTextInput);
    SDL.SDL_StartTextInput();
  }

  public void Dispose()
  {
    SDL.SDL_StopTextInput();
    TextInputEXT.TextInput -= new Action<char>(this.OnTextInput);
  }

  private void OnTextInput(char c)
  {
    if (c == '\b')
      this.backSpace = true;
    else if (c == '\u0016')
      this.buffer += SDL.SDL_GetClipboardText();
    else
      this.buffer += c.ToString();
  }
}
