using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;
using NotchPixel.Core.Taskbar;

namespace v;

public sealed class vj : IEquatable<vj>
{
	[CompilerGenerated]
	private  IReadOnlyList<vb> Et;

	[CompilerGenerated]
	private  float Ew;

	[CompilerGenerated]
	private Type QAK
	{
		[CompilerGenerated]
		get
		{
			return typeof(vj);
		}
	}

	public vj(IReadOnlyList<vb> P_0, float P_1)
	{
		Et = P_0;
		Ew = P_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public IReadOnlyList<vb> v()
	{
		return Et;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(IReadOnlyList<vb> P_0)
	{
		Et = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public float R()
	{
		return Ew;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(float P_0)
	{
		Ew = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.xi());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Zk());
		P_0.Append(v());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Bp());
		P_0.Append(R().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(vj? P_0, vj? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(vj? P_0, vj? P_1)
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
		return (EqualityComparer<Type>.Default.GetHashCode(QAK) * -1521134295 + EqualityComparer<IReadOnlyList<vb>>.Default.GetHashCode(Et)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(Ew);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as vj);
	}

	[CompilerGenerated]
	public bool Equals(vj? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && QAK == P_0.QAK && EqualityComparer<IReadOnlyList<vb>>.Default.Equals(Et, P_0.Et))
			{
				return EqualityComparer<float>.Default.Equals(Ew, P_0.Ew);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public vj Q()
	{
		return new vj(this);
	}

	[CompilerGenerated]
	private vj(vj P_0)
	{
		Et = P_0.Et;
		Ew = P_0.Ew;
	}

	[CompilerGenerated]
	public void o(out IReadOnlyList<vb> P_0, out float P_1)
	{
		P_0 = v();
		P_1 = R();
	}
}
public  struct vJ(TaskProgressKind P_0, float P_1) : IEquatable<vJ>
{
	[CompilerGenerated]
	private  TaskProgressKind Ed = P_0;

	[CompilerGenerated]
	private  float EO = P_1;

	public static readonly vJ EH;

	public const int EU = 65534;

	private const int Ec = 1;

	private const int Eh = 2;

	private const int EI = 4;

	private const int Eu = 8;

	[SpecialName]
	[CompilerGenerated]
	public TaskProgressKind o()
	{
		return Ed;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(TaskProgressKind P_0)
	{
		Ed = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public float v()
	{
		return EO;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(float P_0)
	{
		EO = P_0;
	}

	public static vJ o(int P_0, int P_1)
	{
		float num = (float)(int)MathF.Round((float)Math.Clamp(P_1, 0, 65534) * 100f / 65534f) / 100f;
		if ((P_0 & 4) != 0)
		{
			return new vJ(TaskProgressKind.Failed, num);
		}
		if ((P_0 & 8) != 0)
		{
			return new vJ(TaskProgressKind.Paused, num);
		}
		if ((P_0 & 2) != 0)
		{
			return new vJ(TaskProgressKind.Running, num);
		}
		if ((P_0 & 1) != 0)
		{
			return new vJ(TaskProgressKind.Busy, 0f);
		}
		if (P_1 <= 0)
		{
			return EH;
		}
		return new vJ(TaskProgressKind.Running, num);
	}

	public static vJ o(IReadOnlyList<vL> P_0)
	{
		vJ result = EH;
		foreach (vL item in P_0)
		{
			vJ vJ2 = item.B();
			if (vJ2.o() > result.o() || (vJ2.o() == result.o() && vJ2.v() < result.v()))
			{
				result = vJ2;
			}
		}
		return result;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.xb());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.xK());
		P_0.Append(o().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.xj());
		P_0.Append(v().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(vJ P_0, vJ P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(vJ P_0, vJ P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<TaskProgressKind>.Default.GetHashCode(Ed) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(EO);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is vJ)
		{
			return Equals((vJ)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(vJ P_0)
	{
		if (EqualityComparer<TaskProgressKind>.Default.Equals(Ed, P_0.Ed))
		{
			return EqualityComparer<float>.Default.Equals(EO, P_0.EO);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out TaskProgressKind P_0, out float P_1)
	{
		P_0 = o();
		P_1 = v();
	}
}
