# Vocabulary Quiz — Assignment

This project is a Windows Forms application written in C# for Visual Studio. It was created as a student assignment to help users memorize words by loading word-meaning pairs from a text file and presenting them as a multiple-choice quiz.

- **Course:** Spring 2024

## Contents

- `Program.cs` — Application entry point.
- `Menu.cs` — Main menu form.
- `Sorular.cs` — Quiz logic and UI.
- `*.txt` — Word-meaning pair files used as dictionaries (tab-separated).

## Requirements

- Windows
- .NET 9 SDK
- Visual Studio with the Windows Forms workload

## Build & Run

1. Open the solution in Visual Studio.
2. Set the project as the startup project.
3. Build and run (F5 or Ctrl+F5).

Alternatively, use the .NET CLI:

```ps1
dotnet restore
dotnet run --project vocabulary-quiz.csproj
```

## Usage

1. Select a dictionary file (`.txt`) from the dropdown.
2. Start the quiz — each question shows a word and four possible meanings.
3. Select the correct meaning. Correct answers are highlighted green, wrong answers red.
4. Your score is tracked and displayed at the end of the quiz.

The dictionary files must be tab-separated in the format:

```
word\tmeaning
```

## Notes

- This is an educational example and kept intentionally simple.
- The quiz avoids repeating questions within the same session.

## Author

Abdülsamet Akan

## License

[MIT](https://opensource.org/licenses/MIT)