using System;
using System.Text;
using System.Runtime.InteropServices;

namespace SystemInfoApp
{
    class Program
    {
        // Импорт необходимых функций из Win32 API

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
        public static extern bool GetComputerName(StringBuilder lpBuffer, ref int nSize);

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
        public static extern uint GetWindowsDirectory(StringBuilder lpBuffer, uint uSize);

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
        public static extern uint GetSystemDirectory(StringBuilder lpBuffer, uint uSize);

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
        public static extern uint GetTempPath(int nBufferLength, StringBuilder lpBuffer);

        [DllImport("kernel32.dll")]
        public static extern uint GetVersion();

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
        public static extern bool GetVersionEx(ref OSVERSIONINFOEX osVersionInfo);

        // Структура для получения информации о версии ОС
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        public struct OSVERSIONINFOEX
        {
            public int dwOSVersionInfoSize;
            public uint dwMajorVersion;
            public uint dwMinorVersion;
            public uint dwBuildNumber;
            public uint dwPlatformId;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
            public string szCSDVersion;
            public ushort wServicePackMajor;
            public ushort wServicePackMinor;
            public ushort wSuiteMask;
            public byte wProductType;
            public byte wReserved;
        }

        static void Main(string[] args)
        {
            Console.WriteLine("=== Системная информация ===\n");

            // 1. Получение имени компьютера
            int bufferSize = 256;
            StringBuilder computerName = new StringBuilder(bufferSize);
            GetComputerName(computerName, ref bufferSize);
            Console.WriteLine($"Имя компьютера: {computerName}");

            // 2. Получение путей к системным каталогам
            StringBuilder windowsDir = new StringBuilder(256);
            GetWindowsDirectory(windowsDir, (uint)windowsDir.Capacity);
            Console.WriteLine($"Каталог Windows: {windowsDir}");

            StringBuilder systemDir = new StringBuilder(256);
            GetSystemDirectory(systemDir, (uint)systemDir.Capacity);
            Console.WriteLine($"Системный каталог: {systemDir}");

            StringBuilder tempPath = new StringBuilder(256);
            GetTempPath(tempPath.Capacity, tempPath);
            Console.WriteLine($"Каталог временных файлов: {tempPath}");

            // 3. Получение версии операционной системы
            uint version = GetVersion();
            uint majorVersion = version & 0xFF;
            uint minorVersion = (version >> 8) & 0xFF;
            uint buildNumber = 0;

            if (version < 0x80000000)
            {
                buildNumber = (version >> 16) & 0xFFFF;
            }

            Console.WriteLine($"\nВерсия ОС (через GetVersion): {majorVersion}.{minorVersion}.{buildNumber}");

            // Альтернативный способ через GetVersionEx
            OSVERSIONINFOEX osInfo = new OSVERSIONINFOEX();
            osInfo.dwOSVersionInfoSize = Marshal.SizeOf(typeof(OSVERSIONINFOEX));

            if (GetVersionEx(ref osInfo))
            {
                Console.WriteLine($"Версия ОС (через GetVersionEx): {osInfo.dwMajorVersion}.{osInfo.dwMinorVersion}.{osInfo.dwBuildNumber}");
                Console.WriteLine($"Платформа: {osInfo.dwPlatformId}");
                Console.WriteLine($"Сервис-пак: {osInfo.szCSDVersion}");
            }

            Console.WriteLine("\n=== Завершено ===");
            Console.ReadKey();
        }
    }
}