// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC.BlockEdit
public class SerializeBlockFieldDefine : BlockFieldDefine // TypeDefIndex: 33672
{

	// Fields
	public EditorValueType EditorValueType; // 0x48
	public TypeInfo DefinedType; // 0x50
	public int valueIndex; // 0x58
	public bool onlyForCodeBlock; // 0x5C
	public int BodyIndex; // 0x60
	public int SerializeBlockFieldIndex; // 0x64
	public string desKey; // 0x68

	// Methods

	// RVA: 0x5A1D5E0 Offset: 0x5A1D5E0 VA: 0x5A1D5E0
	public void .ctor(BlockDefine owner) { }

	// RVA: 0x5A1D5E8 Offset: 0x5A1D5E8 VA: 0x5A1D5E8 Slot: 4
	public override bool FromJsonData(JsonData jsonData, ref int serializedFieldIndex) { }

	// RVA: 0x5A1E0C0 Offset: 0x5A1E0C0 VA: 0x5A1E0C0
	private bool RegisterToOwner() { }

	// RVA: 0x5A1E350 Offset: 0x5A1E350 VA: 0x5A1E350
	public bool <>iFixBaseProxy_FromJsonData(JsonData P0, ref int P1) { }
}
