using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using B;
using NAudio.CoreAudioApi;
using NAudio.CoreAudioApi.Interfaces;
using Q;
using R;
using W;

namespace k;

[ComImport]
[Guid("5B0D3235-4DBA-4D44-865E-8F1D0E4FD04D")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface kM
{
	unsafe void o(out byte* P_0, out uint P_1);
}
public sealed class km : IMMNotificationClient, IDisposable
{
	private sealed class o : IAudioSessionEventsHandler, IDisposable
	{
		private readonly AudioSessionControl RIW;

		private readonly Action RIk;

		public o(AudioSessionControl P_0, Action P_1)
		{
			RIW = P_0;
			RIk = P_1;
			try
			{
				RIW.RegisterEventClient(this);
			}
			catch
			{
				kE.o(RIW, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vIT());
				throw;
			}
		}

		public void OnStateChanged(AudioSessionState P_0)
		{
			RIk();
		}

		public void OnSessionDisconnected(AudioSessionDisconnectReason P_0)
		{
			RIk();
		}

		public void OnVolumeChanged(float P_0, bool P_1)
		{
		}

		public void OnDisplayNameChanged(string P_0)
		{
		}

		public void OnIconPathChanged(string P_0)
		{
		}

		public void OnChannelVolumeChanged(uint P_0, nint P_1, uint P_2)
		{
		}

		public void OnGroupingParamChanged(ref Guid P_0)
		{
		}

		public void Dispose()
		{
			kE.o(RIW, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vIT());
		}
	}

	[CompilerGenerated]
	private sealed class v
	{
		public string RIB;

		internal bool o(string P_0)
		{
			return WF.v__dup154(P_0) == WF.v__dup154(RIB);
		}
	}

	private readonly object vEA = new object();

	private readonly List<o> vEd = new List<o>();

	private readonly List<(MMDevice Device, AudioSessionManager Sessions)> vEO = new List<(MMDevice, AudioSessionManager)>();

	private MMDeviceEnumerator? vEH;

	private MMDevice? vEU;

	private volatile bool vEc;

	private int vEh;

	private int vEI;

	private Qo vEu = Qo.Xn;

	private bool vES;

	[CompilerGenerated]
	private kJ vEK = kJ.vEf;

	[CompilerGenerated]
	private Action? vEV;

	[CompilerGenerated]
	private Action? vEs;

	[CompilerGenerated]
	private Action? vEY;

	[CompilerGenerated]
	private Action<Qo>? vEL;

	[CompilerGenerated]
	private IReadOnlyList<string> vEy = Array.Empty<string>();

	private IReadOnlyCollection<string> vEr = Array.Empty<string>();

	private static readonly string[] vET = new string[23]
	{
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.hW(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.hk(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.hB(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.hX(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.hZ(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.hN(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.hl(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.hC(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.hM(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.hD(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.hF(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.hx(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.hp(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.hg(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ha(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.he(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ht(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.hw(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.hf(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.hA(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.hd(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.hO(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.hH()
	};

	[SpecialName]
	[CompilerGenerated]
	public kJ o__dup101251()
	{
		return vEK;
	}

	[SpecialName]
	[CompilerGenerated]
	private void o__dup101252(kJ P_0)
	{
		vEK = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup101253(Action? P_0)
	{
		Action action = vEV;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref vEV, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void v__dup101265(Action? P_0)
	{
		Action action = vEV;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref vEV, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void R(Action? P_0)
	{
		Action action = vEs;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref vEs, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void Q(Action? P_0)
	{
		Action action = vEs;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref vEs, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void E(Action? P_0)
	{
		Action action = vEY;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref vEY, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void W(Action? P_0)
	{
		Action action = vEY;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref vEY, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup101254(Action<Qo>? value)
	{
		Action<Qo> action = vEL;
		Action<Qo> action2;
		do
		{
			action2 = action;
			Action<Qo> value2 = (Action<Qo>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange(ref vEL, value2, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void v__dup101266(Action<Qo>? value)
	{
		Action<Qo> action = vEL;
		Action<Qo> action2;
		do
		{
			action2 = action;
			Action<Qo> value2 = (Action<Qo>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange(ref vEL, value2, action2);
		}
		while ((object)action != action2);
	}

	public void o__dup101255(Qo P_0)
	{
		vEu = P_0;
		try
		{
			vEH = new MMDeviceEnumerator();
			vEH.RegisterEndpointNotificationCallback(this);
			R();
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.cx() + ex.Message);
		}
	}

	public void v__dup101267()
	{
		if (!vEc)
		{
			R();
		}
	}

	private void R()
	{
		lock (vEA)
		{
			if (vEc)
			{
				return;
			}
			M();
			vES = false;
			try
			{
				vEU = vEH?.GetDefaultAudioEndpoint(DataFlow.Capture, Role.Communications);
				if (vEU == null)
				{
					o__dup101252(kJ.vEf);
					return;
				}
				vEU.AudioEndpointVolume.OnVolumeNotification += o__dup101263;
				foreach (MMDevice item in vEH.EnumerateAudioEndPoints(DataFlow.Capture, DeviceState.Active))
				{
					try
					{
						AudioSessionManager audioSessionManager = item.AudioSessionManager;
						audioSessionManager.OnSessionCreated += o__dup101264;
						vEO.Add((item, audioSessionManager));
					}
					catch (Exception ex)
					{
						WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.cp() + item.FriendlyName + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.cg() + ex.Message);
						item.Dispose();
					}
				}
				Q();
				W();
			}
			catch (Exception ex2)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ca() + ex2.Message);
				o__dup101252(kJ.vEf);
				return;
			}
		}
		X();
	}

	private void Q()
	{
		foreach (o item2 in vEd)
		{
			item2.Dispose();
		}
		vEd.Clear();
		foreach (var item3 in vEO)
		{
			AudioSessionManager item = item3.Sessions;
			try
			{
				item.RefreshSessions();
				SessionCollection sessions = item.Sessions;
				for (int i = 0; i < sessions.Count; i++)
				{
					try
					{
						vEd.Add(new o(sessions[i], C));
					}
					catch (Exception ex)
					{
						WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ce() + ex.Message);
					}
				}
			}
			catch (Exception ex2)
			{
				o__dup101256(ex2);
			}
		}
	}

	private void o__dup101256(Exception P_0)
	{
		if (!vES)
		{
			vES = true;
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ct() + P_0.Message);
		}
	}

	private List<RG> E()
	{
		List<RG> list = new List<RG>();
		if (vEH == null)
		{
			return list;
		}
		foreach (MMDevice item in vEH.EnumerateAudioEndPoints(DataFlow.Capture, DeviceState.Active))
		{
			using (item)
			{
				try
				{
					list.Add(new RG(item.ID, item.AudioEndpointVolume.Mute));
				}
				catch (Exception ex)
				{
					o__dup101256(ex);
				}
			}
		}
		return list;
	}

	private void v__dup101268(Qo P_0)
	{
		if ((object)P_0 != vEu)
		{
			vEu = P_0;
			vEL?.Invoke(P_0);
		}
	}

	private void o__dup101257(RP P_0)
	{
		if (vEH != null && (P_0.R().Count > 0 || P_0.Q().Count > 0))
		{
			foreach (MMDevice item in vEH.EnumerateAudioEndPoints(DataFlow.Capture, DeviceState.Active))
			{
				using (item)
				{
					try
					{
						if (P_0.R().Contains(item.ID, StringComparer.OrdinalIgnoreCase))
						{
							item.AudioEndpointVolume.Mute = true;
						}
						else if (P_0.Q().Contains(item.ID, StringComparer.OrdinalIgnoreCase))
						{
							item.AudioEndpointVolume.Mute = false;
						}
					}
					catch (Exception ex)
					{
						WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.cw() + item.FriendlyName + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.cf() + ex.Message);
					}
				}
			}
		}
		v__dup101268(P_0.v());
	}

	private void W()
	{
		if (vEU != null)
		{
			try
			{
				v__dup101268(vEu.o__dup383(vEU.ID, vEU.AudioEndpointVolume.Mute));
			}
			catch (Exception ex)
			{
				o__dup101256(ex);
			}
		}
		RP rP = vEu.o__dup382(E());
		foreach (string item in rP.Q())
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RV() + item + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.cA());
		}
		foreach (string item2 in rP.R())
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RV() + item2 + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.cd());
		}
		o__dup101257(rP);
	}

	public void k()
	{
		if (vEc || Interlocked.Exchange(ref vEh, 0) == 0)
		{
			return;
		}
		if (Interlocked.Exchange(ref vEI, 0) == 1)
		{
			lock (vEA)
			{
				try
				{
					Q();
				}
				catch (Exception ex)
				{
					WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.cO() + ex.Message);
				}
			}
		}
		X();
	}

	[SpecialName]
	[CompilerGenerated]
	public IReadOnlyList<string> B()
	{
		return vEy;
	}

	[SpecialName]
	[CompilerGenerated]
	private void o__dup101258(IReadOnlyList<string> P_0)
	{
		vEy = P_0;
	}

	public void o__dup101259(IReadOnlyCollection<string> P_0)
	{
		if (!vEr.SequenceEqual(P_0, StringComparer.OrdinalIgnoreCase))
		{
			vEr = P_0;
			Interlocked.Exchange(ref vEh, 1);
			k();
		}
	}

	private void X()
	{
		List<string> list = new List<string>();
		kJ kJ2;
		lock (vEA)
		{
			if (vEc || vEU == null)
			{
				return;
			}
			try
			{
				List<string> list2 = new List<string>();
				foreach (var item2 in vEO)
				{
					AudioSessionManager item = item2.Sessions;
					o__dup101260(item, list, list2);
				}
				int num = WF.o__dup149(list, vEr);
				bool flag;
				try
				{
					flag = vEU.AudioEndpointVolume.Mute;
					v__dup101268(vEu.o__dup383(vEU.ID, flag));
				}
				catch (Exception ex)
				{
					o__dup101256(ex);
					flag = vEu.v__dup378();
				}
				kJ2 = new kJ(num >= 0, flag, true, (num >= 0) ? o__dup101262(list2[num]) : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
			}
			catch (Exception ex2)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.cH() + ex2.Message);
				return;
			}
		}
		bool flag2 = !list.SequenceEqual(B(), StringComparer.OrdinalIgnoreCase);
		if (!(kJ2 == o__dup101251()) || flag2)
		{
			o__dup101252(kJ2);
			if (flag2)
			{
				o__dup101258(list);
			}
			vEV?.Invoke();
		}
	}

	private void o__dup101260(AudioSessionManager P_0, List<string> P_1, List<string> P_2)
	{
		try
		{
			P_0.RefreshSessions();
			SessionCollection sessions = P_0.Sessions;
			for (int i = 0; i < sessions.Count; i++)
			{
				using AudioSessionControl audioSessionControl = sessions[i];
				if (audioSessionControl.State != AudioSessionState.AudioSessionStateActive || audioSessionControl.GetProcessID == (uint)Environment.ProcessId)
				{
					continue;
				}
				string text = o__dup101261(audioSessionControl);
				if (!vET.Contains(text, StringComparer.OrdinalIgnoreCase))
				{
					string RIB = BO.o((int)audioSessionControl.GetProcessID, text);
					if (!P_1.Any((string text2) => WF.v__dup154(text2) == WF.v__dup154(RIB)))
					{
						P_1.Add(RIB);
						P_2.Add(text);
					}
				}
			}
		}
		catch (Exception ex)
		{
			o__dup101256(ex);
		}
	}

	private static string o__dup101261(AudioSessionControl P_0)
	{
		try
		{
			int getProcessID = (int)P_0.GetProcessID;
			if (getProcessID == 0)
			{
				return A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
			}
			using Process process = Process.GetProcessById(getProcessID);
			return process.ProcessName;
		}
		catch (Exception)
		{
			return A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
		}
	}

	private static string o__dup101262(string P_0)
	{
		string text = P_0.ToLowerInvariant();
		if (text != null)
		{
			switch (text.Length)
			{
			case 7:
				switch (text[0])
				{
				case 'd':
					break;
				case 'c':
					goto IL_01ea;
				case 'f':
					goto IL_0202;
				case 'v':
					goto IL_021a;
				default:
					goto end_IL_0027;
				}
				if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.cU()))
				{
					break;
				}
				goto IL_03a8;
			case 13:
			{
				char c = text[0];
				if (c != 'd')
				{
					if (c != 'w' || !(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.cK()))
					{
						break;
					}
					goto IL_03ee;
				}
				if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.cS()))
				{
					break;
				}
				goto IL_03a8;
			}
			case 8:
			{
				char c = text[0];
				if (c != 'm')
				{
					if (c != 't')
					{
						if (c != 'w' || !(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.cs()))
						{
							break;
						}
						goto IL_03ee;
					}
					if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.cY()))
					{
						break;
					}
					return A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.hv();
				}
				if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.cV()))
				{
					break;
				}
				goto IL_03b6;
			}
			case 5:
			{
				char c = text[1];
				if ((uint)c <= 107u)
				{
					if (c != 'e')
					{
						if (c != 'k' || !(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.cr()))
						{
							break;
						}
						return A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.cP();
					}
					if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.cL()))
					{
						break;
					}
					goto IL_03b6;
				}
				if (c != 'l')
				{
					if (c != 'p')
					{
						if (c != 'r' || !(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.cT()))
						{
							break;
						}
					}
					else if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.cq()))
					{
						break;
					}
					goto IL_0418;
				}
				if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.cy()))
				{
					break;
				}
				return A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.cG();
			}
			case 6:
			{
				char c = text[0];
				if (c != 'c')
				{
					if (c != 'm')
					{
						if (c != 's' || !(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.cb()))
						{
							break;
						}
						return A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.hR();
					}
					if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.cn()))
					{
						break;
					}
				}
				else if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.cj()))
				{
					break;
				}
				goto IL_0418;
			}
			case 10:
				if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.cu()))
				{
					break;
				}
				goto IL_03a8;
			case 4:
				if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ci()))
				{
					break;
				}
				goto IL_03c4;
			case 0:
				{
					return A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
				}
				IL_03b6:
				return A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.cm();
				IL_03c4:
				return A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.cz();
				IL_01ea:
				if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.cc()))
				{
					break;
				}
				goto IL_03c4;
				IL_0418:
				return A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.hQ();
				IL_03a8:
				return A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.cJ();
				IL_03ee:
				return A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ho();
				IL_0202:
				if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ch()))
				{
					break;
				}
				goto IL_0418;
				IL_021a:
				if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.cI()))
				{
					break;
				}
				goto IL_0418;
				end_IL_0027:
				break;
			}
		}
		return char.ToUpperInvariant(P_0[0]) + P_0.Substring(1);
	}

	public bool Z()
	{
		bool result;
		lock (vEA)
		{
			try
			{
				if (vEU == null || vEH == null)
				{
					return false;
				}
				bool flag = vEu.v__dup378();
				string text = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
				try
				{
					text = vEU.ID;
					flag = vEU.AudioEndpointVolume.Mute;
				}
				catch (Exception ex)
				{
					o__dup101256(ex);
				}
				result = !flag;
				o__dup101257(vEu.o__dup381(flag, text, E()));
			}
			catch (Exception ex2)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.hE() + ex2.Message);
				return false;
			}
		}
		Interlocked.Exchange(ref vEh, 1);
		X();
		return result;
	}

	[SpecialName]
	public bool N()
	{
		return o__dup101251().v();
	}

	public float l()
	{
		lock (vEA)
		{
			if (vEc || vEU == null)
			{
				return 0f;
			}
			try
			{
				return vEU.AudioMeterInformation.MasterPeakValue;
			}
			catch (Exception)
			{
				return 0f;
			}
		}
	}

	private void C()
	{
		if (!vEc)
		{
			Interlocked.Exchange(ref vEh, 1);
			vEs?.Invoke();
		}
	}

	private void o__dup101263(AudioVolumeNotificationData P_0)
	{
		if (P_0.Muted != o__dup101251().v())
		{
			C();
		}
	}

	private void o__dup101264(object? sender, IAudioSessionControl P_1)
	{
		Interlocked.Exchange(ref vEI, 1);
		C();
	}

	public void OnDefaultDeviceChanged(DataFlow P_0, Role P_1, string P_2)
	{
		if (P_0 == DataFlow.Capture && P_1 == Role.Communications && !vEc)
		{
			vEY?.Invoke();
		}
	}

	public void OnDeviceStateChanged(string P_0, DeviceState P_1)
	{
		if (!vEc)
		{
			vEY?.Invoke();
		}
	}

	public void OnDeviceAdded(string P_0)
	{
		if (!vEc)
		{
			vEY?.Invoke();
		}
	}

	public void OnDeviceRemoved(string P_0)
	{
		if (!vEc)
		{
			vEY?.Invoke();
		}
	}

	public void OnPropertyValueChanged(string P_0, PropertyKey P_1)
	{
	}

	private void M()
	{
		foreach (o item in vEd)
		{
			item.Dispose();
		}
		vEd.Clear();
		foreach (var (mMDevice, audioSessionManager) in vEO)
		{
			try
			{
				audioSessionManager.OnSessionCreated -= o__dup101264;
				mMDevice.Dispose();
			}
			catch
			{
			}
		}
		vEO.Clear();
		try
		{
			if (vEU != null)
			{
				vEU.AudioEndpointVolume.OnVolumeNotification -= o__dup101263;
				vEU.Dispose();
			}
		}
		catch
		{
		}
		vEU = null;
	}

	public void Dispose()
	{
		if (vEc)
		{
			return;
		}
		vEc = true;
		lock (vEA)
		{
			try
			{
				M();
				vEH?.UnregisterEndpointNotificationCallback(this);
				vEH?.Dispose();
			}
			catch
			{
			}
			vEH = null;
		}
	}
}
