// Dll : mscorlib.dll
// Namespace: System
[IsReadOnly]
[ComVisible(true)]
[Serializable]
public struct IntPtr : ISerializable, IEquatable<IntPtr> // TypeDefIndex: 40189
{

	// Fields
	private readonly void* m_value; // 0x0
	public static readonly IntPtr Zero; // 0x0

	// Properties
	public static int Size { get; }

	// Methods

	[ReliabilityContract]
	// RVA: 0x8BC8390 Offset: 0x8BC8390 VA: 0x8BC8390
	public void .ctor(int value) { }

	[ReliabilityContract]
	// RVA: 0x8BC83A8 Offset: 0x8BC83A8 VA: 0x8BC83A8
	public void .ctor(long value) { }

	[CLSCompliant(false)]
	[ReliabilityContract]
	// RVA: 0x8BC83B8 Offset: 0x8BC83B8 VA: 0x8BC83B8
	public void .ctor(void* value) { }

	// RVA: 0x8BC83C8 Offset: 0x8BC83C8 VA: 0x8BC83C8
	private void .ctor(SerializationInfo info, StreamingContext context) { }

	[ReliabilityContract]
	// RVA: 0x8BC84A0 Offset: 0x8BC84A0 VA: 0x8BC84A0
	public static int get_Size() { }

	// RVA: 0x8BC84A8 Offset: 0x8BC84A8 VA: 0x8BC84A8 Slot: 4
	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8BC8564 Offset: 0x8BC8564 VA: 0x8BC8564 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x8BC3138 Offset: 0x8BC3138 VA: 0x8BC3138 Slot: 2
	public override int GetHashCode() { }

	[ReliabilityContract]
	// RVA: 0x8BC8554 Offset: 0x8BC8554 VA: 0x8BC8554
	public long ToInt64() { }

	[CLSCompliant(false)]
	[ReliabilityContract]
	// RVA: 0x8BC86BC Offset: 0x8BC86BC VA: 0x8BC86BC
	public void* ToPointer() { }

	// RVA: 0x8BC86CC Offset: 0x8BC86CC VA: 0x8BC86CC Slot: 3
	public override string ToString() { }

	// RVA: 0x8BC8700 Offset: 0x8BC8700 VA: 0x8BC8700
	public string ToString(string format) { }

	[ReliabilityContract]
	// RVA: 0x8BBE064 Offset: 0x8BBE064 VA: 0x8BBE064
	public static bool op_Equality(IntPtr value1, IntPtr value2) { }

	[ReliabilityContract]
	// RVA: 0x8BC76C0 Offset: 0x8BC76C0 VA: 0x8BC76C0
	public static bool op_Inequality(IntPtr value1, IntPtr value2) { }

	[ReliabilityContract]
	// RVA: 0x8BC8794 Offset: 0x8BC8794 VA: 0x8BC8794
	public static IntPtr op_Explicit(int value) { }

	[ReliabilityContract]
	// RVA: 0x8BC879C Offset: 0x8BC879C VA: 0x8BC879C
	public static IntPtr op_Explicit(long value) { }

	[CLSCompliant(false)]
	[ReliabilityContract]
	// RVA: 0x8BC87A0 Offset: 0x8BC87A0 VA: 0x8BC87A0
	public static IntPtr op_Explicit(void* value) { }

	// RVA: 0x8BC87A4 Offset: 0x8BC87A4 VA: 0x8BC87A4
	public static int op_Explicit(IntPtr value) { }

	// RVA: 0x8BC87A8 Offset: 0x8BC87A8 VA: 0x8BC87A8
	public static long op_Explicit(IntPtr value) { }

	[CLSCompliant(false)]
	// RVA: 0x8BC87AC Offset: 0x8BC87AC VA: 0x8BC87AC
	public static void* op_Explicit(IntPtr value) { }

	[ReliabilityContract]
	// RVA: 0x8BC87B0 Offset: 0x8BC87B0 VA: 0x8BC87B0
	public static IntPtr Add(IntPtr pointer, int offset) { }

	[ReliabilityContract]
	// RVA: 0x8BC87B8 Offset: 0x8BC87B8 VA: 0x8BC87B8
	public static IntPtr op_Addition(IntPtr pointer, int offset) { }

	[ReliabilityContract]
	// RVA: 0x8BC87C0 Offset: 0x8BC87C0 VA: 0x8BC87C0
	public static IntPtr op_Subtraction(IntPtr pointer, int offset) { }

	[ReliabilityContract]
	// RVA: 0x8BC87C8 Offset: 0x8BC87C8 VA: 0x8BC87C8
	internal bool IsNull() { }

	// RVA: 0x8BC87E8 Offset: 0x8BC87E8 VA: 0x8BC87E8 Slot: 5
	private bool System.IEquatable<System.IntPtr>.Equals(IntPtr other) { }
}
