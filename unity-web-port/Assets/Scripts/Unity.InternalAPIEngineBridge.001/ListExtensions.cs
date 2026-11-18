using System.Collections.Generic;
using UnityEngine;

public static class ListExtensions
{
	public static T[] GetArrayUnsafe<T>(this List<T> list)
	{
		return NoAllocHelpers.ExtractArrayFromListT(list);
	}
}
