// Decompiled with JetBrains decompiler
// Type: Hacknet.DelayableActionSystem
// Assembly: Hacknet, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 53A81A13-3A29-48FF-8C4F-EAB5283AEBE4
// Assembly location: E:\GOG Games\Hacknet\Hacknet.exe

using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;

#nullable disable
namespace Hacknet;

public class DelayableActionSystem
{
  private static string EncryptionPass = "dasencrypt";
  private Folder folder;

  public DelayableActionSystem(Folder sourceFolder, object osObj)
  {
    DelayableActionSystem delayableActionSystem = this;
    this.folder = sourceFolder;
    ((OS) osObj).UpdateSubscriptions += (Action<float>) (t => delayableActionSystem.Update(t, (object) (OS) osObj));
  }

  internal DelayableActionSystem()
  {
  }

  private void Update(float t, object osObj)
  {
    for (int index = 0; index < this.folder.files.Count; ++index)
    {
      try
      {
        string data1 = this.folder.files[index].data;
        int length = data1.IndexOf('\n');
        string str = data1.Substring(0, length);
        string data2 = data1.Substring(length + 1);
        float num = (float) Convert.ToDouble(str, (IFormatProvider) CultureInfo.InvariantCulture) - t;
        if ((double) num <= 0.0)
        {
          using (Stream streamFromString = Utils.GenerateStreamFromString(FileEncrypter.DecryptString(data2, DelayableActionSystem.EncryptionPass)[2]))
          {
            try
            {
              XmlReader rdr = XmlReader.Create(streamFromString);
              SerializableAction.Deserialize(rdr).Trigger((object) (OS) osObj);
              rdr.Close();
            }
            catch (Exception ex)
            {
              ((OS) osObj).write(Utils.GenerateReportFromException(ex));
              Utils.AppendToErrorFile(Utils.GenerateReportFromException(ex));
            }
          }
          this.folder.files.RemoveAt(index);
          --index;
        }
        else
        {
          StringBuilder stringBuilder = new StringBuilder();
          stringBuilder.Append(num.ToString("0.0000000000", (IFormatProvider) CultureInfo.InvariantCulture));
          stringBuilder.Append('\n');
          stringBuilder.Append(data2);
          this.folder.files[index].data = stringBuilder.ToString();
        }
      }
      catch (Exception ex)
      {
      }
    }
  }

  public virtual void InstantlyResolveAllActions(object osObj)
  {
    for (int index = 0; index < this.folder.files.Count; index = index - 1 + 1)
    {
      string data = this.folder.files[index].data;
      int num = data.IndexOf('\n');
      using (Stream streamFromString = Utils.GenerateStreamFromString(FileEncrypter.DecryptString(data.Substring(num + 1), DelayableActionSystem.EncryptionPass)[2]))
      {
        XmlReader rdr = XmlReader.Create(streamFromString);
        SerializableAction.Deserialize(rdr).Trigger((object) (OS) osObj);
        rdr.Close();
      }
      this.folder.files.RemoveAt(index);
    }
  }

  public virtual void AddAction(SerializableAction action, float delay)
  {
    string str = FileEncrypter.EncryptString(action.GetSaveString(), "das", "UNKNOWN", DelayableActionSystem.EncryptionPass);
    this.folder.files.Add(new FileEntry($"{delay.ToString("0.0000000000", (IFormatProvider) CultureInfo.InvariantCulture)}\n{str}", this.GetNextSeqNumber() + ".act"));
  }

  internal string GetNextSeqNumber()
  {
    int num = 0;
    if (this.folder.files.Count > 0)
    {
      string name = this.folder.files[this.folder.files.Count - 1].name;
      string str = name.Substring(0, name.IndexOf('.'));
      try
      {
        num = Convert.ToInt32(str, (IFormatProvider) CultureInfo.InvariantCulture) + 1;
      }
      catch (Exception ex)
      {
      }
    }
    return num.ToString("000", (IFormatProvider) CultureInfo.InvariantCulture);
  }

  internal static DelayableActionSystem FindDelayableActionSystemOnComputer(Computer c)
  {
    if (c.getDaemon(typeof (IRCDaemon)) is IRCDaemon daemon1)
      return daemon1.DelayedActions;
    if (c.getDaemon(typeof (DLCHubServer)) is DLCHubServer daemon2)
      return daemon2.DelayedActions;
    return c.getDaemon(typeof (FastActionHost)) is FastActionHost daemon3 ? (DelayableActionSystem) daemon3.DelayedActions : throw new InvalidOperationException($"Target computer {c.name} does not contain a Daemon that supports delayable actions");
  }
}
