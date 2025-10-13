# Racso Namespacer Tool

This tool automates the management of namespace folder settings for JetBrains Rider and ReSharper in Unity projects. It
updates the project's `.sln.DotSettings` file to ensure consistent namespace handling across all developers and source
control.

## How to Use

1. Mark folders you want to be treated as namespaces. To do so, you have several alternatives:
    - Create an empty subfolder named `_namespace` inside the folder.
    - Create a file with `.namespace` extension (any name works, including no name) inside the folder.
2. In Unity Editor, go to `Tools > Racso > Run Namespacer (JetBrains Rider - ReSharper)`.

That's it! Only folders marked as namespaces will be treated as such by Rider/ReSharper. The rest will be ignored.

After running the tool, feel free to use Rider's namespace features like "Adjust Namespaces" as usual.

'''Source Control:''' the tool will update or create the `.sln.DotSettings` file in your project root with the
appropriate settings. Push it to
source control to share with your team so everyone has the same configuration.

### Marking alternatives

- A `_namespace` folder is the most Unity Editor-friendly option. It's shown first in the Project View, so it's easy to
  spot if a folder is marked as a namespace. It can be created, moved or deleted from Unity. However, the folder itself
  can't be pushed to Git (its `.meta` file is), so you'll get a recreation warning when you pull these for the first
  time from another machine.
- A `.namespace` file (no name, just the extension) is the least intrusive option, if you prefer that. It doesn't create
  a `.meta` file and isn't shown in the Project View. However, this means that you can't manage it from Unity at all.
- A `_NAME.namespace` file (where `NAME` is any name you choose) can also be managed from Unity, and is shown in Project
  View (after folders). However, it creates two files per folder (the file and its `.meta`), which can be a bit noisy.

| Method                 | Unity Visible? | Has .meta | Git Handling | Pros                                                 | Cons                                                    |
|------------------------|----------------|-----------|--------------|------------------------------------------------------|---------------------------------------------------------|
| `_namespace` folder    | Visible        | Yes       | Push `.meta` | Can manage in Unity. Appears on top in Project View. | Warning on folder recreation when pulling first time.   |
| `.namespace` file      | Hidden         | No        | Push file    | No .meta file created. Doesn't clutter Project View. | Can't manage from Unity.                                |
| `_NAME.namespace` file | Visible        | Yes       | Push both    | Can manage in Unity. First file in Project View.     | Noisy (2 files). Folders appear before it Project View. |

## Why Use This?

- Ensures all developers use the same namespace folder configuration.
- Rider's way of marking folders as namespace providers is a bit clunky and inconsistent:
    - By default, all folders are treated as namespaces, which may not be desired.
    - It uses per-assembly settings, which touches all nested assemblies for a single folder setting, and may produce
      unexpected results if one of those files ever gets out of sync.
    - If you rename or move a folder, the settings for that folder are lost.

## License

Copyright © 2025 Racso.

This software is part of the Racso Toolbox project: https://github.com/Racso/toolbox

Please refer to the Toolbox's README file for more information about licensing and terms of use.