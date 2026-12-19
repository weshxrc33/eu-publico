// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine.Scripting
[NativeHeader("Runtime/Scripting/GarbageCollector.h")]
public static class GarbageCollector // TypeDefIndex: 42536
{

	// Fields
	[CompilerGenerated]
	[DebuggerBrowsable]
	private static Action<GarbageCollector.Mode> GCModeChanged; // 0x0

	// Properties
	public static GarbageCollector.Mode GCMode { set; }

	// Methods

	// RVA: 0x8DB3A70 Offset: 0x8DB3A70 VA: 0x8DB3A70
	public static void set_GCMode(GarbageCollector.Mode value) { }

	[NativeThrows]
	// RVA: 0x8DB3BB0 Offset: 0x8DB3BB0 VA: 0x8DB3BB0
	private static void SetMode(GarbageCollector.Mode mode) { }

	// RVA: 0x8DB3B70 Offset: 0x8DB3B70 VA: 0x8DB3B70
	private static GarbageCollector.Mode GetMode() { }
}

// Dll : UnityEngine.CoreModule.dll
// Namespace: 
public enum Mode // TypeDefIndex: 42535
{

	// Fields
	public int value__; // 0x0
	public const GarbageCollector.Mode Disabled = 0;
	public const GarbageCollector.Mode Enabled = 1;
	public const GarbageCollector.Mode Manual = 2;
}
