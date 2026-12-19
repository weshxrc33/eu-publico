// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC.BlockEdit
public class ArrayValue // TypeDefIndex: 33659
{

	// Fields
	public TypeInfo arrayType; // 0x10
	public List<ValueData> contents; // 0x18
	public BlockEditContext Context; // 0x20

	// Methods

	// RVA: 0x5A17894 Offset: 0x5A17894 VA: 0x5A17894
	public void .ctor(BlockEditContext context) { }

	// RVA: -1 Offset: -1
	public bool Deserialize<T>(IBlockDeserializer<T> deserializer, T serializedData, BlockData owner) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78CD87C Offset: 0x78CD87C VA: 0x78CD87C
	|-ArrayValue.Deserialize<object>
	*/

	// RVA: -1 Offset: -1
	public bool Serialize<T>(IBlockSerializer<T> serializer, T serializedData) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78CE11C Offset: 0x78CE11C VA: 0x78CE11C
	|-ArrayValue.Serialize<object>
	*/

	// RVA: 0x5A179B4 Offset: 0x5A179B4 VA: 0x5A179B4
	public ArrayValue Clone(BlockData owner, GraphData graphData) { }

	// RVA: 0x5A17FAC Offset: 0x5A17FAC VA: 0x5A17FAC
	public bool ToExportProtoData(List<UGCVarValueDataV2> target) { }

	// RVA: 0x5A18274 Offset: 0x5A18274 VA: 0x5A18274
	public ValueData CreateAndAddItem(TypeInfo valueType) { }
}
