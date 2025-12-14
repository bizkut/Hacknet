// Decompiled with JetBrains decompiler
// Type: Hacknet.Input.Stack`1
// Assembly: Hacknet, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 53A81A13-3A29-48FF-8C4F-EAB5283AEBE4
// Assembly location: E:\GOG Games\Hacknet\Hacknet.exe

using System;

#nullable disable
namespace Hacknet.Input;

public class Stack<T>
{
  private T[] stack;

  public int Capacity => this.stack.Length;

  public int Count { get; private set; }

  public Stack()
    : this(32 /*0x20*/)
  {
  }

  public Stack(int capacity)
  {
    if (capacity < 0)
      capacity = 0;
    this.stack = new T[capacity];
  }

  public void Push(ref T item)
  {
    if (this.Count == this.stack.Length)
    {
      T[] destinationArray = new T[this.stack.Length << 1];
      Array.Copy((Array) this.stack, 0, (Array) destinationArray, 0, this.stack.Length);
      this.stack = destinationArray;
    }
    this.stack[this.Count] = item;
    ++this.Count;
  }

  public void Pop(out T item)
  {
    item = this.Count > 0 ? this.stack[this.Count] : throw new InvalidOperationException();
    this.stack[this.Count] = default (T);
    --this.Count;
  }

  public void PopSegment(out ArraySegment<T> segment)
  {
    segment = new ArraySegment<T>(this.stack, 0, this.Count);
    this.Count = 0;
  }
}
