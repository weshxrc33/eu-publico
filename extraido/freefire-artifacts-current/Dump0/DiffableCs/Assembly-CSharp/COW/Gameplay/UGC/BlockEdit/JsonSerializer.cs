// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC.BlockEdit
public class JsonSerializer : IBlockSerializer<JsonWriter> // TypeDefIndex: 33654
{

	// Methods

	// RVA: 0x5A11A34 Offset: 0x5A11A34 VA: 0x5A11A34 Slot: 4
	public bool SerializeString(JsonWriter serializedData, string key, string value, bool ignoreIfNull = false) { }

	// RVA: 0x5A11B14 Offset: 0x5A11B14 VA: 0x5A11B14 Slot: 5
	public bool SerializeBool(JsonWriter serializedData, string key, bool value) { }

	// RVA: 0x5A11BE8 Offset: 0x5A11BE8 VA: 0x5A11BE8 Slot: 6
	public bool SerializeInt(JsonWriter serializedData, string key, int value) { }

	// RVA: 0x5A11CBC Offset: 0x5A11CBC VA: 0x5A11CBC Slot: 7
	public bool SerializeLong(JsonWriter serializedData, string key, long value) { }

	// RVA: 0x5A11D90 Offset: 0x5A11D90 VA: 0x5A11D90 Slot: 8
	public bool SerializeFloat(JsonWriter serializedData, string key, float value) { }

	// RVA: 0x5A11E64 Offset: 0x5A11E64 VA: 0x5A11E64 Slot: 9
	public bool SerializeVector3(JsonWriter serializedData, string key, Vector3 value) { }

	// RVA: -1 Offset: -1 Slot: 10
	public bool SerializeArray<ItemT>(JsonWriter serializedData, string key, List<ItemT> items, Func<IBlockSerializer<JsonWriter>, JsonWriter, ItemT, bool> serializeContentFunc, bool itemIsObject) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7962360 Offset: 0x7962360 VA: 0x7962360
	|-JsonSerializer.SerializeArray<object>
	*/

	// RVA: 0x5A11F5C Offset: 0x5A11F5C VA: 0x5A11F5C Slot: 11
	public bool SerializeObject(JsonWriter serializedData, string key, Func<IBlockSerializer<JsonWriter>, JsonWriter, bool> serializeContentFunc) { }

	// RVA: 0x5A121A0 Offset: 0x5A121A0 VA: 0x5A121A0 Slot: 12
	public bool SerializeTypeInfo(JsonWriter serializer, string key, TypeInfo value) { }

	// RVA: 0x5A12274 Offset: 0x5A12274 VA: 0x5A12274
	public void .ctor() { }
}
