using System;

namespace Unity.Services.Core
{
	public sealed class ServicesCreationException : Exception
	{
		internal ServicesCreationException(string message)
			: base(message)
		{
		}
	}
}
