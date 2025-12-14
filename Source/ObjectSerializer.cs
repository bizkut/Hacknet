// Decompiled with JetBrains decompiler
// Type: Hacknet.ObjectSerializer
// Assembly: Hacknet, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 53A81A13-3A29-48FF-8C4F-EAB5283AEBE4
// Assembly location: E:\GOG Games\Hacknet\Hacknet.exe

using Microsoft.Xna.Framework;
using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using System.Xml;

#nullable disable
namespace Hacknet;

public static class ObjectSerializer
{
  public static string SerializeObject(object o) => ObjectSerializer.SerializeObject(o, false);

  private static string SerializeObject(object o, bool preventOuterTag = false)
  {
    if (o == null)
      return "";
    Type type = o.GetType();
    string tagNameForType = ObjectSerializer.GetTagNameForType(type);
    StringBuilder stringBuilder = new StringBuilder();
    if (!preventOuterTag)
      stringBuilder.Append($"<{tagNameForType}>");
    if (ObjectSerializer.TypeInstanceOfInterface(type, typeof (ICollection)))
    {
      stringBuilder.Append(ObjectSerializer.SerializeCollection((ICollection) o));
    }
    else
    {
      FieldInfo[] fields = type.GetFields();
      for (int index = 0; index < fields.Length; ++index)
      {
        string name = fields[index].Name;
        object obj = fields[index].GetValue(o);
        if (obj != null)
        {
          Type fieldType = fields[index].FieldType;
          string tagValue = !ObjectSerializer.TypeInstanceOfInterface(fieldType, typeof (IFormattable)) ? obj.ToString() : (obj as IFormattable).ToString("", (IFormatProvider) CultureInfo.InvariantCulture);
          if (fieldType == typeof (Color))
            tagValue = Utils.convertColorToParseableString((Color) obj);
          if (!ObjectSerializer.IsSimple(obj.GetType()))
            tagValue = "\n" + ObjectSerializer.SerializeObject(obj, true);
          stringBuilder.Append(ObjectSerializer.GetSerializedStringForPrimative(name, tagValue));
        }
      }
    }
    if (!preventOuterTag)
      stringBuilder.Append($"\n</{tagNameForType}>");
    else
      stringBuilder.Append("\n");
    return stringBuilder.ToString();
  }

  public static string GetTagNameForType(Type t)
  {
    string str = t.Name;
    if (str.StartsWith("Hacknet."))
      str = str.Substring("Hacknet.".Length);
    return str.Replace("`", "_");
  }

  public static bool TypeInstanceOfInterface(Type objType, Type interfaceType)
  {
    return interfaceType.IsAssignableFrom(objType);
  }

  private static string GetSerializedStringForPrimative(string tagName, string tagValue)
  {
    return string.Format((IFormatProvider) CultureInfo.InvariantCulture, "\n\t<{0}>{1}</{0}>", new object[2]
    {
      (object) tagName,
      (object) tagValue
    });
  }

  private static string SerializeCollection(ICollection o)
  {
    StringBuilder stringBuilder = new StringBuilder();
    stringBuilder.Append("\n");
    foreach (object o1 in (IEnumerable) o)
    {
      string str = !ObjectSerializer.IsSimple(o1.GetType()) ? ObjectSerializer.SerializeObject(o1) : ObjectSerializer.GetSerializedStringForPrimative(ObjectSerializer.GetTagNameForType(o1.GetType()), o1.ToString());
      stringBuilder.Append(string.Format((IFormatProvider) CultureInfo.InvariantCulture, "\n\t{0}", new object[1]
      {
        (object) str
      }));
    }
    return stringBuilder.ToString();
  }

  public static bool IsSimple(Type type)
  {
    return type.IsGenericType && type.GetGenericTypeDefinition() == typeof (Nullable<>) ? ObjectSerializer.IsSimple(type.GetGenericArguments()[0]) : type.IsPrimitive || type.IsEnum || type.Equals(typeof (string)) || type.Equals(typeof (Decimal)) || type.Equals(typeof (string)) || type.Equals(typeof (DateTime)) || type.Equals(typeof (TimeSpan));
  }

  public static object DeserializeObject(Stream s, Type t)
  {
    using (XmlReader rdr = XmlReader.Create(s))
      return ObjectSerializer.DeserializeObject(rdr, t);
  }

  public static object DeserializeObject(XmlReader rdr, Type t)
  {
    if (ObjectSerializer.IsSimple(t))
    {
      XmlNamespaceManager namespaceManager = new XmlNamespaceManager((XmlNameTable) new NameTable());
      return rdr.ReadElementContentAs(t, (IXmlNamespaceResolver) namespaceManager);
    }
    return ObjectSerializer.TypeInstanceOfInterface(t, typeof (ICollection)) ? ObjectSerializer.DeserializeCollection(rdr, t) : ObjectSerializer.DeserializeXMLObject(rdr, t);
  }

