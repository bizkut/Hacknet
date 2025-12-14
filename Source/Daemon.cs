// Decompiled with JetBrains decompiler
// Type: Hacknet.Daemon
// Assembly: Hacknet, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 53A81A13-3A29-48FF-8C4F-EAB5283AEBE4
// Assembly location: E:\GOG Games\Hacknet\Hacknet.exe

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

#nullable disable
namespace Hacknet;

internal class Daemon
{
  public string name;
  public bool isListed;
  public Computer comp;
  public OS os;

  public Daemon(Computer computer, string serviceName, OS opSystem)
  {
    this.name = serviceName;
    this.isListed = true;
    this.comp = computer;
    this.os = opSystem;
  }

  public virtual void initFiles()
  {
  }

  public virtual void draw(Rectangle bounds, SpriteBatch sb)
  {
  }

  public virtual void navigatedTo()
  {
  }

  public virtual void userAdded(string name, string pass, byte type)
  {
  }

  public virtual string getSaveString() => "";

  public virtual void loadInit()
  {
  }

  public static bool validUser(byte type) => type == (byte) 1 || type == (byte) 0;

  public void registerAsDefaultBootDaemon()
  {
    if (!this.comp.AllowsDefaultBootModule)
      return;
    FileEntry fileEntry1 = this.comp.files.root.searchForFolder("sys").searchForFile(ComputerTypeInfo.getDefaultBootDaemonFilename((object) this));
    if (fileEntry1 != null)
    {
      if (fileEntry1.data != "[Locked]")
        fileEntry1.data = LocaleTerms.Loc(this.name);
    }
    else
    {
      FileEntry fileEntry2 = new FileEntry(LocaleTerms.Loc(this.name), ComputerTypeInfo.getDefaultBootDaemonFilename((object) this));
      this.comp.files.root.searchForFolder("sys").files.Add(fileEntry2);
    }
  }
}
