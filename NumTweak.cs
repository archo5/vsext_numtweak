using System;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using Microsoft.VisualStudio.PlatformUI;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;

namespace numtweak
{
	[Export(typeof(IWpfTextViewCreationListener))]
	[ContentType("text")]
	[TextViewRole(PredefinedTextViewRoles.Document)]
	internal sealed class NumTweakAdornmentTextViewCreationListener : IWpfTextViewCreationListener
	{
		// field is used by MEF
#pragma warning disable 649, 169
		[Export(typeof(AdornmentLayerDefinition))]
		[Name("NumTweakAdornment")]
		[Order(After = PredefinedAdornmentLayers.Caret)]
		private AdornmentLayerDefinition editorAdornmentLayer;
#pragma warning restore 649, 169

		public void TextViewCreated(IWpfTextView textView)
		{
		}
	}

	[Export(typeof(IWpfTextViewMarginProvider))]
	[Name(NumTweakMargin.MarginName)]
	[Order(After = PredefinedMarginNames.HorizontalScrollBar)]
	[MarginContainer(PredefinedMarginNames.Bottom)]
	[ContentType("text")]
	[TextViewRole(PredefinedTextViewRoles.Interactive)]
	internal sealed class NumTweakMarginFactory : IWpfTextViewMarginProvider
	{
		public IWpfTextViewMargin CreateMargin(IWpfTextViewHost wpfTextViewHost, IWpfTextViewMargin marginContainer)
		{
			return new NumTweakMargin(wpfTextViewHost.TextView);
		}
	}

	internal class NumTweakMargin : Canvas, IWpfTextViewMargin
	{
		public const string MarginName = "NumTweakMargin";
		private bool isDisposed;

		IWpfTextView textView;
		IAdornmentLayer adl;

		Label textAdmt = new Label();

		ARange curRange = ARange.Null;
		string curNumStr;

		void TBRebuildContent(string text, int hlchar)
		{
			var tb = textAdmt.Content as TextBlock;
			tb.Inlines.Clear();
			if (hlchar < 0 || hlchar >= text.Length)
			{
				tb.Inlines.Add(new Run(text));
				return;
			}
			tb.Inlines.Add(new Run(text.Substring(0, hlchar)));
			tb.Inlines.Add(new Underline(new Run(text.Substring(hlchar, 1))));
			tb.Inlines.Add(new Run(text.Substring(hlchar + 1)));
		}

		public NumTweakMargin(IWpfTextView textView)
		{
			textView.VisualElement.PreviewKeyDown += VisualElement_KeyDown;
			textView.VisualElement.PreviewKeyUp += VisualElement_KeyUp;
			textView.VisualElement.MouseWheel += VisualElement_MouseWheel;
			textView.VisualElement.LostKeyboardFocus += VisualElement_LostKeyboardFocus;

			// uncomment to see the debug margin
			//this.Height = 20; // Margin height sufficient to have the label
			this.ClipToBounds = true;
			this.Background = new SolidColorBrush(Colors.LightGreen);
			var label = new Label
			{
				Background = new SolidColorBrush(Colors.LightGreen),
				Content = "NumTweak debug info",
			};

			Children.Add(label);
			this.textView = textView;

			adl = textView.GetAdornmentLayer("NumTweakAdornment");

			textAdmt.HorizontalAlignment = HorizontalAlignment.Left;
			textAdmt.Background = new SolidColorBrush(COL(VSColorTheme.GetThemedColor(EnvironmentColors.ToolWindowBackgroundColorKey)));
			textAdmt.BorderBrush = new SolidColorBrush(COL(VSColorTheme.GetThemedColor(EnvironmentColors.ToolWindowTextColorKey)));
			textAdmt.BorderThickness = new Thickness(1);
			textAdmt.Foreground = new SolidColorBrush(COL(VSColorTheme.GetThemedColor(EnvironmentColors.ToolWindowTextColorKey)));
			textAdmt.Content = new TextBlock();
		}

		void DebugInfo(string str)
		{
			(Children[0] as Label).Content = str;
		}

		private void VisualElement_LostKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
		{
			if (curNumStr != null)
			{
				curNumStr = null;
				adl.RemoveAdornment(textAdmt);
			}
		}

		class TSA : IString
		{
			ITextSnapshot textSnapshot;
			public TSA(ITextSnapshot s) { textSnapshot = s; }

			public char this[int i] => textSnapshot[i];
			public int Length => textSnapshot.Length;
		}

		Color COL(System.Drawing.Color c)
		{
			return Color.FromArgb(c.A, c.R, c.G, c.B);
		}

