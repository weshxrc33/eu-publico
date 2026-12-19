// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIProfileWeaponNodeController : UIBaseController, IUIModelDataChangeObserver, IEasyList // TypeDefIndex: 23159
{

	// Fields
	private const uint WEAPON_TYPE_ALL = 0;
	private UIModelWeaponProficiency m_ModelWeaponProficiency; // 0xB0
	private UIModelProfile m_ModelProfile; // 0xB8
	private UIProfileWeaponNodeView m_View; // 0xC0
	private UIPopMenuSmallControler m_WeaponTypeMenu; // 0xC8
	private UIPopMenuSmallControler m_SeasonMenu; // 0xD0
	private ulong m_AccountID; // 0xD8
	private ulong m_StartShowTime; // 0xE0
	private int m_ShowTime; // 0xE8
	private const string PAGE_NAME = "ProfileWeaponNode";
	private bool m_FistInProfileWeaponNode; // 0xEC
	private uint[] m_CurrentFilter; // 0xF0
	private List<PopMenuData> m_ListWeponTypeFilterData; // 0xF8
	private List<PopMenuData> m_ListSeasonFilterData; // 0x100

	// Methods

	// RVA: 0x3E5AD9C Offset: 0x3E5AD9C VA: 0x3E5AD9C
	public static ResourceID GetResourceID() { }

	// RVA: 0x3E5AE48 Offset: 0x3E5AE48 VA: 0x3E5AE48 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3E5B668 Offset: 0x3E5B668 VA: 0x3E5B668 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3E5B784 Offset: 0x3E5B784 VA: 0x3E5B784 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3E5B2F0 Offset: 0x3E5B2F0 VA: 0x3E5B2F0
	private void InitPopMenu() { }

	// RVA: 0x3E5C2E8 Offset: 0x3E5C2E8 VA: 0x3E5C2E8
	public void InitUI() { }

	// RVA: 0x3E5C414 Offset: 0x3E5C414 VA: 0x3E5C414
	public void PlayItemAnim() { }

	// RVA: 0x3E5C508 Offset: 0x3E5C508 VA: 0x3E5C508
	private void RefreshSeasonBtnState(bool isBR) { }

	// RVA: 0x3E5C5AC Offset: 0x3E5C5AC VA: 0x3E5C5AC
	private void OnBrRankToggleBtnnClick() { }

	// RVA: 0x3E5C838 Offset: 0x3E5C838 VA: 0x3E5C838
	private void OnCsRankToggleBtnnClick() { }

	// RVA: 0x3E5C628 Offset: 0x3E5C628 VA: 0x3E5C628
	private void LogModeSelect(bool isBR) { }

	// RVA: 0x3E5C8B4 Offset: 0x3E5C8B4 VA: 0x3E5C8B4
	private void LogSeasonSelect(uint season) { }

	// RVA: 0x3E5CA44 Offset: 0x3E5CA44 VA: 0x3E5CA44
	private void LogWeaponTypeSelect(uint weaponType) { }

	// RVA: 0x3E5B25C Offset: 0x3E5B25C VA: 0x3E5B25C
	private void ResetCurrentFilter() { }

	// RVA: 0x3E5CBC4 Offset: 0x3E5CBC4 VA: 0x3E5CBC4
	private void OnWeaponTypeFilterSelected(uint weaponType) { }

	// RVA: 0x3E5D174 Offset: 0x3E5D174 VA: 0x3E5D174
	private void OnSeasonFilterSelected(uint season) { }

	// RVA: 0x3E5C7B8 Offset: 0x3E5C7B8 VA: 0x3E5C7B8
	private void OnMatchModeFilterSelected(uint matchMode) { }

	// RVA: 0x3E5CC5C Offset: 0x3E5CC5C VA: 0x3E5CC5C
	private void RefreshViewWithFilter() { }

	// RVA: 0x3E5C138 Offset: 0x3E5C138 VA: 0x3E5C138
	private void RefreshMenuView() { }

	// RVA: 0x3E5B7E8 Offset: 0x3E5B7E8 VA: 0x3E5B7E8
	private void SetWeaponTypeFilterPopMenuDataList() { }

	// RVA: 0x3E5BCDC Offset: 0x3E5BCDC VA: 0x3E5BCDC
	private void SetSeasonFilterPopMenuDataList() { }

	// RVA: 0x3E5D2C8 Offset: 0x3E5D2C8 VA: 0x3E5D2C8
	private void SetWeaponTypeFilterPopMenu() { }

	// RVA: 0x3E5D34C Offset: 0x3E5D34C VA: 0x3E5D34C
	private void SetSeasonFilterPopMenuData() { }

	// RVA: 0x3E5D3D0 Offset: 0x3E5D3D0 VA: 0x3E5D3D0
	private void JumpToBRRank() { }

	// RVA: 0x3E5D7AC Offset: 0x3E5D7AC VA: 0x3E5D7AC
	private void JumpToCSRank() { }

	// RVA: 0x3E5D20C Offset: 0x3E5D20C VA: 0x3E5D20C
	private bool CheckIsSolo() { }

	// RVA: 0x3E5DB88 Offset: 0x3E5DB88 VA: 0x3E5DB88
	public void SetAccountID(ulong accountID) { }

	// RVA: 0x3E5DC04 Offset: 0x3E5DC04 VA: 0x3E5DC04 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3E5DCD0 Offset: 0x3E5DCD0 VA: 0x3E5DCD0 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3E5DD5C Offset: 0x3E5DD5C VA: 0x3E5DD5C Slot: 58
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x3E5DE3C Offset: 0x3E5DE3C VA: 0x3E5DE3C Slot: 59
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x3E5DEAC Offset: 0x3E5DEAC VA: 0x3E5DEAC
	private void OnEnable() { }

	// RVA: 0x3E5DF64 Offset: 0x3E5DF64 VA: 0x3E5DF64
	private void OnDisable() { }

	// RVA: 0x3E5E014 Offset: 0x3E5E014 VA: 0x3E5E014
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3E5E158 Offset: 0x3E5E158 VA: 0x3E5E158
	private bool <RefreshMenuView>b__32_0(PopMenuData x) { }

	[CompilerGenerated]
	// RVA: 0x3E5E200 Offset: 0x3E5E200 VA: 0x3E5E200
	private bool <RefreshMenuView>b__32_1(PopMenuData x) { }

	[CompilerGenerated]
	// RVA: 0x3E5E2A8 Offset: 0x3E5E2A8 VA: 0x3E5E2A8
	private void <SetWeaponTypeFilterPopMenuDataList>b__33_0(object obj) { }

	[CompilerGenerated]
	// RVA: 0x3E5E32C Offset: 0x3E5E32C VA: 0x3E5E32C
	private void <SetWeaponTypeFilterPopMenuDataList>b__33_1(object obj) { }

	[CompilerGenerated]
	// RVA: 0x3E5E3B0 Offset: 0x3E5E3B0 VA: 0x3E5E3B0
	private void <SetSeasonFilterPopMenuDataList>b__34_0(object obj) { }

	// RVA: 0x3E5E434 Offset: 0x3E5E434 VA: 0x3E5E434
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3E5E43C Offset: 0x3E5E43C VA: 0x3E5E43C
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x3E5E444 Offset: 0x3E5E444 VA: 0x3E5E444
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
