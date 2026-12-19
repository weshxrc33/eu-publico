// Dll : mscorlib.dll
// Namespace: System
[ComVisible(true)]
public static class Environment // TypeDefIndex: 40166
{

	// Fields
	private const string mono_corlib_version = "1A5E0066-58DC-428A-B21C-0AD6CDAE2789";
	private static string nl; // 0x0
	private static OperatingSystem os; // 0x8

	// Properties
	public static string CurrentDirectory { get; }
	public static int CurrentManagedThreadId { get; }
	public static bool HasShutdownStarted { get; }
	public static string NewLine { get; }
	internal static PlatformID Platform { get; }
	public static OperatingSystem OSVersion { get; }
	public static string StackTrace { get; }
	public static int TickCount { get; }
	public static int ProcessorCount { get; }
	internal static bool IsRunningOnWindows { get; }

	// Methods

	// RVA: 0x8BBDB34 Offset: 0x8BBDB34 VA: 0x8BBDB34
	internal static string GetResourceString(string key) { }

	// RVA: 0x8BBFA10 Offset: 0x8BBFA10 VA: 0x8BBFA10
	internal static string GetResourceString(string key, object[] values) { }

	// RVA: 0x8BC1D5C Offset: 0x8BC1D5C VA: 0x8BC1D5C
	internal static string GetResourceStringEncodingName(int codePage) { }

	// RVA: 0x8BC1F4C Offset: 0x8BC1F4C VA: 0x8BC1F4C
	public static string get_CurrentDirectory() { }

	// RVA: 0x8BC1F54 Offset: 0x8BC1F54 VA: 0x8BC1F54
	public static int get_CurrentManagedThreadId() { }

	// RVA: 0x8BC1F78 Offset: 0x8BC1F78 VA: 0x8BC1F78
	public static bool get_HasShutdownStarted() { }

	// RVA: 0x8BC1F7C Offset: 0x8BC1F7C VA: 0x8BC1F7C
	private static string GetNewLine() { }

	// RVA: 0x8BC1F80 Offset: 0x8BC1F80 VA: 0x8BC1F80
	public static string get_NewLine() { }

	[CompilerGenerated]
	// RVA: 0x8BC2010 Offset: 0x8BC2010 VA: 0x8BC2010
	internal static PlatformID get_Platform() { }

	// RVA: 0x8BC2014 Offset: 0x8BC2014 VA: 0x8BC2014
	internal static string GetOSVersionString() { }

	// RVA: 0x8BC2018 Offset: 0x8BC2018 VA: 0x8BC2018
	public static OperatingSystem get_OSVersion() { }

	// RVA: 0x8BC20FC Offset: 0x8BC20FC VA: 0x8BC20FC
	internal static Version CreateVersionFromString(string info) { }

	// RVA: 0x8BC2314 Offset: 0x8BC2314 VA: 0x8BC2314
	public static string get_StackTrace() { }

	// RVA: 0x8BC238C Offset: 0x8BC238C VA: 0x8BC238C
	public static int get_TickCount() { }

	// RVA: 0x8BC2390 Offset: 0x8BC2390 VA: 0x8BC2390
	public static void Exit(int exitCode) { }

	// RVA: 0x8BC2394 Offset: 0x8BC2394 VA: 0x8BC2394
	internal static string internalGetEnvironmentVariable_native(IntPtr variable) { }

	// RVA: 0x8BC2398 Offset: 0x8BC2398 VA: 0x8BC2398
	internal static string internalGetEnvironmentVariable(string variable) { }

	// RVA: 0x8BC2464 Offset: 0x8BC2464 VA: 0x8BC2464
	public static string GetEnvironmentVariable(string variable) { }

	// RVA: 0x8BC2468 Offset: 0x8BC2468 VA: 0x8BC2468
	public static string GetFolderPath(Environment.SpecialFolder folder) { }

	// RVA: 0x8BC24F0 Offset: 0x8BC24F0 VA: 0x8BC24F0
	private static string GetWindowsFolderPath(int folder) { }

	// RVA: 0x8BC24AC Offset: 0x8BC24AC VA: 0x8BC24AC
	public static string GetFolderPath(Environment.SpecialFolder folder, Environment.SpecialFolderOption option) { }

	// RVA: 0x8BC2A38 Offset: 0x8BC2A38 VA: 0x8BC2A38
	private static string ReadXdgUserDir(string config_dir, string home_dir, string key, string fallback) { }

	// RVA: 0x8BC2510 Offset: 0x8BC2510 VA: 0x8BC2510
	internal static string UnixGetFolderPath(Environment.SpecialFolder folder, Environment.SpecialFolderOption option) { }

