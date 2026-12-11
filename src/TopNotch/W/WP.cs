using System;
using System.IO;
using System.Media;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;

namespace W;

internal static class WP
{
	[CompilerGenerated]
	private sealed class o
	{
		public string Ref;

		public CancellationToken ReA;

		public int Red;

		internal async Task? o__dup100259()
		{
			try
			{
				for (int i = 0; i < Red; i++)
				{
					if (ReA.IsCancellationRequested)
					{
						break;
					}
					WP.o__dup100256(Ref, ReA);
					if (i < Red - 1)
					{
						await Task.Delay(ml, ReA);
					}
				}
			}
			catch (OperationCanceledException)
			{
			}
			catch (Exception ex2)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vri() + ex2.Message);
			}
		}
	}

	public const string mX = "repeat";

	public const string mZ = "once";

	public const string mN = "off";

	private static readonly TimeSpan ml = TimeSpan.FromSeconds(15L);

	private const int mC = 5;

	private static readonly string[] mM = new string[5]
	{
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.tT(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.tq(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ti(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.tb(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.tj()
	};

	private static readonly object mD = new object();

	private static CancellationTokenSource? mF;

	private static SoundPlayer? mx;

	public static void o__dup100254(string P_0)
	{
		o__dup100255();
		if (P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.tY())
		{
			return;
		}
		int Red = ((P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.tL()) ? 1 : 5);
		CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
		CancellationToken ReA = cancellationTokenSource.Token;
		lock (mD)
		{
			mF = cancellationTokenSource;
		}
		string Ref = v();
		Task.Run(async () =>
		{
			try
			{
				for (int i = 0; i < Red; i++)
				{
					if (ReA.IsCancellationRequested)
					{
						break;
					}
					o__dup100256(Ref, ReA);
					if (i < Red - 1)
					{
						await Task.Delay(ml, ReA);
					}
				}
			}
			catch (OperationCanceledException)
			{
			}
			catch (Exception ex2)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vri() + ex2.Message);
			}
		});
	}

	public static void o__dup100255()
	{
		lock (mD)
		{
			mF?.Cancel();
			mF?.Dispose();
			mF = null;
			try
			{
				mx?.Stop();
			}
			catch (Exception ex)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ty() + ex.Message);
			}
			mx?.Dispose();
			mx = null;
		}
	}

	private static void o__dup100256(string? P_0, CancellationToken P_1)
	{
		try
		{
			if (P_0 == null)
			{
				SystemSounds.Exclamation.Play();
				return;
			}
			SoundPlayer soundPlayer = new SoundPlayer(P_0);
			soundPlayer.Load();
			lock (mD)
			{
				if (P_1.IsCancellationRequested)
				{
					soundPlayer.Dispose();
					return;
				}
				mx?.Dispose();
				mx = soundPlayer;
				soundPlayer.Play();
			}
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.tr() + ex.Message);
			try
			{
				SystemSounds.Exclamation.Play();
			}
			catch
			{
			}
		}
	}

	private static string? v()
	{
		try
		{
			string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Dn());
			string[] array = mM;
			foreach (string path2 in array)
			{
				string text = Path.Combine(path, path2);
				if (File.Exists(text))
				{
					return text;
				}
			}
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.tr() + ex.Message);
		}
		return null;
	}
}
