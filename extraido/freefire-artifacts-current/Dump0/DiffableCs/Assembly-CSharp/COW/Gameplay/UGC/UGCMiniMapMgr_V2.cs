// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCMiniMapMgr_V2 : UGCMiniMapMgr // TypeDefIndex: 33000
{

	// Fields
	private UGCEntityDataStore _repDataMgr; // 0xA8
	private string _MapEntityID; // 0xB0
	private UGCMiniMapRepItem _MapComp; // 0xB8
	private int m_Width; // 0xC0
	private Vector3 m_WorldCenter; // 0xC4
	private Vector4 defalutOffset; // 0xD0
	private Dictionary<string, UGCMiniMapMgr_V2.MapIconItemEntity> m_Icons; // 0xE0
	private Dictionary<string, UGCMiniMapMgr_V2.MapBitItemEntity> m_BitsItems; // 0xE8
	private bool _needRemoveGrass; // 0xF0
	private HashSet<string> _removeGrassEntityCache; // 0xF8
	protected Dictionary<string, Rect> m_ItemRectCache; // 0x100

	// Properties
	public Dictionary<string, UGCMiniMapMgr_V2.MapIconItemEntity> Icons { get; }
	public string MapEntityID { get; }
	private bool NeedRemoveGrass { get; set; }

	// Methods

	// RVA: 0x57E78BC Offset: 0x57E78BC VA: 0x57E78BC
	public Dictionary<string, UGCMiniMapMgr_V2.MapIconItemEntity> get_Icons() { }

	// RVA: 0x57E791C Offset: 0x57E791C VA: 0x57E791C
	public string get_MapEntityID() { }

	// RVA: 0x57E797C Offset: 0x57E797C VA: 0x57E797C Slot: 4
	public override void Init() { }

	// RVA: 0x57E7C78 Offset: 0x57E7C78 VA: 0x57E7C78 Slot: 5
	public override void UnInit() { }

	// RVA: 0x57E7EF4 Offset: 0x57E7EF4 VA: 0x57E7EF4
	private void OnAddMiniMapEntity(string entityID) { }

	// RVA: 0x57E82FC Offset: 0x57E82FC VA: 0x57E82FC
	private void OnRemoveMiniMapEntity(string entityID) { }

	// RVA: 0x57E83D0 Offset: 0x57E83D0 VA: 0x57E83D0
	private void OnAddMiniMapIconEntity(string entityID) { }

	// RVA: 0x57E8978 Offset: 0x57E8978 VA: 0x57E8978
	private void OnRemoveMiniMapIconEntity(string entityID) { }

	// RVA: 0x57E8AAC Offset: 0x57E8AAC VA: 0x57E8AAC
	private void OnAddMiniMapBitEntity(string entityID) { }

	// RVA: 0x57E8CFC Offset: 0x57E8CFC VA: 0x57E8CFC
	private void OnRemoveMiniMapBitEnity(string entityID) { }

	// RVA: 0x57E9140 Offset: 0x57E9140 VA: 0x57E9140
	private void OnChangeMapCenter(Vector3 valueNew) { }

	// RVA: 0x57E95D4 Offset: 0x57E95D4 VA: 0x57E95D4
	private void OnChangeMapSize(int valueNew) { }

	// RVA: 0x57E97A4 Offset: 0x57E97A4 VA: 0x57E97A4
	private void OnChangeDepthMode(bool valueNew) { }

	// RVA: 0x57E9288 Offset: 0x57E9288 VA: 0x57E9288
	private void UpdateMapOffset(Vector3 worldCenter, int width) { }

	// RVA: 0x57E93B0 Offset: 0x57E93B0 VA: 0x57E93B0
	private void ReGenerateBitEntityPos() { }

	// RVA: 0x57E9D08 Offset: 0x57E9D08 VA: 0x57E9D08
	public void OnBitItemTargetChange(string oldEntity, string newEntity, GameObject obj) { }

	// RVA: 0x57E9EA8 Offset: 0x57E9EA8 VA: 0x57E9EA8 Slot: 8
	protected override void OnUpdateGameMapNow() { }

	// RVA: 0x57E9F90 Offset: 0x57E9F90 VA: 0x57E9F90
	private bool get_NeedRemoveGrass() { }

	// RVA: 0x57E9FF0 Offset: 0x57E9FF0 VA: 0x57E9FF0
	private void set_NeedRemoveGrass(bool value) { }

	// RVA: 0x57EA124 Offset: 0x57EA124 VA: 0x57EA124 Slot: 7
	public override void UpdateObjectInGame(string entityID) { }

	// RVA: 0x57EA1D8 Offset: 0x57EA1D8 VA: 0x57EA1D8
	private void UpdateGrass() { }

	// RVA: 0x57EA96C Offset: 0x57EA96C VA: 0x57EA96C
	public void .ctor() { }

	// RVA: 0x57EAB54 Offset: 0x57EAB54 VA: 0x57EAB54
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x57EABB0 Offset: 0x57EABB0 VA: 0x57EABB0
	public void <>iFixBaseProxy_UnInit() { }

	// RVA: 0x57EABB4 Offset: 0x57EABB4 VA: 0x57EABB4
	public void <>iFixBaseProxy_OnUpdateGameMapNow() { }

	// RVA: 0x57EAC10 Offset: 0x57EAC10 VA: 0x57EAC10
	public void <>iFixBaseProxy_UpdateObjectInGame(string P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class MapIconItemEntity // TypeDefIndex: 32998
{

	// Fields
	private string _EntityID; // 0x10
	private string _FollowEntityID; // 0x18
	private Transform _FollowedObject; // 0x20
	private UGCMiniMapIconRepItem _entityComp; // 0x28
	private Vector3 OffsetPosition; // 0x30
	private float IconScale; // 0x3C
	private int IconDepth; // 0x40

	// Methods

	// RVA: 0x57E8504 Offset: 0x57E8504 VA: 0x57E8504
	public void .ctor(string entityID) { }

	// RVA: 0x57EAC6C Offset: 0x57EAC6C VA: 0x57EAC6C
	private void OnFollowTargetChange(string newValue) { }

	// RVA: 0x57EAD68 Offset: 0x57EAD68 VA: 0x57EAD68
	private void OnIconTypeChange(string newValue) { }

	// RVA: 0x57EAE4C Offset: 0x57EAE4C VA: 0x57EAE4C
	private void OnOffsetChange(Vector3 newValue) { }

	// RVA: 0x57EAEE0 Offset: 0x57EAEE0 VA: 0x57EAEE0
	private void OnScaleChange(float newValue) { }

	// RVA: 0x57EAF54 Offset: 0x57EAF54 VA: 0x57EAF54
	private void OnDepthChange(int newValue) { }

	// RVA: 0x57EAFBC Offset: 0x57EAFBC VA: 0x57EAFBC
	public void Update(UISprite s) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class MapBitItemEntity // TypeDefIndex: 32999
{

	// Fields
	private string _EntityID; // 0x10
	private string _TargetEntityID; // 0x18
	private string _CacheTargetEntityID; // 0x20
	private UGCMiniMapBitRepItem _entityComp; // 0x28
	public UGCMiniMapMgr_V2 Owner; // 0x30

	// Properties
	public string TargetObjectEntityID { get; }

	// Methods

	// RVA: 0x57E90C0 Offset: 0x57E90C0 VA: 0x57E90C0
	public string get_TargetObjectEntityID() { }

	// RVA: 0x57E8B94 Offset: 0x57E8B94 VA: 0x57E8B94
	public void .ctor(string entityID) { }

	// RVA: 0x57E988C Offset: 0x57E988C VA: 0x57E988C
	public void OnTargetChange(string targetID) { }

	// RVA: 0x57EB410 Offset: 0x57EB410 VA: 0x57EB410
	public void OnTargetObjectCreated(GameObject o) { }

	// RVA: 0x57E8F14 Offset: 0x57E8F14 VA: 0x57E8F14
	public void OnRemoveEntity() { }
}
