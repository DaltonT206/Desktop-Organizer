using System;
using System.Formats.Tar;
using System.IO;
using System.Security.Cryptography.X509Certificates;
string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
string[] files = Directory.GetFiles(desktopPath);

string[] folderNames = { "Images", "Documents", "Videos", "Music", "Other", "Programs", "PS2 Roms", "PSX Roms", "Zips","Ps3 SYS", "NES Roms", "Splits", "ShortCuts","GBA Games", "Wii Software"};

foreach (string folder in folderNames)
{
    string folderPath = Path.Combine(desktopPath, folder);
    if (!Directory.Exists(folderPath))
    {
        Directory.CreateDirectory(folderPath);
        Console.WriteLine($"(folder) folder Created!");
    }

    else
    {
        Console.WriteLine($"(folder) folder allready exists!");
    }
}

foreach (string file in files)
{
    string fileName = Path.GetFileName(file);
    string extension = Path.GetExtension(file);

    Console.WriteLine($"{fileName} -> {extension}");

    string targetFolder;

    if (extension == ".png" || extension == ".jpg" || extension == ".jpeg" || extension == ".gif")
        targetFolder = "Images";
    else if (extension == ".txt" || extension == ".docx" || extension == ".pdf" || extension == ".xlsx")
        targetFolder = "Documents";
    else if (extension == ".mp4" || extension == ".mov" || extension == ".avi" || extension == ".mkv")
        targetFolder = "Videos";
    else if (extension == ".mp3" || extension == ".wav" || extension == ".flac")
        targetFolder = "Music";
    else if (extension == ".exe" || extension == ".msi")
        targetFolder = "Programs";
    else if (extension == ".Iso")
        targetFolder = "PS2 Roms";
    else if (extension == ".Bin" || extension == ".Cue")
        targetFolder = "PSX Roms";
    else if (extension == ".zip" || extension == ".7z" || extension == ".rar")
        targetFolder = "Zips";
    else if (extension == ".sys")
        targetFolder = "Ps3 SYS";
    else if (extension == ".nes")
        targetFolder = "NES Roms";
    else if (extension == ".lss")
        targetFolder = "Splits";
    else if (extension == ".url")
        targetFolder = "ShortCuts";
    else if (extension == ".gba")
        targetFolder = "GBA Games";
    else if (extension == ".wad" || extension == ".wbfs")
        targetFolder = "Wii Software";
    else
        targetFolder = "Other";

    string destinationPath = Path.Combine(desktopPath, targetFolder, fileName);

    try
    {
        File.Move(file, destinationPath);
        Console.WriteLine($"Moved {fileName} -> {targetFolder}");
    }

    catch (Exception ex)
    {
        Console.WriteLine($"Could Not Move {fileName}: {ex.Message}");
    }
}




