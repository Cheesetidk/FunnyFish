using System;

internal static class _003CPrivateImplementationDetails_003E
{
	internal static void ThrowSwitchExpressionException(object unmatchedValue)
	{
		throw new InvalidOperationException($"Non-exhaustive switch expression value: {unmatchedValue}");
	}
}