	// RVA: 0x8BC2EF8 Offset: 0x8BC2EF8 VA: 0x8BC2EF8
	public static void FailFast(string message, Exception exception) { }

	// RVA: 0x8BC2F00 Offset: 0x8BC2F00 VA: 0x8BC2F00
	internal static void FailFast(string message, Exception exception, string errorSource) { }

	// RVA: 0x8BC2F04 Offset: 0x8BC2F04 VA: 0x8BC2F04
	public static int get_ProcessorCount() { }

	// RVA: 0x8BC24F4 Offset: 0x8BC24F4 VA: 0x8BC24F4
	internal static bool get_IsRunningOnWindows() { }

	// RVA: 0x8BC2F08 Offset: 0x8BC2F08 VA: 0x8BC2F08
	internal static string GetMachineConfigPath() { }

	// RVA: 0x8BC2EF4 Offset: 0x8BC2EF4 VA: 0x8BC2EF4
	internal static string internalGetHome() { }

	// RVA: 0x8BC2F0C Offset: 0x8BC2F0C VA: 0x8BC2F0C
	internal static int GetPageSize() { }

	// RVA: 0x8BC2F10 Offset: 0x8BC2F10 VA: 0x8BC2F10
	internal static string GetStackTrace(Exception e, bool needFileInfo) { }
}

// Dll : mscorlib.dll
// Namespace: 
[ComVisible(true)]
public enum SpecialFolder // TypeDefIndex: 40164
{

	// Fields
	public int value__; // 0x0
	public const Environment.SpecialFolder MyDocuments = 5;
	public const Environment.SpecialFolder Desktop = 0;
	public const Environment.SpecialFolder MyComputer = 17;
	public const Environment.SpecialFolder Programs = 2;
	public const Environment.SpecialFolder Personal = 5;
	public const Environment.SpecialFolder Favorites = 6;
	public const Environment.SpecialFolder Startup = 7;
	public const Environment.SpecialFolder Recent = 8;
	public const Environment.SpecialFolder SendTo = 9;
	public const Environment.SpecialFolder StartMenu = 11;
	public const Environment.SpecialFolder MyMusic = 13;
	public const Environment.SpecialFolder DesktopDirectory = 16;
	public const Environment.SpecialFolder Templates = 21;
	public const Environment.SpecialFolder ApplicationData = 26;
	public const Environment.SpecialFolder LocalApplicationData = 28;
	public const Environment.SpecialFolder InternetCache = 32;
	public const Environment.SpecialFolder Cookies = 33;
	public const Environment.SpecialFolder History = 34;
	public const Environment.SpecialFolder CommonApplicationData = 35;
	public const Environment.SpecialFolder System = 37;
	public const Environment.SpecialFolder ProgramFiles = 38;
	public const Environment.SpecialFolder MyPictures = 39;
	public const Environment.SpecialFolder CommonProgramFiles = 43;
	public const Environment.SpecialFolder MyVideos = 14;
	public const Environment.SpecialFolder NetworkShortcuts = 19;
	public const Environment.SpecialFolder Fonts = 20;
	public const Environment.SpecialFolder CommonStartMenu = 22;
	public const Environment.SpecialFolder CommonPrograms = 23;
	public const Environment.SpecialFolder CommonStartup = 24;
	public const Environment.SpecialFolder CommonDesktopDirectory = 25;
	public const Environment.SpecialFolder PrinterShortcuts = 27;
	public const Environment.SpecialFolder Windows = 36;
	public const Environment.SpecialFolder UserProfile = 40;
	public const Environment.SpecialFolder SystemX86 = 41;
	public const Environment.SpecialFolder ProgramFilesX86 = 42;
	public const Environment.SpecialFolder CommonProgramFilesX86 = 44;
	public const Environment.SpecialFolder CommonTemplates = 45;
	public const Environment.SpecialFolder CommonDocuments = 46;
	public const Environment.SpecialFolder CommonAdminTools = 47;
	public const Environment.SpecialFolder AdminTools = 48;
	public const Environment.SpecialFolder CommonMusic = 53;
	public const Environment.SpecialFolder CommonPictures = 54;
	public const Environment.SpecialFolder CommonVideos = 55;
	public const Environment.SpecialFolder Resources = 56;
	public const Environment.SpecialFolder LocalizedResources = 57;
	public const Environment.SpecialFolder CommonOemLinks = 58;
	public const Environment.SpecialFolder CDBurning = 59;
}

// Dll : mscorlib.dll
// Namespace: 
public enum SpecialFolderOption // TypeDefIndex: 40165
{

	// Fields
	public int value__; // 0x0
	public const Environment.SpecialFolderOption None = 0;
	public const Environment.SpecialFolderOption DoNotVerify = 16384;
	public const Environment.SpecialFolderOption Create = 32768;
}
