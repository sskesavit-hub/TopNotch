using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;

namespace E;

public sealed class EH : IEquatable<EH>
{
	[CompilerGenerated]
	private  byte[] Dq;

	[CompilerGenerated]
	private  string Di;

	[CompilerGenerated]
	private Type QdD
	{
		[CompilerGenerated]
		get
		{
			return typeof(EH);
		}
	}

	public EH(byte[] P_0, string P_1)
	{
		Dq = P_0;
		Di = P_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public byte[] v()
	{
		return Dq;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(byte[] P_0)
	{
		Dq = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string R()
	{
		return Di;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(string P_0)
	{
		Di = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.SG());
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
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.SP());
		P_0.Append(v());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Hk());
		P_0.Append((object?)R());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(EH? P_0, EH? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(EH? P_0, EH? P_1)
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
		return (EqualityComparer<Type>.Default.GetHashCode(QdD) * -1521134295 + EqualityComparer<byte[]>.Default.GetHashCode(Dq)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Di);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as EH);
	}

	[CompilerGenerated]
	public bool Equals(EH? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && QdD == P_0.QdD && EqualityComparer<byte[]>.Default.Equals(Dq, P_0.Dq))
			{
				return EqualityComparer<string>.Default.Equals(Di, P_0.Di);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public EH Q()
	{
		return new EH(this);
	}

	[CompilerGenerated]
	private EH(EH P_0)
	{
		Dq = P_0.Dq;
		Di = P_0.Di;
	}

	[CompilerGenerated]
	public void o(out byte[] P_0, out string P_1)
	{
		P_0 = v();
		P_1 = R();
	}
}
public static class Eh
{
	[Serializable]
	[CompilerGenerated]
	private sealed class o
	{
		public static readonly o fG = new o();

		public static Func<char, bool> fP;

		internal bool o__dup315(char P_0)
		{
			bool flag = char.IsAsciiLetterOrDigit(P_0);
			if (!flag)
			{
				bool flag2 = ((P_0 == ' ' || P_0 == '-') ? true : false);
				flag = flag2;
			}
			return flag;
		}
	}

	private static readonly TimeSpan Fu = TimeSpan.FromDays(825);

	private static readonly TimeSpan FS = TimeSpan.FromDays(30);

	public static byte[] o__dup312(IPAddress P_0, string P_1, DateTimeOffset P_2)
	{
		using ECDsa key = ECDsa.Create(ECCurve.NamedCurves.nistP256);
		string text = new string(P_1.Where((char c) =>
		{
			bool flag = char.IsAsciiLetterOrDigit(c);
			if (!flag)
			{
				bool flag2 = ((c == ' ' || c == '-') ? true : false);
				flag = flag2;
			}
			return flag;
		}).ToArray());
		CertificateRequest certificateRequest = new CertificateRequest((AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.sk() + text).Trim(), key, HashAlgorithmName.SHA256);
		SubjectAlternativeNameBuilder subjectAlternativeNameBuilder = new SubjectAlternativeNameBuilder();
		subjectAlternativeNameBuilder.AddIpAddress(P_0);
		certificateRequest.CertificateExtensions.Add(subjectAlternativeNameBuilder.Build());
		certificateRequest.CertificateExtensions.Add(new X509BasicConstraintsExtension(certificateAuthority: false, hasPathLengthConstraint: false, 0, critical: true));
		certificateRequest.CertificateExtensions.Add(new X509KeyUsageExtension(X509KeyUsageFlags.DigitalSignature, critical: true));
		certificateRequest.CertificateExtensions.Add(new X509EnhancedKeyUsageExtension(new OidCollection
		{
			new Oid(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.sB())
		}, critical: false));
		using X509Certificate2 x509Certificate = certificateRequest.CreateSelfSigned(P_2.AddDays(-1.0), P_2 + Fu);
		return x509Certificate.Export(X509ContentType.Pfx);
	}

	public static X509Certificate2 o__dup313(byte[] P_0)
	{
		return X509CertificateLoader.LoadPkcs12(P_0, null, X509KeyStorageFlags.UserKeySet);
	}

	public static bool o__dup314(X509Certificate2 P_0, IPAddress P_1, DateTimeOffset P_2)
	{
		if (P_2 + FS >= P_0.NotAfter)
		{
			return false;
		}
		foreach (X509SubjectAlternativeNameExtension item in P_0.Extensions.OfType<X509SubjectAlternativeNameExtension>())
		{
			if (item.EnumerateIPAddresses().Contains(P_1))
			{
				return true;
			}
		}
		return false;
	}
}
