using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using NotchPixel.Core.Integrations;
using NotchPixel.Services;
using W;
using Windows.Networking.Connectivity;

namespace k;

public  struct kp(ChatPlatform P_0, string P_1, ChatStatus P_2, string P_3 = "") : IEquatable<kp>
{
	[CompilerGenerated]
	private  ChatPlatform Gr = P_0;

	[CompilerGenerated]
	private  string GT = P_1;

	[CompilerGenerated]
	private  ChatStatus Gq = P_2;

	[CompilerGenerated]
	private  string Gi = P_3;

	[SpecialName]
	[CompilerGenerated]
	public ChatPlatform o()
	{
		return Gr;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(ChatPlatform P_0)
	{
		Gr = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string v()
	{
		return GT;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(string P_0)
	{
		GT = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public ChatStatus R()
	{
		return Gq;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(ChatStatus P_0)
	{
		Gq = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string Q()
	{
		return Gi;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(string P_0)
	{
		Gi = P_0;
	}

	public static kp v(ChatPlatform P_0)
	{
		return new kp(P_0, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), ChatStatus.Off, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.fM());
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
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.fD());
		P_0.Append(o().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.fF());
		P_0.Append((object?)v());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.fx());
		P_0.Append(R().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.fp());
		P_0.Append((object?)Q());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(kp P_0, kp P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(kp P_0, kp P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return ((EqualityComparer<ChatPlatform>.Default.GetHashCode(Gr) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(GT)) * -1521134295 + EqualityComparer<ChatStatus>.Default.GetHashCode(Gq)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Gi);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is kp)
		{
			return Equals((kp)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(kp P_0)
	{
		if (EqualityComparer<ChatPlatform>.Default.Equals(Gr, P_0.Gr) && EqualityComparer<string>.Default.Equals(GT, P_0.GT) && EqualityComparer<ChatStatus>.Default.Equals(Gq, P_0.Gq))
		{
			return EqualityComparer<string>.Default.Equals(Gi, P_0.Gi);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out ChatPlatform P_0, out string P_1, out ChatStatus P_2, out string P_3)
	{
		P_0 = o();
		P_1 = v();
		P_2 = R();
		P_3 = Q();
	}
}
internal sealed class kP : IDisposable
{
	private const int vWB = 6;

	private const int vWX = 71;

	private static readonly TimeSpan vWZ = TimeSpan.FromSeconds(30L);

	private readonly Timer vWN;

	private volatile object vWl = new kG(NetworkKind.None, 0);

	[CompilerGenerated]
	private Action? vWC;

	[SpecialName]
	[CompilerGenerated]
	public void o(Action? P_0)
	{
		Action action = vWC;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref vWC, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(Action? P_0)
	{
		Action action = vWC;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref vWC, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	public kG o()
	{
		return (kG)vWl;
	}

	public kP()
	{
		vWN = new Timer(delegate
		{
			v();
		}, null, TimeSpan.Zero, vWZ);
		NetworkInformation.NetworkStatusChanged += o;
	}

	private void o(object P_0)
	{
		v();
	}

	private void v()
	{
		kG kG2;
		try
		{
			kG2 = R();
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.hs() + ex.Message);
			return;
		}
		if (!(kG2 == o()))
		{
			vWl = kG2;
			vWC?.Invoke();
		}
	}

	private static kG R()
	{
		ConnectionProfile internetConnectionProfile = NetworkInformation.GetInternetConnectionProfile();
		if ((object)internetConnectionProfile == null || internetConnectionProfile.GetNetworkConnectivityLevel() == NetworkConnectivityLevel.None)
		{
			return new kG(NetworkKind.None, 0);
		}
		if (internetConnectionProfile.IsWlanConnectionProfile)
		{
			return new kG(NetworkKind.Wifi, internetConnectionProfile.GetSignalBars().GetValueOrDefault());
		}
		return internetConnectionProfile.NetworkAdapter?.IanaInterfaceType switch
		{
			6u => new kG(NetworkKind.Ethernet, 0), 
			71u => new kG(NetworkKind.Wifi, internetConnectionProfile.GetSignalBars().GetValueOrDefault()), 
			_ => new kG(NetworkKind.Other, 0), 
		};
	}

	public void Dispose()
	{
		NetworkInformation.NetworkStatusChanged -= o;
		vWN.Dispose();
	}

	[CompilerGenerated]
	private void v(object? P_0)
	{
		v();
	}
}
