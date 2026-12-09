using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using Velopack;
using Velopack.Sources;
using Z;

namespace W;

internal static class WK
{
	[Serializable]
	[CompilerGenerated]
	private sealed class o
	{
		public static readonly WK.o RaA = new WK.o();

		public static VelopackHook Rad;

		public static VelopackHook RaO;

		public static VelopackHook RaH;

		public static Func<Task?> RaU;

		internal void o__dup100195(SemanticVersion P_0)
		{
			Za.v__dup100005();
		}

		internal void v(SemanticVersion P_0)
		{
			Za.v__dup100005();
		}

		internal void R(SemanticVersion P_0)
		{
			Za.v__dup100005();
		}

		internal async Task? o__dup100196()
		{
			_ = 2;
			try
			{
				await Task.Delay(bh);
				UpdateManager updateManager = new UpdateManager(new GithubSource(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), null, prerelease: false));
				if (updateManager.IsInstalled)
				{
					UpdateInfo updateInfo = await updateManager.CheckForUpdatesAsync();
					if (updateInfo != null)
					{
						await updateManager.DownloadUpdatesAsync(updateInfo);
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(42, 1);
						defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vrr());
						defaultInterpolatedStringHandler.AppendFormatted(updateInfo.TargetFullRelease.Version);
						defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vrT());
						WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
					}
				}
			}
			catch (Exception ex)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vrq() + ex.Message);
			}
		}
	}

	private const string bc = "";

	private static readonly TimeSpan bh = TimeSpan.FromMinutes(2L);

	public static void o__dup100194()
	{
		if (!ZD.E())
		{
			VelopackApp.Build().OnFirstRun(delegate
			{
				Za.v__dup100005();
			}).OnAfterInstallFastCallback(delegate
			{
				Za.v__dup100005();
			})
				.OnAfterUpdateFastCallback(delegate
				{
					Za.v__dup100005();
				})
				.Run();
		}
	}

	public static void v()
	{
		if (ZD.E() || A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o().Length == 0)
		{
			return;
		}
		Task.Run(async () =>
		{
			_ = 2;
			try
			{
				await Task.Delay(bh);
				UpdateManager updateManager = new UpdateManager(new GithubSource(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), null, prerelease: false));
				if (updateManager.IsInstalled)
				{
					UpdateInfo updateInfo = await updateManager.CheckForUpdatesAsync();
					if (updateInfo != null)
					{
						await updateManager.DownloadUpdatesAsync(updateInfo);
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(42, 1);
						defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vrr());
						defaultInterpolatedStringHandler.AppendFormatted(updateInfo.TargetFullRelease.Version);
						defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vrT());
						WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
					}
				}
			}
			catch (Exception ex)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vrq() + ex.Message);
			}
		});
	}
}
