# 🚀 DupMerge

[![License](https://img.shields.io/github/license/Hawkynt/DupMerge)](https://github.com/Hawkynt/DupMerge/blob/main/LICENSE)
[![Language](https://img.shields.io/github/languages/top/Hawkynt/DupMerge?color=8957D5)](https://github.com/Hawkynt/DupMerge)

[![CI](https://github.com/Hawkynt/DupMerge/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/Hawkynt/DupMerge/actions/workflows/ci.yml)
![Last Commit](https://img.shields.io/github/last-commit/Hawkynt/DupMerge?branch=main)
![Activity](https://img.shields.io/github/commit-activity/m/Hawkynt/DupMerge)

[![Stars](https://img.shields.io/github/stars/Hawkynt/DupMerge?color=FFD700)](https://github.com/Hawkynt/DupMerge/stargazers)
[![Forks](https://img.shields.io/github/forks/Hawkynt/DupMerge?color=008080)](https://github.com/Hawkynt/DupMerge/network/members)
[![Issues](https://img.shields.io/github/issues/Hawkynt/DupMerge)](https://github.com/Hawkynt/DupMerge/issues)
![Code Size](https://img.shields.io/github/languages/code-size/Hawkynt/DupMerge?color=4CAF50)
![Repo Size](https://img.shields.io/github/repo-size/Hawkynt/DupMerge?color=FF9800)

[![Release](https://img.shields.io/github/v/release/Hawkynt/DupMerge)](https://github.com/Hawkynt/DupMerge/releases/latest)
[![Nightly](https://img.shields.io/github/v/release/Hawkynt/DupMerge?include_prereleases&sort=date&filter=nightly-*&label=nightly&color=FF9800)](https://github.com/Hawkynt/DupMerge/releases)
[![Downloads](https://img.shields.io/github/downloads/Hawkynt/DupMerge/total)](https://github.com/Hawkynt/DupMerge/releases)

> Tired of duplicate files cluttering up your disk space? DupMerge to the rescue! 🦸‍♂️ This powerful tool helps you manage duplicate files efficiently by creating or removing links to them. Customize how it handles duplicates with a variety of options, from creating symbolic or hard links to setting file size limits and managing read-only attributes.

![Three identical files become three hard links to one copy](docs/hero.svg)

## 🧭 Vision

Identical files are the cheapest storage win there is: the disk is already holding the bytes, twice.
DupMerge finds them and replaces the copies with links, so the space comes back without anything
being deleted and without any path changing.

The care goes into the reversal. Hard links, symbolic links and real copies are all things you might
want back, so the tool goes in both directions — it will unlink as readily as it links, and it stays
explicit about size limits and read-only attributes rather than deciding for you.

## ✨ Features

-   🚀 **Efficient File Handling:** Quickly identifies duplicate files and creates links to them, saving valuable disk space.
-   🔧 **Customizable Operations:** Offers a range of options for creating symbolic links, deleting links, and even replacing links with file copies.
-   🔩 **Flexible File Size Limits:** Allows you to specify minimum and maximum file sizes for processing, so you only handle the files you want.
-   ⚡ **Multithreading Support:** Utilizes multiple threads for faster file processing, automatically adjusting to your CPU cores for optimal performance.
-   🔒 **Read-Only Attribute Management:** Provides options to set or update the read-only attribute for linked files.
-   🔗 **Versatile Linking Options:** Enables the creation of both hard links and symbolic links, giving you flexibility in how you manage your files.
-   📏 **Long Paths:** Handles paths longer than 260 characters without needing the Windows `LongPathsEnabled` setting.

## 📦 Installation

Download the executable from the [latest release](../../releases/latest) (or a `nightly-*`
prerelease) and put it on your `PATH`. It is a single self-contained binary; there is nothing to
install.

## 🚀 Quick start

```batch
DupMerge [<options>] [<directories>]
```

### Options

-   `-v`, `--info`: Show information only, without making any changes.
-   `-t <n>`, `--threads <n>`: Specify the number of threads to use for crawling. Defaults to the number of CPU cores (up to 8).
-   `-m <n>`, `--minimum <n>`: Specify the minimum file size to process (default: 1).
-   `-M <n>`, `--maximum <n>`: Specify the maximum file size to process.
-   `-s`, `--allow-symlink`: Allow creating symbolic links if a hardlink cannot be created.
-   `-Dhl`, `--delete-hardlinks`: Delete all hard links.
-   `-Dsl`, `--delete-symlinks`, `--delete-symboliclinks`: Delete all symbolic links.
-   `-D`, `--delete`: Same as `-Dhl -Dsl`.
-   `-Rhl`, `--remove-hardlinks`: Remove hard links and replace them with a copy of the linked file.
-   `-Rsl`, `--remove-symlinks`, `--remove-symboliclinks`: Remove symbolic links and replace them with a copy of the linked file.
-   `-R`, `--remove`: Same as `-Rhl -Rsl`.
-   `-sro`, `--set-readonly`: Set the read-only attribute on newly created sym/hard-links.
-   `-uro`, `--update-readonly`: Set the read-only attribute to existing sym/hard-links.
-   `-ro`, `--readonly`: Same as `-sro -uro`.

### Examples 💡

```batch
# Scan the current directory for duplicates and show info only
DupMerge --info .

# Create hardlinks for duplicates in multiple directories, using 4 threads
DupMerge.exe -t 4 C:\path\to\dir1 C:\path\to\dir2

# Delete all symbolic links in the specified directory
DupMerge.exe --delete-symlinks C:\path\to\dir
```

## ⚙️ How it works

```mermaid
flowchart TD
    A["Folders to scan"] --> B["Crawler threads walk the folders<br/>(-t, default: CPU cores, up to 8)"]
    B --> C{"Size within<br/>-m … -M?"}
    C -- no --> X(["skipped"])
    C -- yes --> D["Group by file size<br/>only same-size files are ever compared"]
    D --> E{"Already a<br/>hard or symbolic link?"}
    E -- yes --> L{"Link options"}
    L -- "-D…" --> L1(["delete the link"])
    L -- "-R…" --> L2(["replace the link with a real copy"])
    L -- "-uro" --> L3(["set read-only"])
    L -- "none, or -v" --> L4(["keep, count it"])
    E -- no --> F{"-v info only?"}
    F -- yes --> R(["report, change nothing"])
    F -- no --> G{"SHA-512 equal to a file<br/>of the same size?"}
    G -- no --> K(["remember it for later files"])
    G -- yes --> H{"Every byte equal?<br/>blocks compared from both ends inward"}
    H -- no --> K
    H -- yes --> I["Create a hard link beside the duplicate<br/>(-s: fall back to a symbolic link)"]
    I --> J["Swap it in place of the duplicate<br/>rolled back if any step fails"]
    J --> M(["-sro: mark it read-only"])
```

1. **Crawl.** Several threads walk the folders at once and skip files outside the size limits.
2. **Group by size.** Two files can only be equal if they are the same length, so a file is only
   ever compared with files of its own size, and each size group is handled by one thread at a time.
3. **Existing links.** A file that is already a hard or symbolic link is counted, and the link
   options decide whether it is deleted, turned back into a real copy, or marked read-only.
4. **Compare.** A new file is first compared by its SHA-512 checksum, which is computed once per file
   and cached. Only when the checksums match are the files compared byte for byte, alternating blocks
   from the start and the end so that a difference shows up as early as possible.
5. **Link.** A duplicate is replaced by a hard link to an earlier copy. With `-s`, a symbolic link
   is used wherever a hard link is not possible, for example across volumes. The link is created
   next to the file first and only then swapped into its place, so a failure part-way through
   leaves the original file in place.

## 🛠️ Building

DupMerge is developed in C# and can be compiled using the .NET SDK. You need the .NET 10 SDK (it compiles the sibling extension library) plus the .NET 7 and 8 targeting packs.

```batch
# Clone the repository
git clone https://github.com/Hawkynt/DupMerge.git

# DupMerge builds against the sources of C--FrameworkExtensions.
# Clone it into a parallel directory named Framework.
git clone https://github.com/Hawkynt/C--FrameworkExtensions.git Framework

# Navigate to the project directory
cd DupMerge

# Build the project
dotnet build
```

This will compile the application and place the executable in the `bin/` directory. For a single self-contained binary like the released one:

```batch
dotnet publish DupMerge/DupMerge.csproj -r win-x64 -c Release -f net7.0 --self-contained -p:PublishSingleFile=true
```

## 🤝 Contributing

We welcome contributions to DupMerge! If you have a bug report, feature request, or a patch, please feel free to submit an issue or pull request on GitHub.

## ❤️ Support

If this project saves you time or money, consider supporting its development:

[![GitHub Sponsors](https://img.shields.io/badge/GitHub-Sponsor-EA4AAA?logo=githubsponsors)](https://github.com/sponsors/Hawkynt)
[![PayPal](https://img.shields.io/badge/PayPal-Donate-00457C?logo=paypal)](https://www.paypal.me/hawkynt)

## 📜 License

Licensed under LGPL-3.0-or-later — see [LICENSE](LICENSE).