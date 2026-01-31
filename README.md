# Minesweeper

Simple Minesweeper game written in C# using WinForms and MVP design pattern.

## Prerequisites

- Windows 10/11
- [Visual Studio 2019+](https://visualstudio.microsoft.com/fr/vs/community/) with the **".NET Desktop Development"** workload

## Getting Started

1. Open `Minesweeper.sln` in Visual Studio
2. If NuGet packages are missing, go to **Tools > NuGet Package Manager > Manage NuGet Packages for Solution** and restore them (make sure the package source is set to **nuget.org**)
3. Press **F5** to build and run

## How to Play

- **Left click** to reveal a cell
- **Right click** to place a flag
- Numbers indicate how many adjacent mines surround a cell
- Reveal all non-mine cells to win
