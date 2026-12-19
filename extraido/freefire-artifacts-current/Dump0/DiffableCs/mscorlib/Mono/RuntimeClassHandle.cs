// Dll : mscorlib.dll
// Namespace: Mono
internal struct RuntimeClassHandle // TypeDefIndex: 39834
{

	// Fields
	private RuntimeStructs.MonoClass* value; // 0x0

	// Properties
	internal RuntimeStructs.MonoClass* Value { get; }

	// Methods

	// RVA: 0x897C420 Offset: 0x897C420 VA: 0x897C420
	internal void .ctor(RuntimeStructs.MonoClass* value) { }

	// RVA: 0x897C430 Offset: 0x897C430 VA: 0x897C430
	internal void .ctor(IntPtr ptr) { }

	// RVA: 0x897C488 Offset: 0x897C488 VA: 0x897C488
	internal RuntimeStructs.MonoClass* get_Value() { }

	// RVA: 0x897C498 Offset: 0x897C498 VA: 0x897C498 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x897C5D4 Offset: 0x897C5D4 VA: 0x897C5D4 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x897C63C Offset: 0x897C63C VA: 0x897C63C
	internal static IntPtr GetTypeFromClass(RuntimeStructs.MonoClass* klass) { }

	// RVA: 0x897C640 Offset: 0x897C640 VA: 0x897C640
	internal RuntimeTypeHandle GetTypeHandle() { }
}
