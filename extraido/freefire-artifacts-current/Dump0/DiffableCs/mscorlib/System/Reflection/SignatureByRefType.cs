// Dll : mscorlib.dll
// Namespace: System.Reflection
internal sealed class SignatureByRefType : SignatureHasElementType // TypeDefIndex: 41033
{

	// Properties
	public sealed override bool IsSZArray { get; }
	public sealed override bool IsVariableBoundArray { get; }
	protected sealed override string Suffix { get; }

	// Methods

	// RVA: 0x8A6FB58 Offset: 0x8A6FB58 VA: 0x8A6FB58
	internal void .ctor(SignatureType elementType) { }

	// RVA: 0x8A6FBD0 Offset: 0x8A6FBD0 VA: 0x8A6FBD0 Slot: 60
	protected sealed override bool IsArrayImpl() { }

	// RVA: 0x8A6FBD8 Offset: 0x8A6FBD8 VA: 0x8A6FBD8 Slot: 62
	protected sealed override bool IsByRefImpl() { }

	// RVA: 0x8A6FBE0 Offset: 0x8A6FBE0 VA: 0x8A6FBE0 Slot: 64
	protected sealed override bool IsPointerImpl() { }

	// RVA: 0x8A6FBE8 Offset: 0x8A6FBE8 VA: 0x8A6FBE8 Slot: 71
	public sealed override bool get_IsSZArray() { }

	// RVA: 0x8A6FBF0 Offset: 0x8A6FBF0 VA: 0x8A6FBF0 Slot: 72
	public sealed override bool get_IsVariableBoundArray() { }

	// RVA: 0x8A6FBF8 Offset: 0x8A6FBF8 VA: 0x8A6FBF8 Slot: 77
	public sealed override int GetArrayRank() { }

	// RVA: 0x8A6FC4C Offset: 0x8A6FC4C VA: 0x8A6FC4C Slot: 197
	protected sealed override string get_Suffix() { }
}
