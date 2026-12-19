// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC.BlockEdit
public class LocalVarDefineData : VarDefineData // TypeDefIndex: 33664
{

	// Fields
	public BlockData Owner; // 0x70

	// Methods

	// RVA: 0x5A1B930 Offset: 0x5A1B930 VA: 0x5A1B930
	public void .ctor(BlockEditContext context) { }

	// RVA: -1 Offset: -1 Slot: 6
	public override bool Deserialize<T>(IBlockDeserializer<T> deserializer, T serializedData) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79653A8 Offset: 0x79653A8 VA: 0x79653A8
	|-LocalVarDefineData.Deserialize<object>
	*/

	// RVA: 0x5A192C8 Offset: 0x5A192C8 VA: 0x5A192C8
	public LocalVarDefineData Clone(BlockData owner, GraphData graphData) { }

	// RVA: 0x5A1B964 Offset: 0x5A1B964 VA: 0x5A1B964
	public bool UpdateGetterAndSetter() { }

	// RVA: 0x5A1B9DC Offset: 0x5A1B9DC VA: 0x5A1B9DC
	public BlockData FindProcessOwner() { }
}
