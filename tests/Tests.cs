using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace numtweak.tests
{
	[TestClass]
	public class UtilTests
	{
		public class StrA : IString
		{
			string str;
			public StrA(string s) { str = s; }

			public char this[int i] => str[i];
			public int Length => str.Length;
		}

		[TestMethod]
		public void ExpandNumRange()
		{
			Assert.AreEqual(new ARange() { start = 0, end = 5 },
				Util.ExpandNumRange(new ARange() { start = 3, end = 3 }, new StrA("12345")));
			Assert.AreEqual(ARange.Null,
				Util.ExpandNumRange(new ARange() { start = 2, end = 2 }, new StrA("nope")));
		}

		[TestMethod]
		public void AdjustRangeToNumber()
		{
			Assert.AreEqual(new ARange() { start = 0, end = 5 },
				Util.AdjustRangeToNumber(new ARange() { start = 3, end = 3 }, new StrA("12345")));
			Assert.AreEqual(ARange.Null,
				Util.AdjustRangeToNumber(new ARange() { start = 2, end = 2 }, new StrA("nope")));
			Assert.AreEqual(new ARange() { start = 0, end = 4 },
				Util.AdjustRangeToNumber(new ARange() { start = 4, end = 4 }, new StrA("123.")));
		}

		[TestMethod]
		public void AdjustDigitOfString()
		{
			Assert.AreEqual("1", Util.AdjustDigitOfString("0", 0, true));
			Assert.AreEqual("-1", Util.AdjustDigitOfString("0", 0, false));
			Assert.AreEqual("10", Util.AdjustDigitOfString("9", 0, true));
			Assert.AreEqual("10", Util.AdjustDigitOfString("0", 1, true));
			Assert.AreEqual("0.001", Util.AdjustDigitOfString("0", -3, true));
			Assert.AreEqual("1000", Util.AdjustDigitOfString("0", 3, true));
			Assert.AreEqual("100.", Util.AdjustDigitOfString("100.01", -2, false));
			Assert.AreEqual("5.", Util.AdjustDigitOfString("4.", 0, true));
		}

		[TestMethod]
		public void ExpandPreviewString()
		{
			// no-ops
			Assert.AreEqual("11", Util.ExpandPreviewString("11", 0));
			Assert.AreEqual("11", Util.ExpandPreviewString("11", 1));
			Assert.AreEqual("11.11", Util.ExpandPreviewString("11.11", 0));
			Assert.AreEqual("11.11", Util.ExpandPreviewString("11.11", 1));
			Assert.AreEqual("11.11", Util.ExpandPreviewString("11.11", -1));
			Assert.AreEqual("11.11", Util.ExpandPreviewString("11.11", -2));
			// basic
			Assert.AreEqual("011", Util.ExpandPreviewString("11", 2));
			Assert.AreEqual("11.0", Util.ExpandPreviewString("11", -1));
			Assert.AreEqual("011.11", Util.ExpandPreviewString("11.11", 2));
			Assert.AreEqual("11.110", Util.ExpandPreviewString("11.11", -3));
			// sign
			Assert.AreEqual("-011.11", Util.ExpandPreviewString("-11.11", 2));
		}

		[TestMethod]
		public void FindCharFromEditPos()
		{
			Assert.AreEqual(0, Util.FindCharFromEditPos("123", 2));
			Assert.AreEqual(1, Util.FindCharFromEditPos("123", 1));
			Assert.AreEqual(2, Util.FindCharFromEditPos("123", 0));
			Assert.AreEqual(0, Util.FindCharFromEditPos("123.456", 2));
			Assert.AreEqual(1, Util.FindCharFromEditPos("123.456", 1));
			Assert.AreEqual(2, Util.FindCharFromEditPos("123.456", 0));
			Assert.AreEqual(4, Util.FindCharFromEditPos("123.456", -1));
			Assert.AreEqual(5, Util.FindCharFromEditPos("123.456", -2));
			Assert.AreEqual(6, Util.FindCharFromEditPos("123.456", -3));
		}
	}
}
