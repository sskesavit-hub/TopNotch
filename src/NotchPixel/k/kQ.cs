using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using NAudio.CoreAudioApi;
using NAudio.CoreAudioApi.Interfaces;
using W;

namespace k;

public sealed class kQ : IMMNotificationClient, IDisposable
{
	private readonly object mO = new object();

	private MMDeviceEnumerator? mH;

	private MMDevice? mU;

	private bool mc;

	[CompilerGenerated]
	private kR mh = new kR(0f, false);

	[CompilerGenerated]
	private Action? mI;

	[CompilerGenerated]
	private Action? mu;

	[SpecialName]
	[CompilerGenerated]
	public kR o()
	{
		return mh;
	}

	[SpecialName]
	[CompilerGenerated]
	private void o(kR P_0)
	{
		mh = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(Action? P_0)
	{
		Action action = mI;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref mI, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(Action? P_0)
	{
		Action action = mI;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref mI, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void R(Action? P_0)
	{
		Action action = mu;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref mu, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void Q(Action? P_0)
	{
		Action action = mu;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref mu, value, action2);
		}
		while ((object)action != action2);
	}

	public void v()
	{
		try
		{
			mH = new MMDeviceEnumerator();
			mH.RegisterEndpointNotificationCallback(this);
			Q();
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wQ() + ex.Message);
		}
	}

	public void R()
	{
		if (!mc)
		{
			Q();
		}
	}

	private void Q()
	{
		lock (mO)
		{
			try
			{
				if (mU != null)
				{
					mU.AudioEndpointVolume.OnVolumeNotification -= o;
					mU.Dispose();
					mU = null;
				}
				mU = mH?.GetDefaultAudioEndpoint(DataFlow.Render, Role.Multimedia);
				if (mU != null)
				{
					AudioEndpointVolume audioEndpointVolume = mU.AudioEndpointVolume;
					audioEndpointVolume.OnVolumeNotification += o;
					o(new kR(audioEndpointVolume.MasterVolumeLevelScalar, audioEndpointVolume.Mute));
				}
			}
			catch (Exception ex)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wE() + ex.Message);
				o(new kR(0f, true));
			}
		}
	}

	private void o(AudioVolumeNotificationData P_0)
	{
		o(new kR(P_0.MasterVolume, P_0.Muted));
		mI?.Invoke();
	}

	public float E()
	{
		lock (mO)
		{
			try
			{
				return mU?.AudioMeterInformation.MasterPeakValue ?? 0f;
			}
			catch (Exception)
			{
				return 0f;
			}
		}
	}

	public void o(float P_0)
	{
		lock (mO)
		{
			try
			{
				if (mU != null)
				{
					mU.AudioEndpointVolume.MasterVolumeLevelScalar = Math.Clamp(P_0, 0f, 1f);
				}
			}
			catch (Exception ex)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wW() + ex.Message);
			}
		}
	}

	public void W()
	{
		lock (mO)
		{
			try
			{
				if (mU != null)
				{
					mU.AudioEndpointVolume.Mute = !mU.AudioEndpointVolume.Mute;
				}
			}
			catch (Exception ex)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wk() + ex.Message);
			}
		}
	}

	public void OnDefaultDeviceChanged(DataFlow P_0, Role P_1, string P_2)
	{
		if (P_0 == DataFlow.Render && P_1 == Role.Multimedia && !mc)
		{
			mu?.Invoke();
		}
	}

	public void OnDeviceStateChanged(string P_0, DeviceState P_1)
	{
	}

	public void OnDeviceAdded(string P_0)
	{
	}

	public void OnDeviceRemoved(string P_0)
	{
	}

	public void OnPropertyValueChanged(string P_0, PropertyKey P_1)
	{
	}

	public void Dispose()
	{
		if (mc)
		{
			return;
		}
		mc = true;
		lock (mO)
		{
			try
			{
				if (mU != null)
				{
					mU.AudioEndpointVolume.OnVolumeNotification -= o;
					mU.Dispose();
				}
				mH?.UnregisterEndpointNotificationCallback(this);
				mH?.Dispose();
			}
			catch
			{
			}
		}
	}
}
internal sealed class kq : IEquatable<kq>
{
	[CompilerGenerated]
	private  kj vQB;

	[CompilerGenerated]
	private  ki.o vQX;

	[CompilerGenerated]
	private  bool vQZ;

	[CompilerGenerated]
	private  bool vQN;

	[CompilerGenerated]
	private Type QHN
	{
		[CompilerGenerated]
		get
		{
			return typeof(kq);
		}
	}

	public kq(kj P_0, ki.o P_1, bool P_2, bool P_3 = true)
	{
		vQB = P_0;
		vQX = P_1;
		vQZ = P_2;
		vQN = P_3;
		
	}

	[SpecialName]
	[CompilerGenerated]
	public kj v()
	{
		return vQB;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(kj P_0)
	{
		vQB = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public ki.o R()
	{
		return vQX;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(ki.o P_0)
	{
		vQX = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool Q()
	{
		return vQZ;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(bool P_0)
	{
		vQZ = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool E()
	{
		return vQN;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(bool P_0)
	{
		vQN = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.UW());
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
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Uk());
		P_0.Append(v());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.UB());
		P_0.Append(R());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.UX());
		P_0.Append(Q().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.UZ());
		P_0.Append(E().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(kq? P_0, kq? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(kq? P_0, kq? P_1)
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
		return (((EqualityComparer<Type>.Default.GetHashCode(QHN) * -1521134295 + EqualityComparer<kj>.Default.GetHashCode(vQB)) * -1521134295 + EqualityComparer<ki.o>.Default.GetHashCode(vQX)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(vQZ)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(vQN);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as kq);
	}

	[CompilerGenerated]
	public bool Equals(kq? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && QHN == P_0.QHN && EqualityComparer<kj>.Default.Equals(vQB, P_0.vQB) && EqualityComparer<ki.o>.Default.Equals(vQX, P_0.vQX) && EqualityComparer<bool>.Default.Equals(vQZ, P_0.vQZ))
			{
				return EqualityComparer<bool>.Default.Equals(vQN, P_0.vQN);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public kq W()
	{
		return new kq(this);
	}

	[CompilerGenerated]
	private kq(kq P_0)
	{
		vQB = P_0.vQB;
		vQX = P_0.vQX;
		vQZ = P_0.vQZ;
		vQN = P_0.vQN;
	}

	[CompilerGenerated]
	public void o(out kj P_0, out ki.o P_1, out bool P_2, out bool P_3)
	{
		P_0 = v();
		P_1 = R();
		P_2 = Q();
		P_3 = E();
	}
}
