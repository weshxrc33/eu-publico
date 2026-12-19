// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC.BlockEdit
public class BlockDefineDictionary // TypeDefIndex: 33670
{

	// Fields
	public bool IsDataCorrupted; // 0x10
	public Dictionary<string, BlockDefine> BlockDefines; // 0x18
	public Dictionary<string, DynamicBlockDefineHelper> DynamicBlockDefineHelpers; // 0x20
	public BlockEditContext Context; // 0x28

	// Methods

	// RVA: 0x5A1CA34 Offset: 0x5A1CA34 VA: 0x5A1CA34
	public void .ctor(BlockEditContext context) { }

	// RVA: 0x5A1CB30 Offset: 0x5A1CB30 VA: 0x5A1CB30
	public void Clear() { }

	// RVA: 0x5A1CBDC Offset: 0x5A1CBDC VA: 0x5A1CBDC
	public bool FromJsonData(JsonData jsonData) { }
}
