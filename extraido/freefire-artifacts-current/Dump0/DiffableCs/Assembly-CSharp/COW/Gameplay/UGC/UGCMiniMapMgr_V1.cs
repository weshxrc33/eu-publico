// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCMiniMapMgr_V1 : UGCMiniMapMgr // TypeDefIndex: 32997
{

	// Fields
	private UGCEntityDataStore _repDataMgr; // 0xA8
	protected HashSet<string> m_DirtyMapItemList; // 0xB0
	protected Dictionary<string, Rect> m_ItemRectCache; // 0xB8
	private uint m_MapID; // 0xC0
	private uint m_AreaID; // 0xC4

	// Methods

	// RVA: 0x57E61CC Offset: 0x57E61CC VA: 0x57E61CC Slot: 4
	public override void Init() { }

	// RVA: 0x57E6414 Offset: 0x57E6414 VA: 0x57E6414 Slot: 5
	public override void UnInit() { }

	// RVA: 0x57E64D0 Offset: 0x57E64D0 VA: 0x57E64D0 Slot: 6
	public override void InitMiniMapByLevel(List<EJFKEKKNFBP> allSubLevels) { }

	// RVA: 0x57E6B5C Offset: 0x57E6B5C VA: 0x57E6B5C Slot: 7
	public override void UpdateObjectInGame(string entityID) { }

	// RVA: 0x57E6C10 Offset: 0x57E6C10 VA: 0x57E6C10 Slot: 8
	protected override void OnUpdateGameMapNow() { }

	// RVA: 0x57E76D0 Offset: 0x57E76D0 VA: 0x57E76D0
	public void .ctor() { }

	// RVA: 0x57E7748 Offset: 0x57E7748 VA: 0x57E7748
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x57E77A4 Offset: 0x57E77A4 VA: 0x57E77A4
	public void <>iFixBaseProxy_UnInit() { }

	// RVA: 0x57E77A8 Offset: 0x57E77A8 VA: 0x57E77A8
	public void <>iFixBaseProxy_InitMiniMapByLevel(List<EJFKEKKNFBP> P0) { }

	// RVA: 0x57E7804 Offset: 0x57E7804 VA: 0x57E7804
	public void <>iFixBaseProxy_UpdateObjectInGame(string P0) { }

	// RVA: 0x57E7860 Offset: 0x57E7860 VA: 0x57E7860
	public void <>iFixBaseProxy_OnUpdateGameMapNow() { }
}
