using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;

namespace Racso.Namespacer
{
    public static class NamespacerCore
    {
        public static void UpdateNamespaces(string projectRoot, string assetsRoot, Action<string> log = null)
        {
            log = log ?? Console.WriteLine;
            log($"[RacsoNamespaceUpdater] Project root: {projectRoot}");

            // 1. Find all folders inside assetsRoot, ignoring hidden folders, StreamingAssets, and subfolders
            List<string> allFolders = Directory.GetDirectories(assetsRoot, "*", SearchOption.AllDirectories)
                .Select(f => MakeRelativePath(assetsRoot, f))
                .Where(relPath =>
                {
                    var parts = relPath.Split(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
                    return parts.All(part => !part.StartsWith(".") && !part.EndsWith("~"))
                           && !parts.First().Equals("StreamingAssets", StringComparison.OrdinalIgnoreCase);
                })
                .ToList();

            // 2. Find folders containing a file or subfolder ending with .namespace
            HashSet<string> namespaceFolders = allFolders
                .Where(f =>
                {
                    string absPath = Path.Combine(assetsRoot, f);
                    bool hasNamespaceFile = Directory.GetFiles(absPath)
                        .Any(file => Path.GetFileName(file).EndsWith(".namespace"));
                    bool hasNamespaceSubfolder = Directory.GetDirectories(absPath)
                        .Any(dir => Path.GetFileName(dir) == "_namespace");
                    return hasNamespaceFile || hasNamespaceSubfolder;
                })
                .ToHashSet();

            log($"[RacsoNamespaceUpdater] Found {namespaceFolders.Count} namespace folders.");

            // 3. Update .sln.DotSettings
            string slnDotSettings = Directory.GetFiles(projectRoot, "*.sln.DotSettings", SearchOption.AllDirectories).FirstOrDefault();
            if (slnDotSettings != null)
            {
                log($"[RacsoNamespaceUpdater] Updating {Path.GetFileName(slnDotSettings)}");
                UpdateDotSettingsFile(slnDotSettings, allFolders, namespaceFolders);
            }
            else
            {
                string newFile = Path.Combine(projectRoot, $"{Path.GetFileName(projectRoot)}.sln.DotSettings");
                log($"[RacsoNamespaceUpdater] No .sln.DotSettings file found! Creating a new one at {newFile}.");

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
                log($"[RacsoNamespaceUpdater] Clearing NamespaceFoldersToSkip in {Path.GetFileName(file)}");
                ClearNamespaceFoldersToSkip(file);
            }

            log("[RacsoNamespaceUpdater] Done!");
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

            doc.Root.Elements(s + "Boolean")
                .Where(e => e.Attribute(x + "Key") != null &&
                            e.Attribute(x + "Key").Value.StartsWith("/Default/CodeInspection/NamespaceProvider/NamespaceFoldersToSkip/"))
                .Remove();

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

