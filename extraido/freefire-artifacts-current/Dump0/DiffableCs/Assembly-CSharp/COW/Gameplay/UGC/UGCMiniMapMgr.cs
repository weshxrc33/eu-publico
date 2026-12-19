// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCMiniMapMgr // TypeDefIndex: 32996
{

	// Fields
	private FNLJOBCJLML m_WorkShopGridMgr; // 0x10
	protected object[] m_WSMapArray; // 0x18
	protected bool m_MiniMapVisible; // 0x20
	public Texture2D WSMapTexture; // 0x28
	protected bool _enableMinimapUpdate; // 0x30
	protected bool m_SceneMapDirty; // 0x31
	private bool m_MapDirty; // 0x32
	protected float m_UpdateDelay; // 0x34
	private Color m_WSItemHideColor; // 0x38
	private Color defaultC; // 0x48
	private int textureResolution; // 0x58
	private object[] WorkShopMapColorArr; // 0x60
	private HashSet<int> m_DirtyMapSceneItemSet; // 0x68
	public Dictionary<string, WorkShopItemInfo> m_ItemInfoCache; // 0x70
	public Dictionary<string, IconInfo> m_ItemIconCache; // 0x78
	private UGCEntityDataStore _repDataMgr; // 0x80
	protected bool m_DepthMode; // 0x88
	protected HashSet<uint> SmallMapIDSet; // 0x90
	protected List<Collider> m_WorkingColliderList; // 0x98
	protected List<Collider> m_TempColliderList; // 0xA0

	// Properties
	public EFPAIPBFPCG SceneBuilder { get; }
	public FNLJOBCJLML WorkShopGridMgr { get; set; }
	public object[] WSMapArray { get; }
	public bool IsSceneMapDirty { get; set; }
	public float LowestObjectY { get; }
	public bool IsMapDirty { get; set; }

	// Methods

	// RVA: 0x57E3384 Offset: 0x57E3384 VA: 0x57E3384
	public EFPAIPBFPCG get_SceneBuilder() { }

	// RVA: 0x57E342C Offset: 0x57E342C VA: 0x57E342C
	public FNLJOBCJLML get_WorkShopGridMgr() { }

	// RVA: 0x57E3514 Offset: 0x57E3514 VA: 0x57E3514
	public void set_WorkShopGridMgr(FNLJOBCJLML value) { }

	// RVA: 0x57E3584 Offset: 0x57E3584 VA: 0x57E3584
	public object[] get_WSMapArray() { }

	// RVA: 0x57E35E4 Offset: 0x57E35E4 VA: 0x57E35E4
	public void SetMiniMapVisible(bool value) { }

	// RVA: 0x57E3750 Offset: 0x57E3750 VA: 0x57E3750
	public bool get_IsSceneMapDirty() { }

	// RVA: 0x57E37B0 Offset: 0x57E37B0 VA: 0x57E37B0
	public void set_IsSceneMapDirty(bool value) { }

	// RVA: 0x57E3974 Offset: 0x57E3974 VA: 0x57E3974
	public float get_LowestObjectY() { }

	// RVA: 0x57E39D8 Offset: 0x57E39D8 VA: 0x57E39D8
	public bool get_IsMapDirty() { }

	// RVA: 0x57E3A38 Offset: 0x57E3A38 VA: 0x57E3A38
	public void set_IsMapDirty(bool value) { }

	// RVA: 0x57E3B80 Offset: 0x57E3B80 VA: 0x57E3B80 Slot: 4
	public virtual void Init() { }

	// RVA: 0x57E3BDC Offset: 0x57E3BDC VA: 0x57E3BDC Slot: 5
	public virtual void UnInit() { }

	// RVA: 0x57E3CD4 Offset: 0x57E3CD4 VA: 0x57E3CD4
	public void UpdateObjectInScene(int idx) { }

	// RVA: 0x57E3D80 Offset: 0x57E3D80 VA: 0x57E3D80
	private void UpdateSceneMapNow() { }

	// RVA: 0x57E48A4 Offset: 0x57E48A4 VA: 0x57E48A4
	public void ClearSceneEditMap() { }

	// RVA: 0x57E4988 Offset: 0x57E4988 VA: 0x57E4988 Slot: 6
	public virtual void InitMiniMapByLevel(List<EJFKEKKNFBP> allSubLevels) { }

	// RVA: 0x57E49E4 Offset: 0x57E49E4 VA: 0x57E49E4
	public void UpdateBigMapMiniMapSetting(uint mapID, uint areaID) { }

	// RVA: 0x57E4C58 Offset: 0x57E4C58 VA: 0x57E4C58 Slot: 7
	public virtual void UpdateObjectInGame(string entityID) { }

	// RVA: 0x57E3678 Offset: 0x57E3678 VA: 0x57E3678
	protected void UpdateGameMapNow() { }

	// RVA: 0x57E4CB4 Offset: 0x57E4CB4 VA: 0x57E4CB4 Slot: 8
	protected virtual void OnUpdateGameMapNow() { }

	// RVA: 0x57E4D10 Offset: 0x57E4D10 VA: 0x57E4D10
	protected bool IsLevelObjectDestoryed(string entityID, out GameObject obj) { }

	// RVA: 0x57E4EB8 Offset: 0x57E4EB8 VA: 0x57E4EB8
	protected bool IsItemShownOnMap(string entityID, uint itemID) { }

	// RVA: 0x57E4478 Offset: 0x57E4478 VA: 0x57E4478
	public void GenerateMapBgTexture(bool depthmode) { }

	// RVA: 0x57E4FDC Offset: 0x57E4FDC VA: 0x57E4FDC
	protected void InitMiniBGTexture(uint mapID) { }

	// RVA: 0x57E51F8 Offset: 0x57E51F8 VA: 0x57E51F8
	protected void RemoveMapAreaName() { }

	// RVA: 0x57E52B8 Offset: 0x57E52B8 VA: 0x57E52B8
	protected uint GetBiggestSizeMap(List<EJFKEKKNFBP> allLoadedSubLevel) { }

	// RVA: 0x57E5528 Offset: 0x57E5528 VA: 0x57E5528
	protected void RegisterColliders(GameObject obj) { }

	// RVA: 0x57E5840 Offset: 0x57E5840 VA: 0x57E5840 Slot: 9
	protected virtual void UpdateMapGridArray() { }

	// RVA: 0x57E5E8C Offset: 0x57E5E8C VA: 0x57E5E8C
	public void .ctor() { }
}
