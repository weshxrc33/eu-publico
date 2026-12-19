// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC.BlockEdit
public interface IBlockDeserializer<T> // TypeDefIndex: 33639
{

	// Methods

	//  Slot: 0
	public abstract string ToJson(T data);
	/* GenericInstMethod :
	|
	|-RVA: 0x0 Offset: 0x0
	|-IBlockDeserializer<object>.ToJson
	*/

	//  Slot: 1
	public abstract bool TryGetStringValue(T data, string key, out string result);
	/* GenericInstMethod :
	|
	|-RVA: 0x0 Offset: 0x0
	|-IBlockDeserializer<object>.TryGetStringValue
	*/

	//  Slot: 2
	public abstract bool TryGetBoolValue(T data, string key, out bool result);
	/* GenericInstMethod :
	|
	|-RVA: 0x0 Offset: 0x0
	|-IBlockDeserializer<object>.TryGetBoolValue
	*/

	//  Slot: 3
	public abstract bool TryGetIntValue(T data, string key, out int result);
	/* GenericInstMethod :
	|
	|-RVA: 0x0 Offset: 0x0
	|-IBlockDeserializer<object>.TryGetIntValue
	*/

	//  Slot: 4
	public abstract bool TryGetLongValue(T data, string key, out long result);
	/* GenericInstMethod :
	|
	|-RVA: 0x0 Offset: 0x0
	|-IBlockDeserializer<object>.TryGetLongValue
	*/

	//  Slot: 5
	public abstract bool TryGetFloatValue(T data, string key, out float result);
	/* GenericInstMethod :
	|
	|-RVA: 0x0 Offset: 0x0
	|-IBlockDeserializer<object>.TryGetFloatValue
	*/

	//  Slot: 6
	public abstract bool TryGetVector3Value(T data, string key, out Vector3 result);
	/* GenericInstMethod :
	|
	|-RVA: 0x0 Offset: 0x0
	|-IBlockDeserializer<object>.TryGetVector3Value
	*/

	//  Slot: 7
	public abstract bool TryGetArrayValue(T data, string key, out IList result);
	/* GenericInstMethod :
	|
	|-RVA: 0x0 Offset: 0x0
	|-IBlockDeserializer<object>.TryGetArrayValue
	*/

	//  Slot: 8
	public abstract bool TryGetObjectValue(T data, string key, out T result);
	/* GenericInstMethod :
	|
	|-RVA: 0x0 Offset: 0x0
	|-IBlockDeserializer<object>.TryGetObjectValue
	*/

	//  Slot: 9
	public abstract bool TryGetTypeInfoValue(T data, string key, out TypeInfo result);
	/* GenericInstMethod :
	|
	|-RVA: 0x0 Offset: 0x0
	|-IBlockDeserializer<object>.TryGetTypeInfoValue
	*/
}
