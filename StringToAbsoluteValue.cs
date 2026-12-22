using System;
using System.Globalization;

public static class StringToAbsoluteValue
{
	public static bool TryGetAbsoluteValue(string input, out double result)
	{
		result = 0.0;
		if (double.TryParse(input, NumberStyles.Any, CultureInfo.InvariantCulture, out var result2))
		{
			result = Math.Abs(result2);
			return true;
		}
		return false;
	}
}
