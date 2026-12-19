// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class UGCHudPrefabMgr : IUGCModule, IUGCModuleHudPrefab // TypeDefIndex: 38382
{

	// Fields
	private UGCRuntime ugcRuntime; // 0x10
	private List<JPCMMPNDHIM> prefabList; // 0x18
	private Dictionary<string, Dictionary<string, string>> hudChildren; // 0x20
	private Dictionary<string, Dictionary<string, uint>> hudPathToId; // 0x28
	private Dictionary<string, UGCHudNode> hudNodeMap; // 0x30
	private UniqueIDGenerator widgetEntityIDGen; // 0x38
	private Dictionary<ulong, int> hudDepth; // 0x40
	private Dictionary<ulong, List<string>> hudOwner; // 0x48
	private Dictionary<string, ulong> hudProfileInfo; // 0x50

	// Methods

	// RVA: 0x6F97DAC Offset: 0x6F97DAC VA: 0x6F97DAC
	public UGCHudPrefabMgr Create(UGCRuntime ugcRuntime, HNOBEMDMPPD hudPrefabData) { }

	// RVA: 0x6F98638 Offset: 0x6F98638 VA: 0x6F98638 Slot: 4
	public void Init(object[] args) { }

	// RVA: 0x6F9869C Offset: 0x6F9869C VA: 0x6F9869C Slot: 6
	public void Destroy() { }

	// RVA: 0x6F986F8 Offset: 0x6F986F8 VA: 0x6F986F8
	public void CreateCustomHudWithLogicEntityData(uint hudID, EntityIndex entityIndex, IUGCUser user) { }

	// RVA: 0x6F9A984 Offset: 0x6F9A984 VA: 0x6F9A984
	private void FixEntityRefRedirection(string hudEntityID, List<UGCLogicEntity> instanceEntities, Dictionary<string, string> resolver) { }

	// RVA: 0x6F9B1F8 Offset: 0x6F9B1F8 VA: 0x6F9B1F8 Slot: 7
	public void RemoveCustomHudOrWidgetEntity(string entityID) { }

	// RVA: 0x6F9B5CC Offset: 0x6F9B5CC VA: 0x6F9B5CC
	public void RemoveCustomHudEntity(string hudEntityID) { }

	// RVA: 0x6F9B8DC Offset: 0x6F9B8DC VA: 0x6F9B8DC
	public void RemoveWidgetEntity(string widgetEntityID) { }

	// RVA: 0x6F9BCE0 Offset: 0x6F9BCE0 VA: 0x6F9BCE0
	public string GetOwnerHudEntityID(string entityID) { }

	// RVA: 0x6F9BDF0 Offset: 0x6F9BDF0 VA: 0x6F9BDF0 Slot: 8
	public string FindHudWidgetEntity(string hudEntityID, string widgetFileID) { }

	// RVA: 0x6F9BF1C Offset: 0x6F9BF1C VA: 0x6F9BF1C Slot: 9
	public string FindHudWidgetEntityByString(string hudEntityID, string hudPrefabID, string widgetNameOrPath) { }

	// RVA: 0x6F9C1E8 Offset: 0x6F9C1E8 VA: 0x6F9C1E8
	public int GetHudWidgetEntityType(UGCHudWidgetType widgetType) { }

	// RVA: 0x6F9C380 Offset: 0x6F9C380 VA: 0x6F9C380
	private UGCHudNode GetHudNodeByentityID(string entityID) { }

	// RVA: 0x6F9C510 Offset: 0x6F9C510 VA: 0x6F9C510 Slot: 10
	public void SetHudSizeProp(string entityID, int propID, int itemValue) { }

	// RVA: 0x6F9C9C8 Offset: 0x6F9C9C8 VA: 0x6F9C9C8
	public void CalculateSizeDelta(UGCHudNode hudNode) { }

	// RVA: 0x6F9D550 Offset: 0x6F9D550 VA: 0x6F9D550
	public void GetHudSizeDeltaBySize(string entityID, object s, object d, ref Vector2 src, ref Vector2 dst) { }

	// RVA: 0x6F9D8EC Offset: 0x6F9D8EC VA: 0x6F9D8EC
	public void GetHudSizeDelta(string entityID, long propID, object s, object d, ref Vector2 src, ref Vector2 dst) { }

	// RVA: 0x6F9DCC8 Offset: 0x6F9DCC8 VA: 0x6F9DCC8
	public Vector2 GetSizeDelta(UGCHudNode hudNode) { }

	// RVA: 0x6F9C77C Offset: 0x6F9C77C VA: 0x6F9C77C
	public void UpdateUGCHudSizeByAnchorBox(UGCHudNode hudNode) { }

	// RVA: 0x6F9D050 Offset: 0x6F9D050 VA: 0x6F9D050
	public Vector2 GetParentSize(UGCHudNode hudNode) { }

	// RVA: 0x6F9CC28 Offset: 0x6F9CC28 VA: 0x6F9CC28
	public void SetChildHudSizeDirty(UGCHudNode hudNode) { }

	// RVA: 0x6F9D2C4 Offset: 0x6F9D2C4 VA: 0x6F9D2C4
	public Vector2 GetHudSize(UGCHudNode hudNode) { }

	// RVA: 0x6F9DF58 Offset: 0x6F9DF58 VA: 0x6F9DF58 Slot: 11
	public int GetHudSizeProp(string entityID, int propID) { }

	// RVA: 0x6F982E4 Offset: 0x6F982E4 VA: 0x6F982E4
	public void internalGeneratePathMap(string prefabId, string basePath, List<NMHEBNKPLGN> children) { }

	// RVA: 0x6F9A620 Offset: 0x6F9A620 VA: 0x6F9A620
	public void GeneratePathMap(string prefabId, string basePath, string entityID) { }

	// RVA: 0x6F9E1B0 Offset: 0x6F9E1B0 VA: 0x6F9E1B0
	public void internalCreateAllHudWidgetEntity(string hudEntityID, IUGCUser user, List<NMHEBNKPLGN> children, string parentID) { }

	// RVA: 0x6F98E2C Offset: 0x6F98E2C VA: 0x6F98E2C
	public List<UGCLogicEntity> internalCreateAllHudWidgetEntityWithLogicEntityData(string hudPrefabID, IUGCUser user, string hudEntityID, bool injectIntoHud, string rootParentEntityID, out Dictionary<string, string> sourceToInstance) { }

	// RVA: 0x6F9EFB0 Offset: 0x6F9EFB0 VA: 0x6F9EFB0
	public UGCLogicEntity createWidgetEntity(string hudEntityID, int fileID, int componentType, string entityID, IUGCUser user) { }

	// RVA: 0x6FA455C Offset: 0x6FA455C VA: 0x6FA455C
	private uint AllocateHudFileID(string hudEntityID) { }

	// RVA: 0x6FA4808 Offset: 0x6FA4808 VA: 0x6FA4808
	public string DynamicCreateWidgetEntity(int widgetType, EntityIndex entityIndex, string parentWidgetEntityID) { }

	// RVA: 0x6F9F274 Offset: 0x6F9F274 VA: 0x6F9F274
	private void initEmptyWidgetEntity(UGCLogicEntity widgetEntity, HEPFIGKKCLA data) { }

	// RVA: 0x6F9F3E0 Offset: 0x6F9F3E0 VA: 0x6F9F3E0
	private void InitUIWidgetEasyCellEntity(UGCLogicEntity widgetEntity, HEPFIGKKCLA data) { }

	// RVA: 0x6FA5E80 Offset: 0x6FA5E80 VA: 0x6FA5E80
	private bool initWidgetBaseLayout(string caller, UGCLogicEntity widgetEntity, HEPFIGKKCLA data, out string entityID, out UGCHudNode hudNode) { }

	// RVA: 0x6F9FB7C Offset: 0x6F9FB7C VA: 0x6F9FB7C
	private void initLabelWidgetEntity(UGCLogicEntity widgetEntity, HEPFIGKKCLA data) { }

	// RVA: 0x6F9F4AC Offset: 0x6F9F4AC VA: 0x6F9F4AC
	private void initImageWidgetEntity(UGCLogicEntity widgetEntity, HEPFIGKKCLA data) { }

	// RVA: 0x6FA01B8 Offset: 0x6FA01B8 VA: 0x6FA01B8
	private void initButtonWidgetEntity(UGCLogicEntity widgetEntity, HEPFIGKKCLA data) { }

	// RVA: 0x6FA07D4 Offset: 0x6FA07D4 VA: 0x6FA07D4
	private void initInputWidgetEntity(UGCLogicEntity widgetEntity, HEPFIGKKCLA data) { }

	// RVA: 0x6FA0EF0 Offset: 0x6FA0EF0 VA: 0x6FA0EF0
	private void initPanelEntity(UGCLogicEntity widgetEntity, HEPFIGKKCLA data) { }

	// RVA: 0x6FA15F0 Offset: 0x6FA15F0 VA: 0x6FA15F0
	public void InitScrollViewEntity(UGCLogicEntity widgetEntity, HEPFIGKKCLA data) { }

	// RVA: 0x6FA1E30 Offset: 0x6FA1E30 VA: 0x6FA1E30
	public void InitGridEntity(UGCLogicEntity widgetEntity, HEPFIGKKCLA data) { }

	// RVA: 0x6FA263C Offset: 0x6FA263C VA: 0x6FA263C
	public void InitLayoutEntity(UGCLogicEntity widgetEntity, HEPFIGKKCLA data) { }

	// RVA: 0x6FA2BFC Offset: 0x6FA2BFC VA: 0x6FA2BFC
	public void Init3DContainerEntity(UGCLogicEntity widgetEntity, HEPFIGKKCLA data) { }

	// RVA: 0x6FA30E8 Offset: 0x6FA30E8 VA: 0x6FA30E8
	private void InitTextureEntity(UGCLogicEntity widgetEntity, HEPFIGKKCLA data) { }

	// RVA: 0x6FA3948 Offset: 0x6FA3948 VA: 0x6FA3948
	private void InitProfileInfoEntity(UGCLogicEntity widgetEntity, HEPFIGKKCLA data) { }

	// RVA: 0x6FA408C Offset: 0x6FA408C VA: 0x6FA408C
	public void InitSocialButtonWidgetEntity(UGCLogicEntity widgetEntity, HEPFIGKKCLA data) { }

	// RVA: 0x6FA6880 Offset: 0x6FA6880 VA: 0x6FA6880
	private NMHEBNKPLGN GetWidgetObjByName(string widgetName, List<NMHEBNKPLGN> children) { }

	// RVA: 0x6FA6464 Offset: 0x6FA6464 VA: 0x6FA6464
	private Vector3 CreateVector3(LDPLKBOAPJG value) { }

	// RVA: 0x6FA6614 Offset: 0x6FA6614 VA: 0x6FA6614
	private Vector2 CreateVector2(MELOBFDJIPM value) { }

	// RVA: 0x6FA67C8 Offset: 0x6FA67C8 VA: 0x6FA67C8
	private Vector2 CreateAnchorPropsFromOldAlignData(int horizontalAlignment, int verticalAlignment) { }

	// RVA: 0x6FA63EC Offset: 0x6FA63EC VA: 0x6FA63EC
	private float CreateAlpha(int value) { }

	// RVA: 0x6FA6A70 Offset: 0x6FA6A70 VA: 0x6FA6A70 Slot: 12
	public string[] GetChildren(string entityID) { }

	// RVA: 0x6FA6B7C Offset: 0x6FA6B7C VA: 0x6FA6B7C Slot: 13
	public string GetParent(string entityID) { }

	// RVA: 0x6FA6C78 Offset: 0x6FA6C78 VA: 0x6FA6C78 Slot: 14
	public string CloneEntity(string entityID) { }

	// RVA: 0x6FA7D30 Offset: 0x6FA7D30 VA: 0x6FA7D30
	public string GetHudEntityID(string entityID) { }

	// RVA: 0x6FA7E18 Offset: 0x6FA7E18 VA: 0x6FA7E18
	public List<UGCLogicEntity> CreateWidgetEntitiesFromAsset(string assetID, string hudEntityID, string parentEntityID) { }

	// RVA: 0x6FA7274 Offset: 0x6FA7274 VA: 0x6FA7274
	private string CloneWidgetEntityWithParent(string oriEntityID, string parentEntityID) { }

	// RVA: 0x6FA6E5C Offset: 0x6FA6E5C VA: 0x6FA6E5C
	private string CloneHudEntity(string oriHudEntityID) { }

	// RVA: 0x6FA7F80 Offset: 0x6FA7F80 VA: 0x6FA7F80 Slot: 15
	public void SetParent(string childEntityID, string parentEntityID, bool keepWordPos) { }

	// RVA: 0x6FA852C Offset: 0x6FA852C VA: 0x6FA852C
	private bool CheckSetParentActionLegal(string childEntityID, string parentEntityID) { }

	// RVA: 0x6FA86AC Offset: 0x6FA86AC VA: 0x6FA86AC
	public void SetParentToNewEntity(string childEntityID, string newHudEntityID, string oriHudEntityID, UGCLogicEntity newHudEntity, string parentEntityID, object newPrefabID, object oriPrefabID) { }

	// RVA: 0x6FA8B3C Offset: 0x6FA8B3C VA: 0x6FA8B3C Slot: 16
	public void SetAccountID(string entityID, string value) { }

	// RVA: 0x6FA8E38 Offset: 0x6FA8E38 VA: 0x6FA8E38 Slot: 17
	public string GetAccountID(string entityID) { }

	// RVA: 0x6FA8FEC Offset: 0x6FA8FEC VA: 0x6FA8FEC
	public void SetHudProfileInfoData(ulong accountID, uint headID, uint bannerID, uint pinID, string nickName, uint brRank, uint brPeakRank, uint csRank, uint csPeakRank) { }

	// RVA: 0x6FA90A0 Offset: 0x6FA90A0 VA: 0x6FA90A0 Slot: 5
	public void LoadParameters(Dictionary<object, object> parameters) { }

	// RVA: 0x6FA9104 Offset: 0x6FA9104 VA: 0x6FA9104
	public Vector2 GetWidgetSize(string entityID) { }

	// RVA: 0x6FA9348 Offset: 0x6FA9348 VA: 0x6FA9348
	public UGCUIBehaviour GetWidget(string entityID) { }

	// RVA: 0x6FA94F4 Offset: 0x6FA94F4 VA: 0x6FA94F4
	public bool SetWidgetSize(string entityID, Vector2 size) { }

	// RVA: 0x6FA97C8 Offset: 0x6FA97C8 VA: 0x6FA97C8
	public void CreateCustomHudWithLogicEntityDataByAssetID(string hudAssetID, EntityIndex entityIndex, IUGCUser user) { }

	// RVA: 0x6FA4388 Offset: 0x6FA4388 VA: 0x6FA4388
	public string GetHudAssetID(string hudEntityID) { }

	// RVA: 0x6FA46C0 Offset: 0x6FA46C0 VA: 0x6FA46C0
	public string GetHudWidgetID(string hudEntityID, string widgetID) { }

	// RVA: 0x6FA9FFC Offset: 0x6FA9FFC VA: 0x6FA9FFC
	public void .ctor() { }
}
