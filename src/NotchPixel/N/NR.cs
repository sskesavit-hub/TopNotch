using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace N;

internal sealed class NR : FrameworkElement
{
	private static readonly Brush vma = v(Color.FromArgb(36, 239, 237, 232));

	private static Brush vme = v(Color.FromRgb(10, 132, byte.MaxValue));

	private static readonly Pen vmt = new Pen(v(Color.FromRgb(12, 12, 14)), 3.0);

	private const double vmw = 5.0;

	private const double vmf = 9.0;

	private readonly int vmA;

	private readonly int vmd;

	private int vmO;

	private bool vmH;

	[CompilerGenerated]
	private Action<int>? vmU;

	public static void o(Color P_0)
	{
		vme = v(P_0);
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(Action<int>? P_0)
	{
		Action<int> action = vmU;
		Action<int> action2;
		do
		{
			action2 = action;
			Action<int> value = (Action<int>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref vmU, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(Action<int>? P_0)
	{
		Action<int> action = vmU;
		Action<int> action2;
		do
		{
			action2 = action;
			Action<int> value = (Action<int>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref vmU, value, action2);
		}
		while ((object)action != action2);
	}

	public NR(int P_0, int P_1, int P_2)
	{
		vmA = P_1;
		vmd = P_2;
		vmO = Math.Clamp(P_0, P_1, P_2);
		Width = 170.0;
		Height = 24.0;
		Focusable = true;
		Cursor = Cursors.Hand;
		if (!vmt.IsFrozen)
		{
			vmt.Freeze();
		}
	}

	[SpecialName]
	public int o()
	{
		return vmO;
	}

	[SpecialName]
	public void o(int P_0)
	{
		int num = Math.Clamp(P_0, vmA, vmd);
		if (num != vmO)
		{
			vmO = num;
			InvalidateVisual();
			vmU?.Invoke(num);
		}
	}

	[SpecialName]
	private double v()
	{
		return 9.0;
	}

	[SpecialName]
	private double R()
	{
		return ActualWidth - 9.0;
	}

	private void o(double P_0)
	{
		double num = Math.Clamp((P_0 - v()) / Math.Max(1.0, R() - v()), 0.0, 1.0);
		o((int)Math.Round((double)vmA + num * (double)(vmd - vmA)));
	}

	protected override void OnMouseLeftButtonDown(MouseButtonEventArgs P_0)
	{
		Focus();
		vmH = true;
		CaptureMouse();
		o(P_0.GetPosition(this).X);
		P_0.Handled = true;
	}

	protected override void OnMouseMove(MouseEventArgs P_0)
	{
		if (vmH)
		{
			o(P_0.GetPosition(this).X);
		}
	}

	protected override void OnMouseLeftButtonUp(MouseButtonEventArgs P_0)
	{
		vmH = false;
		ReleaseMouseCapture();
		P_0.Handled = true;
	}

	protected override void OnLostMouseCapture(MouseEventArgs P_0)
	{
		vmH = false;
		base.OnLostMouseCapture(P_0);
	}

	protected override void OnKeyDown(KeyEventArgs P_0)
	{
		int num = ((!Keyboard.Modifiers.HasFlag(ModifierKeys.Shift)) ? 1 : 10);
		switch (P_0.Key)
		{
		case Key.Left:
		case Key.Down:
			o(o() - num);
			P_0.Handled = true;
			break;
		case Key.Up:
		case Key.Right:
			o(o() + num);
			P_0.Handled = true;
			break;
		case Key.Home:
			o(vmA);
			P_0.Handled = true;
			break;
		case Key.End:
			o(vmd);
			P_0.Handled = true;
			break;
		}
	}

	protected override void OnRender(DrawingContext P_0)
	{
		double num = ActualHeight / 2.0;
		double num2 = v();
		double num3 = R();
		double num4 = (double)(vmO - vmA) / (double)Math.Max(1, vmd - vmA);
		double num5 = num2 + num4 * (num3 - num2);
		P_0.DrawRectangle(Brushes.Transparent, null, new Rect(0.0, 0.0, ActualWidth, ActualHeight));
		P_0.DrawRoundedRectangle(vma, null, new Rect(num2, num - 2.5, num3 - num2, 5.0), 2.5, 2.5);
		if (num5 > num2)
		{
			P_0.DrawRoundedRectangle(vme, null, new Rect(num2, num - 2.5, num5 - num2, 5.0), 2.5, 2.5);
		}
		P_0.DrawEllipse(vme, vmt, new Point(num5, num), 9.0, 9.0);
		if (IsKeyboardFocused)
		{
			P_0.DrawEllipse(null, new Pen(vme, 1.5), new Point(num5, num), 12.0, 12.0);
		}
	}

	protected override void OnGotKeyboardFocus(KeyboardFocusChangedEventArgs P_0)
	{
		InvalidateVisual();
		base.OnGotKeyboardFocus(P_0);
	}

	protected override void OnLostKeyboardFocus(KeyboardFocusChangedEventArgs P_0)
	{
		InvalidateVisual();
		base.OnLostKeyboardFocus(P_0);
	}

	private static Brush v(Color P_0)
	{
		SolidColorBrush solidColorBrush = new SolidColorBrush(P_0);
		solidColorBrush.Freeze();
		return solidColorBrush;
	}
}
