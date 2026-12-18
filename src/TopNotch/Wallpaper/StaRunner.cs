using System;
using System.Threading;
using System.Threading.Tasks;

namespace NotchPixel.Wallpaper;

internal static class StaRunner
{
	public static Task<T> RunAsync<T>(Func<T> action)
	{
		TaskCompletionSource<T> tcs = new(TaskCreationOptions.RunContinuationsAsynchronously);
		Thread thread = new(() =>
		{
			try
			{
				T result = action();
				tcs.TrySetResult(result);
			}
			catch (Exception ex)
			{
				tcs.TrySetException(ex);
			}
		})
		{
			IsBackground = true,
			Name = "TopNotch Wallpaper Worker"
		};
		thread.SetApartmentState(ApartmentState.STA);
		thread.Start();
		return tcs.Task;
	}
}
