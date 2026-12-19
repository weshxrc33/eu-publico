// Dll : mscorlib.dll
// Namespace: System
[ComVisible(true)]
public struct ModuleHandle // TypeDefIndex: 40192
{

	// Fields
	private IntPtr value; // 0x0
	public static readonly ModuleHandle EmptyHandle; // 0x0

	// Properties
	internal IntPtr Value { get; }

	// Methods

	// RVA: 0x8BC8BF0 Offset: 0x8BC8BF0 VA: 0x8BC8BF0
	internal void .ctor(IntPtr v) { }

	// RVA: 0x8BC8C00 Offset: 0x8BC8C00 VA: 0x8BC8C00
	internal IntPtr get_Value() { }

	[ReliabilityContract]
	// RVA: 0x8BC8C10 Offset: 0x8BC8C10 VA: 0x8BC8C10 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x8BC8D54 Offset: 0x8BC8D54 VA: 0x8BC8D54 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8BC8D64 Offset: 0x8BC8D64 VA: 0x8BC8D64
	private static void .cctor() { }
}
