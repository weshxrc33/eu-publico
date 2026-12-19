// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC.BlockEdit
public class CanvasData // TypeDefIndex: 33635
{

	// Fields
	public float positionX; // 0x10
	public float positionY; // 0x14
	public float scale; // 0x18

	// Methods

	// RVA: -1 Offset: -1
	public bool Deserialize<T>(IBlockDeserializer<T> deserializer, T serializedData) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78E992C Offset: 0x78E992C VA: 0x78E992C
	|-CanvasData.Deserialize<object>
	*/

	// RVA: -1 Offset: -1
	public bool Serialize<T>(IBlockSerializer<T> serializer, T serializedData) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78E9BD0 Offset: 0x78E9BD0 VA: 0x78E9BD0
	|-CanvasData.Serialize<object>
	*/

	// RVA: 0x5A09C5C Offset: 0x5A09C5C VA: 0x5A09C5C
	public CanvasData Clone() { }

	// RVA: 0x5A09914 Offset: 0x5A09914 VA: 0x5A09914
	public void .ctor() { }
}
