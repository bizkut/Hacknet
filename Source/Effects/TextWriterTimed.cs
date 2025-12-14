// Decompiled with JetBrains decompiler
// Type: Hacknet.Effects.TextWriterTimed
// Assembly: Hacknet, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 53A81A13-3A29-48FF-8C4F-EAB5283AEBE4
// Assembly location: E:\GOG Games\Hacknet\Hacknet.exe

#nullable disable
namespace Hacknet.Effects;

public static class TextWriterTimed
{
  public static int WriteTextToTerminal(
    string wholeText,
    object osObj,
    float timePerChar,
    float normalLettersDelayForNewline,
    float normalLetterDelayForWildcard,
    float elapsedTimeSoFar,
    int charsRenderedSoFar)
  {
    char ch = '%';
    OS os = (OS) osObj;
    int terminal = 0;
    float num = 0.0f;
    for (int index = 0; index < wholeText.Length; ++index)
    {
      num += wholeText[index] == '\n' ? normalLettersDelayForNewline * timePerChar : ((int) wholeText[index] == (int) ch ? normalLetterDelayForWildcard * timePerChar : timePerChar);
      if ((double) num < (double) elapsedTimeSoFar)
        ++terminal;
      else
        break;
    }
    if (charsRenderedSoFar > terminal)
      return terminal;
    for (int index = charsRenderedSoFar; index < terminal; ++index)
    {
      if ((int) wholeText[index] != (int) ch)
      {
        if (wholeText[index] == '\n')
          os.write(" ");
        else
          os.writeSingle(string.Concat((object) wholeText[index]));
      }
    }
    return terminal;
  }
}
