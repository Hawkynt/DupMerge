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