// Dll : mscorlib.dll
// Namespace: System.Numerics
[DefaultMember("Item")]
[Intrinsic]
public struct Vector<T> : IEquatable<Vector<T>>, IFormattable // TypeDefIndex: 41123
{

	// Fields
	private Register register; // 0x0
	private static readonly int s_count; // 0x0
	private static readonly Vector<T> s_zero; // 0x0
	private static readonly Vector<T> s_one; // 0x0
	private static readonly Vector<T> s_allOnes; // 0x0

	// Properties
	public static int Count { get; }
	public static Vector<T> Zero { get; }
	public T Item { get; }

	// Methods

	[Intrinsic]
	// RVA: -1 Offset: -1
	public static int get_Count() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8704070 Offset: 0x8704070 VA: 0x8704070
	|-Vector<ushort>.get_Count
	|
	|-RVA: 0x8743C84 Offset: 0x8743C84 VA: 0x8743C84
	|-Vector<ulong>.get_Count
	|
	|-RVA: 0x8753074 Offset: 0x8753074 VA: 0x8753074
	|-Vector<__Il2CppFullySharedGenericStructType>.get_Count
	*/

	[Intrinsic]
	// RVA: -1 Offset: -1
	public static Vector<T> get_Zero() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x870417C Offset: 0x870417C VA: 0x870417C
	|-Vector<ushort>.get_Zero
	|
	|-RVA: 0x8743D90 Offset: 0x8743D90 VA: 0x8743D90
	|-Vector<ulong>.get_Zero
	|
	|-RVA: 0x8753180 Offset: 0x8753180 VA: 0x8753180
	|-Vector<__Il2CppFullySharedGenericStructType>.get_Zero
	*/

	// RVA: -1 Offset: -1
	private static int InitializeCount() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8704288 Offset: 0x8704288 VA: 0x8704288
	|-Vector<ushort>.InitializeCount
	|
	|-RVA: 0x8743E9C Offset: 0x8743E9C VA: 0x8743E9C
	|-Vector<ulong>.InitializeCount
	|
	|-RVA: 0x875328C Offset: 0x875328C VA: 0x875328C
	|-Vector<__Il2CppFullySharedGenericStructType>.InitializeCount
	*/

