using System;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using E;
using NotchPixel.Core.Agents;

namespace W;

internal static class WG
{
	[CompilerGenerated]
	private static class o
	{
		public static Func<AgentKind, bool> Rep;
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class v
	{
		public static readonly v Reg = new v();

		public static Func<string, bool> Rea;

		internal bool o(string P_0)
		{
			return Directory.Exists(Path.Combine(WG.o__dup100041(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.tg(), P_0));
		}
	}

	[CompilerGenerated]
	private sealed class R
	{
		public AgentKind Ree;

		internal string? o(string P_0)
		{
			return Ree switch
			{
				AgentKind.Claude => Eq.Q__dup483(P_0), 
				AgentKind.Codex => Eq.E(P_0), 
				AgentKind.Antigravity => Eq.v__dup478(P_0), 
				_ => Eq.X(P_0), 
			};
		}
	}

	[CompilerGenerated]
	private sealed class Q
	{
		public AgentKind Ret;

		public int Rew;

		internal string? o(string P_0)
		{
			return Ret switch
			{
				AgentKind.Claude => Eq.o__dup467(P_0, Rew), 
				AgentKind.Codex => Eq.v__dup476(P_0, Rew), 
				AgentKind.Antigravity => Eq.R__dup481(P_0, Rew), 
				_ => Eq.Q__dup484(P_0, Rew), 
			};
		}
	}

	private static volatile bool mB;

	public static string o__dup100040(AgentKind P_0)
	{
		return P_0 switch
		{
			AgentKind.Claude => Path.Combine(o__dup100042(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.tC(), Path.Combine(o__dup100041(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.tM())), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.tD()), 
			AgentKind.Codex => Path.Combine(o__dup100042(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.tF(), Path.Combine(o__dup100041(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.tx())), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.tp()), 
			AgentKind.Antigravity => Path.Combine(o__dup100041(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.tg(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ta(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.tp()), 
			AgentKind.Custom => A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), 
			_ => Path.Combine(o__dup100042(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.te(), Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.tt())), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.tw()), 
		};
	}

	[SpecialName]
	private static string o__dup100041()
	{
		return Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
	}

	private static string o__dup100042(string P_0, string P_1)
	{
		string environmentVariable = Environment.GetEnvironmentVariable(P_0);
		if (environmentVariable == null || environmentVariable.Length <= 0)
		{
			return P_1;
		}
		return Environment.ExpandEnvironmentVariables(environmentVariable);
	}

	public static bool v__dup100046(AgentKind P_0)
	{
		return P_0 switch
		{
			AgentKind.Custom => false, 
			AgentKind.Antigravity => new string[3]
			{
				A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ta(),
				A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.tf(),
				A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.tA()
			}.Any((string path) => Directory.Exists(Path.Combine(o__dup100041(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.tg(), path))), 
			_ => Directory.Exists(Path.GetDirectoryName(o__dup100040(P_0))), 
		};
	}

	public static bool R__dup100048(AgentKind P_0)
	{
		try
		{
			string text = o__dup100040(P_0);
			if (text.Length == 0 || !File.Exists(text))
			{
				return false;
			}
			string text2 = File.ReadAllText(text);
			return P_0 switch
			{
				AgentKind.Claude => Eq.W(text2), 
				AgentKind.Codex => Eq.k(text2), 
				AgentKind.Antigravity => Eq.R__dup482(text2), 
				_ => Eq.Z(text2), 
			};
		}
		catch (Exception ex)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(16, 2);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.td());
			defaultInterpolatedStringHandler.AppendFormatted(P_0);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Z());
			defaultInterpolatedStringHandler.AppendFormatted(ex.Message);
			WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
			return false;
		}
	}

	public static bool v__dup100047()
	{
		return mB;
	}

	public static void R__dup100049()
	{
		mB = Enum.GetValues<AgentKind>().Any(R__dup100048);
	}

	public static (bool Ok, string Message) o__dup100043(AgentKind P_0, int P_1)
	{
		if (!v__dup100046(P_0))
		{
			return (Ok: false, Message: E(P_0));
		}
		return o__dup100045(P_0, (string text) => P_0 switch
		{
			AgentKind.Claude => Eq.o__dup467(text, P_1), 
			AgentKind.Codex => Eq.v__dup476(text, P_1), 
			AgentKind.Antigravity => Eq.R__dup481(text, P_1), 
			_ => Eq.Q__dup484(text, P_1), 
		}, P_1);
	}

	public static (bool Ok, string Message) Q__dup100050(AgentKind P_0)
	{
		string text = o__dup100040(P_0);
		if (text == null || text.Length <= 0 || !File.Exists(text))
		{
			return (Ok: true, Message: A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
		}
		return o__dup100045(P_0, (string text2) => P_0 switch
		{
			AgentKind.Claude => Eq.Q__dup483(text2), 
			AgentKind.Codex => Eq.E(text2), 
			AgentKind.Antigravity => Eq.v__dup478(text2), 
			_ => Eq.X(text2), 
		});
	}

	public static void o__dup100044(int P_0)
	{
		AgentKind[] values = Enum.GetValues<AgentKind>();
		foreach (AgentKind agentKind in values)
		{
			if (R__dup100048(agentKind))
			{
				o__dup100043(agentKind, P_0);
			}
		}
	}

	private static (bool Ok, string Message) o__dup100045(AgentKind P_0, Func<string, string?> edit, int P_2 = 0)
	{
		string text = o__dup100040(P_0);
		try
		{
			string text2 = (File.Exists(text) ? File.ReadAllText(text) : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
			string text3 = edit(text2);
			if (text3 == null)
			{
				return (Ok: false, Message: A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.tO() + Eq.o__dup463(P_2, P_0) + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.tH());
			}
			if (text3 == text2)
			{
				return (Ok: true, Message: A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
			}
			string text4 = text + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.tU();
			if (File.Exists(text) && !File.Exists(text4))
			{
				File.Copy(text, text4);
			}
			string directoryName = Path.GetDirectoryName(text);
			if (directoryName != null && directoryName.Length > 0)
			{
				Directory.CreateDirectory(directoryName);
			}
			string text5 = text + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.tc();
			File.WriteAllText(text5, text3);
			File.Move(text5, text, overwrite: true);
			R__dup100049();
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(24, 2);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.td());
			defaultInterpolatedStringHandler.AppendFormatted(P_0);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Z());
			defaultInterpolatedStringHandler.AppendFormatted(text);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.th());
			WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
			return (Ok: true, Message: A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
		}
		catch (Exception ex) when ((ex is IOException || ex is UnauthorizedAccessException || ex is JsonException) ? true : false)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(16, 2);
			defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.td());
			defaultInterpolatedStringHandler2.AppendFormatted(P_0);
			defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Z());
			defaultInterpolatedStringHandler2.AppendFormatted(ex.Message);
			WA.o__dup100001(defaultInterpolatedStringHandler2.ToStringAndClear());
			return (Ok: false, Message: (ex is JsonException) ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.tu() : (A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.tI() + ex.Message));
		}
	}

	private static string E(AgentKind P_0)
	{
		return P_0 switch
		{
			AgentKind.Claude => A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.tS(), 
			AgentKind.Codex => A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.tK(), 
			AgentKind.Antigravity => A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.tV(), 
			_ => A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ts(), 
		};
	}
}
