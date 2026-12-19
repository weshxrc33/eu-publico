// Dll : mscorlib.dll
// Namespace: Internal.Runtime.Augments
internal sealed class RuntimeThread // TypeDefIndex: 39912
{

	// Fields
	internal static readonly int OptimalMaxSpinWaitsPerSpinIteration; // 0x0
	private readonly Thread thread; // 0x10

	// Properties
	public bool IsBackground { set; }

	// Methods

	// RVA: 0x89A2CBC Offset: 0x89A2CBC VA: 0x89A2CBC
	private void .ctor(Thread t) { }

	// RVA: 0x89A2CF0 Offset: 0x89A2CF0 VA: 0x89A2CF0
	public static RuntimeThread Create(ParameterizedThreadStart start, int maxStackSize) { }

	// RVA: 0x89A2DA0 Offset: 0x89A2DA0 VA: 0x89A2DA0
	public void set_IsBackground(bool value) { }

	// RVA: 0x89A2DBC Offset: 0x89A2DBC VA: 0x89A2DBC
	public void Start(object state) { }

	// RVA: 0x89A2DD8 Offset: 0x89A2DD8 VA: 0x89A2DD8
	public static void Sleep(int millisecondsTimeout) { }

	// RVA: 0x89A2DE0 Offset: 0x89A2DE0 VA: 0x89A2DE0
	public static bool Yield() { }

	// RVA: 0x89A2DE8 Offset: 0x89A2DE8 VA: 0x89A2DE8
	public static bool SpinWait(int iterations) { }

	// RVA: 0x89A2E04 Offset: 0x89A2E04 VA: 0x89A2E04
	public static int GetCurrentProcessorId() { }

	// RVA: 0x89A2E0C Offset: 0x89A2E0C VA: 0x89A2E0C
	private static void .cctor() { }
}