  private static object DeserializeXMLObject(XmlReader rdr, Type t, string overrideExpectedEndTag = null)
  {
    object objectOfType = ObjectSerializer.CreateObjectOfType(t);
    FieldInfo[] fields = t.GetFields();
    XmlNamespaceManager resolver = new XmlNamespaceManager((XmlNameTable) new NameTable());
    string str = ObjectSerializer.GetTagNameForType(t);
    if (overrideExpectedEndTag != null)
      str = overrideExpectedEndTag;
    while (!rdr.EOF)
    {
      if (!string.IsNullOrWhiteSpace(rdr.Name) && rdr.IsStartElement())
      {
        for (int index = 0; index < fields.Length; ++index)
        {
          if (fields[index].Name == rdr.Name)
          {
            int content = (int) rdr.MoveToContent();
            object obj = (object) null;
            if (fields[index].FieldType == typeof (Color))
              obj = (object) Utils.convertStringToColor(rdr.ReadElementContentAsString());
            else if (ObjectSerializer.TypeInstanceOfInterface(fields[index].FieldType, typeof (ICollection)))
              obj = ObjectSerializer.DeserializeCollection(rdr, fields[index].FieldType, fields[index].Name);
            else if (!ObjectSerializer.IsSimple(fields[index].FieldType))
            {
              obj = ObjectSerializer.DeserializeXMLObject(rdr, fields[index].FieldType, fields[index].Name);
            }
            else
            {
              try
              {
                obj = ObjectSerializer.ReadElementContentWithType(rdr, fields[index].FieldType, (IXmlNamespaceResolver) resolver);
              }
              catch (FormatException ex)
              {
              }
            }
            fields[index].SetValue(objectOfType, obj);
            break;
          }
        }
      }
      rdr.Read();
      if (!(rdr.Name == str) || rdr.IsStartElement())
      {
        if (rdr.EOF)
          throw new FormatException();
      }
      else
        break;
    }
    return objectOfType;
  }

  private static object ReadElementContentWithType(
    XmlReader reader,
    Type type,
    IXmlNamespaceResolver resolver)
  {
    if (type == typeof (DateTime))
      return (object) DateTime.Parse(reader.ReadElementContentAsString(), (IFormatProvider) CultureInfo.InvariantCulture);
    if (type == typeof (bool))
      return (object) (reader.ReadElementContentAsString().ToLower() == "true");
    if (type == typeof (TimeSpan))
      return (object) TimeSpan.Parse(reader.ReadElementContentAsString(), (IFormatProvider) CultureInfo.InvariantCulture);
    if (!type.IsEnum)
      return reader.ReadElementContentAs(type, resolver);
    string str = reader.ReadElementContentAsString();
    return Enum.Parse(type, str);
  }

  private static object CreateObjectOfType(Type targetType)
  {
    if (Type.GetTypeCode(targetType) == TypeCode.String)
      return (object) string.Empty;
    Type[] types = new Type[0];
    ConstructorInfo constructor = targetType.GetConstructor(types);
    object obj;
    if (constructor == (ConstructorInfo) null)
    {
      if (!targetType.BaseType.UnderlyingSystemType.FullName.Contains("Enum"))
        throw new ArgumentException($"Unable to instantiate type: {targetType.AssemblyQualifiedName} - Constructor not found");
      obj = Activator.CreateInstance(targetType);
    }
    else
      obj = constructor.Invoke((object[]) null);
    return obj != null ? obj : throw new ArgumentException($"Unable to instantiate type: {targetType.AssemblyQualifiedName} - Unknown Error");
  }

  private static object DeserializeCollection(XmlReader rdr, Type t, string tagName = "list")
  {
    if (!(ObjectSerializer.CreateObjectOfType(t) is IList objectOfType))
      throw new NotSupportedException();
    bool flag1 = rdr.Name.ToLower().StartsWith(tagName.ToLower()) && rdr.IsStartElement();
    while (!flag1)
    {
      rdr.Read();
      flag1 = rdr.Name.ToLower().StartsWith(tagName.ToLower()) && rdr.IsStartElement();
      if (rdr.EOF)
        throw new FormatException();
    }
    bool flag2 = false;
    do
    {
      rdr.Read();
      if (rdr.IsStartElement())
      {
        Type typeForName = ObjectSerializer.GetTypeForName(rdr.Name);
        object obj = ObjectSerializer.DeserializeObject(rdr, typeForName);
        objectOfType.Add(obj);
      }
      if (rdr.Name.ToLower().StartsWith(tagName.ToLower()) && !rdr.IsStartElement())
        flag2 = true;
      if (rdr.EOF)
        throw new FormatException();
    }
    while (!flag2);
    return (object) objectOfType;
  }

  public static Type GetTypeForName(string name)
  {
    if (string.IsNullOrWhiteSpace(name) || name.ToLower() == "none")
      return (Type) null;
    Type type = Type.GetType(name, false, true);
    if (type == (Type) null)
      type = Type.GetType("Hacknet." + name, false, true);
    if (type == (Type) null)
      type = Type.GetType("System." + name, false, true);
    return type;
  }

  public static object DeepCopy(object input)
  {
    return ObjectSerializer.DeserializeObject(Utils.GenerateStreamFromString(ObjectSerializer.SerializeObject(input)), input.GetType());
  }

  public static object GetValueFromObject(object o, string FieldName)
  {
    Type type = o.GetType();
    PropertyInfo[] properties = type.GetProperties();
    for (int index = 0; index < properties.Length; ++index)
    {
      if (properties[index].Name.ToLower() == FieldName.ToLower())
        return properties[index].GetValue(o, (object[]) null);
    }
    FieldInfo[] fields = type.GetFields();
    for (int index = 0; index < fields.Length; ++index)
    {
      if (fields[index].Name.ToLower() == FieldName.ToLower())
        return fields[index].GetValue(o);
    }
    return (object) null;
  }
}
