using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using NotchPixel.Services;
using W;
using Windows.Devices.Bluetooth;
using Windows.Devices.Enumeration;
using Z;

namespace k;

public sealed class kk : IDisposable
{
	private const string mY = "{104EA319-6EE2-4701-BD47-8DDBF425BBE5} 2";

	private const string mL = "System.ItemNameDisplay";

	private const string my = "System.Devices.Aep.Bluetooth.Cod.Major";

	private const int mr = 4;

	private readonly Dictionary<string, kW> mT = new Dictionary<string, kW>();

	private readonly List<DeviceWatcher> mq = new List<DeviceWatcher>();

	private readonly object mi = new object();

	private int mb;

	[CompilerGenerated]
	private Action<BluetoothEvent, kW>? mj;

	[SpecialName]
	public IReadOnlyList<kW> o()
	{
		lock (mi)
		{
			return mT.Values.ToArray();
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(Action<BluetoothEvent, kW>? P_0)
	{
		Action<BluetoothEvent, kW> action = mj;
		Action<BluetoothEvent, kW> action2;
		do
		{
			action2 = action;
			Action<BluetoothEvent, kW> value = (Action<BluetoothEvent, kW>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref mj, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(Action<BluetoothEvent, kW>? P_0)
	{
		Action<BluetoothEvent, kW> action = mj;
		Action<BluetoothEvent, kW> action2;
		do
		{
			action2 = action;
			Action<BluetoothEvent, kW> value = (Action<BluetoothEvent, kW>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref mj, value, action2);
		}
		while ((object)action != action2);
	}

	public void v()
	{
		try
		{
			o(BluetoothDevice.GetDeviceSelectorFromConnectionStatus(BluetoothConnectionStatus.Connected));
			o(BluetoothLEDevice.GetDeviceSelectorFromConnectionStatus(BluetoothConnectionStatus.Connected));
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wZ() + ex.Message);
		}
	}

	private void o(string P_0)
	{
		DeviceWatcher deviceWatcher = DeviceInformation.CreateWatcher(P_0, new _003C_003Ez__ReadOnlyArray<string>(new string[3]
		{
			A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wN(),
			A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wl(),
			A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wC()
		}), DeviceInformationKind.AssociationEndpoint);
		Interlocked.Increment(ref mb);
		deviceWatcher.Added += (DeviceWatcher deviceWatcher2, DeviceInformation deviceInformation) =>
		{
			o(deviceInformation.Id, deviceInformation.Name, deviceInformation.Properties, true);
		};
		deviceWatcher.Updated += (DeviceWatcher deviceWatcher2, DeviceInformationUpdate deviceInformationUpdate) =>
		{
			o(deviceInformationUpdate.Id, null, deviceInformationUpdate.Properties, false);
		};
		deviceWatcher.Removed += (DeviceWatcher deviceWatcher2, DeviceInformationUpdate deviceInformationUpdate) =>
		{
			v(deviceInformationUpdate.Id);
		};
		deviceWatcher.EnumerationCompleted += delegate
		{
			Interlocked.Decrement(ref mb);
		};
		deviceWatcher.Start();
		mq.Add(deviceWatcher);
	}

	[SpecialName]
	private bool R()
	{
		return Volatile.Read(in mb) > 0;
	}

	private void o(string P_0, string? name, IReadOnlyDictionary<string, object> P_2, bool P_3)
	{
		kW kW2;
		BluetoothEvent arg;
		lock (mi)
		{
			mT.TryGetValue(P_0, out var value);
			string text = name ?? (P_2.TryGetValue(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wl(), out object value2) ? (value2 as string) : null) ?? value.v() ?? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wM();
			int? num = ((P_2.TryGetValue(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wN(), out object value3) && value3 is byte b && b <= 100) ? new int?(b) : value.R());
			bool flag = (P_2.TryGetValue(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wC(), out object value4) && Convert.ToInt32(value4) == 4) || value.Q();
			kW2 = new kW(P_0, text, num, flag);
			bool flag2 = value.o() == null;
			mT[P_0] = kW2;
			if (R())
			{
				return;
			}
			if (flag2 | P_3)
			{
				arg = BluetoothEvent.Connected;
			}
			else
			{
				if (num == value.R())
				{
					return;
				}
				arg = BluetoothEvent.BatteryChanged;
			}
		}
		mj?.Invoke(arg, kW2);
	}

	private void v(string P_0)
	{
		kW value;
		lock (mi)
		{
			if (!mT.Remove(P_0, out value) || R())
			{
				return;
			}
		}
		mj?.Invoke(BluetoothEvent.Disconnected, value);
	}

	public void Dispose()
	{
		foreach (DeviceWatcher item in mq)
		{
			try
			{
				item.Stop();
			}
			catch
			{
			}
		}
		mq.Clear();
	}

	[CompilerGenerated]
	private void o(DeviceWatcher P_0, DeviceInformation P_1)
	{
		o(P_1.Id, P_1.Name, P_1.Properties, true);
	}

	[CompilerGenerated]
	private void o(DeviceWatcher P_0, DeviceInformationUpdate P_1)
	{
		o(P_1.Id, null, P_1.Properties, false);
	}

	[CompilerGenerated]
	private void v(DeviceWatcher P_0, DeviceInformationUpdate P_1)
	{
		v(P_1.Id);
	}

	[CompilerGenerated]
	private void o(DeviceWatcher P_0, object P_1)
	{
		Interlocked.Decrement(ref mb);
	}
}
internal sealed class kK
{
	private const double vvI = 1048576.0;

	private TimeSpan vvu;

	private long vvS;

	public kK()
	{
		o();
	}

	public void o()
	{
		vvu = Environment.CpuUsage.TotalTime;
		vvS = Stopwatch.GetTimestamp();
	}

	public kS v()
	{
		TimeSpan totalTime = Environment.CpuUsage.TotalTime;
		long timestamp = Stopwatch.GetTimestamp();
		TimeSpan elapsedTime = Stopwatch.GetElapsedTime(vvS, timestamp);
		double value = ((elapsedTime > TimeSpan.Zero) ? ((totalTime - vvu) / elapsedTime / (double)Environment.ProcessorCount * 100.0) : 0.0);
		vvu = totalTime;
		vvS = timestamp;
		return new kS((double)R() / 1048576.0, Math.Clamp(value, 0.0, 100.0));
	}

	private static long R()
	{
		Zr zr = new Zr
		{
			vby = (uint)Marshal.SizeOf<Zr>()
		};
		if (!ZV.o__dup100954(ZV.Q__dup100982(), ref zr, zr.vby))
		{
			return Environment.WorkingSet;
		}
		return (long)((zr.vbG != 0) ? zr.vbG : zr.vbq);
	}
}
