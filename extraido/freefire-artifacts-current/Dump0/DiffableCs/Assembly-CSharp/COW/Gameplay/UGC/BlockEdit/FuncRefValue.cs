// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC.BlockEdit
public class FuncRefValue // TypeDefIndex: 33660
{

	// Fields
	public string graphId; // 0x10
	public string funcId; // 0x18
	public bool isAsync; // 0x20
	public List<ValueData> args; // 0x28
	public BlockEditContext Context; // 0x30

	// Methods

	// RVA: 0x5A18570 Offset: 0x5A18570 VA: 0x5A18570
	public void .ctor(BlockEditContext context) { }

	// RVA: -1 Offset: -1
	public bool Deserialize<T>(IBlockDeserializer<T> deserializer, T serializedData, BlockData owner) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x794F2D8 Offset: 0x794F2D8 VA: 0x794F2D8
	|-FuncRefValue.Deserialize<object>
	*/

	// RVA: -1 Offset: -1
	public bool Serialize<T>(IBlockSerializer<T> serializer, T serializedData) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x794FB08 Offset: 0x794FB08 VA: 0x794FB08
	|-FuncRefValue.Serialize<object>
	*/

	// RVA: 0x5A18618 Offset: 0x5A18618 VA: 0x5A18618
	public FuncRefValue Clone(BlockData owner, GraphData graphData) { }

	// RVA: 0x5A18870 Offset: 0x5A18870 VA: 0x5A18870
	public void AddItem(ValueData valueData, int index) { }

	// RVA: 0x5A189F0 Offset: 0x5A189F0 VA: 0x5A189F0
	public bool RemoveItem(int index) { }

	// RVA: 0x5A18B1C Offset: 0x5A18B1C VA: 0x5A18B1C
	public bool UpdateGraphId() { }
}
