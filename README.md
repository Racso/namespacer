# Racso Namespacer Tool

This tool automates the management of namespace folder settings for JetBrains Rider and ReSharper in C# projects, with
optional Unity Editor integration. It updates the project's `.sln.DotSettings` file to ensure consistent namespace
handling across all developers and source control.

## How to Use

1. Mark folders you want to be treated as namespaces. You have several alternatives:
    - Create an empty subfolder named `_namespace` inside the folder (recommended).
    - Create a file with `.namespace` extension (no name, or any name) inside the folder.
2. Run the Namespacer tool:
    - **Unity Integration:** In Unity Editor, go to `Tools > Racso > Run Namespacer (JetBrains Rider - ReSharper)`.
    - **Console Tool:** Run the console executable:
      ```
      NamespacerConsole.exe [ProjectRoot]
      ```
        - If `ProjectRoot` is not provided, the current directory is used.
    - **From JetBrains IDE:** Add a Run Configuration to execute the NamespacerConsole Main method.

After running the tool, only folders marked as namespaces will be treated as such by Rider/ReSharper. The rest will be
ignored. You can then use Rider's namespace features like "Adjust Namespaces" as usual.

**Source Control:** The tool will update or create the `.sln.DotSettings` file in your project root with the appropriate
settings. Commit and push it to source control to share with your team so everyone has the same configuration.

## Marking Alternatives

For non-Unity C# projects, we recommend using the `_namespace` folder alternative to mark namespaces.

For Unity projects, each method has its pros and cons:

- A `_namespace` folder is the most Editor-friendly option. It's shown first in the Project View, making it
  easy to spot if a folder is marked as a namespace. It can be created, moved, or deleted from Unity. However,
  the folder itself can't be pushed to Git (its `.meta` file is), so you'll get a recreation warning when you pull these
  for the first time from another machine.
- A `.namespace` file (no name, just the extension) is the least intrusive option, if you prefer that. It doesn't create
  a `.meta` file and isn't shown in the Project View. However, this means that you can't manage it from Unity.
- A `_NAME.namespace` file (where `NAME` is any name you choose) can also be managed from Unity, and is shown in the
  Project View (after folders). However, it creates two files per folder (the file and its `.meta`), which can be a bit
  noisy.

| Method                 | Unity Visible? | Unity `.meta` | Git Handling | Pros                                                 | Cons                                                    |
|------------------------|----------------|---------------|--------------|------------------------------------------------------|---------------------------------------------------------|
| `_namespace` folder    | Visible        | Yes*          | Push `.meta` | Can manage in Unity. Appears on top in Project View. | Warning on folder recreation when pulling first time.   |
| `.namespace` file      | Hidden         | No            | Push file    | No .meta file created. Doesn't clutter Project View. | Can't manage from Unity.                                |
| `_NAME.namespace` file | Visible        | Yes*          | Push both    | Can manage in Unity. First file in Project View.     | Noisy (2 files). Appears after folders in Project View. |

## Why Use This?

- Ensures all developers use the same namespace folder configuration.
- Rider's way of marking folders as namespace providers is a bit clunky and inconsistent:
    - By default, all folders are treated as namespaces, which may not be desired.
    - It uses per-assembly settings, which touches all nested assemblies for a single folder setting, and may produce
      unexpected results if one of those files ever gets out of sync.
    - If you rename or move a folder, the settings for that folder are lost.

## Console Tool Details

- Run `NamespacerConsole.exe [ProjectRoot]` from any terminal or IDE.
- If `ProjectRoot` is omitted, the current directory is used.

## License

Copyright © 2025 Racso.

This software is part of the Racso Toolbox project: https://github.com/Racso/toolbox

Please refer to the Toolbox's README file for more information about licensing and terms of use.