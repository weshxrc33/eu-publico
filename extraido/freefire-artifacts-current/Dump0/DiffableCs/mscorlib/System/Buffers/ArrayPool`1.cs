// Dll : mscorlib.dll
// Namespace: System.Buffers
public abstract class ArrayPool<T> // TypeDefIndex: 41411
{

	// Fields
	[CompilerGenerated]
	private static readonly ArrayPool<T> <Shared>k__BackingField; // 0x0

	// Properties
	public static ArrayPool<T> Shared { get; }

	// Methods

	[CompilerGenerated]
	// RVA: -1 Offset: -1
	public static ArrayPool<T> get_Shared() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B7D248 Offset: 0x7B7D248 VA: 0x7B7D248
	|-ArrayPool<byte>.get_Shared
	|
	|-RVA: 0x7B7D540 Offset: 0x7B7D540 VA: 0x7B7D540
	|-ArrayPool<char>.get_Shared
	|
	|-RVA: 0x7B7D838 Offset: 0x7B7D838 VA: 0x7B7D838
	|-ArrayPool<int>.get_Shared
	|
	|-RVA: 0x7B7DB30 Offset: 0x7B7DB30 VA: 0x7B7DB30
	|-ArrayPool<__Il2CppFullySharedGenericType>.get_Shared
	*/

	//  Slot: 4
	public abstract T[] Rent(int minimumLength);
	/* GenericInstMethod :
	|
	|-RVA: 0x0 Offset: 0x0
	|-ArrayPool<__Il2CppFullySharedGenericType>.Rent
	*/

	//  Slot: 5
	public abstract void Return(T[] array, bool clearArray = false);
	/* GenericInstMethod :
	|
	|-RVA: 0x0 Offset: 0x0
	|-ArrayPool<__Il2CppFullySharedGenericType>.Return
	*/

	// RVA: -1 Offset: -1
	protected void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B7D354 Offset: 0x7B7D354 VA: 0x7B7D354
	|-ArrayPool<byte>..ctor
	|
	|-RVA: 0x7B7D64C Offset: 0x7B7D64C VA: 0x7B7D64C
	|-ArrayPool<char>..ctor
	|
	|-RVA: 0x7B7D944 Offset: 0x7B7D944 VA: 0x7B7D944
	|-ArrayPool<int>..ctor
	|
	|-RVA: 0x7B7DC3C Offset: 0x7B7DC3C VA: 0x7B7DC3C
	|-ArrayPool<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	private static void .cctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B7D35C Offset: 0x7B7D35C VA: 0x7B7D35C
	|-ArrayPool<byte>..cctor
	|
	|-RVA: 0x7B7D654 Offset: 0x7B7D654 VA: 0x7B7D654
	|-ArrayPool<char>..cctor
	|
	|-RVA: 0x7B7D94C Offset: 0x7B7D94C VA: 0x7B7D94C
	|-ArrayPool<int>..cctor
	|
	|-RVA: 0x7B7DC44 Offset: 0x7B7DC44 VA: 0x7B7DC44
	|-ArrayPool<__Il2CppFullySharedGenericType>..cctor
	*/
}
