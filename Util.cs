
using System;
using System.Globalization;
using System.Text;

namespace numtweak
{
	public struct ARange // absolute range (both ends are positions)
	{
		public int start;
		public int end;

		public int Length { get { return end - start; } }
		public bool Valid { get { return start <= end; } }
		public override string ToString()
		{
			if (start == 0 && end == -1)
				return "ARange(NULL)";
			return string.Format("ARange({0}, {1})", start, end);
		}

		public static readonly ARange Null = new ARange() { start = 0, end = -1 };
	}
	public interface IString
	{
		char this[int position] { get; }
		int Length { get; }
	}

	public static class Util
	{
		public static bool IsDigit(char c) { return c >= '0' && c <= '9'; }
		public static bool IsDigitOrDP(char c) { return IsDigit(c) || c == '.'; }
		public static bool IsNumeric(char c)
		{
			if (c >= '0' && c <= '9')
				return true;
			if (c == '.' || c == '-' || c == '+')
				return true;
			return false;
		}

		public static bool ValidAdjacentSeq(IString str, int firstchar)
		{
			char c0 = str[firstchar];
			char c1 = str[firstchar + 1];
			if (IsDigit(c0) || IsDigit(c1))
				return true;
			if (c0 == '-' && c1 == '.')
				return true;
			return false;
		}

		static string ReadRangeFromStr(ARange range, IString str)
		{
			var ca = new char[range.Length];
			for (int i = 0; i < range.Length; i++)
				ca[i] = str[range.start + i];
			return new string(ca);
		}

		public static ARange ExpandNumRange(ARange range, IString str)
		{
			while (range.start > 0 && IsNumeric(str[range.start - 1]) && ValidAdjacentSeq(str, range.start - 1))
				range.start--;
			while (range.end < str.Length && IsNumeric(str[range.end]) && ValidAdjacentSeq(str, range.end - 1))
				range.end++;

			decimal dummy;
			if (!decimal.TryParse(
				ReadRangeFromStr(range, str),
				NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
				CultureInfo.InvariantCulture,
				out dummy))
				return ARange.Null;
			return range;
		}

		// returns invalid range if cannot adjust
		public static ARange AdjustRangeToNumber(ARange range, IString str)
		{
			if (!range.Valid)
				return ARange.Null;

			// expand from a single position
			if (range.start == range.end)
			{
				if (range.end < str.Length && IsDigit(str[range.end]))
					range.end++;
				else if (range.start > 0 && IsDigitOrDP(str[range.start - 1]))
					range.start--;
				else
					return ARange.Null;

				return ExpandNumRange(range, str);
			}

			// first check whether all the characters in the range are valid
			bool anyinvalid = false;
			for (int i = range.start; i < range.end; i++)
			{
				if (!IsNumeric(str[i]))
				{
					anyinvalid = true;
					break;
				}
			}

			if (!anyinvalid)
			{
				return ExpandNumRange(range, str);
			}

			// TODO shrink range?
			return ARange.Null;
		}

		public static string AdjustDigitOfString(string numstr, int adjustpos, bool inc)
		{
			bool enddot = numstr.EndsWith(".");
			decimal dec = decimal.Parse(numstr, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture);
			dec += new decimal(Math.Pow(10, adjustpos) * (inc ? 1 : -1));
			string ret = dec.ToString(CultureInfo.InvariantCulture);
			if (ret.Contains("."))
				ret = ret.TrimEnd('0');
			else if (enddot)
				ret += ".";
			return ret;
		}

		public static string ExpandPreviewString(string str, int adjustpos)
		{
			int cpos = str.IndexOf(".");
			if (adjustpos < 0)
			{
				if (cpos < 0)
					return str + "." + new string('0', -adjustpos);

				int tgtpos = cpos - adjustpos;
				while (str.Length <= tgtpos)
					str += "0";
				return str;
			}
			int epos = cpos < 0 ? str.Length : cpos;
			int spos = epos;
			while (spos > 0 && IsDigit(str[spos - 1]))
				spos--;
			if (adjustpos >= epos - spos)
				return str.Insert(spos, new string('0', 1 + adjustpos - (epos - spos)));

			return str;
		}

		public static int FindCharFromEditPos(string str, int adjustpos)
		{
			int cpos = str.IndexOf(".");
			if (cpos < 0 && adjustpos < 0)
				throw new Exception("adjustpos < 0 when no decimal point");
			if (cpos < 0)
				cpos = str.Length;
			if (adjustpos >= 0)
				return cpos - 1 - adjustpos;
			else
				return cpos - adjustpos;
		}
	}
}
