// Dll : mscorlib.dll
// Namespace: System
public static class Console // TypeDefIndex: 40173
{

	// Fields
	internal static TextWriter stdout; // 0x0
	private static TextWriter stderr; // 0x8
	private static TextReader stdin; // 0x10
	internal static bool IsRunningOnAndroid; // 0x18
	private static Encoding inputEncoding; // 0x20
	private static Encoding outputEncoding; // 0x28
	private static ConsoleCancelEventHandler cancel_event; // 0x30

	// Properties
	public static Encoding InputEncoding { get; }
	public static Encoding OutputEncoding { get; }

	// Methods

	// RVA: 0x8BC3148 Offset: 0x8BC3148 VA: 0x8BC3148
	private static void .cctor() { }

	// RVA: 0x8BC35CC Offset: 0x8BC35CC VA: 0x8BC35CC
	private static void SetupStreams(Encoding inputEncoding, Encoding outputEncoding) { }

	// RVA: 0x8BC4148 Offset: 0x8BC4148 VA: 0x8BC4148
	private static Stream Open(IntPtr handle, FileAccess access, int bufferSize) { }

	// RVA: 0x8BC406C Offset: 0x8BC406C VA: 0x8BC406C
	public static Stream OpenStandardError(int bufferSize) { }

	// RVA: 0x8BC3EB4 Offset: 0x8BC3EB4 VA: 0x8BC3EB4
	public static Stream OpenStandardInput(int bufferSize) { }

	// RVA: 0x8BC3F90 Offset: 0x8BC3F90 VA: 0x8BC3F90
	public static Stream OpenStandardOutput(int bufferSize) { }

	// RVA: 0x8BC42BC Offset: 0x8BC42BC VA: 0x8BC42BC
	public static void SetError(TextWriter newError) { }

	// RVA: 0x8BC43B8 Offset: 0x8BC43B8 VA: 0x8BC43B8
	public static void SetOut(TextWriter newOut) { }

	// RVA: 0x8BC44B4 Offset: 0x8BC44B4 VA: 0x8BC44B4
	public static void WriteLine(string value) { }

	// RVA: 0x8BC4558 Offset: 0x8BC4558 VA: 0x8BC4558
	public static Encoding get_InputEncoding() { }

	// RVA: 0x8BC45D4 Offset: 0x8BC45D4 VA: 0x8BC45D4
	public static Encoding get_OutputEncoding() { }

	// RVA: 0x8BC4650 Offset: 0x8BC4650 VA: 0x8BC4650
	public static ConsoleKeyInfo ReadKey() { }

	// RVA: 0x8BC4728 Offset: 0x8BC4728 VA: 0x8BC4728
	public static ConsoleKeyInfo ReadKey(bool intercept) { }

	// RVA: 0x8BC4898 Offset: 0x8BC4898 VA: 0x8BC4898
	private static void DoConsoleCancelEvent() { }
}

// Dll : mscorlib.dll
// Namespace: 
private class WindowsConsole // TypeDefIndex: 40172
{

	// Fields
	public static bool ctrlHandlerAdded; // 0x0
	private static Console.WindowsConsole.WindowsCancelHandler cancelHandler; // 0x8

	// Methods

	// RVA: 0x8BC4AC8 Offset: 0x8BC4AC8 VA: 0x8BC4AC8
	private static extern int GetConsoleCP() { }

	// RVA: 0x8BC4B4C Offset: 0x8BC4B4C VA: 0x8BC4B4C
	private static extern int GetConsoleOutputCP() { }

	// RVA: 0x8BC4BD4 Offset: 0x8BC4BD4 VA: 0x8BC4BD4
	private static bool DoWindowsConsoleCancelEvent(int keyCode) { }

	// RVA: 0x8BC3420 Offset: 0x8BC3420 VA: 0x8BC3420
	public static int GetInputCodePage() { }

	// RVA: 0x8BC34F4 Offset: 0x8BC34F4 VA: 0x8BC34F4
	public static int GetOutputCodePage() { }

	// RVA: 0x8BC4C68 Offset: 0x8BC4C68 VA: 0x8BC4C68
	private static void .cctor() { }
}

// Dll : mscorlib.dll
// Namespace: 
private sealed class WindowsCancelHandler : MulticastDelegate // TypeDefIndex: 40171
{

	// Methods

	// RVA: 0x8BC4D78 Offset: 0x8BC4D78 VA: 0x8BC4D78
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x8BC4EB8 Offset: 0x8BC4EB8 VA: 0x8BC4EB8 Slot: 13
	public virtual bool Invoke(int keyCode);
}
