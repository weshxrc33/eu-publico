// Dll : mscorlib.dll
// Namespace: System
[IsReadOnly]
[DefaultMember("Item")]
internal struct ParamsArray // TypeDefIndex: 40050
{

	// Fields
	private static readonly object[] s_oneArgArray; // 0x0
	private static readonly object[] s_twoArgArray; // 0x8
	private static readonly object[] s_threeArgArray; // 0x10
	private readonly object _arg0; // 0x0
	private readonly object _arg1; // 0x8
	private readonly object _arg2; // 0x10
	private readonly object[] _args; // 0x18

	// Properties
	public int Length { get; }
	public object Item { get; }

	// Methods

	// RVA: 0x8B771FC Offset: 0x8B771FC VA: 0x8B771FC
	public void .ctor(object arg0) { }

	// RVA: 0x8B772A8 Offset: 0x8B772A8 VA: 0x8B772A8
	public void .ctor(object arg0, object arg1) { }

	// RVA: 0x8B77360 Offset: 0x8B77360 VA: 0x8B77360
	public void .ctor(object arg0, object arg1, object arg2) { }

	// RVA: 0x8B774C8 Offset: 0x8B774C8 VA: 0x8B774C8
	public void .ctor(object[] args) { }

	// RVA: 0x8B7759C Offset: 0x8B7759C VA: 0x8B7759C
	public int get_Length() { }

	// RVA: 0x8B775D4 Offset: 0x8B775D4 VA: 0x8B775D4
	public object get_Item(int index) { }

	// RVA: 0x8B776A4 Offset: 0x8B776A4 VA: 0x8B776A4
	private object GetAtSlow(int index) { }

	// RVA: 0x8B77854 Offset: 0x8B77854 VA: 0x8B77854
	private static void .cctor() { }
}
