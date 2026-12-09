using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;

namespace Q;

public  struct QN(float P_0, float P_1, float P_2, float P_3) : IEquatable<QN>
{
	[CompilerGenerated]
	private  float Ze = P_0;

	[CompilerGenerated]
	private  float Zt = P_1;

	[CompilerGenerated]
	private  float Zw = P_2;

	[CompilerGenerated]
	private  float Zf = P_3;

	[SpecialName]
	[CompilerGenerated]
	public float o()
	{
		return Ze;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(float P_0)
	{
		Ze = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public float v()
	{
		return Zt;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(float P_0)
	{
		Zt = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public float R()
	{
		return Zw;
	}

	[SpecialName]
	[CompilerGenerated]
	public void R(float P_0)
	{
		Zw = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public float Q()
	{
		return Zf;
	}

	[SpecialName]
	[CompilerGenerated]
	public void Q(float P_0)
	{
		Zf = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.fM());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Wu());
		P_0.Append(o().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.fD());
		P_0.Append(v().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.fF());
		P_0.Append(R().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.fx());
		P_0.Append(Q().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(QN P_0, QN P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(QN P_0, QN P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return ((EqualityComparer<float>.Default.GetHashCode(Ze) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(Zt)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(Zw)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(Zf);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is QN)
		{
			return Equals((QN)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(QN P_0)
	{
		if (EqualityComparer<float>.Default.Equals(Ze, P_0.Ze) && EqualityComparer<float>.Default.Equals(Zt, P_0.Zt) && EqualityComparer<float>.Default.Equals(Zw, P_0.Zw))
		{
			return EqualityComparer<float>.Default.Equals(Zf, P_0.Zf);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out float P_0, out float P_1, out float P_2, out float P_3)
	{
		P_0 = o();
		P_1 = v();
		P_2 = R();
		P_3 = Q();
	}
}
public static class Qn
{
	public  struct o(string? P_0, string? P_1) : IEquatable<o>
	{
		[CompilerGenerated]
		private  string? fN = P_0;

		[CompilerGenerated]
		private  string? fl = P_1;

		[SpecialName]
		[CompilerGenerated]
		public string? o__dup486()
		{
			return fN;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o__dup487(string? P_0)
		{
			fN = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public string? v()
		{
			return fl;
		}

		[SpecialName]
		[CompilerGenerated]
		public void v(string? P_0)
		{
			fl = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.by());
			stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.j());
			if (o__dup488(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool o__dup488(StringBuilder P_0)
		{
			P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.br());
			P_0.Append((object?)o__dup486());
			P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.bT());
			P_0.Append((object?)v());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(o P_0, o P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(o P_0, o P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return EqualityComparer<string>.Default.GetHashCode(fN) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(fl);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is o)
			{
				return Equals((o)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(o P_0)
		{
			if (EqualityComparer<string>.Default.Equals(fN, P_0.fN))
			{
				return EqualityComparer<string>.Default.Equals(fl, P_0.fl);
			}
			return false;
		}

		[CompilerGenerated]
		public void o__dup489(out string? P_0, out string? P_1)
		{
			P_0 = o__dup486();
			P_1 = v();
		}
	}

	public const int lJ = 68;

	public static string o__dup455(string P_0, string P_1, string P_2)
	{
		string text = Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(P_0 + P_1)));
		return Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(text + P_2)));
	}

	public static string o__dup456(string? authentication)
	{
		string value = ((authentication == null) ? AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ() : (AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.UV() + authentication + AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Us()));
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(51, 2);
		defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.UY());
		defaultInterpolatedStringHandler.AppendFormatted(68);
		defaultInterpolatedStringHandler.AppendFormatted(value);
		defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.UL());
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}

	public static string o__dup457(string P_0, string P_1)
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(46, 2);
		defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Uy());
		defaultInterpolatedStringHandler.AppendFormatted(P_0);
		defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ur());
		defaultInterpolatedStringHandler.AppendFormatted(P_1);
		defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.UT());
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}

	public static o? v(string P_0)
	{
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(P_0);
			JsonElement rootElement = jsonDocument.RootElement;
			if (rootElement.GetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Uq()).GetInt32() != 0)
			{
				return null;
			}
			if (!rootElement.GetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.kM()).TryGetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ui(), out var value))
			{
				return new o(null, null);
			}
			return new o(value.GetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ub()).GetString(), value.GetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Uj()).GetString());
		}
		catch (JsonException)
		{
			return null;
		}
	}

	public static bool R(string P_0)
	{
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(P_0);
			return jsonDocument.RootElement.GetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Uq()).GetInt32() == 2;
		}
		catch (JsonException)
		{
			return false;
		}
	}

	public static Qj o__dup458(Qj P_0, string P_1, double P_2)
	{
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(P_1);
			JsonElement rootElement = jsonDocument.RootElement;
			int @int = rootElement.GetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Uq()).GetInt32();
			JsonElement property = rootElement.GetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.kM());
			return @int switch
			{
				5 => o__dup459(P_0, property, P_2), 
				7 => v(P_0, property, P_2), 
				_ => P_0, 
			};
		}
		catch (Exception ex) when ((ex is JsonException || ex is KeyNotFoundException || ex is InvalidOperationException) ? true : false)
		{
			return P_0;
		}
	}

	private static Qj o__dup459(Qj P_0, JsonElement P_1, double P_2)
	{
		string text = P_1.GetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Un()).GetString();
		JsonElement property = P_1.GetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.UJ());
		Qj result;
		if (!(text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Um()))
		{
			if (!(text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Uz()))
			{
				if (text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.UG())
				{
					result = P_0;
					result.o(property.GetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.co()).GetString() ?? AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ());
					return result;
				}
				return P_0;
			}
			bool boolean = property.GetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.UP()).GetBoolean();
			result = P_0;
			result.R(boolean);
			result.v((boolean && !P_0.R()) ? P_2 : P_0.E());
			return result;
		}
		bool boolean2 = property.GetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.UP()).GetBoolean();
		result = P_0;
		result.v(boolean2);
		result.o((boolean2 && !P_0.v()) ? P_2 : P_0.Q());
		return result;
	}

	private static Qj v(Qj P_0, JsonElement P_1, double P_2)
	{
		if (!P_1.TryGetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.cv(), out var value))
		{
			return P_0;
		}
		string text = P_1.GetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.cR()).GetString();
		Qj result;
		if (!(text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.cQ()))
		{
			if (!(text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.cE()))
			{
				if (text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.cW())
				{
					result = P_0;
					result.o(value.GetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.cB()).GetString() ?? AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ());
					return result;
				}
				return P_0;
			}
			bool boolean = value.GetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.UP()).GetBoolean();
			double num = P_2 - value.GetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ck()).GetDouble() / 1000.0;
			result = P_0;
			result.R(boolean);
			result.v(boolean ? num : P_0.E());
			return result;
		}
		bool boolean2 = value.GetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.UP()).GetBoolean();
		double num2 = P_2 - value.GetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ck()).GetDouble() / 1000.0;
		result = P_0;
		result.v(boolean2);
		result.o(boolean2 ? num2 : P_0.Q());
		return result;
	}
}
