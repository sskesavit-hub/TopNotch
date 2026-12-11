using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using SkiaSharp;
using W;

namespace B;

internal sealed class BR
{
	public const int vWt = 24;

	private readonly object vWw = new object();

	private readonly List<Bv> vWf = new List<Bv>();

	private readonly List<SKImage> vWA = new List<SKImage>();

	private IReadOnlyList<Bv> vWd = Array.Empty<Bv>();

	[CompilerGenerated]
	private Action? vWO;

	[CompilerGenerated]
	private Action? vWH;

	[SpecialName]
	public IReadOnlyList<Bv> o()
	{
		return vWd;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(Action? P_0)
	{
		Action action = vWO;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref vWO, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(Action? P_0)
	{
		Action action = vWO;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref vWO, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void R(Action? P_0)
	{
		Action action = vWH;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref vWH, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void Q(Action? P_0)
	{
		Action action = vWH;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref vWH, value, action2);
		}
		while ((object)action != action2);
	}

	public void o(BQ P_0, Action? action = null)
	{
		lock (vWw)
		{
			vWf.Insert(0, new Bv(P_0, DateTimeOffset.Now, action));
			while (vWf.Count > 24)
			{
				List<Bv> list = vWf;
				v(list[list.Count - 1]);
				vWf.RemoveAt(vWf.Count - 1);
			}
			vWd = new _003C_003Ez__ReadOnlyArray<Bv>(vWf.ToArray());
		}
		vWH?.Invoke();
		vWO?.Invoke();
	}

	public void o(Bv P_0)
	{
		lock (vWw)
		{
			if (!vWf.Remove(P_0))
			{
				return;
			}
			v(P_0);
			vWd = new _003C_003Ez__ReadOnlyArray<Bv>(vWf.ToArray());
		}
		vWO?.Invoke();
	}

	public void v()
	{
		lock (vWw)
		{
			foreach (Bv item in vWf)
			{
				v(item);
			}
			vWf.Clear();
			vWd = Array.Empty<Bv>();
		}
		vWO?.Invoke();
	}

	private void v(Bv P_0)
	{
		SKImage sKImage = P_0.v().QHp;
		if (sKImage != null)
		{
			vWA.Add(sKImage);
		}
	}

	public void o(Func<SKImage, bool> P_0)
	{
		lock (vWw)
		{
			if (vWA.Count == 0)
			{
				return;
			}
			for (int num = vWA.Count - 1; num >= 0; num--)
			{
				if (!P_0(vWA[num]))
				{
					vWA[num].Dispose();
					vWA.RemoveAt(num);
				}
			}
		}
	}
}
internal sealed class Br : IDisposable
{
	private const int vCc = 192;

	private const int vCh = 32;

	private readonly object vCI = new object();

	private readonly Dictionary<string, SKImage?> vCu = new Dictionary<string, SKImage>(StringComparer.OrdinalIgnoreCase);

	private readonly LinkedList<string> vCS = new LinkedList<string>();

	private readonly Queue<string> vCK = new Queue<string>();

	private readonly HashSet<string> vCV = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

	private readonly List<SKImage> vCs = new List<SKImage>();

	private readonly Dictionary<string, DateTime> vCY = new Dictionary<string, DateTime>(StringComparer.OrdinalIgnoreCase);

	private const double vCL = 10.0;

	private Thread? vCy;

	private bool vCr;

	[CompilerGenerated]
	private Action? vCT;

	[SpecialName]
	[CompilerGenerated]
	public void o(Action? P_0)
	{
		Action action = vCT;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref vCT, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(Action? P_0)
	{
		Action action = vCT;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref vCT, value, action2);
		}
		while ((object)action != action2);
	}

	public SKImage? o(string P_0)
	{
		lock (vCI)
		{
			if (vCr)
			{
				return null;
			}
			if (vCu.TryGetValue(P_0, out SKImage value))
			{
				return value;
			}
			if (vCY.TryGetValue(P_0, out var value2) && (DateTime.UtcNow - value2).TotalSeconds < 10.0)
			{
				return null;
			}
			vCY.Remove(P_0);
			if (vCV.Add(P_0))
			{
				vCK.Enqueue(P_0);
			}
			if (vCy == null)
			{
				vCy = new Thread(o)
				{
					IsBackground = true,
					Name = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.VG(),
					Priority = ThreadPriority.BelowNormal
				};
				vCy.SetApartmentState(ApartmentState.STA);
				vCy.Start();
			}
			else
			{
				Monitor.PulseAll(vCI);
			}
			return null;
		}
	}

	private void o()
	{
		while (true)
		{
			string text;
			lock (vCI)
			{
				while (vCK.Count == 0 && !vCr)
				{
					Monitor.Wait(vCI);
				}
				if (vCr)
				{
					break;
				}
				text = vCK.Dequeue();
			}
			SKImage sKImage = null;
			try
			{
				sKImage = Bh.o__dup100414(text, 192, true);
			}
			catch (Exception ex)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.VP() + ex.Message);
			}
			lock (vCI)
			{
				if (vCr)
				{
					sKImage?.Dispose();
					break;
				}
				vCV.Remove(text);
				if (sKImage == null)
				{
					vCY[text] = DateTime.UtcNow;
					continue;
				}
				vCu[text] = sKImage;
				vCS.AddLast(text);
				while (vCS.Count > 32)
				{
					string value = vCS.First.Value;
					vCS.RemoveFirst();
					if (vCu.Remove(value, out SKImage value2) && value2 != null)
					{
						vCs.Add(value2);
					}
				}
			}
			try
			{
				vCT?.Invoke();
			}
			catch (Exception ex2)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.so() + ex2.Message);
			}
		}
	}

	public void v()
	{
		lock (vCI)
		{
			foreach (SKImage vC in vCs)
			{
				vC.Dispose();
			}
			vCs.Clear();
		}
	}

	public void Dispose()
	{
		lock (vCI)
		{
			vCr = true;
			Monitor.PulseAll(vCI);
			foreach (SKImage value in vCu.Values)
			{
				value?.Dispose();
			}
			vCu.Clear();
			v();
		}
	}
}
