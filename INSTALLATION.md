# Installation Guide

## Prerequisites

1. **Visual Studio** (any version from 2017 onwards)
   - Download from: https://visualstudio.microsoft.com/downloads/
   - Choose "Community" edition (free)
   - During installation, make sure to select ".NET desktop development" workload

2. **Alternative: Visual Studio Build Tools**
   - If you don't want the full Visual Studio IDE
   - Download from: https://visualstudio.microsoft.com/downloads/#build-tools-for-visual-studio-2022
   - Install with ".NET desktop build tools" workload

3. **EPPlus NuGet Package**
   - The application requires EPPlus 4.5.3.3 for Excel file processing
   - This will be automatically installed when you build the project

## Building the Application

### Method 1: Using Visual Studio
1. Open `ProjetBiat.sln` in Visual Studio
2. Press `Ctrl+Shift+B` or go to `Build > Build Solution`
3. The executable will be created in `bin\Debug\ProjetBiat.exe`

### Method 2: Using Command Line
1. Open Command Prompt or PowerShell
2. Navigate to the project directory
3. Run the provided `build.bat` file:
   ```
   build.bat
   ```

### Method 3: Using MSBuild directly
If you have MSBuild in your PATH:
```
msbuild ProjetBiat.sln /p:Configuration=Debug
```

## Running the Application

1. Navigate to `bin\Debug\` folder
2. Run `ProjetBiat.exe`

## Troubleshooting

### "MSBuild not found" error
- Install Visual Studio or Build Tools as described above
- Make sure the ".NET desktop development" workload is installed

### "Framework not found" error
- Install .NET Framework 4.7.2 or later
- Download from: https://dotnet.microsoft.com/download/dotnet-framework

### Build errors
- Make sure all files are present in the project
- Check that the project file (`ProjetBiat.csproj`) is not corrupted
- Try cleaning and rebuilding the solution

## File Structure

```
ProjetBiat/
├── Form1.cs                 # Main form logic
├── Form1.Designer.cs        # Form design
├── SimpleExcelProcessor.cs  # CSV processing logic
├── Program.cs              # Application entry point
├── ProjetBiat.csproj       # Project file
├── ProjetBiat.sln          # Solution file
├── sample_data.csv         # Sample data file
├── build.bat              # Build script
├── README.md              # Usage instructions
└── INSTALLATION.md        # This file
```

## Excel File Support

This application directly supports Excel files (.xlsx and .xls formats):

1. **Supported Formats:**
   - Excel 2007+ (.xlsx)
   - Excel 97-2003 (.xls)

2. **Data Structure:**
   - The application reads from the first worksheet
   - Expected columns: Salary, RIB, Employee Name, Employee Number
   - All data is read as text for processing

3. **File Requirements:**
   - Excel files should not be open when reading
   - Files should be properly formatted with data in the first worksheet
   - The application will read all rows and columns from the worksheet 