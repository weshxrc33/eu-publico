// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIClanMemberPageController : UIPreviewBaseController, IEasyList, IUIModelDataChangeObserver // TypeDefIndex: 20076
{

	// Fields
	private UIClanMemberPageView m_View; // 0xC8
	private UIModelClan m_ModelClan; // 0xD0
	private UIModelTailor m_ModelTailor; // 0xD8
	private UIModelProfile m_ModelProfile; // 0xE0
	private UIModelUser m_ModelUser; // 0xE8
	private UIModelClanTrend m_ModelClanTrend; // 0xF0
	private UIModelCollectionCustom m_ModelCollectionCustom; // 0xF8
	private List<UIClanMemberPageController.ClanMemberData> m_ClanMembersExpand; // 0x100
	private List<UIClanMemberPageController.ClanMemberData> m_ClanMembersShrink; // 0x108
	private List<UISprite> m_DesIconExpandLists; // 0x110
	private List<UISprite> m_DesIconShrinkLists; // 0x118
	private bool isCurrentTab; // 0x120
	public bool IsExpanded; // 0x121
	private ulong m_SelectedAccountID; // 0x128
	private UIClanMemberPageController.EnumSortState m_CurrentExpandSortState; // 0x130
	private UIClanMemberPageController.EnumSortType m_CurrentExpandSortType; // 0x134
	private UIClanMemberPageController.EnumSortState m_CurrentShrinkSortState; // 0x138
	private UIClanMemberPageController.EnumSortType m_CurrentShrinkSortType; // 0x13C
	private bool m_HasInitShrinkEasyList; // 0x140
	private bool m_HasInitExpandEasyList; // 0x141
	private Color32 White; // 0x144
	private Color32 Grey; // 0x148
	private ulong m_LastClickExpandBtnTs; // 0x150
	private const ulong SwitchColdDownTime = 3;
	private int m_BGWidth; // 0x158
	private UIRoot m_UIRoot; // 0x160
	private bool m_HasInitData; // 0x168

	// Methods

	// RVA: 0x2EF6748 Offset: 0x2EF6748 VA: 0x2EF6748
	public static ResourceID GetResourceID() { }

	// RVA: 0x2EF67F4 Offset: 0x2EF67F4 VA: 0x2EF67F4 Slot: 91
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x2EF6864 Offset: 0x2EF6864 VA: 0x2EF6864 Slot: 90
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x2EF69A8 Offset: 0x2EF69A8 VA: 0x2EF69A8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2EF82E0 Offset: 0x2EF82E0 VA: 0x2EF82E0 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2EF8D48 Offset: 0x2EF8D48 VA: 0x2EF8D48
	private void InitBGWidth() { }

	// RVA: 0x2EF83F8 Offset: 0x2EF83F8 VA: 0x2EF83F8
	private void SetExtendPanel() { }

	// RVA: 0x2EF8E64 Offset: 0x2EF8E64 VA: 0x2EF8E64 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2EF8F24 Offset: 0x2EF8F24 VA: 0x2EF8F24 Slot: 71
	protected override UIWidget GetFrontEndPreviewBorder() { }

	// RVA: 0x2EF8F8C Offset: 0x2EF8F8C VA: 0x2EF8F8C Slot: 72
	protected override FrontendPreviewType GetPreviewUIType() { }

	// RVA: 0x2EF85B0 Offset: 0x2EF85B0 VA: 0x2EF85B0
	public void RefreshViewData(List<ClanMember> memberList) { }

	// RVA: 0x2EF94E4 Offset: 0x2EF94E4 VA: 0x2EF94E4
	public void RefreshOnlyData() { }

	// RVA: 0x2EF95C8 Offset: 0x2EF95C8 VA: 0x2EF95C8
	public void RefreshAvatar() { }

	// RVA: 0x2EF9818 Offset: 0x2EF9818 VA: 0x2EF9818
	private void OnClickExtend() { }

	// RVA: 0x2EF91D0 Offset: 0x2EF91D0 VA: 0x2EF91D0
	private void OnMemberItemSelected(ulong value) { }

	// RVA: 0x2EFA500 Offset: 0x2EFA500 VA: 0x2EFA500
	private void OnTabSelected(int value) { }

	// RVA: 0x2EFA61C Offset: 0x2EFA61C VA: 0x2EFA61C
	private void OnClickInspect() { }

	// RVA: 0x2EFA828 Offset: 0x2EFA828 VA: 0x2EFA828
	private void OnClickGift() { }

	// RVA: 0x2EFAAC0 Offset: 0x2EFAAC0 VA: 0x2EFAAC0
	private void OnClickBtnShrinkSwitch() { }

	// RVA: 0x2EFAC08 Offset: 0x2EFAC08 VA: 0x2EFAC08
	private void OnClickBtnExtendSwitch() { }

	// RVA: 0x2EFAD4C Offset: 0x2EFAD4C VA: 0x2EFAD4C
	private void OnClickWeeklyActivenessShrinkBtn() { }

	// RVA: 0x2EFB0B0 Offset: 0x2EFB0B0 VA: 0x2EFB0B0
	private void OnClickStatusShrinkBtn() { }

	// RVA: 0x2EFB1B0 Offset: 0x2EFB1B0 VA: 0x2EFB1B0
	private void OnClickWeeklyActivenessBtn() { }

	// RVA: 0x2EFB2B0 Offset: 0x2EFB2B0 VA: 0x2EFB2B0
	private void OnClickTotalActivenessBtn() { }

	// RVA: 0x2EFB3B0 Offset: 0x2EFB3B0 VA: 0x2EFB3B0
	private void OnClickWeeklyClanWarPointBtn() { }

	// RVA: 0x2EFB4B0 Offset: 0x2EFB4B0 VA: 0x2EFB4B0
	private void OnClickTotalClanWarPointBtn() { }

	// RVA: 0x2EFB5B0 Offset: 0x2EFB5B0 VA: 0x2EFB5B0
	private void OnClickStatusBtn() { }

	// RVA: 0x2EFB6B0 Offset: 0x2EFB6B0 VA: 0x2EFB6B0
	private void OnClickExitBtn() { }

	// RVA: 0x2EFC23C Offset: 0x2EFC23C VA: 0x2EFC23C
	private void OnClickNoLikeBtn() { }

	// RVA: 0x2EFC3E8 Offset: 0x2EFC3E8 VA: 0x2EFC3E8
	private void OnRecruitClick() { }

	// RVA: 0x2EFC6C0 Offset: 0x2EFC6C0 VA: 0x2EFC6C0
	public void OnOpenApplyList() { }

	// RVA: 0x2EFBB50 Offset: 0x2EFBB50 VA: 0x2EFBB50
	private void OnQuitBtnClick() { }

	// RVA: 0x2EFC8A4 Offset: 0x2EFC8A4 VA: 0x2EFC8A4
	private void OnApplyActingLeaderBtnClick() { }

	// RVA: 0x2EFB738 Offset: 0x2EFB738 VA: 0x2EFB738
	private void OnDisbandBtnClick() { }

	// RVA: 0x2EFCB04 Offset: 0x2EFCB04 VA: 0x2EFCB04 Slot: 92
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2EFD5C4 Offset: 0x2EFD5C4 VA: 0x2EFD5C4 Slot: 93
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2EF9640 Offset: 0x2EF9640 VA: 0x2EF9640
	private void TryShowPreviewAvatar(ulong accountID) { }

	// RVA: 0x2EFCE4C Offset: 0x2EFCE4C VA: 0x2EFCE4C
	private bool ShowAvatar(ulong accountID) { }

	// RVA: 0x2EFD44C Offset: 0x2EFD44C VA: 0x2EFD44C
	private void ShowLoading(bool show) { }

	// RVA: 0x2EF8FEC Offset: 0x2EF8FEC VA: 0x2EF8FEC
	private void RefreshClanNum() { }

	// RVA: 0x2EF7F84 Offset: 0x2EF7F84 VA: 0x2EF7F84
	private void RefreshClanInfo() { }

	// RVA: 0x2EF8980 Offset: 0x2EF8980 VA: 0x2EF8980
	private void RefreshExpandState() { }

	// RVA: 0x2EFA24C Offset: 0x2EFA24C VA: 0x2EFA24C
	private void RefreshHighLight() { }

	// RVA: 0x2EF7BF4 Offset: 0x2EF7BF4 VA: 0x2EF7BF4
	private void ClearAllIconExpandColor() { }

	// RVA: 0x2EF7DBC Offset: 0x2EF7DBC VA: 0x2EF7DBC
	private void ClearAllIconShrinkColor() { }

	// RVA: 0x2EFD684 Offset: 0x2EFD684 VA: 0x2EFD684
	private int WeeklyActivenessComparison(UIClanMemberPageController.ClanMemberData p1, UIClanMemberPageController.ClanMemberData p2) { }

	// RVA: 0x2EFD8AC Offset: 0x2EFD8AC VA: 0x2EFD8AC
	private int TotalActivenessComparison(UIClanMemberPageController.ClanMemberData p1, UIClanMemberPageController.ClanMemberData p2) { }

	// RVA: 0x2EFDA3C Offset: 0x2EFDA3C VA: 0x2EFDA3C
	private int WeeklyClanWarPointComparison(UIClanMemberPageController.ClanMemberData p1, UIClanMemberPageController.ClanMemberData p2) { }

	// RVA: 0x2EFDBCC Offset: 0x2EFDBCC VA: 0x2EFDBCC
	private int TotalClanWarPointComparison(UIClanMemberPageController.ClanMemberData p1, UIClanMemberPageController.ClanMemberData p2) { }

	// RVA: 0x2EFDD5C Offset: 0x2EFDD5C VA: 0x2EFDD5C
	private int StatusComparison(UIClanMemberPageController.ClanMemberData p1, UIClanMemberPageController.ClanMemberData p2) { }

	// RVA: 0x2EFD814 Offset: 0x2EFD814 VA: 0x2EFD814
	private void SwapComparer(ref UIClanMemberPageController.ClanMemberData p1, ref UIClanMemberPageController.ClanMemberData p2) { }

	// RVA: 0x2EFAE4C Offset: 0x2EFAE4C VA: 0x2EFAE4C
	private void SortMember() { }

	[IDTag(1)]
	// RVA: 0x2EFDF08 Offset: 0x2EFDF08 VA: 0x2EFDF08
	private void RefreshkLikeBtnState(uint likes, ulong accountId) { }

	[IDTag(0)]
	// RVA: 0x2EF9F80 Offset: 0x2EF9F80 VA: 0x2EF9F80
	private void RefreshkLikeBtnState() { }

	// RVA: 0x2EFD4EC Offset: 0x2EFD4EC VA: 0x2EFD4EC
	private void UpdateDeputyCaptainButtonState() { }

	// RVA: 0x2EFDF84 Offset: 0x2EFDF84 VA: 0x2EFDF84
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2EFE044 Offset: 0x2EFE044 VA: 0x2EFE044
	private bool <OnClickNoLikeBtn>b__58_0(UIClanMemberPageController.ClanMemberData x) { }

	[CompilerGenerated]
	// RVA: 0x2EFE07C Offset: 0x2EFE07C VA: 0x2EFE07C
	private void <OnApplyActingLeaderBtnClick>b__62_0() { }

	[CompilerGenerated]
	// RVA: 0x2EFE098 Offset: 0x2EFE098 VA: 0x2EFE098
	private bool <RefreshHighLight>b__72_0(ClanHighLightInfo x) { }

	[CompilerGenerated]
	// RVA: 0x2EFE0BC Offset: 0x2EFE0BC VA: 0x2EFE0BC
	private bool <RefreshkLikeBtnState>b__83_0(UIClanMemberPageController.ClanMemberData x) { }

	[CompilerGenerated]
	// RVA: 0x2EFE0F4 Offset: 0x2EFE0F4 VA: 0x2EFE0F4
	private bool <RefreshkLikeBtnState>b__83_1(ulong id) { }

	// RVA: 0x2EFE104 Offset: 0x2EFE104 VA: 0x2EFE104
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2EFE10C Offset: 0x2EFE10C VA: 0x2EFE10C
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2EFE114 Offset: 0x2EFE114 VA: 0x2EFE114
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EnumSortState // TypeDefIndex: 20071
{

	// Fields
	public int value__; // 0x0
	public const UIClanMemberPageController.EnumSortState None = 0;
	public const UIClanMemberPageController.EnumSortState AscendingOrder = 1;
	public const UIClanMemberPageController.EnumSortState DescendingOrder = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EnumSortType // TypeDefIndex: 20072
{

	// Fields
	public int value__; // 0x0
	public const UIClanMemberPageController.EnumSortType None = 0;
	public const UIClanMemberPageController.EnumSortType WeeklyActiveness = 1;
	public const UIClanMemberPageController.EnumSortType TotalActiveness = 2;
	public const UIClanMemberPageController.EnumSortType WeeklyClanWarPoint = 3;
	public const UIClanMemberPageController.EnumSortType TotalClanWarPoint = 4;
	public const UIClanMemberPageController.EnumSortType Status = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ClanMemberData // TypeDefIndex: 20073
{

	// Fields
	public ClanMember clanMember; // 0x10
	public bool expandState; // 0x18

	// Methods

	// RVA: 0x2F1BC20 Offset: 0x2F1BC20 VA: 0x2F1BC20
	public void .ctor(ClanMember clanMember, bool expandState) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 20074
{

	// Fields
	public static readonly UIClanMemberPageController.<>c <>9; // 0x0
	public static Action <>9__61_0; // 0x8
	public static Action <>9__63_0; // 0x10

	// Methods

	// RVA: 0x2F1BC68 Offset: 0x2F1BC68 VA: 0x2F1BC68
	private static void .cctor() { }

	// RVA: 0x2F1BCCC Offset: 0x2F1BCCC VA: 0x2F1BCCC
	public void .ctor() { }

	// RVA: 0x2F1BCD4 Offset: 0x2F1BCD4 VA: 0x2F1BCD4
	internal void <OnQuitBtnClick>b__61_0() { }

	// RVA: 0x2F1BD50 Offset: 0x2F1BD50 VA: 0x2F1BD50
	internal void <OnDisbandBtnClick>b__63_0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass67_0 // TypeDefIndex: 20075
{

	// Fields
	public ulong accountID; // 0x10

	// Methods

	// RVA: 0x2F1BDCC Offset: 0x2F1BDCC VA: 0x2F1BDCC
	public void .ctor() { }

	// RVA: 0x2F1BDD4 Offset: 0x2F1BDD4 VA: 0x2F1BDD4
	internal bool <ShowAvatar>b__0(UIClanMemberPageController.ClanMemberData x) { }
}
