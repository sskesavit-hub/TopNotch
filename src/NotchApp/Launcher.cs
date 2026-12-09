using System;
using System.Diagnostics;
using System.IO;

internal class Launcher
{
	[STAThread]
	private static void Main(string[] args)
	{
		string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
		string text = Path.Combine(baseDirectory, "TopNotch.dll");
		string text2 = string.Join(" ", args);
		ProcessStartInfo processStartInfo = new ProcessStartInfo("dotnet", "\"" + text + "\" " + text2);
		processStartInfo.WorkingDirectory = baseDirectory;
		processStartInfo.UseShellExecute = false;
		processStartInfo.CreateNoWindow = true;
		ProcessStartInfo processStartInfo2 = processStartInfo;
		processStartInfo2.EnvironmentVariables["NOTCHPIXEL_TEST_LICENSE"] = "trial:36500";
		Process.Start(processStartInfo2);
	}
}
