using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Linq;
using System.Collections.Generic;

class Program
{
    [DllImport("user32.dll")]
    static extern bool SetForegroundWindow(IntPtr hWnd);

    [DllImport("user32.dll")]
    static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);
    
    [DllImport("user32.dll")]
    static extern bool IsIconic(IntPtr hWnd);

    [DllImport("user32.dll", SetLastError = true)]
    static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

    [DllImport("user32.dll")]
    static extern uint GetWindowThreadProcessId(IntPtr hWnd, IntPtr ProcessId);

    [DllImport("kernel32.dll")]
    static extern uint GetCurrentThreadId();

    [DllImport("user32.dll")]
    static extern bool AttachThreadInput(uint idAttach, uint idAttachTo, bool fAttach);

    [DllImport("user32.dll")]
    static extern IntPtr GetForegroundWindow();

    const int SW_RESTORE = 9;
    const int SW_SHOW = 5;

    static void ForceForegroundWindow(IntPtr hWnd)
    {
        uint foreThread = GetWindowThreadProcessId(GetForegroundWindow(), IntPtr.Zero);
        uint appThread = GetCurrentThreadId();
        bool attached = false;
        
        if (foreThread != appThread && foreThread != 0)
        {
            attached = AttachThreadInput(appThread, foreThread, true);
        }

        if (IsIconic(hWnd))
        {
            ShowWindow(hWnd, SW_RESTORE);
        }
        else
        {
            ShowWindow(hWnd, SW_SHOW);
        }

        SetForegroundWindow(hWnd);

        if (attached)
        {
            AttachThreadInput(appThread, foreThread, false);
        }
    }

    static readonly Dictionary<string, string> Aliases = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        { "ppt", "POWERPNT" },
        { "chrome", "chrome" },
        { "zen", "zen" },
        { "obsidian", "Obsidian" },
        { "antigravity", "antigravity" }
    };

    static readonly Dictionary<string, string> Executables = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        { "ppt", "powerpnt" },
        { "chrome", "chrome" },
        { "zen", "zen" },
        { "obsidian", "obsidian" },
        { "antigravity", "antigravity" }
    };

    static void Main(string[] args)
    {
        if (args.Length == 0)
        {
            Console.WriteLine("====== 极速窗口切换工具 ======");
            Console.WriteLine("用法:");
            Console.WriteLine("  sw <应用名>      - 将此应用的窗口切换到最前方（毫秒级无强制最大化）");
            Console.WriteLine("  sw new <应用名>  - 强制开启该应用的新界面 / 新实例");
            Console.WriteLine("\n支持快捷别名的应用:");
            Console.WriteLine("  ppt, chrome, zen, obsidian, antigravity");
            return;
        }

        bool createNew = false;
        string target = string.Empty;

        if (args[0].Equals("new", StringComparison.OrdinalIgnoreCase) && args.Length > 1)
        {
            createNew = true;
            target = args[1];
        }
        else
        {
            target = args[0];
        }

        string procName = Aliases.ContainsKey(target) ? Aliases[target] : target;
        string exeName = Executables.ContainsKey(target) ? Executables[target] : target;

        if (createNew)
        {
            Console.WriteLine("正在启动新界面: " + exeName + " ...");
            StartNew(exeName);
            return;
        }

        var processes = Process.GetProcessesByName(procName);
        if (processes.Length == 0)
        {
            processes = Process.GetProcesses().Where(p => p.MainWindowHandle != IntPtr.Zero && p.ProcessName.ToLower().Contains(procName.ToLower())).ToArray();
        }

        IntPtr targetHWnd = IntPtr.Zero;
        
        foreach (var p in processes)
        {
            if (p.MainWindowHandle != IntPtr.Zero)
            {
                targetHWnd = p.MainWindowHandle;
                break;
            }
        }

        if (targetHWnd != IntPtr.Zero)
        {
            ForceForegroundWindow(targetHWnd);
        }
        else
        {
            Console.WriteLine("未检测到正在运行的 " + target + " 窗口，自动通过命令启动新实例...");
            StartNew(exeName);
        }
    }

    static void StartNew(string exeName)
    {
        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = exeName,
                UseShellExecute = true
            });
        }
        catch (Exception ex)
        {
            Console.WriteLine("无法通过快捷方式调用启动 " + exeName + ": " + ex.Message);
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = "cmd.exe",
                    Arguments = "/c start \"\" \"" + exeName + "\"",
                    UseShellExecute = false,
                    CreateNoWindow = true
                });
            }
            catch (Exception ex2)
            {
                Console.WriteLine("CMD 备用方式启动失败: " + ex2.Message);
            }
        }
    }
}
