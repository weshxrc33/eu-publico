// Dll : mscorlib.dll
// Namespace: System
[ComVisible(true)]
[IsReadOnly]
[CLSCompliant(false)]
[Serializable]
public struct UIntPtr : ISerializable, IEquatable<UIntPtr> // TypeDefIndex: 40225
{

	// Fields
	public static readonly UIntPtr Zero; // 0x0
	private readonly void* _pointer; // 0x0

	// Properties
	public static int Size { get; }

	// Methods

	// RVA: 0x8BDAE54 Offset: 0x8BDAE54 VA: 0x8BDAE54
	public void .ctor(ulong value) { }

	// RVA: 0x8BDAE6C Offset: 0x8BDAE6C VA: 0x8BDAE6C
	public void .ctor(uint value) { }

	// RVA: 0x8BDAE84 Offset: 0x8BDAE84 VA: 0x8BDAE84 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x8BDAFCC Offset: 0x8BDAFCC VA: 0x8BDAFCC Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8BDAFDC Offset: 0x8BDAFDC VA: 0x8BDAFDC
	public ulong ToUInt64() { }

	// RVA: 0x8BDAFEC Offset: 0x8BDAFEC VA: 0x8BDAFEC Slot: 3
	public override string ToString() { }

	// RVA: 0x8BDB044 Offset: 0x8BDB044 VA: 0x8BDB044 Slot: 4
	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8BDB0F8 Offset: 0x8BDB0F8 VA: 0x8BDB0F8
	public static bool op_Equality(UIntPtr value1, UIntPtr value2) { }

	// RVA: 0x8BDB104 Offset: 0x8BDB104 VA: 0x8BDB104
	public static bool op_Inequality(UIntPtr value1, UIntPtr value2) { }

	// RVA: 0x8BDB110 Offset: 0x8BDB110 VA: 0x8BDB110
	public static UIntPtr op_Explicit(ulong value) { }

	// RVA: 0x8BDB114 Offset: 0x8BDB114 VA: 0x8BDB114
	public static UIntPtr op_Explicit(uint value) { }

	// RVA: 0x8BDAE5C Offset: 0x8BDAE5C VA: 0x8BDAE5C
	public static int get_Size() { }

	// RVA: 0x8BDB11C Offset: 0x8BDB11C VA: 0x8BDB11C Slot: 5
	private bool System.IEquatable<System.UIntPtr>.Equals(UIntPtr other) { }

	// RVA: 0x8BDB13C Offset: 0x8BDB13C VA: 0x8BDB13C
	private static void .cctor() { }
}
