// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIDetailTipsController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 16468
{

	// Fields
	public static readonly Vector3 s_offset; // 0x0
	private const float m_HeightSpace = 40;
	private const int m_DefaultMaxLine = 24;
	public Action<UIDetailTipsController> _onClose; // 0xF0
	protected UIDetailTipsView m_View; // 0xF8
	protected EDetailTipsStyle m_TipsStyle; // 0x100
	private bool m_CloseWithCollider; // 0x104
	private UIModelBigEvent m_ModelBigEvent; // 0x108
	private UIModelWishList m_ModelWishList; // 0x110
	private UIModelInventory m_ModelInventory; // 0x118
	private UIModelIPCollab m_ModelIPCollab; // 0x120
	private UIDetailTipsBtnItemController m_IPCollabGainCtrl; // 0x128
	private bool m_IsIPCollabTips; // 0x130
	private UICountDownController m_CountDownCtrl; // 0x138
	private UIRoot m_UIRoot; // 0x140
	private int m_AdjustWidthDiff; // 0x148
	private uint m_BigEventUseType; // 0x14C
	protected uint m_CurrentItemId; // 0x150
	private string m_CurrentItemName; // 0x158
	private ItemStateInWishList m_WishListNodeState; // 0x160
	private UICountDownController m_CDController; // 0x168
	private UIClickMask m_ClickMask; // 0x170
	private bool m_ShowLimitLabel; // 0x178
	private const string RankCallsignDescNumColor = "FFBA00";
	private const string RankCallsignDefaultMedalSprite = "Icon_Rank_Medal_6";
	public const uint MaxUseChannelCnt = 3;
	private bool m_AddClickMask; // 0x179
	private const int QuickMessageDetailTipHeight = 60;
	private const int QuickMessageDetailTipOffset = 6;
	private bool m_CloseWithClickMask; // 0x17A

	// Methods

	// RVA: 0x1DAA64C Offset: 0x1DAA64C VA: 0x1DAA64C
	public static ResourceID GetResourceID() { }

	// RVA: 0x1DAA6F0 Offset: 0x1DAA6F0 VA: 0x1DAA6F0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1DAB178 Offset: 0x1DAB178 VA: 0x1DAB178
	private void SetItemInfoActive(bool v) { }

	// RVA: 0x1DAAD98 Offset: 0x1DAAD98 VA: 0x1DAAD98
	private void SetGainInfoActive(bool v) { }

	// RVA: 0x1DAAEC4 Offset: 0x1DAAEC4 VA: 0x1DAAEC4
	private void SetGoUseInfoActive(bool v) { }

	// RVA: 0x1DAAD24 Offset: 0x1DAAD24 VA: 0x1DAAD24
	private void SetCommonIconInfoActive(bool v) { }

	// RVA: 0x1DAAE50 Offset: 0x1DAAE50 VA: 0x1DAAE50
	private void SetFakeItemInfoActive(bool v) { }

	// RVA: 0x1DAAF7C Offset: 0x1DAAF7C VA: 0x1DAAF7C
	public void SetWishListNodeActive(bool v) { }

	// RVA: 0x1DAB208 Offset: 0x1DAB208 VA: 0x1DAB208
	private void OnWishListNodeClick() { }

	// RVA: 0x1DAB7DC Offset: 0x1DAB7DC VA: 0x1DAB7DC
	private void OnGotoClick() { }

	// RVA: 0x1DABD6C Offset: 0x1DABD6C VA: 0x1DABD6C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1DABF4C Offset: 0x1DABF4C VA: 0x1DABF4C Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x1DABFA4 Offset: 0x1DABFA4 VA: 0x1DABFA4 Slot: 60
	public override int MinGroupDepth() { }

	// RVA: 0x1DAC008 Offset: 0x1DAC008 VA: 0x1DAC008
	public void SetTipsStype(EDetailTipsStyle style) { }

	[IDTag(1)]
	// RVA: 0x1DA7544 Offset: 0x1DA7544 VA: 0x1DA7544
	public void SetData(Vector3 itemPos, string title, string descrip, bool showItemCount = true, bool isIpCollabTips = false) { }

	[IDTag(3)]
	// RVA: 0x1DA8368 Offset: 0x1DA8368 VA: 0x1DA8368
	public void SetData(Vector3 itemPos, string title, string descrip, List<ResourceID> spriteResIds, bool needResize = false) { }

	[IDTag(4)]
	// RVA: 0x1DA6AB4 Offset: 0x1DA6AB4 VA: 0x1DA6AB4
	public void SetData(Vector3 itemPos, uint id) { }

	[IDTag(2)]
	// RVA: 0x1DA4488 Offset: 0x1DA4488 VA: 0x1DA4488
	public void SetData(Vector3 itemPos, BaseItemInfo info, bool showTypeIcon = true, bool showItemCount = true, bool isIpCollabTips = false) { }

	// RVA: 0x1DAC068 Offset: 0x1DAC068 VA: 0x1DAC068
	public void SetCountDownInfo(ulong endTime, bool closeOnFinish = true, string prefix = "", OnFinished cb, uint color = 520159232) { }

	// RVA: 0x1DAC39C Offset: 0x1DAC39C VA: 0x1DAC39C
	private void ConvertSeasonLimitedItemInfo(BaseItemInfo info) { }

	[IDTag(0)]
	// RVA: 0x1DA4AC0 Offset: 0x1DA4AC0 VA: 0x1DA4AC0
	public void SetData(Vector3 itemPos, BaseItemInfo info, string name, string descrip, Vector3 offset, bool use_collider, EArrowFixedType arrowFixedType, bool showTypeIcon = true, bool showTitle = false, string subTitle = "", bool showClock = false, ulong endTime = 0, OnFinished onFinished, bool showItemCount = true, bool isIpCollabTips = false) { }

	// RVA: 0x1DA8A28 Offset: 0x1DA8A28 VA: 0x1DA8A28
	public void SetCommonIconData(Vector3 itemPos, string name, string descrip, ResourceID iconRes, bool use_collider = false, bool makePixelPerfect = true, Nullable<ResourceID> iconVfxRes, string goposKey = "", uint gopos = 0, string subgopos = "", LabelPosStyle style = 0, bool addClickMask = false) { }

	// RVA: 0x1DAE0F0 Offset: 0x1DAE0F0 VA: 0x1DAE0F0
	public void AddDetailTipsBtnItemsInTipsGo(int count, Action<int, UIDetailTipsBtnItemController> initAction) { }

	// RVA: 0x1DAE2AC Offset: 0x1DAE2AC VA: 0x1DAE2AC
	public void SetItemTime(string time) { }

	// RVA: 0x1DAD764 Offset: 0x1DAD764 VA: 0x1DAD764
	private void RefreshMVPHeadSignTips(BaseItemInfo info) { }

	// RVA: 0x1DAE3C0 Offset: 0x1DAE3C0 VA: 0x1DAE3C0
	private void OnMVPHeadSignGotoClick() { }

	// RVA: 0x1DAE4DC Offset: 0x1DAE4DC VA: 0x1DAE4DC
	public void SetItemCount(uint count) { }

	[IteratorStateMachine]
	// RVA: 0x1DAE00C Offset: 0x1DAE00C VA: 0x1DAE00C
	private IEnumerator SetPosition(Vector3 itemPos) { }

	// RVA: 0x1DADBB0 Offset: 0x1DADBB0 VA: 0x1DADBB0
	private void FixDescriptionScrollViewSize() { }

	// RVA: 0x1DAC6B4 Offset: 0x1DAC6B4 VA: 0x1DAC6B4
	private bool TryRefreshRankCallsignDescription(CSSharedItemData item) { }

	// RVA: 0x1DAE704 Offset: 0x1DAE704 VA: 0x1DAE704
	private static ResourceID GetRankCallsignDescMedalRes(RankCallsignAwardDesc awardDesc) { }

	// RVA: 0x1DAD0AC Offset: 0x1DAD0AC VA: 0x1DAD0AC
	private void RefreshIpCollabTips(bool isIpCollabTips) { }

	// RVA: 0x1DAE954 Offset: 0x1DAE954 VA: 0x1DAE954
	private void RefreshIPCollabTipsGain(ItemChannelInfo m_TargetItemChannelInfo) { }

	// RVA: 0x1DACB1C Offset: 0x1DACB1C VA: 0x1DACB1C
	private void OpenDetailTipsItem(BaseItemInfo info) { }

	// RVA: 0x1DAD40C Offset: 0x1DAD40C VA: 0x1DAD40C
	private void OpenDetailBigEventTemplateTipsItem(uint infoId) { }

	// RVA: 0x1DAD64C Offset: 0x1DAD64C VA: 0x1DAD64C
	private void AddShowProbabilityBtnItem(CSSharedItemData itData) { }

	// RVA: 0x1DAEBA4 Offset: 0x1DAEBA4 VA: 0x1DAEBA4
	private void CreateShowProbabilityTipsBtnItem(uint itemId) { }

	// RVA: 0x1DAED94 Offset: 0x1DAED94 VA: 0x1DAED94
	private void CloseWithCollider() { }

	// RVA: 0x1DA7DA4 Offset: 0x1DA7DA4 VA: 0x1DA7DA4
	public string GetTipsDescrtion() { }

	// RVA: 0x1DAEE08 Offset: 0x1DAEE08 VA: 0x1DAEE08
	private void OnNavigationPused() { }

	// RVA: 0x1DA6828 Offset: 0x1DA6828 VA: 0x1DA6828
	public void SetBigEventTemplateUseType(uint useType) { }

	// RVA: 0x1DA7024 Offset: 0x1DA7024 VA: 0x1DA7024
	public void SetShowLimitLabel(bool showLimitLabel) { }

	// RVA: 0x1DAC4DC Offset: 0x1DAC4DC VA: 0x1DAC4DC
	private void SubTitleForCoins(string subTitle) { }

	// RVA: 0x1DADC44 Offset: 0x1DADC44 VA: 0x1DADC44
	private void SetQuickMessageView(BaseItemInfo info) { }

	// RVA: 0x1DA7C48 Offset: 0x1DA7C48 VA: 0x1DA7C48
	public void SetCloseWithClickMask() { }

	// RVA: 0x1DAEE7C Offset: 0x1DAEE7C VA: 0x1DAEE7C
	private void CloseWithClickMask() { }

	// RVA: 0x1DAEF80 Offset: 0x1DAEF80 VA: 0x1DAEF80
	protected void RefreshItemSourceData() { }

	// RVA: 0x1DAF1E4 Offset: 0x1DAF1E4 VA: 0x1DAF1E4 Slot: 80
	public virtual void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1DAF5B4 Offset: 0x1DAF5B4 VA: 0x1DAF5B4 Slot: 81
	public virtual uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1DA8084 Offset: 0x1DA8084 VA: 0x1DA8084
	public void SetCurrentTipsRenderQueue(int renderQueueValue) { }

	// RVA: 0x1DAF668 Offset: 0x1DAF668 VA: 0x1DAF668
	public void .ctor() { }

	// RVA: 0x1DAF6DC Offset: 0x1DAF6DC VA: 0x1DAF6DC
	private static void .cctor() { }

	// RVA: 0x1DAF734 Offset: 0x1DAF734 VA: 0x1DAF734
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1DAF73C Offset: 0x1DAF73C VA: 0x1DAF73C
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x1DAF744 Offset: 0x1DAF744 VA: 0x1DAF744
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }

	// RVA: 0x1DAF74C Offset: 0x1DAF74C VA: 0x1DAF74C
	public int <>iFixBaseProxy_MinGroupDepth() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 16463
{

	// Fields
	public static readonly UIDetailTipsController.<>c <>9; // 0x0
	public static Converter<BundleShowData, uint> <>9__35_0; // 0x8

	// Methods

	// RVA: 0x1DAF754 Offset: 0x1DAF754 VA: 0x1DAF754
	private static void .cctor() { }

	// RVA: 0x1DAF7B8 Offset: 0x1DAF7B8 VA: 0x1DAF7B8
	public void .ctor() { }

	// RVA: 0x1DAF7C0 Offset: 0x1DAF7C0 VA: 0x1DAF7C0
	internal uint <OnGotoClick>b__35_0(BundleShowData item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass48_0 // TypeDefIndex: 16464
{

	// Fields
	public uint gopos; // 0x10
	public string subgopos; // 0x18
	public UIDetailTipsController <>4__this; // 0x20

	// Methods

	// RVA: 0x1DAF7D8 Offset: 0x1DAF7D8 VA: 0x1DAF7D8
	public void .ctor() { }

	// RVA: 0x1DAF7E0 Offset: 0x1DAF7E0 VA: 0x1DAF7E0
	internal void <SetCommonIconData>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass59_0 // TypeDefIndex: 16465
{

	// Fields
	public UIDetailTipsController <>4__this; // 0x10
	public ItemChannelInfo m_TargetItemChannelInfo; // 0x18

	// Methods

	// RVA: 0x1DAF988 Offset: 0x1DAF988 VA: 0x1DAF988
	public void .ctor() { }

	// RVA: 0x1DAF990 Offset: 0x1DAF990 VA: 0x1DAF990
	internal void <RefreshIPCollabTipsGain>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass63_0 // TypeDefIndex: 16466
{

	// Fields
	public uint itemId; // 0x10
	public UIDetailTipsController <>4__this; // 0x18
	public Action <>9__1; // 0x20

	// Methods

	// RVA: 0x1DAFA20 Offset: 0x1DAFA20 VA: 0x1DAFA20
	public void .ctor() { }

	// RVA: 0x1DAFA28 Offset: 0x1DAFA28 VA: 0x1DAFA28
	internal void <CreateShowProbabilityTipsBtnItem>b__0() { }

	// RVA: 0x1DAFB38 Offset: 0x1DAFB38 VA: 0x1DAFB38
	internal void <CreateShowProbabilityTipsBtnItem>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <SetPosition>d__54 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 16467
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIDetailTipsController <>4__this; // 0x20
	public Vector3 itemPos; // 0x28
	private Transform <contentTr>5__2; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1DAFC60 Offset: 0x1DAFC60 VA: 0x1DAFC60
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1DAFC8C Offset: 0x1DAFC8C VA: 0x1DAFC8C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1DAFC90 Offset: 0x1DAFC90 VA: 0x1DAFC90 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1DAFFD4 Offset: 0x1DAFFD4 VA: 0x1DAFFD4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1DAFFDC Offset: 0x1DAFFDC VA: 0x1DAFFDC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1DB001C Offset: 0x1DB001C VA: 0x1DB001C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
