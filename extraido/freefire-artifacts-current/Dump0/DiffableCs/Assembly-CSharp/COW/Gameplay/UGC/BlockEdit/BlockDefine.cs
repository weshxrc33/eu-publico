// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC.BlockEdit
public class BlockDefine // TypeDefIndex: 33669
{

	// Fields
	public string blockType; // 0x10
	public string typeName; // 0x18
	public string nameKey; // 0x20
	public int funcType; // 0x28
	public string scriptName; // 0x30
	public string apiRefName; // 0x38
	public int module; // 0x40
	public bool IsNotExportable; // 0x44
	public List<SerializeBlockFieldDefine> SerializeBlockFields; // 0x48
	public TypeChangeRuleDefine TypeChangeRule; // 0x50
	public BlockEditContext Context; // 0x58
	private UGCBlockConfigData mConfigData; // 0x60
	public BlockDefine.UGCAPITarget apiTarget; // 0x68

	// Properties
	public string url { get; }
	public string APIRef { get; }
	public UGCBlockConfigData ConfigData { get; }

	// Methods

	// RVA: 0x5A1C340 Offset: 0x5A1C340 VA: 0x5A1C340
	public string get_url() { }

	// RVA: 0x5A1C594 Offset: 0x5A1C594 VA: 0x5A1C594
	public string get_APIRef() { }

	// RVA: 0x5A1C3F4 Offset: 0x5A1C3F4 VA: 0x5A1C3F4
	public UGCBlockConfigData get_ConfigData() { }

	// RVA: 0x5A1C680 Offset: 0x5A1C680 VA: 0x5A1C680
	public void .ctor(BlockEditContext context) { }

	// RVA: 0x5A1C6B4 Offset: 0x5A1C6B4 VA: 0x5A1C6B4 Slot: 4
	public virtual bool FromJsonData(JsonData jsonData) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum UGCAPITarget // TypeDefIndex: 33668
{

	// Fields
	public int value__; // 0x0
	public const BlockDefine.UGCAPITarget All = 0;
	public const BlockDefine.UGCAPITarget Client = 1;
	public const BlockDefine.UGCAPITarget GameServer = 2;
}
