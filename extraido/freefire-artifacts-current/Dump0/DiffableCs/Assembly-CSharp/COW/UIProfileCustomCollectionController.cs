// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIProfileCustomCollectionController : UIBaseController, IEasyList, IUIModelDataChangeObserver // TypeDefIndex: 18342
{

	// Fields
	private UIProfileCustomCollectionView m_View; // 0xB0
	private List<ProfileCustomCollectionTabData> m_TabDataList; // 0xB8
	private Bounds m_CancelAreaBounds; // 0xC0
	private ProfileCustomTab m_CurrentTab; // 0xD8
	private UIModelProfileCustom m_ModelProfileCustom; // 0xE0
	private UIModelCollection m_ModelCollection; // 0xE8
	private UIModelInventory m_ModelInventory; // 0xF0
	private UIModelNewVault m_ModelNewVault; // 0xF8
	private UIModelWeaponSkinPokedex m_ModelWeaponSkinPokedex; // 0x100
	private UIModelAchievement m_ModelAchievement; // 0x108
	private UIModelProfile m_ModelProfile; // 0x110
	private UIModelUser m_ModelUser; // 0x118
	private UIModelBooyahPass m_ModelBP; // 0x120
	private UIModelWeaponProficiency m_ModelWeaponProficiency; // 0x128
	private UIModelLadderMatch m_ModelLadderMatch; // 0x130
	private UIModelCSPeakTournamentLadderMatch m_ModelCSPeakTournamentLadderMatch; // 0x138
	private UIModelRelationShip m_ModelRelationShip; // 0x140
	private UIModelClanWarV2 m_ModelClanWarV2; // 0x148
	private UIModelLeaderBoardTitle m_ModelLeaderBoardTitle; // 0x150
	private UIModelClan m_ModelClan; // 0x158
	private UIModelPet m_ModelPet; // 0x160
	private UIModelRole m_ModelRole; // 0x168
	private UIModelSparkPet m_ModelSparkPet; // 0x170
	private List<WeaponSkinBaseInfo> m_WeaponSkinItemList; // 0x178
	private List<AchievementProfileItemData> m_AchievementProfileItemList; // 0x180
	private List<TitleInfo> m_SortedTitleList; // 0x188
	private UIPopMenuSmallControler m_WeaponTypeFilterPopMenu; // 0x190
	private CollectionDataManager.ECollectionWeaponType m_CurrentFilterWeaponType; // 0x198
	private List<uint> m_SortedItemList; // 0x1A0
	private UIProfileCustomCollectionController.VaultItemType m_CurrentFilterVaultType; // 0x1A8
	private Dictionary<uint, List<uint>> m_DicVaultTypeToItemIds; // 0x1B0
	private HashSet<uint> m_BundleClothesSetItemIds; // 0x1B8
	public Dictionary<uint, string> m_DictVaultItemTypeToName; // 0x1C0
	private uint m_CurrentFilterWeaponProficiencyType; // 0x1C8
	private UIPopMenuSmallControler m_WeaponProficiencyPopMenu; // 0x1D0
	private UIPopMenuSmallControler m_VaultTypeFilterPopMenu; // 0x1D8
	private List<BasicEPInfo> m_AllEpList; // 0x1E0
	private List<uint> m_BattleCardTypeList; // 0x1E8
	private List<uint> m_BattleCardCSTypeList; // 0x1F0
	private List<uint> m_BattleCardCSPeakTypeList; // 0x1F8
	private List<RankingPlayerTitleInfo> m_RankBRList; // 0x200
	private List<RankingPlayerTitleInfo> m_RankCSList; // 0x208
	private List<WeaponPowerPlayerTitleInfo> m_WeaponPowerBRList; // 0x210
	private List<WeaponPowerPlayerTitleInfo> m_WeaponPowerCSList; // 0x218
	private List<GuildWarPlayerTitleInfo> m_ClanWarList; // 0x220
	private List<CSPeakPlayerTitleInfo> m_PeakCSList; // 0x228
	private List<PrivilegeIconConfig> m_PrivilegeBadgeList; // 0x230
	private Vector4 ORIGINAL_SCROLLVIEW_BASECLIP; // 0x238
	private Vector3 ORIGINAL_SCROLLVIEW_POSITION; // 0x248
	private const uint POPMENU_HEIGHT = 54;
	public static float ShowScale; // 0x0
	public static float ShowScaleWeapon; // 0x4
	private uint m_DelayCallShowBattleCardGuide; // 0x254
	private bool m_IsClanInfoGet; // 0x258
	private bool m_IsClanWarInfoGet; // 0x259
	private bool m_IsClanHonorRegionGet; // 0x25A
	private bool m_IsClanHonorGlobalGet; // 0x25B
	private bool m_IsClanHonorWarTitleGet; // 0x25C
	private bool m_HasRefreshClanTab; // 0x25D
	private bool m_IsAchievementInfoGet; // 0x25E
	private bool m_IsSeasonStatsInfoGet; // 0x25F
	private bool m_IsCSPeakSeasonStatsInfoGet; // 0x260
	private List<uint> m_VehicleItemList; // 0x268
	private GameObject m_CommonLoading; // 0x270

	// Methods

	// RVA: 0x271874C Offset: 0x271874C VA: 0x271874C
	public static ResourceID GetResourceID() { }

	// RVA: 0x27187F8 Offset: 0x27187F8 VA: 0x27187F8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2718FE8 Offset: 0x2718FE8 VA: 0x2718FE8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2719148 Offset: 0x2719148 VA: 0x2719148 Slot: 29
	protected override void OnUIOpenAsChild() { }

	// RVA: 0x271A28C Offset: 0x271A28C VA: 0x271A28C Slot: 56
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x271A36C Offset: 0x271A36C VA: 0x271A36C Slot: 57
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x2719218 Offset: 0x2719218 VA: 0x2719218
	private void InitLeftTab() { }

	// RVA: 0x271A208 Offset: 0x271A208 VA: 0x271A208
	private void SelectTab(ProfileCustomTab tab) { }

	// RVA: 0x271A3DC Offset: 0x271A3DC VA: 0x271A3DC
	private void OnTabClick(ProfileCustomTab tab) { }

	// RVA: 0x271CEC0 Offset: 0x271CEC0 VA: 0x271CEC0
	private void CheckShowEmptyContainer() { }

	// RVA: 0x271CDD4 Offset: 0x271CDD4 VA: 0x271CDD4
	private void CheckShowClanGotoContainer() { }

	// RVA: 0x271A9CC Offset: 0x271A9CC VA: 0x271A9CC
	private void ClearAllPopMenuUI() { }

	// RVA: 0x271AC14 Offset: 0x271AC14 VA: 0x271AC14
	private void RefreshCollectionUI(ProfileCustomTab tab) { }

	// RVA: 0x2719874 Offset: 0x2719874 VA: 0x2719874
	private void InitItemTemplate() { }

	// RVA: 0x271B0CC Offset: 0x271B0CC VA: 0x271B0CC
	private void RefreshVaultPopMenu() { }

	// RVA: 0x271CFAC Offset: 0x271CFAC VA: 0x271CFAC
	private void GenerateVaultTypeFilterData() { }

	// RVA: 0x271D588 Offset: 0x271D588 VA: 0x271D588
	private void OnVaultTypeClicked(object data) { }

	// RVA: 0x271D6D0 Offset: 0x271D6D0 VA: 0x271D6D0
	private void GetSortedItemList() { }

	// RVA: 0x271B3C8 Offset: 0x271B3C8 VA: 0x271B3C8
	private void RefreshVaultItem() { }

	// RVA: 0x271F7F0 Offset: 0x271F7F0 VA: 0x271F7F0
	private void AddVaultTypeItem(UIProfileCustomCollectionController.VaultItemType itemVaultType, uint item) { }

	// RVA: 0x271EAEC Offset: 0x271EAEC VA: 0x271EAEC
	private void FilterSortedItemList() { }

	// RVA: 0x271FA3C Offset: 0x271FA3C VA: 0x271FA3C
	private ProfileCustomModuleData CreateVaultModule(uint item) { }

	// RVA: 0x271FB24 Offset: 0x271FB24 VA: 0x271FB24
	private ProfileCustomModuleData CreateLoadingCardModule(uint item) { }

	// RVA: 0x271FC0C Offset: 0x271FC0C VA: 0x271FC0C
	private ProfileCustomModuleData CreateFinalShotModule(uint item) { }

	// RVA: 0x271EE1C Offset: 0x271EE1C VA: 0x271EE1C
	private void AddVaultItemToTable() { }

	[IDTag(0)]
	// RVA: 0x271FCF4 Offset: 0x271FCF4 VA: 0x271FCF4
	private int CompareByQualityAndId(uint a, uint b) { }

	// RVA: 0x271B448 Offset: 0x271B448 VA: 0x271B448
	private void RefreshVehicleItem() { }

	// RVA: 0x271FE70 Offset: 0x271FE70 VA: 0x271FE70
	private void GetVehicleItemList() { }

	// RVA: 0x27201C8 Offset: 0x27201C8 VA: 0x27201C8
	private ProfileCustomModuleData CreateVehicleModule(uint item) { }

	// RVA: 0x271B714 Offset: 0x271B714 VA: 0x271B714
	private void RefreshWeaponSkinPopMenu() { }

	// RVA: 0x27202B0 Offset: 0x27202B0 VA: 0x27202B0
	private void GenerateWeaponTypeFilterData() { }

	// RVA: 0x27208F4 Offset: 0x27208F4 VA: 0x27208F4
	private void ConductFilterByWeaponType(object data) { }

	// RVA: 0x27209E4 Offset: 0x27209E4 VA: 0x27209E4
	private void GetSortedWeaponSkinItemList() { }

	// RVA: 0x271BA10 Offset: 0x271BA10 VA: 0x271BA10
	private void RefreshWeaponSkinItem() { }

	// RVA: 0x2720DA4 Offset: 0x2720DA4 VA: 0x2720DA4
	private void AddItemsToPokedexTable(List<WeaponSkinBaseInfo> list) { }

	// RVA: 0x271BCB0 Offset: 0x271BCB0 VA: 0x271BCB0
	private void RequestAchievementInfo() { }

	// RVA: 0x272125C Offset: 0x272125C VA: 0x272125C
	public void RefreshAchievementTab() { }

	// RVA: 0x2721728 Offset: 0x2721728 VA: 0x2721728
	public void RefreshAchievementItem() { }

	// RVA: 0x2721320 Offset: 0x2721320 VA: 0x2721320
	private void RefreshAchievementPointItem() { }

	[IDTag(1)]
	// RVA: 0x2721C30 Offset: 0x2721C30 VA: 0x2721C30
	private int CompareByQualityAndId(WeaponSkinBaseInfo a, WeaponSkinBaseInfo b) { }

	// RVA: 0x271BD38 Offset: 0x271BD38 VA: 0x271BD38
	private void RefreshTitleItem() { }

	// RVA: 0x271CD6C Offset: 0x271CD6C VA: 0x271CD6C
	private void RequestLeaderBoardItem() { }

	// RVA: 0x271C038 Offset: 0x271C038 VA: 0x271C038
	private void RefreshLeaderBoardItem() { }

	// RVA: 0x271CA70 Offset: 0x271CA70 VA: 0x271CA70
	private void RefreshWeaponProficiencyPopMenu() { }

	// RVA: 0x2721EB4 Offset: 0x2721EB4 VA: 0x2721EB4
	private void GenerateWeaponProficiencyTypeFilterData() { }

	// RVA: 0x27223E8 Offset: 0x27223E8 VA: 0x27223E8
	private void OnWeaponProficiencyPopMenuSelected(object obj) { }

	// RVA: 0x27224D8 Offset: 0x27224D8 VA: 0x27224D8
	private void RefreshWeaponProficiencyItem() { }

	// RVA: 0x2722894 Offset: 0x2722894 VA: 0x2722894
	private int ComparePickItem(uint weaponIdX, uint weaponIdY) { }

	// RVA: 0x2722988 Offset: 0x2722988 VA: 0x2722988
	private void RefreshInformationTab() { }

	// RVA: 0x2722A78 Offset: 0x2722A78 VA: 0x2722A78
	private void RefreshInformationItem() { }

	// RVA: 0x2722D3C Offset: 0x2722D3C VA: 0x2722D3C
	private void RefreshKOLPrivilegeItem() { }

	// RVA: 0x2722FC8 Offset: 0x2722FC8 VA: 0x2722FC8
	private void RefreshBigEventCollectionItem() { }

	// RVA: 0x27259E0 Offset: 0x27259E0 VA: 0x27259E0
	private ProfileCustomModuleData CreateMyBPModule() { }

	// RVA: 0x272345C Offset: 0x272345C VA: 0x272345C
	private void RefreshBPItem() { }

	// RVA: 0x2725B14 Offset: 0x2725B14 VA: 0x2725B14
	private void GetMyBattleCardData(out BattleStatsInfo statsInfo, out BattleStatsInfo statsInfoCS, out BattleStatsInfo statsInfoCSPeak) { }

	// RVA: 0x2724858 Offset: 0x2724858 VA: 0x2724858
	private void RefreshBattleCardItem() { }

	// RVA: 0x2725E78 Offset: 0x2725E78 VA: 0x2725E78
	private int RefreshOccupationItems(uint matchMode, Vector2Int cellSize) { }

	// RVA: 0x27253B8 Offset: 0x27253B8 VA: 0x27253B8
	private void RefreshPrivilegeItem() { }

	// RVA: 0x27260A8 Offset: 0x27260A8 VA: 0x27260A8
	private ProfileCustomModuleData CreateMySignatureModule() { }

	// RVA: 0x27235B8 Offset: 0x27235B8 VA: 0x27235B8
	private void RefreshPersonalSingatureItem() { }

	// RVA: 0x2723714 Offset: 0x2723714 VA: 0x2723714
	private void RefreshCloseFriendItem() { }

	// RVA: 0x2726210 Offset: 0x2726210 VA: 0x2726210
	private void ShowBattleCardGuide() { }

	// RVA: 0x2724604 Offset: 0x2724604 VA: 0x2724604
	private void RefreshSparkPetItem() { }

	// RVA: 0x2723AA8 Offset: 0x2723AA8 VA: 0x2723AA8
	public void RefreshSocialMediaItem() { }

	// RVA: 0x27263F4 Offset: 0x27263F4 VA: 0x27263F4
	private void ReorderSocialMediaItems() { }

	// RVA: 0x2726490 Offset: 0x2726490 VA: 0x2726490
	private void RefreshClanItem() { }

	// RVA: 0x2726574 Offset: 0x2726574 VA: 0x2726574
	private void RefreshClanInfoItem() { }

	// RVA: 0x27266D0 Offset: 0x27266D0 VA: 0x27266D0
	private void RefreshClanLeaderBoardItem() { }

	// RVA: 0x2726978 Offset: 0x2726978 VA: 0x2726978
	private void RefreshClanGloryItem() { }

	// RVA: 0x2726B98 Offset: 0x2726B98 VA: 0x2726B98
	private void HideInvalidClanWarTitle() { }

	// RVA: 0x2726D68 Offset: 0x2726D68 VA: 0x2726D68
	private void RefreshClanTab() { }

	// RVA: 0x2726E20 Offset: 0x2726E20 VA: 0x2726E20
	private void OnClanHonorLeaderBoardUpdate(int value) { }

	// RVA: 0x2726F18 Offset: 0x2726F18 VA: 0x2726F18
	private void OnClanGotoButtonClick() { }

	// RVA: 0x2718F60 Offset: 0x2718F60 VA: 0x2718F60
	public void ShowCancelDragArea(bool show) { }

	// RVA: 0x2726FD8 Offset: 0x2726FD8 VA: 0x2726FD8
	public void RefreshCancelAreaBounds(Transform relativeTrans) { }

	// RVA: 0x2727078 Offset: 0x2727078 VA: 0x2727078
	public bool InCancelArea(Bounds b) { }

	// RVA: 0x2727158 Offset: 0x2727158 VA: 0x2727158 Slot: 58
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x272457C Offset: 0x272457C VA: 0x272457C
	private bool ShouldShowSparkPetItem() { }

	// RVA: 0x2727688 Offset: 0x2727688 VA: 0x2727688 Slot: 59
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x271BAD4 Offset: 0x271BAD4 VA: 0x271BAD4
	private void ShowLoading(bool show) { }

	// RVA: 0x2727898 Offset: 0x2727898 VA: 0x2727898
	public bool AutoFillData_Left(ref List<ProfileCustomModuleData> dataList) { }

	// RVA: 0x2728088 Offset: 0x2728088 VA: 0x2728088
	public bool AutoFillData_Right(ref List<ProfileCustomModuleData> dataList) { }

	// RVA: 0x2728630 Offset: 0x2728630 VA: 0x2728630
	private List<uint> RandomGetTopQualityItems(int count) { }

	// RVA: 0x2728E00 Offset: 0x2728E00 VA: 0x2728E00
	private List<WeaponSkinBaseInfo> RandomGetTopQualityWeaponSkins(int count) { }

	// RVA: 0x2728CEC Offset: 0x2728CEC VA: 0x2728CEC
	private bool AutoFill_VaultModulePosition(ProfileCustomModuleData module, int index) { }

	// RVA: 0x27294FC Offset: 0x27294FC VA: 0x27294FC
	private bool AutoFill_WeaponSkinModulePosition(ProfileCustomModuleData module, int index) { }

	[IDTag(0)]
	// RVA: 0x2728B98 Offset: 0x2728B98 VA: 0x2728B98
	private void DoShuffle(List<uint> list) { }

	[IDTag(1)]
	// RVA: 0x27293A8 Offset: 0x27293A8 VA: 0x27293A8
	private void DoShuffle(List<WeaponSkinBaseInfo> list) { }

	// RVA: 0x27295E0 Offset: 0x27295E0 VA: 0x27295E0
	public void .ctor() { }

	// RVA: 0x272A89C Offset: 0x272A89C VA: 0x272A89C
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x272A8F0 Offset: 0x272A8F0 VA: 0x272A8F0
	private int <RefreshWeaponProficiencyItem>b__110_0(uint x, uint y) { }

	// RVA: 0x272A8F4 Offset: 0x272A8F4 VA: 0x272A8F4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x272A8FC Offset: 0x272A8FC VA: 0x272A8FC
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x272A904 Offset: 0x272A904 VA: 0x272A904
	public void <>iFixBaseProxy_OnUIOpenAsChild() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum VaultItemType // TypeDefIndex: 18339
{

	// Fields
	public int value__; // 0x0
	public const UIProfileCustomCollectionController.VaultItemType All = 0;
	public const UIProfileCustomCollectionController.VaultItemType Set = 1;
	public const UIProfileCustomCollectionController.VaultItemType Bundle = 2;
	public const UIProfileCustomCollectionController.VaultItemType Hair = 3;
	public const UIProfileCustomCollectionController.VaultItemType Face = 4;
	public const UIProfileCustomCollectionController.VaultItemType HeadAdditive = 5;
	public const UIProfileCustomCollectionController.VaultItemType Chest = 6;
	public const UIProfileCustomCollectionController.VaultItemType Legs = 7;
	public const UIProfileCustomCollectionController.VaultItemType Feet = 8;
	public const UIProfileCustomCollectionController.VaultItemType Flight = 9;
	public const UIProfileCustomCollectionController.VaultItemType Emote = 10;
	public const UIProfileCustomCollectionController.VaultItemType FinalShot = 11;
	public const UIProfileCustomCollectionController.VaultItemType SuperEmote = 12;
	public const UIProfileCustomCollectionController.VaultItemType Pet = 13;
	public const UIProfileCustomCollectionController.VaultItemType LoadingCard = 14;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 18340
{

	// Fields
	public static readonly UIProfileCustomCollectionController.<>c <>9; // 0x0
	public static Comparison<uint> <>9__94_0; // 0x8

	// Methods

	// RVA: 0x272A90C Offset: 0x272A90C VA: 0x272A90C
	private static void .cctor() { }

	// RVA: 0x272A970 Offset: 0x272A970 VA: 0x272A970
	public void .ctor() { }

	// RVA: 0x272A978 Offset: 0x272A978 VA: 0x272A978
	internal int <GenerateWeaponTypeFilterData>b__94_0(uint a, uint b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass76_0 // TypeDefIndex: 18341
{

	// Fields
	public UIProfileCustomCollectionController <>4__this; // 0x10
	public ProfileCustomDragTemplate dragTemplate; // 0x18

	// Methods

	// RVA: 0x272AA04 Offset: 0x272AA04 VA: 0x272AA04
	public void .ctor() { }

	// RVA: 0x272AA0C Offset: 0x272AA0C VA: 0x272AA0C
	internal UITable2.IUITable2Item <InitItemTemplate>b__0() { }

	// RVA: 0x272AC48 Offset: 0x272AC48 VA: 0x272AC48
	internal UITable2.IUITable2Item <InitItemTemplate>b__1() { }

	// RVA: 0x272AD2C Offset: 0x272AD2C VA: 0x272AD2C
	internal UITable2.IUITable2Item <InitItemTemplate>b__2() { }

	// RVA: 0x272AE10 Offset: 0x272AE10 VA: 0x272AE10
	internal UITable2.IUITable2Item <InitItemTemplate>b__3() { }

	// RVA: 0x272AFE8 Offset: 0x272AFE8 VA: 0x272AFE8
	internal UITable2.IUITable2Item <InitItemTemplate>b__4() { }

	// RVA: 0x272B0CC Offset: 0x272B0CC VA: 0x272B0CC
	internal UITable2.IUITable2Item <InitItemTemplate>b__5() { }

	// RVA: 0x272B1B0 Offset: 0x272B1B0 VA: 0x272B1B0
	internal UITable2.IUITable2Item <InitItemTemplate>b__6() { }

	// RVA: 0x272B388 Offset: 0x272B388 VA: 0x272B388
	internal UITable2.IUITable2Item <InitItemTemplate>b__7() { }

	// RVA: 0x272B46C Offset: 0x272B46C VA: 0x272B46C
	internal UITable2.IUITable2Item <InitItemTemplate>b__8() { }

	// RVA: 0x272B644 Offset: 0x272B644 VA: 0x272B644
	internal UITable2.IUITable2Item <InitItemTemplate>b__9() { }

	// RVA: 0x272B810 Offset: 0x272B810 VA: 0x272B810
	internal UITable2.IUITable2Item <InitItemTemplate>b__10() { }

	// RVA: 0x272B9E8 Offset: 0x272B9E8 VA: 0x272B9E8
	internal UITable2.IUITable2Item <InitItemTemplate>b__11() { }

	// RVA: 0x272BBC0 Offset: 0x272BBC0 VA: 0x272BBC0
	internal UITable2.IUITable2Item <InitItemTemplate>b__12() { }

	// RVA: 0x272BCA4 Offset: 0x272BCA4 VA: 0x272BCA4
	internal UITable2.IUITable2Item <InitItemTemplate>b__13() { }

	// RVA: 0x272BD88 Offset: 0x272BD88 VA: 0x272BD88
	internal UITable2.IUITable2Item <InitItemTemplate>b__14() { }

	// RVA: 0x272BE6C Offset: 0x272BE6C VA: 0x272BE6C
	internal UITable2.IUITable2Item <InitItemTemplate>b__15() { }

	// RVA: 0x272BF50 Offset: 0x272BF50 VA: 0x272BF50
	internal UITable2.IUITable2Item <InitItemTemplate>b__16() { }

	// RVA: 0x272C034 Offset: 0x272C034 VA: 0x272C034
	internal UITable2.IUITable2Item <InitItemTemplate>b__17() { }

	// RVA: 0x272C118 Offset: 0x272C118 VA: 0x272C118
	internal UITable2.IUITable2Item <InitItemTemplate>b__18() { }

	// RVA: 0x272C1FC Offset: 0x272C1FC VA: 0x272C1FC
	internal UITable2.IUITable2Item <InitItemTemplate>b__19() { }

	// RVA: 0x272C2E0 Offset: 0x272C2E0 VA: 0x272C2E0
	internal UITable2.IUITable2Item <InitItemTemplate>b__20() { }

	// RVA: 0x272C4B8 Offset: 0x272C4B8 VA: 0x272C4B8
	internal UITable2.IUITable2Item <InitItemTemplate>b__21() { }

	// RVA: 0x272C690 Offset: 0x272C690 VA: 0x272C690
	internal UITable2.IUITable2Item <InitItemTemplate>b__22() { }

	// RVA: 0x272C774 Offset: 0x272C774 VA: 0x272C774
	internal UITable2.IUITable2Item <InitItemTemplate>b__23() { }
}
