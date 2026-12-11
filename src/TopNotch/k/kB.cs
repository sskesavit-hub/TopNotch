using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using W;
using Windows.Storage;
using Windows.Storage.FileProperties;

namespace k;

public  struct kB(bool P_0, int P_1) : IEquatable<kB>
{
	[CompilerGenerated]
	private  bool mn = P_0;

	[CompilerGenerated]
	private  int mJ = P_1;

	[SpecialName]
	[CompilerGenerated]
	public bool o()
	{
		return mn;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(bool P_0)
	{
		mn = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int v()
	{
		return mJ;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(int P_0)
	{
		mJ = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wD());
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
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wF());
		P_0.Append(o().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wx());
		P_0.Append(v().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(kB P_0, kB P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(kB P_0, kB P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<bool>.Default.GetHashCode(mn) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(mJ);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is kB)
		{
			return Equals((kB)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(kB P_0)
	{
		if (EqualityComparer<bool>.Default.Equals(mn, P_0.mn))
		{
			return EqualityComparer<int>.Default.Equals(mJ, P_0.mJ);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out bool P_0, out int P_1)
	{
		P_0 = o();
		P_1 = v();
	}
}
internal static class kb
{
	[CompilerGenerated]
	private sealed class o
	{
		public string Rhv;

		internal bool o__dup100039(string P_0)
		{
			return Rhv.EndsWith(P_0, StringComparison.OrdinalIgnoreCase);
		}
	}

	[CompilerGenerated]
	private sealed class v
	{
		public string RhR;

		internal bool o(string P_0)
		{
			return RhR.EndsWith(P_0, StringComparison.OrdinalIgnoreCase);
		}
	}

	private static readonly string[] vQO = new string[10]
	{
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.UM(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.UD(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.UF(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ux(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Up(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ug(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ua(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ue(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ut(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Uw()
	};

	private static readonly string[] vQH = new string[20]
	{
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.AC(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Uf(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.UA(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ud(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.UO(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.UH(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.UU(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Uc(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Uh(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.UI(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Uu(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.US(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.UK(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.UV(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Us(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.UY(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.UL(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Uy(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ur(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.UT()
	};

	public static bool o__dup100037(string P_0)
	{
		if (!v__dup100038(P_0))
		{
			return R(P_0);
		}
		return true;
	}

	private static bool v__dup100038(string P_0)
	{
		return vQO.Any((string value) => P_0.EndsWith(value, StringComparison.OrdinalIgnoreCase));
	}

	private static bool R(string P_0)
	{
		return vQH.Any((string value) => P_0.EndsWith(value, StringComparison.OrdinalIgnoreCase));
	}

	public static async Task<string> Q(string P_0)
	{
		_ = 3;
		try
		{
			StorageFile storageFile = await StorageFile.GetFileFromPathAsync(P_0);
			string item = Wk.o__dup165((long)(await storageFile.GetBasicPropertiesAsync()).Size);
			List<string> list = new List<string>();
			if (v__dup100038(P_0))
			{
				VideoProperties videoProperties = await storageFile.Properties.GetVideoPropertiesAsync();
				if (videoProperties.Width != 0)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
					defaultInterpolatedStringHandler.AppendFormatted(videoProperties.Width);
					defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.aS());
					defaultInterpolatedStringHandler.AppendFormatted(videoProperties.Height);
					list.Add(defaultInterpolatedStringHandler.ToStringAndClear());
				}
				if (videoProperties.Duration > TimeSpan.Zero)
				{
					list.Add(WN.o__dup212(videoProperties.Duration.TotalSeconds));
				}
				if (videoProperties.Bitrate != 0)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(5, 1);
					defaultInterpolatedStringHandler2.AppendFormatted((double)videoProperties.Bitrate / 1000000.0, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vIA());
					defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vId());
					list.Add(defaultInterpolatedStringHandler2.ToStringAndClear());
				}
			}
			else
			{
				ImageProperties imageProperties = await storageFile.Properties.GetImagePropertiesAsync();
				if (imageProperties.Width != 0)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(1, 2);
					defaultInterpolatedStringHandler3.AppendFormatted(imageProperties.Width);
					defaultInterpolatedStringHandler3.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.aS());
					defaultInterpolatedStringHandler3.AppendFormatted(imageProperties.Height);
					list.Add(defaultInterpolatedStringHandler3.ToStringAndClear());
					double num = (double)imageProperties.Width * (double)imageProperties.Height / 1000000.0;
					if (num >= 1.0)
					{
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler4 = new DefaultInterpolatedStringHandler(3, 1);
						defaultInterpolatedStringHandler4.AppendFormatted(num, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vIA());
						defaultInterpolatedStringHandler4.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vIO());
						list.Add(defaultInterpolatedStringHandler4.ToStringAndClear());
					}
				}
				if (!string.IsNullOrWhiteSpace(imageProperties.CameraModel))
				{
					list.Add(imageProperties.CameraModel.Trim());
				}
			}
			list.Add(item);
			return string.Join(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.C(), list);
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vIH() + P_0 + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rg() + ex.Message);
			return A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
		}
	}
}
