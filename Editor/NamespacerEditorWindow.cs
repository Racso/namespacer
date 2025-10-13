#if UNITY_EDITOR

using System.IO;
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
			string assetsRoot = Application.dataPath;

			// Delegate to NamespacerCore
			NamespacerCore.UpdateNamespaces(
				projectRoot,
				assetsRoot,
				Debug.Log
			);

			AssetDatabase.Refresh();
		}
	}
}

#endif