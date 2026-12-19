// Dll : Assembly-CSharp.dll
// Namespace: COW
public class WorkShopPrefabResourceContentConfigData : CSVBaseData // TypeDefIndex: 12123
{

	// Fields
	public uint PrefabID; // 0x10
	public uint OptionID; // 0x14
	public uint PrefabSortID; // 0x18
	public bool IsNew; // 0x1C
	public EUGCAssetProviderType Type; // 0x20
	public List<ModeTemplate> MustMode; // 0x28
	public uint MustModeSortID; // 0x30
	public List<ModeTemplate> ForbiddenMode; // 0x38
	public List<int> ForbiddenTemplateIDs; // 0x40

	// Methods

	// RVA: 0x533C0EC Offset: 0x533C0EC VA: 0x533C0EC Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x533C148 Offset: 0x533C148 VA: 0x533C148 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x533C464 Offset: 0x533C464 VA: 0x533C464
	protected List<ModeTemplate> GetModeTemplateFromConfig(string modeString) { }

	// RVA: 0x533C6A4 Offset: 0x533C6A4 VA: 0x533C6A4
	public void .ctor() { }

	// RVA: 0x533C7DC Offset: 0x533C7DC VA: 0x533C7DC
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x533C828 Offset: 0x533C828 VA: 0x533C828
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
