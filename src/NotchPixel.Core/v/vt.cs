using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;
using NotchPixel.Core.Taskbar;
using NotchPixel.Core.Widgets;

namespace v;

public static class vt
{
	[Serializable]
	[CompilerGenerated]
	private sealed class o
	{
		public static readonly o tx = new o();

		public static Func<WidgetTiles, string> tp;

		internal string o__dup553(WidgetTiles P_0)
		{
			return P_0.ToString();
		}
	}

	[CompilerGenerated]
	private sealed class v
	{
		public WidgetTiles tg;

		internal bool o(WidgetTiles P_0)
		{
			return P_0 != tg;
		}
	}

	[CompilerGenerated]
	private sealed class R
	{
		public WidgetTiles ta;

		internal bool o(WidgetTiles P_0)
		{
			return ta.HasFlag(P_0);
		}
	}

	public const int Qw = 4;

	public static readonly IReadOnlyList<WidgetTiles> Qf = new _003C_003Ez__ReadOnlyArray<WidgetTiles>(new WidgetTiles[20]
	{
		WidgetTiles.Date,
		WidgetTiles.Timer,
		WidgetTiles.Weather,
		WidgetTiles.Stats,
		WidgetTiles.Clock,
		WidgetTiles.Todo,
		WidgetTiles.Photos,
		WidgetTiles.Battery,
		WidgetTiles.DayClock,
		WidgetTiles.Note,
		WidgetTiles.Countdown,
		WidgetTiles.Calculator,
		WidgetTiles.Currency,
		WidgetTiles.Website,
		WidgetTiles.Ping,
		WidgetTiles.PlayTime,
		WidgetTiles.ScreenTime,
		WidgetTiles.Air,
		WidgetTiles.Sun,
		WidgetTiles.Progress
	});

	public static IReadOnlyList<WidgetTiles> o__dup549(IReadOnlyList<string>? names, WidgetTiles P_1)
	{
		if (names == null)
		{
			return o__dup552(P_1);
		}
		List<WidgetTiles> list = new List<WidgetTiles>();
		foreach (string name in names)
		{
			if (Enum.TryParse<WidgetTiles>(name, ignoreCase: true, out var result) && Qf.Contains(result) && !list.Contains(result))
			{
				list.Add(result);
				if (list.Count == 4)
				{
					break;
				}
			}
		}
		return list;
	}

	public static IReadOnlyList<string> o__dup550(IReadOnlyList<WidgetTiles> P_0)
	{
		List<string> list = new List<string>();
		list.AddRange(P_0.Select((WidgetTiles widgetTiles) => widgetTiles.ToString()));
		return new _003C_003Ez__ReadOnlyList<string>(list);
	}

	public static IReadOnlyList<WidgetTiles> o__dup551(IReadOnlyList<WidgetTiles> P_0, WidgetTiles P_1)
	{
		if (P_0.Contains(P_1))
		{
			List<WidgetTiles> list = new List<WidgetTiles>();
			list.AddRange(P_0.Where((WidgetTiles widgetTiles) => widgetTiles != P_1));
			return new _003C_003Ez__ReadOnlyList<WidgetTiles>(list);
		}
		if (P_0.Count >= 4)
		{
			return P_0;
		}
		int num = 0;
		WidgetTiles[] array = new WidgetTiles[1 + P_0.Count];
		foreach (WidgetTiles item in P_0)
		{
			array[num] = item;
			num++;
		}
		array[num] = P_1;
		return new _003C_003Ez__ReadOnlyArray<WidgetTiles>(array);
	}

	public static IReadOnlyList<WidgetTiles> o__dup552(WidgetTiles P_0)
	{
		List<WidgetTiles> list = new List<WidgetTiles>();
		list.AddRange(Qf.Where((WidgetTiles widgetTiles) => P_0.HasFlag(widgetTiles)).Take(4));
		return new _003C_003Ez__ReadOnlyList<WidgetTiles>(list);
	}
}
public  struct vT(TaskbarAppActionKind P_0, nint P_1) : IEquatable<vT>
{
	[CompilerGenerated]
	private  TaskbarAppActionKind EM = P_0;

	[CompilerGenerated]
	private  nint ED = P_1;

	[SpecialName]
	[CompilerGenerated]
	public TaskbarAppActionKind o()
	{
		return EM;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(TaskbarAppActionKind P_0)
	{
		EM = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public nint v()
	{
		return ED;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(nint P_0)
	{
		ED = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.xS());
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.j());
		if (o(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool o(StringBuilder P_0)
	{
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.xK());
		P_0.Append(o().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.xV());
		P_0.Append(((object)v()/*cast due to constrained. prefix*/).ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(vT P_0, vT P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(vT P_0, vT P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<TaskbarAppActionKind>.Default.GetHashCode(EM) * -1521134295 + EqualityComparer<nint>.Default.GetHashCode(ED);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is vT)
		{
			return Equals((vT)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(vT P_0)
	{
		if (EqualityComparer<TaskbarAppActionKind>.Default.Equals(EM, P_0.EM))
		{
			return EqualityComparer<nint>.Default.Equals(ED, P_0.ED);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out TaskbarAppActionKind P_0, out nint P_1)
	{
		P_0 = o();
		P_1 = v();
	}
}
