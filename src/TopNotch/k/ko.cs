using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using W;
using Z;

namespace k;

public sealed class ko : IEquatable<ko>
{
	[CompilerGenerated]
	private  string mp;

	[CompilerGenerated]
	private  string mg;

	[CompilerGenerated]
	private  bool ma;

	[CompilerGenerated]
	private  string me;

	[CompilerGenerated]
	private Type QOj
	{
		[CompilerGenerated]
		get
		{
			return typeof(ko);
		}
	}

	public ko(string P_0, string P_1, bool P_2, string P_3 = "")
	{
		mp = P_0;
		mg = P_1;
		ma = P_2;
		me = P_3;
		
	}

	[SpecialName]
	[CompilerGenerated]
	public string v()
	{
		return mp;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(string P_0)
	{
		mp = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string R()
	{
		return mg;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(string P_0)
	{
		mg = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool Q()
	{
		return ma;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(bool P_0)
	{
		ma = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string E()
	{
		return me;
	}

	[SpecialName]
	[CompilerGenerated]
	public void R(string P_0)
	{
		me = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.tn());
		stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.NI());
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
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.aj());
		P_0.Append((object?)v());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ni());
		P_0.Append((object?)R());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.tJ());
		P_0.Append(Q().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.tm());
		P_0.Append((object?)E());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(ko? P_0, ko? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(ko? P_0, ko? P_1)
	{
		if ((object)P_0 != P_1)
		{
			return P_0?.Equals(P_1) ?? false;
		}
		return true;
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (((EqualityComparer<Type>.Default.GetHashCode(QOj) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(mp)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(mg)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(ma)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(me);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as ko);
	}

	[CompilerGenerated]
	public bool Equals(ko? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && QOj == P_0.QOj && EqualityComparer<string>.Default.Equals(mp, P_0.mp) && EqualityComparer<string>.Default.Equals(mg, P_0.mg) && EqualityComparer<bool>.Default.Equals(ma, P_0.ma))
			{
				return EqualityComparer<string>.Default.Equals(me, P_0.me);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public ko W()
	{
		return new ko(this);
	}

	[CompilerGenerated]
	private ko(ko P_0)
	{
		mp = P_0.mp;
		mg = P_0.mg;
		ma = P_0.ma;
		me = P_0.me;
	}

	[CompilerGenerated]
	public void o(out string P_0, out string P_1, out bool P_2, out string P_3)
	{
		P_0 = v();
		P_1 = R();
		P_2 = Q();
		P_3 = E();
	}
}
internal static class kO
{
	[Serializable]
	[CompilerGenerated]
	private sealed class o
	{
		public static readonly o ROX = new o();

		public static Func<string, bool> ROZ;

		internal bool o__dup101239(string P_0)
		{
			if (!P_0.StartsWith(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vha(), StringComparison.Ordinal) && !P_0.StartsWith(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vhe(), StringComparison.Ordinal) && !P_0.StartsWith(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vht(), StringComparison.Ordinal) && !P_0.StartsWith(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vhw(), StringComparison.Ordinal) && !P_0.StartsWith(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vhf(), StringComparison.Ordinal))
			{
				return !P_0.StartsWith(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vhA(), StringComparison.Ordinal);
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class v
	{
		public DateTime RON;

		internal void o()
		{
			kO.o__dup101236(RON);
		}
	}

	private static readonly Regex voU = new Regex(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.dI(), RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

	[SpecialName]
	private static string o__dup101234()
	{
		return Path.Combine(ZP.vJG, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.dM());
	}

	public static void v__dup101237()
	{
		try
		{
			Directory.CreateDirectory(ZP.vJG);
			if (File.Exists(o__dup101234()))
			{
				DateTime RON = File.GetLastWriteTime(o__dup101234());
				Task.Run(() =>
				{
					o__dup101236(RON);
				});
			}
			File.WriteAllText(o__dup101234(), Environment.ProcessId.ToString());
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.dD() + ex.Message);
		}
	}

	public static bool o__dup101235(int P_0)
	{
		try
		{
			return File.Exists(o__dup101234()) && File.ReadAllText(o__dup101234()).Trim() == P_0.ToString(CultureInfo.InvariantCulture);
		}
		catch (Exception)
		{
			return false;
		}
	}

	public static void R()
	{
		try
		{
			File.Delete(o__dup101234());
		}
		catch (Exception)
		{
		}
	}

	private static void o__dup101236(DateTime P_0)
	{
		try
		{
			List<string> list = v__dup101238(P_0);
			string text;
			if (list.Count != 0)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(46, 3);
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.dF());
				defaultInterpolatedStringHandler.AppendFormatted(P_0, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.dx());
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.dp());
				defaultInterpolatedStringHandler.AppendFormatted(Environment.NewLine);
				defaultInterpolatedStringHandler.AppendFormatted(string.Join(Environment.NewLine, list));
				text = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			else
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(76, 1);
				defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.dF());
				defaultInterpolatedStringHandler2.AppendFormatted(P_0, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.dx());
				defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.dg());
				text = defaultInterpolatedStringHandler2.ToStringAndClear();
			}
			WA.o__dup100001(text);
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.da() + ex.Message);
		}
	}

	private static List<string> v__dup101238(DateTime P_0)
	{
		long value = (long)Math.Clamp((DateTime.Now - P_0).TotalMilliseconds + 60000.0, 60000.0, 604800000.0);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(170, 1);
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.de());
		defaultInterpolatedStringHandler.AppendFormatted(value);
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.dt());
		string text = defaultInterpolatedStringHandler.ToStringAndClear();
		using Process process = Process.Start(new ProcessStartInfo(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.dw(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.df() + text + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.dA())
		{
			RedirectStandardOutput = true,
			UseShellExecute = false,
			CreateNoWindow = true
		});
		if (process == null)
		{
			return new List<string>();
		}
		string text2 = process.StandardOutput.ReadToEnd();
		process.WaitForExit(10000);
		List<string> list = new List<string>();
		string[] array = text2.Split(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.dd(), StringSplitOptions.RemoveEmptyEntries);
		foreach (string text3 in array)
		{
			if (voU.IsMatch(text3))
			{
				IEnumerable<string> values = (from text4 in text3.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
					where !text4.StartsWith(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vha(), StringComparison.Ordinal) && !text4.StartsWith(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vhe(), StringComparison.Ordinal) && !text4.StartsWith(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vht(), StringComparison.Ordinal) && !text4.StartsWith(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vhw(), StringComparison.Ordinal) && !text4.StartsWith(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vhf(), StringComparison.Ordinal) && !text4.StartsWith(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vhA(), StringComparison.Ordinal)
					select text4).Take(18);
				list.Add(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Af() + string.Join(Environment.NewLine + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Af(), values));
				if (list.Count >= 3)
				{
					break;
				}
			}
		}
		return list;
	}

	public static string? Q()
	{
		try
		{
			string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(22, 1);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.dO());
			defaultInterpolatedStringHandler.AppendFormatted(DateTime.Now, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.dH());
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.dU());
			string text = Path.Combine(folderPath, defaultInterpolatedStringHandler.ToStringAndClear());
			if (File.Exists(text))
			{
				File.Delete(text);
			}
			using ZipArchive zipArchive = ZipFile.Open(text, ZipArchiveMode.Create);
			string[] array = new string[3]
			{
				ZP.v(),
				ZP.v() + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.NM(),
				Path.Combine(ZP.vJG, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.dc())
			};
			foreach (string path in array)
			{
				if (!File.Exists(path))
				{
					continue;
				}
				using FileStream fileStream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
				using Stream destination = zipArchive.CreateEntry(Path.GetFileName(path)).Open();
				fileStream.CopyTo(destination);
			}
			return text;
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.dh() + ex.Message);
			return null;
		}
	}
}
