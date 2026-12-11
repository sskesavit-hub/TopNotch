using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace W;

public sealed class Wo
{
	[CompilerGenerated]
	private static class o
	{
		public static Func<string, string> Of;
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class v
	{
		public static readonly v OA = new v();

		public static Func<string, bool> Od;

		public static Func<(string Id, long Start), (string, long Start)> OO;

		internal bool o(string P_0)
		{
			return P_0.Length > 0;
		}

		internal (string, long Start) o((string Id, long Start) s)
		{
			return (WF.v__dup154(s.Id), Start: s.Start);
		}
	}

	[CompilerGenerated]
	private sealed class R
	{
		public HashSet<string> OH;

		public Func<string, bool> OU;

		internal bool o(string P_0)
		{
			return !OH.Contains(P_0);
		}
	}

	[CompilerGenerated]
	private sealed class Q
	{
		public HashSet<(string, long Start)> Oc;

		internal bool o((string App, long Start) c)
		{
			return !Oc.Contains(c);
		}
	}

	public static readonly TimeSpan pL = TimeSpan.FromSeconds(30L);

	private readonly Dictionary<string, long> py = new Dictionary<string, long>(StringComparer.Ordinal);

	private readonly HashSet<(string App, long Start)> pr = new HashSet<(string, long)>();

	[SpecialName]
	public int o__dup235()
	{
		return pr.Count;
	}

	public void o__dup236(IEnumerable<string> P_0, long P_1)
	{
		HashSet<string> OH = (from text in P_0.Select(WF.v__dup154)
			where text.Length > 0
			select text).ToHashSet(StringComparer.Ordinal);
		string[] array = py.Keys.Where((string item) => !OH.Contains(item)).ToArray();
		foreach (string key in array)
		{
			py.Remove(key);
		}
		foreach (string item in OH)
		{
			py.TryAdd(item, P_1);
		}
	}

	public bool o__dup237(string P_0, long P_1)
	{
		string text = WF.v__dup154(P_0);
		if (text.Length == 0)
		{
			return true;
		}
		bool flag = py.TryGetValue(text, out var value);
		if (flag && P_1 >= value - pL.Ticks)
		{
			pr.Add((text, P_1));
		}
		if (!flag)
		{
			return !pr.Contains((text, P_1));
		}
		return true;
	}

	public void o__dup238(IEnumerable<(string Id, long Start)> started)
	{
		if (pr.Count != 0)
		{
			HashSet<(string, long Start)> Oc = started.Select(((string Id, long Start) s) => (WF.v__dup154(s.Id), Start: s.Start)).ToHashSet();
			pr.RemoveWhere(((string App, long Start) c) => !Oc.Contains(c));
		}
	}
}
