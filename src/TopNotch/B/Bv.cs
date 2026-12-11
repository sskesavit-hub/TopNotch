using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Media;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using NAudio.CoreAudioApi;
using NAudio.Wave;
using W;

namespace B;

public sealed class Bv : IEquatable<Bv>
{
	[CompilerGenerated]
	private  BQ vWg;

	[CompilerGenerated]
	private  DateTimeOffset vWa;

	[CompilerGenerated]
	private readonly Action? vWe;

	[CompilerGenerated]
	private Type QHD
	{
		[CompilerGenerated]
		get
		{
			return typeof(Bv);
		}
	}

	public Action? QHF
	{
		[CompilerGenerated]
		get
		{
			return vWe;
		}
		[CompilerGenerated]
		init
		{
			vWe = value;
		}
	}

	public Bv(BQ P_0, DateTimeOffset P_1, Action? Action)
	{
		vWg = P_0;
		vWa = P_1;
		vWe = Action;
		
	}

	[SpecialName]
	[CompilerGenerated]
	public BQ v()
	{
		return vWg;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(BQ P_0)
	{
		vWg = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public DateTimeOffset R()
	{
		return vWa;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(DateTimeOffset P_0)
	{
		vWa = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.hq());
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
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.hi());
		P_0.Append(v());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.fb());
		P_0.Append(R().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.hb());
		P_0.Append(QHF);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(Bv? P_0, Bv? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(Bv? P_0, Bv? P_1)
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
		return ((EqualityComparer<Type>.Default.GetHashCode(QHD) * -1521134295 + EqualityComparer<BQ>.Default.GetHashCode(vWg)) * -1521134295 + EqualityComparer<DateTimeOffset>.Default.GetHashCode(vWa)) * -1521134295 + EqualityComparer<Action>.Default.GetHashCode(vWe);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as Bv);
	}

	[CompilerGenerated]
	public bool Equals(Bv? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && QHD == P_0.QHD && EqualityComparer<BQ>.Default.Equals(vWg, P_0.vWg) && EqualityComparer<DateTimeOffset>.Default.Equals(vWa, P_0.vWa))
			{
				return EqualityComparer<Action>.Default.Equals(vWe, P_0.vWe);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public Bv E()
	{
		return new Bv(this);
	}

	[CompilerGenerated]
	private Bv(Bv P_0)
	{
		vWg = P_0.vWg;
		vWa = P_0.vWa;
		vWe = P_0.vWe;
	}

	[CompilerGenerated]
	public void o(out BQ P_0, out DateTimeOffset P_1, out Action? Action)
	{
		P_0 = v();
		P_1 = R();
		Action = QHF;
	}
}
internal sealed class BV : IDisposable
{
	[CompilerGenerated]
	private static class o
	{
		public static Func<string, bool> RyS;
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class v
	{
		public static readonly v RyK = new v();

		public static EventHandler<WaveInEventArgs> RyV;

		public static Action Rys;

		internal void o(object? _, WaveInEventArgs P_1)
		{
		}

		internal void o()
		{
			try
			{
				string RyY = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Dn());
				string text = new string[3]
				{
					A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vST(),
					A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.tj(),
					A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vSq()
				}.Select((string P_0) => Path.Combine(RyY, P_0)).FirstOrDefault(File.Exists);
				if (text == null)
				{
					SystemSounds.Asterisk.Play();
					return;
				}
				using SoundPlayer soundPlayer = new SoundPlayer(text);
				soundPlayer.PlaySync();
			}
			catch (Exception ex)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vSi() + ex.Message);
			}
		}
	}

	[CompilerGenerated]
	private sealed class R
	{
		public string RyY;

		internal string o(string P_0)
		{
			return Path.Combine(RyY, P_0);
		}
	}

	private WasapiCapture? vlD;

	private MMDevice? vlF;

	[SpecialName]
	public bool o__dup101269()
	{
		return vlD != null;
	}

	public bool v__dup101270()
	{
		if (vlD != null)
		{
			return true;
		}
		try
		{
			using MMDeviceEnumerator mMDeviceEnumerator = new MMDeviceEnumerator();
			vlF = mMDeviceEnumerator.GetDefaultAudioEndpoint(DataFlow.Capture, Role.Communications);
			vlD = new WasapiCapture(vlF)
			{
				ShareMode = AudioClientShareMode.Shared
			};
			vlD.DataAvailable += delegate
			{
			};
			vlD.StartRecording();
			return true;
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.VE() + ex.Message);
			R__dup101271();
			return false;
		}
	}

	public void R__dup101271()
	{
		try
		{
			vlD?.StopRecording();
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.VW() + ex.Message);
		}
		vlD?.Dispose();
		vlD = null;
		vlF?.Dispose();
		vlF = null;
	}

	public static void Q()
	{
		Task.Run(() =>
		{
			try
			{
				string RyY = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Dn());
				string text = new string[3]
				{
					A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vST(),
					A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.tj(),
					A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vSq()
				}.Select((string P_0) => Path.Combine(RyY, P_0)).FirstOrDefault(File.Exists);
				if (text == null)
				{
					SystemSounds.Asterisk.Play();
					return;
				}
				using SoundPlayer soundPlayer = new SoundPlayer(text);
				soundPlayer.PlaySync();
			}
			catch (Exception ex)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vSi() + ex.Message);
			}
		});
	}

	public void Dispose()
	{
		R__dup101271();
	}
}
