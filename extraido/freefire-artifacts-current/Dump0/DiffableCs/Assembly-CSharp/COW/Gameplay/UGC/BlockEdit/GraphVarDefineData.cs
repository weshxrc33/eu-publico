// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC.BlockEdit
public class GraphVarDefineData : VarDefineData // TypeDefIndex: 33665
{

	// Fields
	public GraphData Owner; // 0x70
	public int index; // 0x78

	// Methods

	// RVA: 0x5A1BC4C Offset: 0x5A1BC4C VA: 0x5A1BC4C
	public void .ctor(BlockEditContext context) { }

	// RVA: -1 Offset: -1 Slot: 6
	public override bool Deserialize<T>(IBlockDeserializer<T> deserializer, T serializedData) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79569F0 Offset: 0x79569F0 VA: 0x79569F0
	|-GraphVarDefineData.Deserialize<object>
	*/

	// RVA: 0x5A09924 Offset: 0x5A09924 VA: 0x5A09924
	public ICPIFDBPAEJ ToExportProtoData() { }

	// RVA: 0x5A1BC80 Offset: 0x5A1BC80 VA: 0x5A1BC80
	public bool BuildGetterAndSetter() { }

	// RVA: 0x5A1BDCC Offset: 0x5A1BDCC VA: 0x5A1BDCC
	public bool UpdateGetterAndSetter() { }

	// RVA: 0x5A1BE44 Offset: 0x5A1BE44 VA: 0x5A1BE44
	public void InitDefaultValue() { }

	// RVA: -1 Offset: -1 Slot: 7
	public override bool Serialize<T>(IBlockSerializer<T> serializer, T serializedData) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7956EC4 Offset: 0x7956EC4 VA: 0x7956EC4
	|-GraphVarDefineData.Serialize<object>
	*/

	// RVA: 0x5A0A418 Offset: 0x5A0A418 VA: 0x5A0A418
	public GraphVarDefineData Clone(GraphData targetGraph) { }
}