	[Intrinsic]
	// RVA: -1 Offset: -1
	public void .ctor(T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8704A00 Offset: 0x8704A00 VA: 0x8704A00
	|-Vector<ushort>..ctor
	|
	|-RVA: 0x8744614 Offset: 0x8744614 VA: 0x8744614
	|-Vector<ulong>..ctor
	|
	|-RVA: 0x8753A04 Offset: 0x8753A04 VA: 0x8753A04
	|-Vector<__Il2CppFullySharedGenericStructType>..ctor
	*/

	// RVA: -1 Offset: -1
	internal void .ctor(void* dataPointer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8707748 Offset: 0x8707748 VA: 0x8707748
	|-Vector<ushort>..ctor
	|
	|-RVA: 0x874735C Offset: 0x874735C VA: 0x874735C
	|-Vector<ulong>..ctor
	|
	|-RVA: 0x8756E88 Offset: 0x8756E88 VA: 0x8756E88
	|-Vector<__Il2CppFullySharedGenericStructType>..ctor
	*/

	// RVA: -1 Offset: -1
	internal void .ctor(void* dataPointer, int offset) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8707840 Offset: 0x8707840 VA: 0x8707840
	|-Vector<ushort>..ctor
	|
	|-RVA: 0x8747454 Offset: 0x8747454 VA: 0x8747454
	|-Vector<ulong>..ctor
	|
	|-RVA: 0x8756FE4 Offset: 0x8756FE4 VA: 0x8756FE4
	|-Vector<__Il2CppFullySharedGenericStructType>..ctor
	*/

	// RVA: -1 Offset: -1
	private void .ctor(ref Register existingRegister) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x870892C Offset: 0x870892C VA: 0x870892C
	|-Vector<ushort>..ctor
	|
	|-RVA: 0x8748540 Offset: 0x8748540 VA: 0x8748540
	|-Vector<ulong>..ctor
	|
	|-RVA: 0x87583F0 Offset: 0x87583F0 VA: 0x87583F0
	|-Vector<__Il2CppFullySharedGenericStructType>..ctor
	*/

	[Intrinsic]
	// RVA: -1 Offset: -1
	public T get_Item(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8708944 Offset: 0x8708944 VA: 0x8708944
	|-Vector<ushort>.get_Item
	|
	|-RVA: 0x8748558 Offset: 0x8748558 VA: 0x8748558
	|-Vector<ulong>.get_Item
	|
	|-RVA: 0x8758408 Offset: 0x8758408 VA: 0x8758408
	|-Vector<__Il2CppFullySharedGenericStructType>.get_Item
	*/

	// RVA: -1 Offset: -1 Slot: 0
	public override bool Equals(object obj) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x87093C0 Offset: 0x87093C0 VA: 0x87093C0
	|-Vector<ushort>.Equals
	|
	|-RVA: 0x8748FD4 Offset: 0x8748FD4 VA: 0x8748FD4
	|-Vector<ulong>.Equals
	|
	|-RVA: 0x8758F40 Offset: 0x8758F40 VA: 0x8758F40
	|-Vector<__Il2CppFullySharedGenericStructType>.Equals
	*/

	[Intrinsic]
	// RVA: -1 Offset: -1 Slot: 4
	public bool Equals(Vector<T> other) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x87095C8 Offset: 0x87095C8 VA: 0x87095C8
	|-Vector<ushort>.Equals
	|
	|-RVA: 0x87491DC Offset: 0x87491DC VA: 0x87491DC
	|-Vector<ulong>.Equals
	|
	|-RVA: 0x87591B0 Offset: 0x87591B0 VA: 0x87591B0
	|-Vector<__Il2CppFullySharedGenericStructType>.Equals
	*/

	// RVA: -1 Offset: -1 Slot: 2
	public override int GetHashCode() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x870A324 Offset: 0x870A324 VA: 0x870A324
	|-Vector<ushort>.GetHashCode
	|
	|-RVA: 0x8749F38 Offset: 0x8749F38 VA: 0x8749F38
	|-Vector<ulong>.GetHashCode
	|
	|-RVA: 0x875A10C Offset: 0x875A10C VA: 0x875A10C
	|-Vector<__Il2CppFullySharedGenericStructType>.GetHashCode
	*/

	// RVA: -1 Offset: -1 Slot: 3
	public override string ToString() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x870D210 Offset: 0x870D210 VA: 0x870D210
	|-Vector<ushort>.ToString
	|
	|-RVA: 0x874CE24 Offset: 0x874CE24 VA: 0x874CE24
	|-Vector<ulong>.ToString
	|
	|-RVA: 0x875D7D0 Offset: 0x875D7D0 VA: 0x875D7D0
	|-Vector<__Il2CppFullySharedGenericStructType>.ToString
	*/

	// RVA: -1 Offset: -1 Slot: 5
	public string ToString(string format, IFormatProvider formatProvider) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x870D36C Offset: 0x870D36C VA: 0x870D36C
	|-Vector<ushort>.ToString
	|
	|-RVA: 0x874CF80 Offset: 0x874CF80 VA: 0x874CF80
	|-Vector<ulong>.ToString
	|
	|-RVA: 0x875D968 Offset: 0x875D968 VA: 0x875D968
	|-Vector<__Il2CppFullySharedGenericStructType>.ToString
	*/

	// RVA: -1 Offset: -1
	public static bool op_Equality(Vector<T> left, Vector<T> right) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x870D8B4 Offset: 0x870D8B4 VA: 0x870D8B4
	|-Vector<ushort>.op_Equality
	|
	|-RVA: 0x874D4C8 Offset: 0x874D4C8 VA: 0x874D4C8
	|-Vector<ulong>.op_Equality
	|
	|-RVA: 0x875E158 Offset: 0x875E158 VA: 0x875E158
	|-Vector<__Il2CppFullySharedGenericStructType>.op_Equality
	*/

	// RVA: -1 Offset: -1
	public static bool op_Inequality(Vector<T> left, Vector<T> right) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x870D9DC Offset: 0x870D9DC VA: 0x870D9DC
	|-Vector<ushort>.op_Inequality
	|
	|-RVA: 0x874D5F0 Offset: 0x874D5F0 VA: 0x874D5F0
	|-Vector<ulong>.op_Inequality
	|
	|-RVA: 0x875E2D0 Offset: 0x875E2D0 VA: 0x875E2D0
	|-Vector<__Il2CppFullySharedGenericStructType>.op_Inequality
	*/

	[Intrinsic]
	[CLSCompliant(false)]
	// RVA: -1 Offset: -1
	public static Vector<ulong> op_Explicit(Vector<T> value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x870DAE8 Offset: 0x870DAE8 VA: 0x870DAE8
	|-Vector<ushort>.op_Explicit
	|
	|-RVA: 0x874D6FC Offset: 0x874D6FC VA: 0x874D6FC
	|-Vector<ulong>.op_Explicit
	|
	|-RVA: 0x875E42C Offset: 0x875E42C VA: 0x875E42C
	|-Vector<__Il2CppFullySharedGenericStructType>.op_Explicit
	*/

	[Intrinsic]
	// RVA: -1 Offset: -1
	internal static Vector<T> Equals(Vector<T> left, Vector<T> right) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x870DB78 Offset: 0x870DB78 VA: 0x870DB78
	|-Vector<ushort>.Equals
	|
	|-RVA: 0x874D750 Offset: 0x874D750 VA: 0x874D750
	|-Vector<ulong>.Equals
	|
	|-RVA: 0x875E480 Offset: 0x875E480 VA: 0x875E480
	|-Vector<__Il2CppFullySharedGenericStructType>.Equals
	*/

	// RVA: -1 Offset: -1
	private static bool ScalarEquals(T left, T right) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8710EC8 Offset: 0x8710EC8 VA: 0x8710EC8
	|-Vector<ushort>.ScalarEquals
	|
	|-RVA: 0x8750AA0 Offset: 0x8750AA0 VA: 0x8750AA0
	|-Vector<ulong>.ScalarEquals
	|
	|-RVA: 0x8762B60 Offset: 0x8762B60 VA: 0x8762B60
	|-Vector<__Il2CppFullySharedGenericStructType>.ScalarEquals
	*/

	// RVA: -1 Offset: -1
	private static T GetOneValue() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8711E44 Offset: 0x8711E44 VA: 0x8711E44
	|-Vector<ushort>.GetOneValue
	|
	|-RVA: 0x8751A1C Offset: 0x8751A1C VA: 0x8751A1C
	|-Vector<ulong>.GetOneValue
	|
	|-RVA: 0x8763C6C Offset: 0x8763C6C VA: 0x8763C6C
	|-Vector<__Il2CppFullySharedGenericStructType>.GetOneValue
	*/

	// RVA: -1 Offset: -1
	private static T GetAllBitsSetValue() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8712790 Offset: 0x8712790 VA: 0x8712790
	|-Vector<ushort>.GetAllBitsSetValue
	|
	|-RVA: 0x8752368 Offset: 0x8752368 VA: 0x8752368
	|-Vector<ulong>.GetAllBitsSetValue
	|
	|-RVA: 0x8764610 Offset: 0x8764610 VA: 0x8764610
	|-Vector<__Il2CppFullySharedGenericStructType>.GetAllBitsSetValue
	*/

	// RVA: -1 Offset: -1
	private static void .cctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x87130DC Offset: 0x87130DC VA: 0x87130DC
	|-Vector<ushort>..cctor
	|
	|-RVA: 0x8752CB4 Offset: 0x8752CB4 VA: 0x8752CB4
	|-Vector<ulong>..cctor
	|
	|-RVA: 0x8764FB4 Offset: 0x8764FB4 VA: 0x8764FB4
	|-Vector<__Il2CppFullySharedGenericStructType>..cctor
	*/
}

// Dll : mscorlib.dll
// Namespace: 
private struct VectorSizeHelper<T> // TypeDefIndex: 41122
{

	// Fields
	internal Vector<T> _placeholder; // 0x0
	internal byte _byte; // 0x0
}
