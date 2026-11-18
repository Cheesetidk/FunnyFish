using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using Unity.Collections;

public static class NativeArrayExtensions
{
	public static ref T ItemRef<T>(this in NativeArray<T> @this, int index) where T : struct
	{
		ThrowIfIndexOutOfRange(index, @this.m_Length);
		return ref ItemRefUnsafe(in @this, index);
	}

	public unsafe static ref T ItemRefUnsafe<T>(this in NativeArray<T> @this, int index) where T : struct
	{
		return ref Unsafe.Add(ref Unsafe.AsRef<T>(@this.m_Buffer), index);
	}

	public static ref readonly T ItemRef<T>(this in NativeArray<T>.ReadOnly @this, int index) where T : struct
	{
		ThrowIfIndexOutOfRange(index, @this.m_Length);
		return ref ItemRefUnsafe(in @this, index);
	}

	public unsafe static ref readonly T ItemRefUnsafe<T>(this in NativeArray<T>.ReadOnly @this, int index) where T : struct
	{
		return ref Unsafe.Add(ref Unsafe.AsRef<T>(@this.m_Buffer), index);
	}

	[DoesNotReturn]
	private static void ThrowIfIndexOutOfRange(int index, int length)
	{
		if ((uint)index >= (uint)length)
		{
			throw new IndexOutOfRangeException($"Index {index} is out of range (must be between 0 and {length - 1}).");
		}
	}
}
