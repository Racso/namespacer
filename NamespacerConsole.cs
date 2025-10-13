using System;
using System.IO;

namespace Racso.Namespacer
{
	public static class NamespacerConsole
	{
		public static int Main(string[] args)
		{
			string projectRoot = args.Length > 0 ? args[0] : Directory.GetCurrentDirectory();
			string assetsRoot = projectRoot;

			Console.WriteLine($"Project root: {projectRoot}");
			Console.WriteLine($"Assets root: {assetsRoot}");

			if (!Directory.Exists(projectRoot))
			{
				Console.WriteLine($"Project root does not exist: {projectRoot}");
				return 2;
			}

			if (!Directory.Exists(assetsRoot))
			{
				Console.WriteLine($"Assets root does not exist: {assetsRoot}");
				return 3;
			}

			try
			{
				NamespacerCore.UpdateNamespaces(projectRoot, assetsRoot, Console.WriteLine);
				return 0;
			}
			catch (Exception ex)
			{
				Console.WriteLine($"Error: {ex.Message}");
				return 4;
			}
		}
	}
}