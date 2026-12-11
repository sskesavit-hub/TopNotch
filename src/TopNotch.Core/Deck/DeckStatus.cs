using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;

namespace NotchPixel.Core.Deck;

public sealed record DeckStatus(int? Cpu, int? Gpu, int? Ram, int? Temp, double Volume, bool Muted, bool MicMuted, bool InputBlocked, DeckMedia? Media, int? CpuTemp = null, int? GpuTemp = null, bool Recording = false, double RecordingSeconds = 0.0)
{
	public static readonly DeckStatus Empty = new DeckStatus(null, null, null, null, 0.0, Muted: false, MicMuted: false, InputBlocked: false, null);

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.sA());
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.j());
		if (PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		builder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.sd());
		builder.Append(Cpu.ToString());
		builder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.sO());
		builder.Append(Gpu.ToString());
		builder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.sH());
		builder.Append(Ram.ToString());
		builder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.sU());
		builder.Append(Temp.ToString());
		builder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.sc());
		builder.Append(Volume.ToString());
		builder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.wF());
		builder.Append(Muted.ToString());
		builder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.sh());
		builder.Append(MicMuted.ToString());
		builder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.sI());
		builder.Append(InputBlocked.ToString());
		builder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.su());
		builder.Append(Media);
		builder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.sS());
		builder.Append(CpuTemp.ToString());
		builder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.sK());
		builder.Append(GpuTemp.ToString());
		builder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Uh());
		builder.Append(Recording.ToString());
		builder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.sV());
		builder.Append(RecordingSeconds.ToString());
		return true;
	}
}
