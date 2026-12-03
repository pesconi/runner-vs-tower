# Runs a program on a Windows desktop of its own (never shown), waits for it and returns its exit code.
# T-FOCO (docs/decisoes.md, 2026-12-03, user: "a unity as vezes aparece tomando o foco da tela por menos de 1 segundo"): every batch Unity
# launch took the keyboard focus from whatever was in front (a game, a browser), also when started hidden: Unity opens a
# console and a window of its own and activates them. Windows on another desktop cannot be activated on the user's, so
# the batch runs (and the processes they start) stay out of the way; rendering with a GPU works there as usual.
#   powershell -NoProfile -ExecutionPolicy Bypass -File Tools/run-hidden.ps1 <program> [arguments...]
$program, $rest = $args
if (-not $program) { Write-Error "usage: run-hidden.ps1 <program> [arguments...]"; exit 2 }
$quoted = foreach ($a in @($program) + $rest) { if ($a -match '[\s"]') { '"' + ($a -replace '(\*)"', '$1$1\"' -replace '(\+)$', '$1$1') + '"' } else { $a } }
Add-Type @"
using System;
using System.Runtime.InteropServices;
public static class BatchDesktop {
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    struct STARTUPINFO {
        public int cb; public string lpReserved, lpDesktop, lpTitle;
        public int dwX, dwY, dwXSize, dwYSize, dwXCountChars, dwYCountChars, dwFillAttribute, dwFlags;
        public short wShowWindow, cbReserved2; public IntPtr lpReserved2, hStdInput, hStdOutput, hStdError;
    }
    [StructLayout(LayoutKind.Sequential)]
    struct PROCESS_INFORMATION { public IntPtr hProcess, hThread; public int dwProcessId, dwThreadId; }
    [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    static extern IntPtr CreateDesktopW(string name, IntPtr device, IntPtr devmode, int flags, uint access, IntPtr security);
    [DllImport("user32.dll")] static extern bool CloseDesktop(IntPtr desktop);
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    static extern bool CreateProcessW(string application, System.Text.StringBuilder commandLine, IntPtr processSecurity, IntPtr threadSecurity,
        bool inherit, uint flags, IntPtr environment, string directory, ref STARTUPINFO startup, out PROCESS_INFORMATION information);
    [DllImport("kernel32.dll")] static extern uint WaitForSingleObject(IntPtr handle, uint milliseconds);
    [DllImport("kernel32.dll")] static extern bool GetExitCodeProcess(IntPtr process, out uint code);
    [DllImport("kernel32.dll")] static extern bool CloseHandle(IntPtr handle);

    public static int Run(string commandLine) {
        const uint GenericAll = 0x10000000, NewConsole = 0x00000010, Infinite = 0xFFFFFFFF;
        const string Name = "JungleDegreeBatch";
        IntPtr desktop = CreateDesktopW(Name, IntPtr.Zero, IntPtr.Zero, 0, GenericAll, IntPtr.Zero);
        if (desktop == IntPtr.Zero) throw new System.ComponentModel.Win32Exception(Marshal.GetLastWin32Error(), "CreateDesktop");
        try {
            var startup = new STARTUPINFO { lpDesktop = Name };
            startup.cb = Marshal.SizeOf(startup);
            PROCESS_INFORMATION information;
            if (!CreateProcessW(null, new System.Text.StringBuilder(commandLine), IntPtr.Zero, IntPtr.Zero, false, NewConsole, IntPtr.Zero, null,
                    ref startup, out information))
                throw new System.ComponentModel.Win32Exception(Marshal.GetLastWin32Error(), "CreateProcess");
            WaitForSingleObject(information.hProcess, Infinite);
            uint code;
            GetExitCodeProcess(information.hProcess, out code);
            CloseHandle(information.hThread);
            CloseHandle(information.hProcess);
            return unchecked((int)code);
        } finally { CloseDesktop(desktop); }
    }
}
"@
exit [BatchDesktop]::Run($quoted -join ' ')
