// Dll : mscorlib.dll
// Namespace: System
[ComVisible(true)]
[Serializable]
public struct RuntimeMethodHandle : ISerializable // TypeDefIndex: 40204
{

	// Fields
	private IntPtr value; // 0x0

	// Properties
	public IntPtr Value { get; }

	// Methods

	// RVA: 0x8BCEBA8 Offset: 0x8BCEBA8 VA: 0x8BCEBA8
	internal void .ctor(IntPtr v) { }

	// RVA: 0x8BCEBB8 Offset: 0x8BCEBB8 VA: 0x8BCEBB8
	private void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8BCED74 Offset: 0x8BCED74 VA: 0x8BCED74
	public IntPtr get_Value() { }

	// RVA: 0x8BCED84 Offset: 0x8BCED84 VA: 0x8BCED84 Slot: 4
	public void GetObjectData(SerializationInfo info, StreamingContext context) { }

	[ReliabilityContract]
	// RVA: 0x8BCEF54 Offset: 0x8BCEF54 VA: 0x8BCEF54 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x8BCF088 Offset: 0x8BCF088 VA: 0x8BCF088 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8BCF098 Offset: 0x8BCF098 VA: 0x8BCF098
	internal static string ConstructInstantiation(RuntimeMethodInfo method, TypeNameFormatFlags format) { }

	// RVA: 0x8BCF25C Offset: 0x8BCF25C VA: 0x8BCF25C
	internal bool IsNullHandle() { }
}
