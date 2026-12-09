using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;
using NotchPixel.Core.Deck;
using Q;

namespace E;

public sealed class Eo
{
	[CompilerGenerated]
	private sealed class o
	{
		public DateTimeOffset fd;

		internal bool o__dup408(QP P_0)
		{
			return P_0.X() <= fd;
		}

		internal bool v(QP P_0)
		{
			return P_0.X() > fd;
		}
	}

	[CompilerGenerated]
	private sealed class v
	{
		public int fO;

		internal bool o(QP P_0, int P_1)
		{
			return P_1 != fO;
		}
	}

	[CompilerGenerated]
	private sealed class R
	{
		public Ev fH;

		internal bool o(QP P_0)
		{
			return P_0.v() == fH.v__dup559();
		}
	}

	[CompilerGenerated]
	private sealed class Q
	{
		public string fU;

		internal bool o(QP P_0)
		{
			return P_0.v() == fU;
		}

		internal bool v(QP P_0)
		{
			return P_0.v() != fU;
		}
	}

	public const int Cg = 8;

	public static readonly Eo Ca = new Eo(Array.Empty<QP>());

	private readonly QP[] Ce;

	private Eo(QP[] P_0)
	{
		Ce = P_0;
	}

	[SpecialName]
	public IReadOnlyList<QP> o__dup402()
	{
		return Ce;
	}

	[SpecialName]
	public int v__dup407()
	{
		return Ce.Length;
	}

	public Eo o__dup403(Ev P_0, DateTimeOffset P_1)
	{
		if (P_0.Z())
		{
			return o__dup404(P_0.v__dup559());
		}
		QP qP = new QP(P_0.v__dup559(), P_0.R(), P_0.Q(), P_0.E(), P_0.W(), P_0.k(), P_1, P_1.AddSeconds(P_0.B()));
		int num = Array.FindIndex(Ce, (QP qP2) => qP2.v() == P_0.v__dup559());
		if (num >= 0)
		{
			QP[] array = (QP[])Ce.Clone();
			array[num] = qP;
			return new Eo(array);
		}
		QP[] array2 = ((Ce.Length < 8) ? Ce : o__dup406(Ce));
		int num2 = 0;
		QP[] array3 = new QP[1 + array2.Length];
		ReadOnlySpan<QP> readOnlySpan = new ReadOnlySpan<QP>(array2);
		readOnlySpan.CopyTo(new Span<QP>(array3).Slice(num2, readOnlySpan.Length));
		num2 += readOnlySpan.Length;
		array3[num2] = qP;
		return new Eo(array3);
	}

	public Eo o__dup404(string P_0)
	{
		if (Array.FindIndex(Ce, (QP qP) => qP.v() == P_0) < 0)
		{
			return this;
		}
		return new Eo(Ce.Where((QP qP) => qP.v() != P_0).ToArray());
	}

	public Eo o__dup405(DateTimeOffset P_0)
	{
		if (!Ce.Any((QP qP) => qP.X() <= P_0))
		{
			return this;
		}
		return new Eo(Ce.Where((QP qP) => qP.X() > P_0).ToArray());
	}

	private static QP[] o__dup406(QP[] P_0)
	{
		int fO = 0;
		for (int i = 1; i < P_0.Length; i++)
		{
			if (P_0[i].B() < P_0[fO].B())
			{
				fO = i;
			}
		}
		return P_0.Where((QP qP, int num) => num != fO).ToArray();
	}
}
public sealed class EO
{
	private sealed class o : Exception
	{
		public o(string P_0)
			: base(P_0)
		{
		}
	}

