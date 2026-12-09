// BarunaTools.exe — launcher Baruna tools
// Membuka jendela aplikasi (Edge/Chrome mode --app):
//   1. index.html di sebelah exe        -> offline penuh
//   2. ..\index.html (di dalam repo)    -> offline penuh
//   3. https://b4run404.github.io/baruna-tools/  (butuh internet)
// Compile:
//   csc /nologo /target:winexe /out:BarunaTools.exe /win32icon:baruna.ico BarunaTools.cs

using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;

static class BarunaTools
{
    [STAThread]
    static void Main()
    {
        string exeDir = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
        if (string.IsNullOrEmpty(exeDir)) exeDir = Environment.CurrentDirectory;

        string[] kandidat =
        {
            Path.Combine(exeDir, "index.html"),
            Path.Combine(exeDir, "baruna-tools", "index.html"),
            Path.GetFullPath(Path.Combine(exeDir, "..", "index.html"))
        };

        string url = "https://b4run404.github.io/baruna-tools/";
        foreach (string p in kandidat)
        {
            try
            {
                if (File.Exists(Path.GetFullPath(p)))
                {
                    url = new Uri(Path.GetFullPath(p)).AbsoluteUri;
                    break;
                }
            }
            catch { }
        }

        string browser = CariBrowser();
        if (browser != null)
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = browser,
                Arguments = "--app=\"" + url + "\" --window-size=1280,860",
                UseShellExecute = false
            });
            return;
        }

        // cadangan: browser default (jendela biasa)
        try { Process.Start(new ProcessStartInfo(url) { UseShellExecute = true }); }
        catch { }
    }

    static string CariBrowser()
    {
        string[] roots =
        {
            Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),
            Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData)
        };
        string[] jalur =
        {
            Path.Combine("Microsoft", "Edge", "Application", "msedge.exe"),
            Path.Combine("Google", "Chrome", "Application", "chrome.exe"),
            Path.Combine("Chromium", "Application", "chrome.exe")
        };
        foreach (string root in roots)
        {
            if (string.IsNullOrEmpty(root)) continue;
            foreach (string j in jalur)
            {
                string p = Path.Combine(root, j);
                if (File.Exists(p)) return p;
            }
        }
        return null;
    }
}
