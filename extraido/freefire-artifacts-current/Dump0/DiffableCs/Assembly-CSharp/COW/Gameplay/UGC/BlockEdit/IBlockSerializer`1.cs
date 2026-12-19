// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC.BlockEdit
public interface IBlockSerializer<T> // TypeDefIndex: 33640
{

	// Methods

	//  Slot: 0
	public abstract bool SerializeString(T data, string key, string value, bool ignoreIfNull = false);
	/* GenericInstMethod :
	|
	|-RVA: 0x0 Offset: 0x0
	|-IBlockSerializer<object>.SerializeString
	*/

	//  Slot: 1
	public abstract bool SerializeBool(T data, string key, bool value);
	/* GenericInstMethod :
	|
	|-RVA: 0x0 Offset: 0x0
	|-IBlockSerializer<object>.SerializeBool
	*/

	//  Slot: 2
	public abstract bool SerializeInt(T data, string key, int value);
	/* GenericInstMethod :
	|
	|-RVA: 0x0 Offset: 0x0
	|-IBlockSerializer<object>.SerializeInt
	*/

	//  Slot: 3
	public abstract bool SerializeLong(T data, string key, long value);
	/* GenericInstMethod :
	|
	|-RVA: 0x0 Offset: 0x0
	|-IBlockSerializer<object>.SerializeLong
	*/

	//  Slot: 4
	public abstract bool SerializeFloat(T data, string key, float value);
	/* GenericInstMethod :
	|
	|-RVA: 0x0 Offset: 0x0
	|-IBlockSerializer<object>.SerializeFloat
	*/

	//  Slot: 5
	public abstract bool SerializeVector3(T data, string key, Vector3 value);
	/* GenericInstMethod :
	|
	|-RVA: 0x0 Offset: 0x0
	|-IBlockSerializer<object>.SerializeVector3
	*/

	//  Slot: 6
	public abstract bool SerializeArray<ItemT>(T data, string key, List<ItemT> items, Func<IBlockSerializer<T>, T, ItemT, bool> serializeContentFunc, bool itemIsObject);
	/* GenericInstMethod :
	|
	|-RVA: 0x0 Offset: 0x0
	|-IBlockSerializer<object>.SerializeArray<object>
	*/

	//  Slot: 7
	public abstract bool SerializeObject(T data, string key, Func<IBlockSerializer<T>, T, bool> serializeContentFunc);
	/* GenericInstMethod :
	|
	|-RVA: 0x0 Offset: 0x0
	|-IBlockSerializer<object>.SerializeObject
	*/

	//  Slot: 8
	public abstract bool SerializeTypeInfo(T data, string key, TypeInfo value);
	/* GenericInstMethod :
	|
	|-RVA: 0x0 Offset: 0x0
	|-IBlockSerializer<object>.SerializeTypeInfo
	*/
}
