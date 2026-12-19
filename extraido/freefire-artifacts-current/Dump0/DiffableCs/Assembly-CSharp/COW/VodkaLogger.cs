// Dll : Assembly-CSharp.dll
// Namespace: COW
public static class VodkaLogger // TypeDefIndex: 14345
{

	// Fields
	private static VodkaLogLevel _currentLevel; // 0x0
	private static readonly List<string> _buffer; // 0x8
	private const int MaxBufferSize = 500;
	private const string Tag = "[VodkaLog] ";
	private static Func<DateTime> GetDateTimeNowFunc; // 0x10

	// Properties
	public static VodkaLogLevel CurrentLevel { get; set; }
	public static int BufferCount { get; }

	// Methods

	// RVA: 0x15AE30C Offset: 0x15AE30C VA: 0x15AE30C
	public static void RegisterDateNowFunc(Func<DateTime> func) { }

	// RVA: 0x15AE3C0 Offset: 0x15AE3C0 VA: 0x15AE3C0
	public static VodkaLogLevel get_CurrentLevel() { }

	// RVA: 0x15AE464 Offset: 0x15AE464 VA: 0x15AE464
	public static void set_CurrentLevel(VodkaLogLevel value) { }

	// RVA: 0x15AE510 Offset: 0x15AE510 VA: 0x15AE510
	public static string GetBufferedLogs() { }

	// RVA: 0x15AE6D0 Offset: 0x15AE6D0 VA: 0x15AE6D0
	public static void ClearBuffer() { }

	// RVA: 0x15AE868 Offset: 0x15AE868 VA: 0x15AE868
	public static int get_BufferCount() { }

	// RVA: 0x15AE9E8 Offset: 0x15AE9E8 VA: 0x15AE9E8
	private static void Log(VodkaLogLevel level, string message) { }

	// RVA: 0x15AEF1C Offset: 0x15AEF1C VA: 0x15AEF1C
	public static void Fatal(string message) { }

	// RVA: 0x15AA4D8 Offset: 0x15AA4D8 VA: 0x15AA4D8
	public static void Error(string message) { }

	// RVA: 0x15AEFC4 Offset: 0x15AEFC4 VA: 0x15AEFC4
	public static void Warning(string message) { }

	// RVA: 0x15AF06C Offset: 0x15AF06C VA: 0x15AF06C
	public static void Debug(string message) { }

	// RVA: 0x15AF114 Offset: 0x15AF114 VA: 0x15AF114
	public static void Info(string message) { }

	// RVA: 0x15AF1BC Offset: 0x15AF1BC VA: 0x15AF1BC
	private static void .cctor() { }
}