	private sealed record Reply<T>(bool Success, T Data, string? Error)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.jB());
			stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.j());
			if (PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool PrintMembers(StringBuilder builder)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			builder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.jX());
			builder.Append(Success.ToString());
			builder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.jZ());
			builder.Append(Data);
			builder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.pk());
			builder.Append((object?)Error);
			return true;
		}
	}

	[CompilerGenerated]
	private sealed class R
	{
		public string fn;

		internal bool o(DeckAction P_0)
		{
			return P_0.Id == fn;
		}
	}

	[CompilerGenerated]
	private sealed class Q
	{
		public string fJ;

		internal bool o(DeckAppChoice P_0)
		{
			return P_0.Id == fJ;
		}
	}

	[CompilerGenerated]
	private sealed class E
	{
		public string fm;

		internal bool o(DeckAction P_0)
		{
			return P_0.Id == fm;
		}
	}

	public const int DA = 4096;

	public const int Dd = 2000;

	public const int DO = 50;

	public const int DH = 500;

	public const int DU = 10;

	public const string Dc = "Content-Security-Policy: default-src 'self'; img-src 'self' blob:; base-uri 'none'; form-action 'none'; frame-ancestors 'none'\r\nX-Content-Type-Options: nosniff\r\nReferrer-Policy: no-referrer\r\n";

	private static readonly HashSet<string> Dh = new HashSet<string>(StringComparer.Ordinal)
	{
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.SJ(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Sm(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Sz()
	};

	private static readonly JsonSerializerOptions DI = new JsonSerializerOptions
	{
		PropertyNamingPolicy = JsonNamingPolicy.CamelCase
	};

	private static readonly JsonDocumentOptions Du = new JsonDocumentOptions
	{
		MaxDepth = 8
	};

	private readonly ES DS;

	private readonly EV DK;

	private readonly Func<IReadOnlySet<string>> DV;

	private readonly Func<string, EH?> Ds;

	private readonly Func<DateTimeOffset> DY;

	private readonly EI DL;

	private readonly Dictionary<string, (DateTimeOffset Window, int Count)> Dy = new Dictionary<string, (DateTimeOffset, int)>(StringComparer.Ordinal);

	[CompilerGenerated]
	private Action? Dr;

	[CompilerGenerated]
	private Action<string, Exception>? DT;

	public Action<string, Exception>? QdM
	{
		[CompilerGenerated]
		get
		{
			return DT;
		}
		[CompilerGenerated]
		set
		{
			DT = value;
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup490(Action? P_0)
	{
		Action action = Dr;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref Dr, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(Action? P_0)
	{
		Action action = Dr;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref Dr, value, action2);
		}
		while ((object)action != action2);
	}

	public EO(ES P_0, EV P_1, Func<IReadOnlySet<string>> P_2, Func<string, EH?> files, Func<DateTimeOffset> P_4, Func<TimeSpan, Action, IDisposable> P_5)
	{
		DS = P_0;
		DK = P_1;
		DV = P_2;
		Ds = files;
		DY = P_4;
		DL = new EI(P_0.Q, P_5);
	}

	public void v()
	{
		DL.v();
	}

	public Ed o__dup491(EA P_0)
	{
		if (!DV().Contains(P_0.Q()))
		{
			return o__dup500(403, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.He());
		}
		string text = P_0.v();
		if (!(text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.HZ()))
		{
			if (text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.HN())
			{
				return R__dup502(P_0);
			}
			return o__dup500(405, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.uS());
		}
		return v(P_0);
	}

	private Ed v(EA P_0)
	{
		if (!P_0.R().StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.uK(), StringComparison.Ordinal))
		{
			return Q__dup507(P_0.R());
		}
		if (!Q__dup506(P_0))
		{
			return o__dup500(401, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ha());
		}
		string text = P_0.R();
		if (!(text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.uV()))
		{
			if (!(text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.us()))
			{
				if (!(text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.uY()))
				{
					if (text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.uL())
					{
						return o__dup499(new
						{
							choices = DS.W()
						});
					}
					if (P_0.R().StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ur(), StringComparison.Ordinal))
					{
						return o__dup498(DS.W(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.uT() + P_0.R().Substring(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ur().Length)), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.uq());
					}
					if (P_0.R().StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ui(), StringComparison.Ordinal))
					{
						return o__dup498(DS.k(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ub() + P_0.R().Substring(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ui().Length)), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.uq());
					}
					return o__dup500(404, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.uj());
				}
				return o__dup498(DS.E(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.uy());
			}
			return o__dup499(DS.Q());
		}
		string pc = DS.o();
		string accent = DS.v();
		IReadOnlyList<DeckAction> readOnlyList = DS.R();
		IReadOnlyList<DeckAction> readOnlyList2 = Ec.o__dup173();
		int num = 0;
		DeckAction[] array = new DeckAction[readOnlyList.Count + readOnlyList2.Count];
		foreach (DeckAction item in readOnlyList)
		{
			array[num] = item;
			num++;
		}
		foreach (DeckAction item2 in readOnlyList2)
		{
			array[num] = item2;
			num++;
		}
		return o__dup499(new
		{
			pc = pc,
			accent = accent,
			actions = (IEnumerable<DeckAction>)new _003C_003Ez__ReadOnlyArray<DeckAction>(array)
		});
	}

	private Ed R__dup502(EA P_0)
	{
		if (P_0.k().Length > 4096)
		{
			return o__dup500(413, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.un());
		}
		if (!P_0.R().StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.uJ(), StringComparison.Ordinal) && !Q__dup506(P_0))
		{
			return o__dup500(401, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ha());
		}
		if (!o__dup497(P_0.E()))
		{
			return o__dup500(415, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.um());
		}
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(P_0.k(), Du);
			if (jsonDocument.RootElement.ValueKind != JsonValueKind.Object)
			{
				return o__dup500(400, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.uz());
			}
			JsonElement rootElement = jsonDocument.RootElement;
			string text = P_0.R();
			Ed result;
			if (text != null)
			{
				switch (text.Length)
				{
				case 9:
					break;
				case 11:
					goto IL_017a;
				case 14:
					goto IL_01f5;
				case 10:
					goto IL_023d;
				case 13:
					goto IL_0255;
				case 16:
					goto IL_026d;
				default:
					goto IL_0383;
				}
				switch (text[5])
				{
				case 'p':
					break;
				case 't':
					goto IL_01c5;
				case 's':
					goto IL_01dd;
				default:
					goto IL_0383;
				}
				if (text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.uJ())
				{
					result = o__dup492(rootElement, P_0);
					goto IL_0396;
				}
			}
			goto IL_0383;
			IL_01f5:
			if (!(text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.So()))
			{
				goto IL_0383;
			}
			result = o__dup493(rootElement);
			goto IL_0396;
			IL_017a:
			char c = text[5];
			if (c != 'a')
			{
				if (c != 'v' || !(text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.SR()))
				{
					goto IL_0383;
				}
				result = o__dup494(rootElement, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Sk(), DS.o);
			}
			else
			{
				if (!(text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Sv()))
				{
					goto IL_0383;
				}
				result = v(rootElement);
			}
			goto IL_0396;
			IL_0255:
			if (!(text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.SE()))
			{
				goto IL_0383;
			}
			result = R__dup503(rootElement);
			goto IL_0396;
			IL_023d:
			if (!(text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.SQ()))
			{
				goto IL_0383;
			}
			result = E__dup508(rootElement);
			goto IL_0396;
			IL_026d:
			if (!(text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.SW()))
			{
				goto IL_0383;
			}
			result = Q__dup505(rootElement);
			goto IL_0396;
			IL_01dd:
			if (!(text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.uP()))
			{
				goto IL_0383;
			}
			result = o__dup494(rootElement, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.SB(), DS.v);
			goto IL_0396;
			IL_0383:
			result = o__dup500(404, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.uj());
			goto IL_0396;
			IL_01c5:
			if (!(text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.uG()))
			{
				goto IL_0383;
			}
			result = W(rootElement);
			goto IL_0396;
			IL_0396:
			return result;
		}
		catch (JsonException)
		{
			return o__dup500(400, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.SX());
		}
		catch (Eu eu)
		{
			return o__dup500(409, eu.Message);
		}
		catch (o o2)
		{
			return o__dup500(400, o2.Message);
		}
		catch (Exception ex2) when (!(ex2 is OutOfMemoryException))
		{
			QdM?.Invoke(P_0.R(), ex2);
			return o__dup500(500, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.SZ());
		}
	}

	private Ed o__dup492(JsonElement P_0, EA P_1)
	{
		if (!v(P_1.B()))
		{
			return o__dup500(429, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.SN());
		}
		string text = o__dup495(P_0, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.dL());
		if (text == null)
		{
			return o__dup500(400, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Sl());
		}
		string text2 = DK.o__dup615(text, R__dup504(P_1.X()), P_1.B());
		if (text2 != null)
		{
			return o__dup499(new
			{
				ticket = text2,
				pc = DS.o()
			});
		}
		return o__dup500(403, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.SC());
	}

	private Ed o__dup493(JsonElement P_0)
	{
		string text = o__dup495(P_0, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.SM());
		if (text == null)
		{
			return o__dup500(400, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.SD());
		}
		EK eK = DK.o__dup617(text);
		return o__dup499(new
		{
			state = eK.o().ToString().ToLowerInvariant(),
			token = eK.v()
		});
	}

	private Ed v(JsonElement P_0)
	{
		string fn = o__dup495(P_0, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.kH());
		if (fn == null)
		{
			return o__dup500(400, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.SF());
		}
		if (!Ec.o__dup173().Concat(DS.R()).Any((DeckAction deckAction) => deckAction.Id == fn))
		{
			return o__dup500(404, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Sx());
		}
		DS.o(fn);
		return o__dup499<object>(null);
	}

	private Ed R__dup503(JsonElement P_0)
	{
		string fJ = o__dup495(P_0, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.kH());
		if (fJ == null)
		{
			return o__dup500(400, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.SF());
		}
		if (!DS.W().Any((DeckAppChoice deckAppChoice) => deckAppChoice.Id == fJ))
		{
			return o__dup500(404, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Sp());
		}
		if (DS.R().Count >= 48)
		{
			return o__dup500(400, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Sg());
		}
		DS.B(fJ);
		return o__dup499<object>(null);
	}

	private Ed Q__dup505(JsonElement P_0)
	{
		string fm = o__dup495(P_0, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.kH());
		if (fm == null)
		{
			return o__dup500(400, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.SF());
		}
		if (!DS.R().Any((DeckAction deckAction) => deckAction.Id == fm))
		{
			return o__dup500(404, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Sp());
		}
		DS.X(fm);
		return o__dup499<object>(null);
	}

	private Ed E__dup508(JsonElement P_0)
	{
		string text = o__dup495(P_0, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Uq());
		if (!(text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Sa()))
		{
			if (!(text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Se()))
			{
				if (!(text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.St()))
				{
					if (!(text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Sw()))
					{
						if (!(text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Sf()))
						{
							return o__dup500(400, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.SH());
						}
						DS.o(o__dup496(v(P_0, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.SO()), 50));
					}
					else
					{
						string text2 = k(P_0);
						DS.Q(text2);
						DL.v(text2);
					}
				}
				else
				{
					string text3 = k(P_0);
					DS.R(text3);
					DL.o__dup416(text3);
				}
			}
			else
			{
				DS.v(k(P_0));
			}
		}
		else
		{
			DS.o(o__dup496(v(P_0, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.SA()), 2000), o__dup496(v(P_0, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Sd()), 2000));
			DL.o__dup417();
		}
		return o__dup499<object>(null);
	}

	private Ed W(JsonElement P_0)
	{
		string text = o__dup495(P_0, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.dF());
		bool flag = text == null;
		if (!flag)
		{
			int length = text.Length;
			bool flag2 = ((length < 1 || length > 500) ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(29, 1);
			defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.SU());
			defaultInterpolatedStringHandler.AppendFormatted(500);
			defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Sc());
			return o__dup500(400, defaultInterpolatedStringHandler.ToStringAndClear());
		}
		DS.E(text);
		return o__dup499<object>(null);
	}

	private Ed o__dup494(JsonElement P_0, string P_1, Action<double> P_2)
	{
		if (!P_0.TryGetProperty(P_1, out var value) || value.ValueKind != JsonValueKind.Number)
		{
			return o__dup500(400, P_1 + AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Sh());
		}
		double num = value.GetDouble();
		bool flag = double.IsNaN(num);
		if (!flag)
		{
			bool flag2 = ((num < 0.0 || num > 1.0) ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			return o__dup500(400, P_1 + AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.SI());
		}
		P_2(num);
		return o__dup499<object>(null);
	}

	private static string? o__dup495(JsonElement P_0, string P_1)
	{
		if (!P_0.TryGetProperty(P_1, out var value) || value.ValueKind != JsonValueKind.String)
		{
			return null;
		}
		try
		{
			return value.GetString();
		}
		catch (InvalidOperationException)
		{
			return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ();
		}
	}

	private static int v(JsonElement P_0, string P_1)
	{
		if (!P_0.TryGetProperty(P_1, out var value) || value.ValueKind != JsonValueKind.Number || !value.TryGetInt32(out var value2))
		{
			throw new o(P_1 + AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Su());
		}
		return value2;
	}

	private static string k(JsonElement P_0)
	{
		string text = o__dup495(P_0, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.SS());
		if (text == null || !Dh.Contains(text))
		{
			throw new o(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.SK());
		}
		return text;
	}

	private static int o__dup496(int P_0, int P_1)
	{
		return Math.Clamp(P_0, -P_1, P_1);
	}

	private static bool o__dup497(string P_0)
	{
		return P_0.Split(';')[0].Trim().Equals(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.SV(), StringComparison.OrdinalIgnoreCase);
	}

	private bool Q__dup506(EA P_0)
	{
		if (!P_0.W().StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ss(), StringComparison.Ordinal))
		{
			return false;
		}
		if ((object)DK.v__dup621(P_0.W().Substring(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ss().Length)) == null)
		{
			return false;
		}
		Dr?.Invoke();
		return true;
	}

	private bool v(string P_0)
	{
		DateTimeOffset dateTimeOffset = DY();
		lock (Dy)
		{
			if (Dy.Count > 256)
			{
				Dy.Clear();
			}
			var (dateTimeOffset2, num) = Dy.GetValueOrDefault(P_0);
			if (dateTimeOffset - dateTimeOffset2 >= TimeSpan.FromMinutes(1L))
			{
				num = 0;
				dateTimeOffset2 = dateTimeOffset;
			}
			Dy[P_0] = (dateTimeOffset2, num + 1);
			return num < 10;
		}
	}

	public static string R__dup504(string P_0)
	{
		if (!P_0.Contains(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.SY(), StringComparison.Ordinal))
		{
			if (!P_0.Contains(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.SL(), StringComparison.Ordinal))
			{
				if (!P_0.Contains(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Sy(), StringComparison.Ordinal))
				{
					return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Sr();
				}
				return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ST();
			}
			return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.SL();
		}
		if (!P_0.Contains(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Sq(), StringComparison.Ordinal))
		{
			return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Si();
		}
		return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.SY();
	}

	private Ed Q__dup507(string P_0)
	{
		string arg = ((P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ac()) ? AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Sb() : P_0.Substring(1));
		EH eH = Ds(arg);
		if ((object)eH == null)
		{
			return o__dup500(404, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.uj());
		}
		return new Ed(200, eH.R(), eH.v(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Sj());
	}

	private static Ed o__dup498(byte[]? bytes, string P_1)
	{
		if (bytes != null)
		{
			return new Ed(200, P_1, bytes, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Sn());
		}
		return o__dup500(404, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.uj());
	}

	private static Ed o__dup499<T>(T P_0)
	{
		return o__dup501(200, new Reply<T>(Success: true, P_0, null));
	}

	private static Ed o__dup500(int P_0, string P_1)
	{
		return o__dup501(P_0, new Reply<object>(Success: false, null, P_1));
	}

	private static Ed o__dup501<T>(int P_0, Reply<T> P_1)
	{
		return new Ed(P_0, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.SV(), JsonSerializer.SerializeToUtf8Bytes(P_1, DI), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Sn());
	}
}
