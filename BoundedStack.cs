using System;
using System.Collections.Generic;

public class BoundedStack<Type>
{
	private List<Type> items = new List<Type>();
	private int maxSize;

	public BoundedStack(int maxSize)
	{
		this.maxSize = maxSize;
	}

	public void Push(Type item)
	{
		if (items.Count >= maxSize)
		{
			items.RemoveAt(0);
		}

		items.Add(item);
	}

	public Type Pop()
	{
		if (items.Count == 0)
		{
			throw new InvalidOperationException("Stack is empty");
		}

		Type top = items[items.Count - 1];
		items.RemoveAt(items.Count - 1);
		return top;
	}

	public int Count()
	{
		return items.Count;
	}
}