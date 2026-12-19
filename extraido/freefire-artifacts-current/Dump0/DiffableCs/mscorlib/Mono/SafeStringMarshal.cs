// Dll : mscorlib.dll
// Namespace: Mono
internal struct SafeStringMarshal : IDisposable // TypeDefIndex: 39855
{

	// Fields
	private readonly string str; // 0x0
	private IntPtr marshaled_string; // 0x8

	// Properties
	public IntPtr Value { get; }

	// Methods

	// RVA: 0x897D418 Offset: 0x897D418 VA: 0x897D418
	private static IntPtr StringToUtf8_icall(ref string str) { }

	// RVA: 0x897D41C Offset: 0x897D41C VA: 0x897D41C
	public static IntPtr StringToUtf8(string str) { }

	// RVA: 0x897D440 Offset: 0x897D440 VA: 0x897D440
	public static void GFree(IntPtr ptr) { }

	// RVA: 0x897CFE4 Offset: 0x897CFE4 VA: 0x897CFE4
	public void .ctor(string str) { }

	// RVA: 0x897D470 Offset: 0x897D470 VA: 0x897D470
	public IntPtr get_Value() { }

	// RVA: 0x897D518 Offset: 0x897D518 VA: 0x897D518 Slot: 4
	public void Dispose() { }
}
