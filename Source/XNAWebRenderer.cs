// Decompiled with JetBrains decompiler
// Type: XNAWebRenderer
// Assembly: Hacknet, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 53A81A13-3A29-48FF-8C4F-EAB5283AEBE4
// Assembly location: E:\GOG Games\Hacknet\Hacknet.exe

using System;
using System.Runtime.InteropServices;

#nullable disable
public static class XNAWebRenderer
{
  private const string nativeLibName = "XNAWebRenderer.dll";

  [DllImport("XNAWebRenderer.dll", CallingConvention = CallingConvention.Cdecl)]
  public static extern void XNAWR_Initialize(
    [MarshalAs(UnmanagedType.LPStr)] string initialURL,
    XNAWebRenderer.TextureUpdatedDelegate callback,
    int width,
    int height);

  [DllImport("XNAWebRenderer.dll", CallingConvention = CallingConvention.Cdecl)]
  public static extern void XNAWR_Shutdown();

  [DllImport("XNAWebRenderer.dll", CallingConvention = CallingConvention.Cdecl)]
  public static extern void XNAWR_Update();

  [DllImport("XNAWebRenderer.dll", CallingConvention = CallingConvention.Cdecl)]
  public static extern void XNAWR_LoadURL([MarshalAs(UnmanagedType.LPStr)] string URL);

  [DllImport("XNAWebRenderer.dll", CallingConvention = CallingConvention.Cdecl)]
  public static extern void XNAWR_SetViewport(int width, int height);

  public delegate void TextureUpdatedDelegate(IntPtr buffer);
}
