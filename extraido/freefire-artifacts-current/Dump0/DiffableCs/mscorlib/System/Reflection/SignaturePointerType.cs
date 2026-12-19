// Dll : mscorlib.dll
// Namespace: System.Reflection
internal sealed class SignaturePointerType : SignatureHasElementType // TypeDefIndex: 41038
{

	// Properties
	public sealed override bool IsSZArray { get; }
	public sealed override bool IsVariableBoundArray { get; }
	protected sealed override string Suffix { get; }

	// Methods

	// RVA: 0x8A709FC Offset: 0x8A709FC VA: 0x8A709FC
	internal void .ctor(SignatureType elementType) { }

	// RVA: 0x8A70A74 Offset: 0x8A70A74 VA: 0x8A70A74 Slot: 60
	protected sealed override bool IsArrayImpl() { }

	// RVA: 0x8A70A7C Offset: 0x8A70A7C VA: 0x8A70A7C Slot: 62
	protected sealed override bool IsByRefImpl() { }

	// RVA: 0x8A70A84 Offset: 0x8A70A84 VA: 0x8A70A84 Slot: 64
	protected sealed override bool IsPointerImpl() { }

	// RVA: 0x8A70A8C Offset: 0x8A70A8C VA: 0x8A70A8C Slot: 71
	public sealed override bool get_IsSZArray() { }

	// RVA: 0x8A70A94 Offset: 0x8A70A94 VA: 0x8A70A94 Slot: 72
	public sealed override bool get_IsVariableBoundArray() { }

	// RVA: 0x8A70A9C Offset: 0x8A70A9C VA: 0x8A70A9C Slot: 77
	public sealed override int GetArrayRank() { }

	// RVA: 0x8A70AF0 Offset: 0x8A70AF0 VA: 0x8A70AF0 Slot: 197
	protected sealed override string get_Suffix() { }
}
