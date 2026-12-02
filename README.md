# Memory Match

Memory Match is a desktop card-matching game built with C# and WPF.

## Features

-   Three difficulty levels:
    -   **Easy** --- 4×4 board (8 pairs)
    -   **Medium** --- 6×6 board (18 pairs)
    -   **Hard** --- 8×8 board (32 pairs)
-   Three card themes: **Emojis**, **Animals**, and **Nature**.
-   Randomized card placement at the start of each game.
-   Move counter and game timer.
-   Pause and resume gameplay.
-   Automatic matching check and card reset after an incorrect pair.
-   Victory screen showing the final time and number of moves.
-   Play Again and Main Menu navigation.
-   Theme-based colors for the game board and victory screen, with a
    neutral main menu.

## Built With

-   C#
-   WPF (Windows Presentation Foundation)
-   .NET 10 (`net10.0-windows`)
-   XAML

## Requirements

-   Windows
-   .NET 10 SDK
-   Visual Studio with the **.NET desktop development** workload

## Run the Project

1.  Clone or download this repository.
2.  Open `MemoryMatch.slnx` or the `MemoryMatch.csproj` file in Visual
    Studio.
3.  Restore NuGet packages if prompted.
4.  Build the solution.
5.  Run the project.

## How to Play

1.  Choose a difficulty level.
2.  Choose a card theme.
3.  Select **Start Game**.
4.  Flip two cards at a time to find matching pairs.
5.  Try to find all pairs using as few moves and as little time as
    possible.
6.  Use **Pause** to pause the game, **Resume** to continue, or **Menu**
    to return to the main menu.

## Project Structure

-   `MainWindow.xaml` --- main application window and navigation frame.
-   `MenuPage.xaml` / `MenuPage.xaml.cs` --- difficulty and theme
    selection.
-   `GamePage.xaml` / `GamePage.xaml.cs` --- game board, card
    generation, matching logic, timer, and pause functionality.
-   `VictoryPage.xaml` / `VictoryPage.xaml.cs` --- end-of-game results
    and replay/navigation actions.
-   `Card.cs` --- card data model.
-   `Dictionary.xaml` --- shared button and card styles.

## Status

MVP completed.
