// Decompiled with JetBrains decompiler
// Type: Hacknet.Administrator
// Assembly: Hacknet, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 53A81A13-3A29-48FF-8C4F-EAB5283AEBE4
// Assembly location: E:\GOG Games\Hacknet\Hacknet.exe

#nullable disable
namespace Hacknet;

internal class Administrator
{
  public bool ResetsPassword = false;
  public bool IsSuper = false;

  public virtual void disconnectionDetected(Computer c, OS os)
  {
  }

  public virtual void traceEjectionDetected(Computer c, OS os)
  {
  }
}
