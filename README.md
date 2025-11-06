# Assignment 3 – Grading System (C#)

A C# console application that converts numeric grades to letter grades and vice versa.  
This project demonstrates nested conditional logic, `if-else` statements, `switch` statements, and basic input parsing.

---

## Description
The program prompts the user to choose a grade conversion direction:  
1️⃣ Numeric → Letter  
2️⃣ Letter → Numeric  

Depending on the selection, it performs the appropriate conversion and displays the result.  
The application illustrates decision-making structures and validates user input through conditional checks.

---

## Features
- Accepts **numeric grades (0–100)** and converts them to letters (`A`–`F`).
- Accepts **letter grades (A–F)** and returns the numeric range.
- Demonstrates:
  - `if-else` statements for numeric-to-letter conversion.
  - `switch` statement for letter-to-numeric conversion.
- Handles invalid menu input with an error message.
- Converts user input to uppercase using `char.ToUpper()` for flexible input handling.

---

## Core Logic
1. Display program instructions and input options.  
2. Read the user’s choice (`1` or `2`).  
3. If `1`:  
   - Read an integer grade.  
   - Use nested `if-else` to determine and print the corresponding letter grade.  
4. If `2`:  
   - Read a single-character letter grade.  
   - Use `switch` to print the numeric grade range.  
5. Else:  
   - Print an “Invalid input” message.  

---

## Input Validation
- Checks for valid menu option (`1` or `2`).  
- Accepts integer grades only within `0–100`.  
- Uses `char.ToUpper()` to handle lowercase letter input.  

---

## Build & Run

### Requirements
- .NET 6.0 SDK or newer

### Execution
Run the program from Visual Studio or the terminal:
```bash
dotnet run
