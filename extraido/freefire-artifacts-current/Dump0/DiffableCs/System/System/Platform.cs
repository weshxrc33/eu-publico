// Dll : System.dll
// Namespace: System
internal static class Platform // TypeDefIndex: 43187
{

	// Fields
	private static bool checkedOS; // 0x0
	private static bool isMacOS; // 0x1
	private static bool isAix; // 0x2
	private static bool isIBMi; // 0x3
	private static bool isFreeBSD; // 0x4
	private static bool isOpenBSD; // 0x5

	// Properties
	public static bool IsMacOS { get; }
	public static bool IsFreeBSD { get; }
	public static bool IsOpenBSD { get; }
	public static bool IsIBMi { get; }
	public static bool IsAix { get; }

	// Methods

	// RVA: 0x8C8CD24 Offset: 0x8C8CD24 VA: 0x8C8CD24
	private static extern int uname(IntPtr buf) { }

	// RVA: 0x8C8CDB8 Offset: 0x8C8CDB8 VA: 0x8C8CDB8
	private static void CheckOS() { }

	// RVA: 0x8C8D014 Offset: 0x8C8D014 VA: 0x8C8D014
	public static bool get_IsMacOS() { }

	// RVA: 0x8C8D110 Offset: 0x8C8D110 VA: 0x8C8D110
	public static bool get_IsFreeBSD() { }

	// RVA: 0x8C8D190 Offset: 0x8C8D190 VA: 0x8C8D190
	public static bool get_IsOpenBSD() { }

	// RVA: 0x8C8D210 Offset: 0x8C8D210 VA: 0x8C8D210
	public static bool get_IsIBMi() { }

	// RVA: 0x8C8D290 Offset: 0x8C8D290 VA: 0x8C8D290
	public static bool get_IsAix() { }
}
