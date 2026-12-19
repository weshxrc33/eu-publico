// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UILeaderBoardTitleProfileController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 22475
{

	// Fields
	private UIModelWeaponPower m_WeaponPowerModel; // 0xF0
	private UIModelAreaLeaderBoard m_ModelAreaLeaderBoard; // 0xF8
	private UIModelLeaderBoardTitle m_LeaderBoardTitleModel; // 0x100
	private UIModelClanWarV2 m_ClanWarModel; // 0x108
	private UILeaderBoardTitleProfileView m_View; // 0x110
	private List<WeaponPowerPlayerTitleInfo> m_WeaponPowerBRList; // 0x118
	private List<WeaponPowerPlayerTitleInfo> m_WeaponPowerCSList; // 0x120
	private List<RankingPlayerTitleInfo> m_RankBRList; // 0x128
	private List<RankingPlayerTitleInfo> m_RankCSList; // 0x130
	private List<CSPeakPlayerTitleInfo> m_PeakCSList; // 0x138
	private List<GuildWarPlayerTitleInfo> m_ClanWarList; // 0x140
	private uint m_ChooseTitleID; // 0x148
	private uint m_NewBRTitleID; // 0x14C
	private uint m_SelectedBRTitleID; // 0x150
	private uint m_NewCSTitleID; // 0x154
	private uint m_SelectedCSTitleID; // 0x158
	private uint m_NewClanTitleID; // 0x15C
	private uint m_SelectedClanTitleID; // 0x160
	private uint m_NewBRRankTitleID; // 0x164
	private uint m_SelectedBRRankTitleID; // 0x168
	private uint m_NewCSRankTitleID; // 0x16C
	private uint m_SelectedCSRankTitleID; // 0x170
	private uint m_NewPeakCSTitleID; // 0x174
	private uint m_SelectedPeakCSTitleID; // 0x178
	private int m_LastSelectIndex; // 0x17C
	private bool m_IsLocalPLayer; // 0x180
	private ulong m_AccountID; // 0x188
	private ELeaderBoardTitleType m_CurTitleType; // 0x190
	private const string GM_TITLE_TIP = "T_46_LYF_RANKBOARD_GMTIPS";

	// Methods

	// RVA: 0x3B0FEA8 Offset: 0x3B0FEA8 VA: 0x3B0FEA8
	public static ResourceID GetResourceID() { }

	// RVA: 0x3B0FF54 Offset: 0x3B0FF54 VA: 0x3B0FF54 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3B10B6C Offset: 0x3B10B6C VA: 0x3B10B6C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3B10BD0 Offset: 0x3B10BD0 VA: 0x3B10BD0
	public void SetIsLocalPlayer(bool isLocalPLayer, ulong accountID) { }

	// RVA: 0x3B10C48 Offset: 0x3B10C48 VA: 0x3B10C48
	public void RefreshUI() { }

	// RVA: 0x3B10620 Offset: 0x3B10620 VA: 0x3B10620
	private void InitTemplate() { }

	// RVA: 0x3B109F4 Offset: 0x3B109F4 VA: 0x3B109F4
	private void InitToggleGrid() { }

	// RVA: 0x3B10E64 Offset: 0x3B10E64 VA: 0x3B10E64
	private void RefreshBRList() { }

	// RVA: 0x3B118D0 Offset: 0x3B118D0 VA: 0x3B118D0
	private void RefreshCSList() { }

	// RVA: 0x3B12778 Offset: 0x3B12778 VA: 0x3B12778
	private void RefreshClanList() { }

	// RVA: 0x3B10DFC Offset: 0x3B10DFC VA: 0x3B10DFC
	private void RefreshView() { }

	// RVA: 0x3B12A3C Offset: 0x3B12A3C VA: 0x3B12A3C
	private void HideInvalidClanWarTitle() { }

	// RVA: 0x3B12FDC Offset: 0x3B12FDC VA: 0x3B12FDC
	private void RefreshStatus() { }

	// RVA: 0x3B132E4 Offset: 0x3B132E4 VA: 0x3B132E4
	private void RefreshEmptyNodeStatus() { }

	// RVA: 0x3B12BE0 Offset: 0x3B12BE0 VA: 0x3B12BE0
	private void GetSelectedTitleInfo() { }

	// RVA: 0x3B13F30 Offset: 0x3B13F30 VA: 0x3B13F30
	private void SetEquipTitleID(int compareIndex, bool isBR) { }

	// RVA: 0x3B1412C Offset: 0x3B1412C VA: 0x3B1412C
	private void OnConfirmBtnClick() { }

	// RVA: 0x3B14B1C Offset: 0x3B14B1C VA: 0x3B14B1C
	private void OnRemoveBtnClick() { }

	// RVA: 0x3B13C48 Offset: 0x3B13C48 VA: 0x3B13C48
	private void OnBattleRoyalBtnClick(UIToggleButton button) { }

	// RVA: 0x3B13708 Offset: 0x3B13708 VA: 0x3B13708
	private void OnCounterStrikeBtnClick(UIToggleButton button) { }

	// RVA: 0x3B13A2C Offset: 0x3B13A2C VA: 0x3B13A2C
	private void OnClanTitleBtnClick(UIToggleButton btn) { }

	// RVA: 0x3B14EB8 Offset: 0x3B14EB8 VA: 0x3B14EB8
	private void RefreshConfirmStateByItemClick(uint chooseTitleID, ELeaderBoardTitleType curTitleType) { }

	// RVA: 0x3B14A74 Offset: 0x3B14A74 VA: 0x3B14A74
	private void RefreshConfirmBtn(bool showConfirm) { }

	// RVA: 0x3B14FBC Offset: 0x3B14FBC VA: 0x3B14FBC
	private void GoposBtnClick(ELeaderBoardTitleType type) { }

	// RVA: 0x3B15530 Offset: 0x3B15530 VA: 0x3B15530
	private void OnBtnSetRegionClick() { }

	// RVA: 0x3B15594 Offset: 0x3B15594 VA: 0x3B15594
	public void OnItemClick(int index, uint titleID, ELeaderBoardTitleType titleType) { }

	// RVA: 0x3B1587C Offset: 0x3B1587C VA: 0x3B1587C
	public int GetLastSelectIndex() { }

	// RVA: 0x3B158DC Offset: 0x3B158DC VA: 0x3B158DC
	public bool IsItemEquip(uint itemTitleID, ELeaderBoardTitleType itemTitleType) { }

	// RVA: 0x3B1489C Offset: 0x3B1489C VA: 0x3B1489C
	private void UpdateProfilePreferenceLeaderBoardTitle() { }

	// RVA: 0x3B1442C Offset: 0x3B1442C VA: 0x3B1442C
	private void RefreshItemState(uint titleID, ELeaderBoardTitleType titleType, bool onlyRefreshEquip = false, bool isEquip = true) { }

	// RVA: 0x3B15CD8 Offset: 0x3B15CD8 VA: 0x3B15CD8
	private int GetDataListIndex(uint titleID, ELeaderBoardTitleType titleType) { }

	// RVA: 0x3B159A0 Offset: 0x3B159A0 VA: 0x3B159A0
	private UILeaderBoardTitleProfileController.TitleTemplateType GetTemplateTypeByLeaderBoardTitleType(ELeaderBoardTitleType titleType) { }

	// RVA: 0x3B15B30 Offset: 0x3B15B30 VA: 0x3B15B30
	private void RefreshItemStateByTable2Item(UITable2.Item item, uint titleID, ELeaderBoardTitleType titleType, bool onlyRefreshEquip = false, bool isEquip = true) { }

	// RVA: 0x3B14BD0 Offset: 0x3B14BD0 VA: 0x3B14BD0
	private void RefreshInEquipState() { }

	// RVA: 0x3B16288 Offset: 0x3B16288 VA: 0x3B16288 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3B16344 Offset: 0x3B16344 VA: 0x3B16344 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3B16468 Offset: 0x3B16468 VA: 0x3B16468
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3B16640 Offset: 0x3B16640 VA: 0x3B16640
	private UITable2.IUITable2Item <InitTemplate>b__37_0() { }

	[CompilerGenerated]
	// RVA: 0x3B16748 Offset: 0x3B16748 VA: 0x3B16748
	private UITable2.IUITable2Item <InitTemplate>b__37_1() { }

	[CompilerGenerated]
	// RVA: 0x3B16850 Offset: 0x3B16850 VA: 0x3B16850
	private UITable2.IUITable2Item <InitTemplate>b__37_2() { }

	[CompilerGenerated]
	// RVA: 0x3B16958 Offset: 0x3B16958 VA: 0x3B16958
	private UITable2.IUITable2Item <InitTemplate>b__37_3() { }

	[CompilerGenerated]
	// RVA: 0x3B16A0C Offset: 0x3B16A0C VA: 0x3B16A0C
	private UITable2.IUITable2Item <InitTemplate>b__37_4() { }

	[CompilerGenerated]
	// RVA: 0x3B16AC0 Offset: 0x3B16AC0 VA: 0x3B16AC0
	private UITable2.IUITable2Item <InitTemplate>b__37_5() { }

	[CompilerGenerated]
	// RVA: 0x3B16B74 Offset: 0x3B16B74 VA: 0x3B16B74
	private UITable2.IUITable2Item <InitTemplate>b__37_6() { }

	[CompilerGenerated]
	// RVA: 0x3B16C28 Offset: 0x3B16C28 VA: 0x3B16C28
	private UITable2.IUITable2Item <InitTemplate>b__37_7() { }

	[CompilerGenerated]
	// RVA: 0x3B16D30 Offset: 0x3B16D30 VA: 0x3B16D30
	private UITable2.IUITable2Item <InitTemplate>b__37_8() { }

	[CompilerGenerated]
	// RVA: 0x3B16E38 Offset: 0x3B16E38 VA: 0x3B16E38
	private UITable2.IUITable2Item <InitTemplate>b__37_9() { }

	[CompilerGenerated]
	// RVA: 0x3B16F40 Offset: 0x3B16F40 VA: 0x3B16F40
	private void <RefreshBRList>b__39_0() { }

	[CompilerGenerated]
	// RVA: 0x3B16F48 Offset: 0x3B16F48 VA: 0x3B16F48
	private void <RefreshBRList>b__39_1() { }

	[CompilerGenerated]
	// RVA: 0x3B16F50 Offset: 0x3B16F50 VA: 0x3B16F50
	private void <RefreshCSList>b__40_0() { }

	[CompilerGenerated]
	// RVA: 0x3B16F58 Offset: 0x3B16F58 VA: 0x3B16F58
	private void <RefreshCSList>b__40_1() { }

	[CompilerGenerated]
	// RVA: 0x3B16F60 Offset: 0x3B16F60 VA: 0x3B16F60
	private void <RefreshCSList>b__40_2() { }

	// RVA: 0x3B16F68 Offset: 0x3B16F68 VA: 0x3B16F68
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3B16F70 Offset: 0x3B16F70 VA: 0x3B16F70
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum TitleTemplateType // TypeDefIndex: 22472
{

	// Fields
	public int value__; // 0x0
	public const UILeaderBoardTitleProfileController.TitleTemplateType None = 0;
	public const UILeaderBoardTitleProfileController.TitleTemplateType RankTitleSpilt = 1;
	public const UILeaderBoardTitleProfileController.TitleTemplateType WeaponTitleSpilt = 2;
	public const UILeaderBoardTitleProfileController.TitleTemplateType TitleItem = 3;
	public const UILeaderBoardTitleProfileController.TitleTemplateType RankTitleItem = 4;
	public const UILeaderBoardTitleProfileController.TitleTemplateType WeaponTitleItem = 5;
	public const UILeaderBoardTitleProfileController.TitleTemplateType RankTitleGopos = 6;
	public const UILeaderBoardTitleProfileController.TitleTemplateType WeaponTitleGopos = 7;
	public const UILeaderBoardTitleProfileController.TitleTemplateType PeakTitleSpilt = 8;
	public const UILeaderBoardTitleProfileController.TitleTemplateType PeakTitleItem = 9;
	public const UILeaderBoardTitleProfileController.TitleTemplateType PeakTitleGopos = 10;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum Table2StaticItemType // TypeDefIndex: 22473
{

	// Fields
	public int value__; // 0x0
	public const UILeaderBoardTitleProfileController.Table2StaticItemType None = 0;
	public const UILeaderBoardTitleProfileController.Table2StaticItemType Spilt = 1;
	public const UILeaderBoardTitleProfileController.Table2StaticItemType Gopos = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class Table2StaticItem // TypeDefIndex: 22474
{

	// Fields
	public UILeaderBoardTitleProfileController.Table2StaticItemType Type; // 0x10
	public string Text; // 0x18
	public Action ClickAction; // 0x20
	public string Text2; // 0x28

	// Methods

	// RVA: 0x3B1185C Offset: 0x3B1185C VA: 0x3B1185C
	public void .ctor(UILeaderBoardTitleProfileController.Table2StaticItemType type, string text, Action clickAction, string text2) { }
}
