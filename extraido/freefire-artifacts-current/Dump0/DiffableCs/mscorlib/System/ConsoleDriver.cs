// Dll : mscorlib.dll
// Namespace: System
internal static class ConsoleDriver // TypeDefIndex: 40174
{

	// Fields
	internal static IConsoleDriver driver; // 0x0
	private static bool is_console; // 0x8
	private static bool called_isatty; // 0x9

	// Properties
	public static bool IsConsole { get; }

	// Methods

	// RVA: 0x8BC4ECC Offset: 0x8BC4ECC VA: 0x8BC4ECC
	private static void .cctor() { }

	// RVA: 0x8BC4F98 Offset: 0x8BC4F98 VA: 0x8BC4F98
	private static IConsoleDriver CreateNullConsoleDriver() { }

	// RVA: 0x8BC4FDC Offset: 0x8BC4FDC VA: 0x8BC4FDC
	private static IConsoleDriver CreateWindowsConsoleDriver() { }

	// RVA: 0x8BC5034 Offset: 0x8BC5034 VA: 0x8BC5034
	private static IConsoleDriver CreateTermInfoDriver(string term) { }

	// RVA: 0x8BC4790 Offset: 0x8BC4790 VA: 0x8BC4790
	public static ConsoleKeyInfo ReadKey(bool intercept) { }

	// RVA: 0x8BC3CF0 Offset: 0x8BC3CF0 VA: 0x8BC3CF0
	public static bool get_IsConsole() { }

	// RVA: 0x8BC562C Offset: 0x8BC562C VA: 0x8BC562C
	private static bool Isatty(IntPtr handle) { }

	// RVA: 0x8BC5630 Offset: 0x8BC5630 VA: 0x8BC5630
	internal static int InternalKeyAvailable(int ms_timeout) { }

	// RVA: 0x8BC5634 Offset: 0x8BC5634 VA: 0x8BC5634
	internal static bool TtySetup(string keypadXmit, string teardown, out byte[] control_characters, out int* address) { }

	// RVA: 0x8BC5638 Offset: 0x8BC5638 VA: 0x8BC5638
	internal static bool SetEcho(bool wantEcho) { }
}
