using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using E;
using SkiaSharp;
using W;
using Windows.Foundation;
using Windows.Storage.Streams;
using Windows.UI.Notifications;
using Z;
using k;

namespace B;

public  struct BD(bool P_0, int P_1, bool P_2, bool P_3, int P_4 = -1) : IEquatable<BD>
{
	[CompilerGenerated]
	private  bool vBT = P_0;

	[CompilerGenerated]
	private  int vBq = P_1;

	[CompilerGenerated]
	private  bool vBi = P_2;

	[CompilerGenerated]
	private  bool vBb = P_3;

	[CompilerGenerated]
	private  int vBj = P_4;

	[SpecialName]
	[CompilerGenerated]
	public bool o()
	{
		return vBT;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(bool P_0)
	{
		vBT = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int v()
	{
		return vBq;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(int P_0)
	{
		vBq = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool R()
	{
		return vBi;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(bool P_0)
	{
		vBi = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool Q()
	{
		return vBb;
	}

	[SpecialName]
	[CompilerGenerated]
	public void R(bool P_0)
	{
		vBb = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int E()
	{
		return vBj;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(int P_0)
	{
		vBj = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Sc());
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
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Sh());
		P_0.Append(o().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wx());
		P_0.Append(v().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.SI());
		P_0.Append(R().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Su());
		P_0.Append(Q().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.SS());
		P_0.Append(E().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(BD P_0, BD P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(BD P_0, BD P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (((EqualityComparer<bool>.Default.GetHashCode(vBT) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(vBq)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(vBi)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(vBb)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(vBj);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is BD)
		{
			return Equals((BD)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(BD P_0)
	{
		if (EqualityComparer<bool>.Default.Equals(vBT, P_0.vBT) && EqualityComparer<int>.Default.Equals(vBq, P_0.vBq) && EqualityComparer<bool>.Default.Equals(vBi, P_0.vBi) && EqualityComparer<bool>.Default.Equals(vBb, P_0.vBb))
		{
			return EqualityComparer<int>.Default.Equals(vBj, P_0.vBj);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out bool P_0, out int P_1, out bool P_2, out bool P_3, out int P_4)
	{
		P_0 = o();
		P_1 = v();
		P_2 = R();
		P_3 = Q();
		P_4 = E();
	}
}
internal sealed class Bd
{
	[CompilerGenerated]
	private sealed class o
	{
		public UserNotification Rsf;

		public string RsA;

		public string Rsd;

		public Func<Task<SKImage?>> RsO;

		internal Lazy<Task<SKImage?>> o__dup100216(string P_0)
		{
			return new Lazy<Task<SKImage>>(() => v__dup100206(Rsf, RsA, Rsd));
		}

		internal Task<SKImage?> o__dup100217()
		{
			return v__dup100206(Rsf, RsA, Rsd);
		}
	}

	[CompilerGenerated]
	private sealed class v
	{
		public string RsH;

		public List<string> RsU;

		public string Rsc;

		internal SKImage? o()
		{
			return Bd.o__dup100199(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.eO() + RsH, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.XH(), RsU);
		}

		internal SKImage? v__dup100218()
		{
			return Bd.o__dup100199(Rsc, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vSx(), RsU);
		}
	}

	[CompilerGenerated]
	private sealed class R
	{
		public TaskCompletionSource<SKImage?> Rsh;

		public Func<SKImage?> RsI;

		internal void o()
		{
			try
			{
				Rsh.SetResult(RsI());
			}
			catch (Exception exception)
			{
				Rsh.SetException(exception);
			}
		}
	}

	private const int vZJ = 96;

	private readonly ConcurrentDictionary<string, Lazy<Task<SKImage?>>> vZm = new ConcurrentDictionary<string, Lazy<Task<SKImage>>>(StringComparer.OrdinalIgnoreCase);

	public async Task<SKImage?> o__dup100197(UserNotification P_0, string P_1, string P_2)
	{
		string key = ((P_1.Length > 0) ? P_1 : (A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vSf() + P_2));
		Lazy<Task<SKImage>> orAdd = vZm.GetOrAdd(key, delegate
		{
			return new Lazy<Task<SKImage>>(() => v__dup100206(P_0, P_1, P_2));
		});
		try
		{
			SKImage sKImage = await orAdd.Value;
			return (sKImage == null) ? null : o__dup100204(sKImage);
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vSA() + P_2 + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.cf() + ex.Message);
			return null;
		}
	}

	private static async Task<SKImage?> v__dup100206(UserNotification P_0, string P_1, string P_2)
	{
		List<string> RsU = new List<string>(3);
		SKImage sKImage = await o__dup100198(P_0, RsU);
		string text = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
		if (sKImage == null && P_1.Length > 0)
		{
			sKImage = await o__dup100202(() => o__dup100199(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.eO() + P_1, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.XH(), RsU));
			text = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vSp();
		}
		if (sKImage == null)
		{
			string Rsc = o__dup100200(P_1);
			if (Rsc != null)
			{
				sKImage = await o__dup100202(() => o__dup100199(Rsc, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vSx(), RsU));
				text = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vSg();
			}
		}
		if (sKImage == null)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(63, 3);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vSa());
			defaultInterpolatedStringHandler.AppendFormatted(P_2);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wo());
			defaultInterpolatedStringHandler.AppendFormatted(P_1);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Z());
			defaultInterpolatedStringHandler.AppendFormatted(string.Join(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vfF(), RsU));
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vSe());
			WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		else if (text.Length > 0)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(35, 2);
			defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vSt());
			defaultInterpolatedStringHandler2.AppendFormatted(P_2);
			defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vSw());
			defaultInterpolatedStringHandler2.AppendFormatted(text);
			defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.lW());
			WA.o__dup100001(defaultInterpolatedStringHandler2.ToStringAndClear());
		}
		return sKImage;
	}

	private static async Task<SKImage?> o__dup100198(UserNotification P_0, List<string> P_1)
	{
		_ = 1;
		try
		{
			using IRandomAccessStreamWithContentType windowsruntimeStream = await P_0.AppInfo.DisplayInfo.GetLogo(new Size(96f, 96f)).OpenReadAsync();
			using Stream stream = windowsruntimeStream.AsStreamForRead();
			using MemoryStream memoryStream = new MemoryStream();
			await stream.CopyToAsync(memoryStream);
			if (memoryStream.Length == 0L)
			{
				P_1.Add(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vSd());
				return null;
			}
			using SKData data = SKData.CreateCopy(memoryStream.ToArray());
			using SKBitmap sKBitmap = SKBitmap.Decode(data);
			if (sKBitmap == null)
			{
				P_1.Add(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vSO());
				return null;
			}
			if (o__dup100203(sKBitmap))
			{
				P_1.Add(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vSH());
				return null;
			}
			return SKImage.FromBitmap(sKBitmap);
		}
		catch (Exception ex)
		{
			P_1.Add(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vSU() + ex.Message);
			return null;
		}
	}

	private static SKImage? o__dup100199(string P_0, string P_1, List<string> P_2)
	{
		try
		{
			SKImage? obj = Bh.o__dup100414(P_0, 96, false) ?? (ZZ.o__dup101044(P_0) ? kT.Q(P_0) : null);
			if (obj == null)
			{
				P_2.Add(P_1 + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ku());
			}
			return obj;
		}
		catch (Exception ex)
		{
			P_2.Add(P_1 + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rg() + ex.Message);
			return null;
		}
	}

	private static string? o__dup100200(string P_0)
	{
		string text = P_0;
		if (ER.o(P_0, out Guid guid, out string path))
		{
			string text2 = o__dup100201(guid);
			text = ((text2 != null) ? Path.Combine(text2, path) : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
		}
		if (!ER.o(text) || !File.Exists(text))
		{
			return null;
		}
		return text;
	}

	private static string? o__dup100201(Guid P_0)
	{
		if (o__dup100205(P_0, 0u, 0, out var ptr) != 0)
		{
			return null;
		}
		try
		{
			return Marshal.PtrToStringUni(ptr);
		}
		finally
		{
			Marshal.FreeCoTaskMem(ptr);
		}
	}

	private static Task<SKImage?> o__dup100202(Func<SKImage?> work)
	{
		TaskCompletionSource<SKImage?> Rsh = new TaskCompletionSource<SKImage>(TaskCreationOptions.RunContinuationsAsynchronously);
		Thread thread = new Thread(() =>
		{
			try
			{
				Rsh.SetResult(work());
			}
			catch (Exception exception)
			{
				Rsh.SetException(exception);
			}
		});
		thread.IsBackground = true;
		thread.Name = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.KS();
		thread.SetApartmentState(ApartmentState.STA);
		thread.Start();
		return Rsh.Task;
	}

	private static bool o__dup100203(SKBitmap P_0)
	{
		for (int i = 0; i < P_0.Height; i += 2)
		{
			for (int j = 0; j < P_0.Width; j += 2)
			{
				if (P_0.GetPixel(j, i).Alpha > 8)
				{
					return false;
				}
			}
		}
		return true;
	}

	private static SKImage? o__dup100204(SKImage P_0)
	{
		using SKPixmap sKPixmap = P_0.PeekPixels();
		return (sKPixmap == null) ? null : SKImage.FromPixelCopy(sKPixmap);
	}

	[DllImport("shell32.dll", EntryPoint = "SHGetKnownFolderPath")]
	private static extern int o__dup100205([MarshalAs(UnmanagedType.LPStruct)] Guid P_0, uint P_1, nint P_2, out nint P_3);
}
