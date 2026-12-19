// Dll : Assembly-CSharp.dll
// Namespace: COW
public class SceneEditAreaDataManager : SingletonModule<SceneEditAreaDataManager> // TypeDefIndex: 12129
{

	// Fields
	private Dictionary<uint, WorkshopSceneData> m_WorkshopMapDatas; // 0x18
	private Dictionary<uint, List<WorkShopEditAreaConfigData>> m_MapCanEditAreaDic; // 0x20

	// Methods

	// RVA: 0x533D8A8 Offset: 0x533D8A8 VA: 0x533D8A8 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x533DE70 Offset: 0x533DE70 VA: 0x533DE70 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x533DF1C Offset: 0x533DF1C VA: 0x533DF1C
	public bool CheckMapCanAreaEdit(uint mapID) { }

	// RVA: 0x533E00C Offset: 0x533E00C VA: 0x533E00C
	public bool CheckIsBigMapGlobalEdit(uint mapID, uint areaID) { }

	// RVA: 0x533E0CC Offset: 0x533E0CC VA: 0x533E0CC
	public bool CheckIsBigMapAreaEdit(uint mapID, uint areaID) { }

	// RVA: 0x533E18C Offset: 0x533E18C VA: 0x533E18C
	public List<WorkShopEditAreaConfigData> GetMapCanEditAreas(uint mapID) { }

	// RVA: 0x533E248 Offset: 0x533E248 VA: 0x533E248
	public WorkshopSceneData GetSceneDataByMapAndAreaID(uint mapID, uint areaID) { }

	// RVA: 0x533E41C Offset: 0x533E41C VA: 0x533E41C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass8_0 // TypeDefIndex: 12128
{

	// Fields
	public uint areaID; // 0x10

	// Methods

	// RVA: 0x533E414 Offset: 0x533E414 VA: 0x533E414
	public void .ctor() { }

	// RVA: 0x533E518 Offset: 0x533E518 VA: 0x533E518
	internal bool <GetSceneDataByMapAndAreaID>b__0(WorkShopEditAreaConfigData item) { }
}
