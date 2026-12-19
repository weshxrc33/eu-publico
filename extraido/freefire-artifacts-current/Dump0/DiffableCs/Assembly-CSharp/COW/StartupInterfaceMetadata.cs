// Dll : Assembly-CSharp.dll
// Namespace: COW
public static class StartupInterfaceMetadata // TypeDefIndex: 32076
{

	// Fields
	internal const string InterfaceMetadataKey = "FFPerfStartupInterfaceMetadata";
	internal const string FullMethodMetadataKey = "FFPerfStartupFullMethodMetadata";
	private const int MaxContainerCount = 2048;
	private const int MaxMethodCount = 262144;
	private const int NativePriorityProcess = 0;
	private const BindingFlags DeclaredMemberFlags = 62;
	private static bool s_Requested; // 0x0
	private static bool s_Completed; // 0x1
	private static bool s_StopRequested; // 0x2
	private static int s_Scheduled; // 0x4
	private static int s_Running; // 0x8
	private static int s_Reported; // 0xC
	private static Thread s_Worker; // 0x10
	private static int s_CallbackManagedThreadId; // 0x18
	private static string s_FailureType; // 0x20
	private static bool s_FullMethodsRequested; // 0x28
	private static long s_PreparedMethodCount; // 0x30
	private static int s_SkippedTypeCount; // 0x38
	private static string s_FirstSkippedType; // 0x40
	private const string NativeLibrary = "libc";

	// Properties
	public static bool WasRequested { get; }

	// Methods

	// RVA: 0x5503F80 Offset: 0x5503F80 VA: 0x5503F80
	public static void SaveOptions(bool interfaceMetadata, bool fullMethods) { }

	// RVA: 0x5504098 Offset: 0x5504098 VA: 0x5504098
	public static void ConfigureFullMethods(int mode) { }

	// RVA: 0x5504160 Offset: 0x5504160 VA: 0x5504160
	public static bool get_WasRequested() { }

	// RVA: 0x55041F0 Offset: 0x55041F0 VA: 0x55041F0
	public static bool Track(Thread worker) { }

	// RVA: 0x55042EC Offset: 0x55042EC VA: 0x55042EC
	public static void Run() { }

	// RVA: 0x5506DA0 Offset: 0x5506DA0 VA: 0x5506DA0
	public static void Complete() { }

	// RVA: 0x55045BC Offset: 0x55045BC VA: 0x55045BC
	private static bool PrepareWorkerPriority() { }

	// RVA: 0x5507110 Offset: 0x5507110 VA: 0x5507110
	internal static int ParseKernelPriority(string stat, int expectedTid) { }

	// RVA: 0x5507390 Offset: 0x5507390 VA: 0x5507390
	private static bool IsStandardContainer(Type type) { }

	// RVA: 0x55075EC Offset: 0x55075EC VA: 0x55075EC
	private static bool PrepareFullMethods(Type container) { }

	// RVA: 0x55078C8 Offset: 0x55078C8 VA: 0x55078C8
	private static bool PrepareEnumerableInterface(Type container) { }

	// RVA: 0x5507B00 Offset: 0x5507B00 VA: 0x5507B00
	private static void RecordSkippedType(string typeName) { }

	// RVA: 0x550651C Offset: 0x550651C VA: 0x550651C
	public static int PrepareTypes(Type[] roots) { }

	// RVA: 0x5506E68 Offset: 0x5506E68 VA: 0x5506E68
	private static extern int ReadNativeThreadId() { }

	// RVA: 0x5506EEC Offset: 0x5506EEC VA: 0x5506EEC
	private static extern int ReadNativePriority(int which, uint who) { }

	// RVA: 0x550706C Offset: 0x550706C VA: 0x550706C
	private static extern int WriteNativePriority(int which, uint who, int priority) { }

	// RVA: 0x5506F94 Offset: 0x5506F94 VA: 0x5506F94
	private static int ReadKernelPriority(int nativeThreadId) { }

	// RVA: 0x55047E8 Offset: 0x55047E8 VA: 0x55047E8
	private static Type[] ResolveStartupRoots() { }
}
