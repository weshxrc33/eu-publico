// Dll : protobuf-net.dll
// Namespace: ProtoBuf
public static class Serializer // TypeDefIndex: 43488
{

	// Methods

	// RVA: -1 Offset: -1
	public static T Deserialize<T>(Stream source) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79A9630 Offset: 0x79A9630 VA: 0x79A9630
	|-Serializer.Deserialize<object>
	|
	|-RVA: 0x79A97D8 Offset: 0x79A97D8 VA: 0x79A97D8
	|-Serializer.Deserialize<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public static void Serialize<T>(Stream destination, T instance) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79A9F80 Offset: 0x79A9F80 VA: 0x79A9F80
	|-Serializer.Serialize<object>
	|
	|-RVA: 0x79AA010 Offset: 0x79AA010 VA: 0x79AA010
	|-Serializer.Serialize<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public static T DeserializeWithLengthPrefix<T>(Stream source, PrefixStyle style) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79A99DC Offset: 0x79A99DC VA: 0x79A99DC
	|-Serializer.DeserializeWithLengthPrefix<object>
	|
	|-RVA: 0x79A9A48 Offset: 0x79A9A48 VA: 0x79A9A48
	|-Serializer.DeserializeWithLengthPrefix<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public static T DeserializeWithLengthPrefix<T>(Stream source, PrefixStyle style, int fieldNumber) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79A9B80 Offset: 0x79A9B80 VA: 0x79A9B80
	|-Serializer.DeserializeWithLengthPrefix<object>
	|
	|-RVA: 0x79A9D54 Offset: 0x79A9D54 VA: 0x79A9D54
	|-Serializer.DeserializeWithLengthPrefix<__Il2CppFullySharedGenericType>
	*/
}

// Dll : protobuf-net.dll
// Namespace: 
public sealed class TypeResolver : MulticastDelegate // TypeDefIndex: 43487
{

	// Methods

	// RVA: 0x8C22BDC Offset: 0x8C22BDC VA: 0x8C22BDC
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x8C22C80 Offset: 0x8C22C80 VA: 0x8C22C80 Slot: 13
	public virtual Type Invoke(int fieldNumber);
}
