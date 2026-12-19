// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIBooyahPassPayPrivilegeController : UINavigationController, IUIModelDataChangeObserver // TypeDefIndex: 19885
{

	// Fields
	private UIBooyahPassPayPrivilegeView m_View; // 0x128
	private UIModelBooyahPass m_ModelBooyahPass; // 0x130
	private UICommonDiamondPurchaseBtnController m_PremiumPass1PurchaseBtn; // 0x138
	private UICommonDiamondPurchaseBtnController m_PremiumPass2PurchaseBtn; // 0x140
	private Coroutine m_BooyahPassPurchasedCoroutine; // 0x148
	private Vector2 MINIREWARD_SIZE; // 0x150
	private Vector2 MAXREWARD_SIZE; // 0x158
	private const int SCROLL_COUNT = 40;
	private const uint BIG_REWARD_NUM = 2;
	private const string NAVIGATION_TITLE = "PayPrivilegeNavigation";
	private const string NORMAL_GEM_SPRITE_NAME = "FF_UI_FlashStore_Diamond";
	private const string BOOYAHPASS_PAY_LOG = "BooyahPassPayPrivilege";
	private List<UIBooyahPassImportantRewardMaxController> m_BigRewardList; // 0x160
	private IEnumerator m_ShowActiveEffect; // 0x168
	private bool m_HasInitTopBarView; // 0x170
	private UIBooyahPassPrivilegeWndController m_PrivilegeCtrl; // 0x178
	private bool m_IsForbid; // 0x180

	// Methods

	// RVA: 0x2DE8A40 Offset: 0x2DE8A40 VA: 0x2DE8A40
	public static ResourceID GetResourceID() { }

	// RVA: 0x2DE8AEC Offset: 0x2DE8AEC VA: 0x2DE8AEC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2DE9228 Offset: 0x2DE9228 VA: 0x2DE9228 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2DE928C Offset: 0x2DE928C VA: 0x2DE928C Slot: 74
	public override bool OverwriteBackButtonLogic() { }

	// RVA: 0x2DE935C Offset: 0x2DE935C VA: 0x2DE935C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2DE93C0 Offset: 0x2DE93C0 VA: 0x2DE93C0 Slot: 76
	protected override void OnHelpButtonClick() { }

	// RVA: 0x2DE91B0 Offset: 0x2DE91B0 VA: 0x2DE91B0
	private void RefreshView() { }

	// RVA: 0x2DEA88C Offset: 0x2DEA88C VA: 0x2DEA88C
	private void ChangeForbidEscState(bool isForbid) { }

	// RVA: 0x2DE96C0 Offset: 0x2DE96C0 VA: 0x2DE96C0
	private void ShowNewBieGuide() { }

	// RVA: 0x2DEA8F4 Offset: 0x2DEA8F4 VA: 0x2DEA8F4
	private void ShowBeginGuide() { }

	// RVA: 0x2DEAA84 Offset: 0x2DEAA84 VA: 0x2DEAA84
	private void ShowRewardGuide() { }

	// RVA: 0x2DEAD28 Offset: 0x2DEAD28 VA: 0x2DEAD28
	private void ShowPayGuide() { }

	// RVA: 0x2DE8FF8 Offset: 0x2DE8FF8 VA: 0x2DE8FF8
	private void SetCndTexture() { }

	// RVA: 0x2DEAFCC Offset: 0x2DEAFCC VA: 0x2DEAFCC
	private void InitTopBar() { }

	// RVA: 0x2DEB130 Offset: 0x2DEB130 VA: 0x2DEB130
	private static void OnTopBarGemsTokenClick() { }

	// RVA: 0x2DE97B0 Offset: 0x2DE97B0 VA: 0x2DE97B0
	private void RefreshPrivilegeArea() { }

	// RVA: 0x2DEA018 Offset: 0x2DEA018 VA: 0x2DEA018
	private void RefreshRewardArea() { }

	// RVA: 0x2DEA5FC Offset: 0x2DEA5FC VA: 0x2DEA5FC
	private void RefreshPurchaseArea() { }

	// RVA: 0x2DEB40C Offset: 0x2DEB40C VA: 0x2DEB40C Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x2DEBA14 Offset: 0x2DEBA14 VA: 0x2DEBA14
	public void ShowActivePrivilegeEffect(UiBooyahpaseeActivePrivilegeContext ctx) { }

	[IteratorStateMachine]
	// RVA: 0x2DEBB04 Offset: 0x2DEBB04 VA: 0x2DEBB04
	private IEnumerator ShowActiveEffect(Vector3 posFrom) { }

	// RVA: 0x2DEB5BC Offset: 0x2DEB5BC VA: 0x2DEB5BC
	private void ShowInitEffect() { }

	// RVA: 0x2DEB54C Offset: 0x2DEB54C VA: 0x2DEB54C
	private void RefreshPurchaseButtonGroup(object[] data) { }

	// RVA: 0x2DEBC18 Offset: 0x2DEBC18 VA: 0x2DEBC18
	private void RefreshPremiumDiamondPurchaseButton() { }

	// RVA: 0x2DEBF10 Offset: 0x2DEBF10 VA: 0x2DEBF10
	private void RefreshPremiumPlusDiamondPurchaseButton() { }

	// RVA: 0x2DEB290 Offset: 0x2DEB290 VA: 0x2DEB290
	private void RefreshBackFlowView() { }

	// RVA: 0x2DEC208 Offset: 0x2DEC208 VA: 0x2DEC208
	private void PP1ShowPrivilegeWnd() { }

	// RVA: 0x2DEC2FC Offset: 0x2DEC2FC VA: 0x2DEC2FC
	private void PP2ShowPrivilegeWnd() { }

	// RVA: 0x2DEC3F8 Offset: 0x2DEC3F8 VA: 0x2DEC3F8
	private bool HasRepurchaseDiscount() { }

	// RVA: 0x2DEC4B8 Offset: 0x2DEC4B8 VA: 0x2DEC4B8
	private void OnPremiumPass1PurchaseBtnClick() { }

	// RVA: 0x2DEC97C Offset: 0x2DEC97C VA: 0x2DEC97C
	private void OnPremiumPass2PurchaseBtnClick() { }

	// RVA: 0x2DEC738 Offset: 0x2DEC738 VA: 0x2DEC738
	private uint GetRequiredRegularGemsAfterPrimeGems(uint gemCost) { }

	// RVA: 0x2DEC80C Offset: 0x2DEC80C VA: 0x2DEC80C
	private void OpenSecondPurchaseConfirmWnd(BooyahPassStatusType type) { }

	// RVA: 0x2DECBFC Offset: 0x2DECBFC VA: 0x2DECBFC
	private void BtnShowPirvilegeIntroduceWnd(EPrivilegeIndex index) { }

	// RVA: 0x2DE8EC4 Offset: 0x2DE8EC4 VA: 0x2DE8EC4
	private void InitBPRewardItemTemplate() { }

	// RVA: 0x2DED518 Offset: 0x2DED518 VA: 0x2DED518 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2DED57C Offset: 0x2DED57C VA: 0x2DED57C
	private void Update() { }

	// RVA: 0x2DED5D8 Offset: 0x2DED5D8 VA: 0x2DED5D8
	private void StartBooyahPassPurchasedProcedure(bool success, bool isPremiumPlus) { }

	[IteratorStateMachine]
	// RVA: 0x2DED704 Offset: 0x2DED704 VA: 0x2DED704
	private IEnumerator BooyahPassPurchasedCoroutine(bool isPremiumPlus) { }

	// RVA: 0x2DED7F8 Offset: 0x2DED7F8 VA: 0x2DED7F8 Slot: 77
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2DEDA88 Offset: 0x2DEDA88 VA: 0x2DEDA88 Slot: 78
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2DEDB44 Offset: 0x2DEDB44 VA: 0x2DEDB44
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2DEDC08 Offset: 0x2DEDC08 VA: 0x2DEDC08
	private void <ShowBeginGuide>b__26_0() { }

	[CompilerGenerated]
	// RVA: 0x2DEDC78 Offset: 0x2DEDC78 VA: 0x2DEDC78
	private void <ShowRewardGuide>b__27_0() { }

	[CompilerGenerated]
	// RVA: 0x2DEDCE8 Offset: 0x2DEDCE8 VA: 0x2DEDCE8
	private void <ShowPayGuide>b__28_0() { }

	[CompilerGenerated]
	// RVA: 0x2DEDD4C Offset: 0x2DEDD4C VA: 0x2DEDD4C
	private void <RefreshPrivilegeArea>b__32_3() { }

	[CompilerGenerated]
	// RVA: 0x2DEDD54 Offset: 0x2DEDD54 VA: 0x2DEDD54
	private void <RefreshPrivilegeArea>b__32_4() { }

	[CompilerGenerated]
	// RVA: 0x2DEDD5C Offset: 0x2DEDD5C VA: 0x2DEDD5C
	private void <RefreshPrivilegeArea>b__32_0() { }

	[CompilerGenerated]
	// RVA: 0x2DEDD64 Offset: 0x2DEDD64 VA: 0x2DEDD64
	private void <RefreshPrivilegeArea>b__32_1() { }

	[CompilerGenerated]
	// RVA: 0x2DEDD6C Offset: 0x2DEDD6C VA: 0x2DEDD6C
	private void <RefreshPrivilegeArea>b__32_2() { }

	[CompilerGenerated]
	// RVA: 0x2DEDD74 Offset: 0x2DEDD74 VA: 0x2DEDD74
	private bool <ShowActiveEffect>b__37_0() { }

	// RVA: 0x2DEDDE0 Offset: 0x2DEDDE0 VA: 0x2DEDDE0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2DEDDE8 Offset: 0x2DEDDE8 VA: 0x2DEDDE8
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2DEDDF0 Offset: 0x2DEDDF0 VA: 0x2DEDDF0
	public bool <>iFixBaseProxy_OverwriteBackButtonLogic() { }

	// RVA: 0x2DEDDF8 Offset: 0x2DEDDF8 VA: 0x2DEDDF8
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x2DEDE00 Offset: 0x2DEDE00 VA: 0x2DEDE00
	public void <>iFixBaseProxy_OnHelpButtonClick() { }

	// RVA: 0x2DEDE08 Offset: 0x2DEDE08 VA: 0x2DEDE08
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x2DEDE10 Offset: 0x2DEDE10 VA: 0x2DEDE10
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass51_0 // TypeDefIndex: 19881
{

	// Fields
	public UIBooyahPassPayPrivilegeController <>4__this; // 0x10
	public Vector3 itemScale; // 0x18

	// Methods

	// RVA: 0x2DED510 Offset: 0x2DED510 VA: 0x2DED510
	public void .ctor() { }

	// RVA: 0x2DEDE18 Offset: 0x2DEDE18 VA: 0x2DEDE18
	internal UITable2.IUITable2Item <InitBPRewardItemTemplate>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass55_0 // TypeDefIndex: 19882
{

	// Fields
	public UIBooyahPassUnlockedSharePopupWndController popup; // 0x10
	public UIBooyahPassPrivilegeWndController ctrl; // 0x18

	// Methods

	// RVA: 0x2DEDF00 Offset: 0x2DEDF00 VA: 0x2DEDF00
	public void .ctor() { }

	// RVA: 0x2DEDF08 Offset: 0x2DEDF08 VA: 0x2DEDF08
	internal bool <BooyahPassPurchasedCoroutine>b__0() { }

	// RVA: 0x2DEDF74 Offset: 0x2DEDF74 VA: 0x2DEDF74
	internal bool <BooyahPassPurchasedCoroutine>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <BooyahPassPurchasedCoroutine>d__55 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 19883
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIBooyahPassPayPrivilegeController <>4__this; // 0x20
	public bool isPremiumPlus; // 0x28
	private UIBooyahPassPayPrivilegeController.<>c__DisplayClass55_0 <>8__1; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2DED7CC Offset: 0x2DED7CC VA: 0x2DED7CC
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2DEDFE0 Offset: 0x2DEDFE0 VA: 0x2DEDFE0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2DEDFE4 Offset: 0x2DEDFE4 VA: 0x2DEDFE4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2DEE7C4 Offset: 0x2DEE7C4 VA: 0x2DEE7C4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2DEE7CC Offset: 0x2DEE7CC VA: 0x2DEE7CC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2DEE80C Offset: 0x2DEE80C VA: 0x2DEE80C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ShowActiveEffect>d__37 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 19884
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIBooyahPassPayPrivilegeController <>4__this; // 0x20
	public Vector3 posFrom; // 0x28
	private bool <showTrailVFX>5__2; // 0x34
	private GameObject <PremiunTrailVFX>5__3; // 0x38
	private GameObject <PremiunTrailPlusVFX>5__4; // 0x40

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2DEBBEC Offset: 0x2DEBBEC VA: 0x2DEBBEC
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2DEE814 Offset: 0x2DEE814 VA: 0x2DEE814 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2DEE818 Offset: 0x2DEE818 VA: 0x2DEE818 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2DEEEBC Offset: 0x2DEEEBC VA: 0x2DEEEBC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2DEEEC4 Offset: 0x2DEEEC4 VA: 0x2DEEEC4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2DEEF04 Offset: 0x2DEEF04 VA: 0x2DEEF04 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
