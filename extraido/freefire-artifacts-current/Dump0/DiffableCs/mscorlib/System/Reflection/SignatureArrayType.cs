// Dll : mscorlib.dll
// Namespace: System.Reflection
internal sealed class SignatureArrayType : SignatureHasElementType // TypeDefIndex: 41032
{

	// Fields
	private readonly int _rank; // 0x20
	private readonly bool _isMultiDim; // 0x24

	// Properties
	public sealed override bool IsSZArray { get; }
	public sealed override bool IsVariableBoundArray { get; }
	protected sealed override string Suffix { get; }

	// Methods

	// RVA: 0x8A6F940 Offset: 0x8A6F940 VA: 0x8A6F940
	internal void .ctor(SignatureType elementType, int rank, bool isMultiDim) { }

	// RVA: 0x8A6FA4C Offset: 0x8A6FA4C VA: 0x8A6FA4C Slot: 60
	protected sealed override bool IsArrayImpl() { }

	// RVA: 0x8A6FA54 Offset: 0x8A6FA54 VA: 0x8A6FA54 Slot: 62
	protected sealed override bool IsByRefImpl() { }

	// RVA: 0x8A6FA5C Offset: 0x8A6FA5C VA: 0x8A6FA5C Slot: 64
	protected sealed override bool IsPointerImpl() { }

	// RVA: 0x8A6FA64 Offset: 0x8A6FA64 VA: 0x8A6FA64 Slot: 71
	public sealed override bool get_IsSZArray() { }

	// RVA: 0x8A6FA74 Offset: 0x8A6FA74 VA: 0x8A6FA74 Slot: 72
	public sealed override bool get_IsVariableBoundArray() { }

	// RVA: 0x8A6FA7C Offset: 0x8A6FA7C VA: 0x8A6FA7C Slot: 77
	public sealed override int GetArrayRank() { }

	// RVA: 0x8A6FA84 Offset: 0x8A6FA84 VA: 0x8A6FA84 Slot: 197
	protected sealed override string get_Suffix() { }
}
