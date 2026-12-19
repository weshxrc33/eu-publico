// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC.BlockEdit
public class ProcessBlockBodyDefine // TypeDefIndex: 33687
{

	// Fields
	public List<BlockFieldDefine> fields; // 0x10
	public bool isLinkable; // 0x18
	public List<SerializeBlockFieldDefine> SerializeBlockFields; // 0x20
	public BlockDefine Owner; // 0x28

	// Methods

	// RVA: 0x5A22698 Offset: 0x5A22698 VA: 0x5A22698
	public void .ctor(BlockDefine owner) { }

	// RVA: 0x5A226D4 Offset: 0x5A226D4 VA: 0x5A226D4
	public bool FromJsonData(JsonData jsonData, string blockName, ref int serializedFieldIndex) { }
}
