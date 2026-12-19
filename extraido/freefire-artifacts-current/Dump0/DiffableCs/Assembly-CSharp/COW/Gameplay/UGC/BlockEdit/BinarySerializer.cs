// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC.BlockEdit
public class BinarySerializer : IBlockSerializer<SerializedGraph> // TypeDefIndex: 33638
{

	// Methods

	// RVA: 0x5A0EE48 Offset: 0x5A0EE48 VA: 0x5A0EE48 Slot: 4
	public bool SerializeString(SerializedGraph serializedData, string key, string value, bool ignoreIfNull = false) { }

	// RVA: 0x5A0F004 Offset: 0x5A0F004 VA: 0x5A0F004 Slot: 5
	public bool SerializeBool(SerializedGraph serializedData, string key, bool value) { }

	// RVA: 0x5A0F18C Offset: 0x5A0F18C VA: 0x5A0F18C Slot: 6
	public bool SerializeInt(SerializedGraph serializedData, string key, int value) { }

	// RVA: 0x5A0F30C Offset: 0x5A0F30C VA: 0x5A0F30C Slot: 7
	public bool SerializeLong(SerializedGraph serializedData, string key, long value) { }

	// RVA: 0x5A0F494 Offset: 0x5A0F494 VA: 0x5A0F494 Slot: 8
	public bool SerializeFloat(SerializedGraph serializedData, string key, float value) { }

	// RVA: 0x5A0F638 Offset: 0x5A0F638 VA: 0x5A0F638 Slot: 9
	public bool SerializeVector3(SerializedGraph serializedData, string key, Vector3 value) { }

	// RVA: -1 Offset: -1 Slot: 10
	public bool SerializeArray<ItemT>(SerializedGraph serializedData, string key, List<ItemT> items, Func<IBlockSerializer<SerializedGraph>, SerializedGraph, ItemT, bool> serializeContentFunc, bool itemIsObject) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78D5C10 Offset: 0x78D5C10 VA: 0x78D5C10
	|-BinarySerializer.SerializeArray<object>
	*/

	// RVA: 0x5A0F824 Offset: 0x5A0F824 VA: 0x5A0F824 Slot: 11
	public bool SerializeObject(SerializedGraph serializedData, string key, Func<IBlockSerializer<SerializedGraph>, SerializedGraph, bool> serializeContentFunc) { }

	// RVA: 0x5A0FAF4 Offset: 0x5A0FAF4 VA: 0x5A0FAF4 Slot: 12
	public bool SerializeTypeInfo(SerializedGraph serializedData, string key, TypeInfo value) { }

	// RVA: 0x5A0FD5C Offset: 0x5A0FD5C VA: 0x5A0FD5C
	public void .ctor() { }
}