		int GetCurEditPos()
		{
			int pos = 0;
			if (Keyboard.IsKeyDown(Key.D5)) pos = 3;
			if (Keyboard.IsKeyDown(Key.D6)) pos = 2;
			if (Keyboard.IsKeyDown(Key.D7)) pos = 1;
			if (Keyboard.IsKeyDown(Key.D8)) pos = -1;
			if (Keyboard.IsKeyDown(Key.D9)) pos = -2;
			if (Keyboard.IsKeyDown(Key.D0)) pos = -3;
			return pos;
		}

		bool IsModKey(Key k)
		{
			return k == Key.D5
				|| k == Key.D6
				|| k == Key.D7
				|| k == Key.D8
				|| k == Key.D9
				|| k == Key.D0;
		}

		void UpdatePreview()
		{
			int pos = GetCurEditPos();
			string previewstr = Util.ExpandPreviewString(curNumStr, pos);
			int cpos = Util.FindCharFromEditPos(previewstr, pos);
			TBRebuildContent(previewstr, cpos);
			DebugInfo(curNumStr);
		}

		void Adjust(bool inc)
		{
			int pos = GetCurEditPos();
			curNumStr = Util.AdjustDigitOfString(curNumStr, pos, inc);
			UpdatePreview();
		}

		private void VisualElement_MouseWheel(object sender, MouseWheelEventArgs e)
		{
			DebugInfo("WHEEL");
			if (Keyboard.IsKeyDown(Key.RightAlt))
			{
				if (curNumStr != null)
					Adjust(e.Delta > 0);
				e.Handled = true;
			}
		}

		private void VisualElement_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.Key == Key.RightAlt || e.SystemKey == Key.RightAlt)
			{
				if (!e.IsRepeat)
					DebugInfo("RIGHT ALT DOWN");
				if (curNumStr == null)
				{
					int pos = textView.Selection.ActivePoint.Position.Position;
					var range = Util.AdjustRangeToNumber(new ARange() { start = pos, end = pos }, new TSA(textView.TextSnapshot));
					if (range.Valid)
					{
						curRange = range;
						curNumStr = textView.TextSnapshot.GetText(range.start, range.Length);

						var sspan = new SnapshotSpan(textView.TextSnapshot, curRange.start, curNumStr.Length);
						Geometry geometry = textView.TextViewLines.GetMarkerGeometry(sspan);
						if (geometry != null)
						{
							Canvas.SetLeft(textAdmt, geometry.Bounds.Left);
							Canvas.SetTop(textAdmt, geometry.Bounds.Top);
							adl.AddAdornment(AdornmentPositioningBehavior.TextRelative, sspan, this, textAdmt, (object tag, UIElement element) => { });
							UpdatePreview();
						}
					}
				}
				e.Handled = true;
			}
			if (Keyboard.IsKeyDown(Key.RightAlt))
			{
				if (IsModKey(e.SystemKey) && curNumStr != null)
					UpdatePreview();
				e.Handled = true; // eat all other keys as well while we're active
			}
		}

		private void VisualElement_KeyUp(object sender, KeyEventArgs e)
		{
			if (e.Key == Key.RightAlt || e.SystemKey == Key.RightAlt)
			{
				DebugInfo("RIGHT ALT UP");
				if (curNumStr != null)
				{
					var tspan = new Microsoft.VisualStudio.Text.Span(curRange.start, curRange.Length);
					if (textView.TextSnapshot.GetText(tspan) != curNumStr)
						textView.TextBuffer.Replace(tspan, curNumStr);
					var sspan = new SnapshotSpan(textView.TextSnapshot, curRange.start, curNumStr.Length);
					textView.Selection.Select(sspan, false);
					curNumStr = null;
					adl.RemoveAdornment(textAdmt);
				}
				e.Handled = true;
			}
			if (Keyboard.IsKeyDown(Key.RightAlt))
			{
				if (IsModKey(e.SystemKey) && curNumStr != null)
					UpdatePreview();
				e.Handled = true; // eat all other keys as well while we're active
			}
		}

		// IWpfTextViewMargin
		public FrameworkElement VisualElement
		{
			get
			{
				this.ThrowIfDisposed();
				return this;
			}
		}

		// ITextViewMargin
		public double MarginSize
		{
			get
			{
				this.ThrowIfDisposed();
				return this.ActualHeight;
			}
		}

		public bool Enabled
		{
			get
			{
				this.ThrowIfDisposed();
				return true;
			}
		}

		public ITextViewMargin GetTextViewMargin(string marginName)
		{
			return string.Equals(marginName, NumTweakMargin.MarginName, StringComparison.OrdinalIgnoreCase) ? this : null;
		}

		public void Dispose()
		{
			if (!this.isDisposed)
			{
				GC.SuppressFinalize(this);
				this.isDisposed = true;
			}
		}

		private void ThrowIfDisposed()
		{
			if (this.isDisposed)
			{
				throw new ObjectDisposedException(MarginName);
			}
		}
	}
}
