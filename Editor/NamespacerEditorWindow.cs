using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using UnityEditor;
using UnityEngine;

namespace Racso.Namespacer
{
	public static class NamespacerEditorWindow
	{
		private const string MenuPath = "Tools/Racso/Run Namespacer (JetBrains Rider - ReSharper)";

		[MenuItem(MenuPath)]
		public static void UpdateNamespaces()
		{
			string projectRoot = Directory.GetParent(Application.dataPath).FullName;
			Debug.Log($"[RacsoNamespaceUpdater] Project root: {projectRoot}");

			// 1. Find all folders inside Assets, ignoring hidden folders, StreamingAssets, and subfolders
			string assetsRoot = Application.dataPath;
			List<string> allFolders = Directory.GetDirectories(assetsRoot, "*", SearchOption.AllDirectories)
				.Select(f => MakeRelativePath(assetsRoot, f))
				.Where(relPath =>
				{
					var parts = relPath.Split(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
					// Ignore hidden folders and StreamingAssets
					return parts.All(part => !part.StartsWith(".") && !part.EndsWith("~"))
					       && !parts.First().Equals("StreamingAssets", System.StringComparison.OrdinalIgnoreCase);
				})
				.ToList();

			// 2. Find folders containing a file or subfolder ending with .namespace
			HashSet<string> namespaceFolders = allFolders
				.Where(f =>
				{
					string absPath = Path.Combine(assetsRoot, f);
					// Check files
					bool hasNamespaceFile = Directory.GetFiles(absPath)
						.Any(file => Path.GetFileName(file).EndsWith(".namespace"));
					// Check subfolders
					bool hasNamespaceSubfolder = Directory.GetDirectories(absPath)
						.Any(dir => Path.GetFileName(dir) == "_namespace");
					return hasNamespaceFile || hasNamespaceSubfolder;
				})
				.ToHashSet();

			Debug.Log($"[RacsoNamespaceUpdater] Found {namespaceFolders.Count} namespace folders.");

// 3. Update .sln.DotSettings
			string slnDotSettings = Directory.GetFiles(projectRoot, "*.sln.DotSettings", SearchOption.AllDirectories).FirstOrDefault();
			if (slnDotSettings != null)
			{
				Debug.Log($"[RacsoNamespaceUpdater] Updating {Path.GetFileName(slnDotSettings)}");
				UpdateDotSettingsFile(slnDotSettings, allFolders, namespaceFolders);
			}
			else
			{
				// Create new .sln.DotSettings file without BOM
				string newFile = Path.Combine(projectRoot, $"{Path.GetFileName(projectRoot)}.sln.DotSettings");
				Debug.LogWarning($"[RacsoNamespaceUpdater] No .sln.DotSettings file found! Creating a new one at {newFile}.");

				XNamespace wpf = "http://schemas.microsoft.com/winfx/2006/xaml/presentation";
				var doc = new XDocument(
					new XElement(wpf + "ResourceDictionary",
						new XAttribute(XNamespace.Xmlns + "x", "http://schemas.microsoft.com/winfx/2006/xaml"),
						new XAttribute(XNamespace.Xmlns + "s", "clr-namespace:System;assembly=mscorlib"),
						new XAttribute(XNamespace.Xmlns + "ss", "urn:shemas-jetbrains-com:settings-storage-xaml"),
						new XAttribute(XNamespace.Xmlns + "wpf", "http://schemas.microsoft.com/winfx/2006/xaml/presentation")
					)
				);
				using (var writer = new StreamWriter(newFile, false, new System.Text.UTF8Encoding(false)))
				{
					doc.Save(writer);
				}

				UpdateDotSettingsFile(newFile, allFolders, namespaceFolders);
			}

			// 4. Clear NamespaceFoldersToSkip from all .csproj.DotSettings
			string[] csprojDotSettingsFiles = Directory.GetFiles(projectRoot, "*.csproj.DotSettings", SearchOption.AllDirectories);
			foreach (string file in csprojDotSettingsFiles)
			{
				Debug.Log($"[RacsoNamespaceUpdater] Clearing NamespaceFoldersToSkip in {Path.GetFileName(file)}");
				ClearNamespaceFoldersToSkip(file);
			}

			Debug.Log("[RacsoNamespaceUpdater] Done!");
			AssetDatabase.Refresh();
		}

		private static void UpdateDotSettingsFile(string filePath, List<string> allFolders, HashSet<string> namespaceFolders)
		{
			XDocument doc;
			if (File.Exists(filePath))
			{
				doc = XDocument.Load(filePath);
			}
			else
			{
				doc = new XDocument(new XElement("wpf:ResourceDictionary",
					new XAttribute(XNamespace.Xmlns + "x", "http://schemas.microsoft.com/winfx/2006/xaml"),
					new XAttribute(XNamespace.Xmlns + "s", "clr-namespace:System;assembly=mscorlib"),
					new XAttribute(XNamespace.Xmlns + "wpf", "http://schemas.microsoft.com/winfx/2006/xaml/presentation")
				));
			}

			XNamespace s = "clr-namespace:System;assembly=mscorlib";
			XNamespace x = "http://schemas.microsoft.com/winfx/2006/xaml";

			// Remove old NamespaceFoldersToSkip entries
			doc.Root.Elements(s + "Boolean")
				.Where(e => e.Attribute(x + "Key") != null &&
				            e.Attribute(x + "Key").Value.StartsWith("/Default/CodeInspection/NamespaceProvider/NamespaceFoldersToSkip/"))
				.Remove();

			// Add new entries
			foreach (string folder in allFolders)
			{
				string escaped = folder.Replace("\\", "_005C").Replace("/", "_005C");
				string key = $"/Default/CodeInspection/NamespaceProvider/NamespaceFoldersToSkip/={escaped}/@EntryIndexedValue";
				bool value = !namespaceFolders.Contains(folder);

				XElement elem = new XElement(s + "Boolean",
					new XAttribute(x + "Key", key),
					value.ToString()
				);

				doc.Root.Add(elem);
			}

			doc.Save(filePath);
		}

		private static void ClearNamespaceFoldersToSkip(string filePath)
		{
			if (!File.Exists(filePath))
				return;

			XDocument doc = XDocument.Load(filePath);
			XNamespace s = "clr-namespace:System;assembly=mscorlib";
			XNamespace x = "http://schemas.microsoft.com/winfx/2006/xaml";

			doc.Root.Elements(s + "Boolean")
				.Where(e => e.Attribute(x + "Key") != null &&
				            e.Attribute(x + "Key").Value.StartsWith("/Default/CodeInspection/NamespaceProvider/NamespaceFoldersToSkip/"))
				.Remove();

			doc.Save(filePath);
		}

		private static string MakeRelativePath(string root, string fullPath)
		{
			string relative = fullPath.Substring(root.Length).TrimStart(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
			return relative;
		}
	}
}