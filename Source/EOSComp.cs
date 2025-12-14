// Decompiled with JetBrains decompiler
// Type: Hacknet.EOSComp
// Assembly: Hacknet, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 53A81A13-3A29-48FF-8C4F-EAB5283AEBE4
// Assembly location: E:\GOG Games\Hacknet\Hacknet.exe

using System;
using System.Xml;

#nullable disable
namespace Hacknet;

internal class EOSComp
{
  public static void AddEOSComp(XmlReader rdr, Computer compAttatchedTo, object osObj)
  {
    OS os = (OS) osObj;
    string compName = "Unregistered eOS Device";
    string str1 = compAttatchedTo.idName + "_eos";
    bool flag = false;
    if (rdr.MoveToAttribute("name"))
      compName = ComputerLoader.filter(rdr.ReadContentAsString());
    if (rdr.MoveToAttribute("id"))
      str1 = rdr.ReadContentAsString();
    if (rdr.MoveToAttribute("empty"))
      flag = rdr.ReadContentAsString().ToLower() == "true";
    string newPass = "alpine";
    if (rdr.MoveToAttribute("passOverride"))
      newPass = rdr.ReadContentAsString();
    Computer device = new Computer(compName, NetworkMap.generateRandomIP(), os.netMap.getRandomPosition(), 0, (byte) 5, os);
    device.idName = str1;
    string str2 = "ePhone";
    if (rdr.MoveToAttribute("icon"))
      str2 = rdr.ReadContentAsString();
    device.icon = str2;
    device.location = compAttatchedTo.location + Corporation.getNearbyNodeOffset(compAttatchedTo.location, Utils.random.Next(12), 12, os.netMap);
    device.setAdminPassword(newPass);
    ComputerLoader.loadPortsIntoComputer("22,3659", (object) device);
    device.portsNeededForCrack = 2;
    EOSComp.GenerateEOSFilesystem(device);
    rdr.Read();
    Folder folder1 = device.files.root.searchForFolder("eos");
    Folder folder2 = folder1.searchForFolder("notes");
    Folder folder3 = folder1.searchForFolder("mail");
    while (!(rdr.Name == "eosDevice") || rdr.IsStartElement())
    {
      if (rdr.Name.ToLower() == "note" && rdr.IsStartElement())
      {
        string nameEntry = (string) null;
        if (rdr.MoveToAttribute("filename"))
          nameEntry = ComputerLoader.filter(rdr.ReadContentAsString());
        int content = (int) rdr.MoveToContent();
        string dataEntry = ComputerLoader.filter(rdr.ReadElementContentAsString().TrimStart());
        if (nameEntry == null)
        {
          int length = dataEntry.IndexOf("\n");
          if (length == -1)
            length = dataEntry.IndexOf("\n");
          if (length == -1)
            length = dataEntry.Length;
          string str3 = dataEntry.Substring(0, length);
          if (str3.Length > 50)
            str3 = str3.Substring(0, 47) + "...";
          nameEntry = str3.Replace(" ", "_").Replace(":", "").ToLower().Trim() + ".txt";
        }
        FileEntry fileEntry = new FileEntry(dataEntry, nameEntry);
        folder2.files.Add(fileEntry);
      }
      if (rdr.Name.ToLower() == "mail" && rdr.IsStartElement())
      {
        string str4 = (string) null;
        string str5 = (string) null;
        if (rdr.MoveToAttribute("username"))
          str4 = ComputerLoader.filter(rdr.ReadContentAsString());
        if (rdr.MoveToAttribute("pass"))
          str5 = ComputerLoader.filter(rdr.ReadContentAsString());
        string dataEntry = $"MAIL ACCOUNT : {str4}\nAccount   :{str4}\nPassword :{str5}\nLast Sync :{DateTime.Now.ToString()}\n\n{Computer.generateBinaryString(512 /*0x0200*/)}";
        string nameEntry = str4 + ".act";
        folder3.files.Add(new FileEntry(dataEntry, nameEntry));
      }
      if (rdr.Name.ToLower() == "file" && rdr.IsStartElement())
      {
        string nameEntry = (string) null;
        if (rdr.MoveToAttribute("name"))
          nameEntry = rdr.ReadContentAsString();
        string path = "home";
        if (rdr.MoveToAttribute("path"))
          path = rdr.ReadContentAsString();
        int content = (int) rdr.MoveToContent();
        string dataEntry = ComputerLoader.filter(rdr.ReadElementContentAsString()).TrimStart();
        device.getFolderFromPath(path, true).files.Add(new FileEntry(dataEntry, nameEntry));
      }
      rdr.Read();
      if (rdr.EOF)
        break;
    }
    if (flag)
    {
      Folder folder4 = folder1.searchForFolder("apps");
      if (folder4 != null)
      {
        folder4.files.Clear();
        folder4.folders.Clear();
      }
    }
    os.netMap.nodes.Add(device);
    ComputerLoader.postAllLoadedActions += (Action) (() => device.links.Add(os.netMap.nodes.IndexOf(compAttatchedTo)));
    if (compAttatchedTo.attatchedDeviceIDs != null)
      compAttatchedTo.attatchedDeviceIDs += ",";
    compAttatchedTo.attatchedDeviceIDs += device.idName;
  }

  public static Folder GenerateEOSFolder()
  {
    Folder eosFolder = new Folder("eos");
    Folder folder1 = new Folder("apps");
    Folder folder2 = new Folder("system");
    Folder folder3 = new Folder("notes");
    Folder folder4 = new Folder("mail");
    eosFolder.folders.Add(folder1);
    eosFolder.folders.Add(folder3);
    eosFolder.folders.Add(folder4);
    eosFolder.folders.Add(folder2);
    folder2.files.Add(new FileEntry(Computer.generateBinaryString(1024 /*0x0400*/), "core.sys"));
    folder2.files.Add(new FileEntry(Computer.generateBinaryString(1024 /*0x0400*/), "runtime.bin"));
    int num = 4 + Utils.random.Next(8);
    for (int index = 0; index < num; ++index)
      folder1.folders.Add(EOSAppGenerator.GetAppFolder());
    return eosFolder;
  }

  public static void GenerateEOSFilesystem(Computer device)
  {
    if (device.files.root.searchForFolder("eos") != null)
      return;
    device.files.root.folders.Insert(0, EOSComp.GenerateEOSFolder());
  }
}
