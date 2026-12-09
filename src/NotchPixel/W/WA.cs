using System;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Channels;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using Z;

namespace W;

internal static class WA
{
	[Serializable]
	[CompilerGenerated]
	private sealed class o
	{
		public static readonly o RkJ = new o();

		public static WaitCallback Rkm;

		internal void o__dup100006(object? _, EventArgs P_1)
		{
			WA.o__dup100002();
		}

		internal void o__dup100007(object? P_0)
		{
			v();
		}
	}

	private static readonly object sZ;

	private static readonly string sN;

	private const long sl = 2097152L;

	private const int sC = 50;

	private const int sM = 2048;

	private static readonly Channel<string> sD;

	private static int sF;

	private static int sx;

	private static StreamWriter? sp;

	private static int sg;

	static WA()
	{
		sZ = new object();
		sN = ZP.v();
		sD = Channel.CreateBounded<string>(new BoundedChannelOptions(2048)
		{
			FullMode = BoundedChannelFullMode.DropWrite,
			SingleReader = true
		});
		sg = 50;
		AppDomain.CurrentDomain.ProcessExit += delegate
		{
			o__dup100002();
		};
	}

	public static void o__dup100001(string P_0)
	{
		string text = DateTime.Now.ToString(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.NZ(), CultureInfo.InvariantCulture) + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.N() + P_0;
		if (P_0.StartsWith(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.NN(), StringComparison.Ordinal))
		{
			v(text);
		}
		else if (!sD.Writer.TryWrite(text))
		{
			Interlocked.Increment(ref sx);
		}
		else if (Interlocked.CompareExchange(ref sF, 1, 0) == 0)
		{
			ThreadPool.UnsafeQueueUserWorkItem(delegate
			{
				v();
			}, null);
		}
	}

	private static void v(string P_0)
	{
		try
		{
			lock (sZ)
			{
				R();
				Q()?.WriteLine(P_0);
				sp?.Flush();
				if (sp?.BaseStream is FileStream fileStream)
				{
					fileStream.Flush(flushToDisk: true);
				}
			}
		}
		catch
		{
		}
	}

	public static void o__dup100002()
	{
		try
		{
			lock (sZ)
			{
				R();
				if (sp?.BaseStream is FileStream fileStream)
				{
					fileStream.Flush(flushToDisk: true);
				}
			}
		}
		catch
		{
		}
	}

	private static void v()
	{
		string item;
		do
		{
			try
			{
				lock (sZ)
				{
					R();
				}
			}
			catch
			{
			}
			Volatile.Write(ref sF, 0);
		}
		while (sD.Reader.TryPeek(out item) && Interlocked.CompareExchange(ref sF, 1, 0) == 0);
	}

	private static void R()
	{
		bool flag = false;
		string item;
		while (sD.Reader.TryRead(out item))
		{
			StreamWriter streamWriter = Q();
			if (streamWriter != null)
			{
				int num = Interlocked.Exchange(ref sx, 0);
				if (num > 0)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(38, 1);
					defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Nl());
					defaultInterpolatedStringHandler.AppendFormatted(num);
					defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.NC());
					streamWriter.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
				}
				streamWriter.WriteLine(item);
				flag = true;
				if (++sg >= 50)
				{
					sg = 0;
					E();
				}
			}
		}
		if (flag)
		{
			sp?.Flush();
		}
	}

	private static StreamWriter? Q()
	{
		if (sp != null)
		{
			return sp;
		}
		try
		{
			Directory.CreateDirectory(Path.GetDirectoryName(sN));
			sp = new StreamWriter(new FileStream(sN, FileMode.Append, FileAccess.Write, FileShare.ReadWrite | FileShare.Delete), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false))
			{
				AutoFlush = false
			};
		}
		catch (Exception ex) when ((ex is IOException || ex is UnauthorizedAccessException) ? true : false)
		{
			sp = null;
		}
		return sp;
	}

	private static void E()
	{
		if (sp == null)
		{
			return;
		}
		sp.Flush();
		if (sp.BaseStream.Length <= 2097152)
		{
			return;
		}
		sp.Dispose();
		sp = null;
		try
		{
			File.Move(sN, sN + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.NM(), overwrite: true);
		}
		catch (Exception ex) when ((ex is IOException || ex is UnauthorizedAccessException) ? true : false)
		{
			try
			{
				using (FileStream fileStream = new FileStream(sN, FileMode.Open, FileAccess.Write, FileShare.ReadWrite | FileShare.Delete))
				{
					fileStream.SetLength(0L);
				}
				Q()?.WriteLine(DateTime.Now.ToString(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.NZ(), CultureInfo.InvariantCulture) + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ND() + ex.Message + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.NF());
			}
			catch (Exception ex2) when ((ex2 is IOException || ex2 is UnauthorizedAccessException) ? true : false)
			{
			}
		}
	}
}
