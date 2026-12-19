// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIGachaLimitChestContentController : UIGachaContentBase, ILuckySpinContent // TypeDefIndex: 20711
{

	// Fields
	private static UIGachaLimitChestContentController.eUIGachaLimitChestState m_curState; // 0x0
	private UIGachaLimitChestContentView m_View; // 0x138
	private bool m_bIsFilledItemRenderer; // 0x140
	private UIGachaLimitChestSelectRewardItemController[] m_SelectableItemRenderers; // 0x148
	private UIGachaLimitChestItemController[] m_itemRenderers; // 0x150
	private int m_nFirstSelectIndex; // 0x158
	private uint m_uFirstSelectID; // 0x15C
	private int m_nSecondSelectIndex; // 0x160
	private uint m_uSecondSelectID; // 0x164
	private uint m_LastGachaId; // 0x168
	private float m_fLoadingEndEffectTimer; // 0x16C
	private float m_fLoadingEndEffectAllTimer; // 0x170
	private GameObject m_PageStartEffect; // 0x178
	private GameObject m_BoxEffectGo; // 0x180
	private Animator m_BoxEffectAnimator; // 0x188
	private float m_fShowSelectEffectTimer; // 0x190
	private float m_fShowSelectEffectAllTimer; // 0x194
	private float m_fShowIdleTimer; // 0x198
	private float m_fAniCloseItemDescTimer; // 0x19C
	private string m_strDescKey; // 0x1A0
	private bool m_bIsShowedSecondSelectPage; // 0x1A8
	private GameObject m_audioSelectAni; // 0x1B0
	private GameObject m_audioShowAni; // 0x1B8
	private bool m_bIsSplashLock; // 0x1C0
	private string m_strRules1PriceKey; // 0x1C8
	private string m_strRules2PriceKey; // 0x1D0
	private string m_strRules3PriceKey; // 0x1D8
	private float m_fShowItemComeOutTimer; // 0x1E0
	private float m_fShowItemComeOutAllTimer; // 0x1E4
	private uint m_unGachaLoadingTarID; // 0x1E8
	private int m_nGachaLoadingTarIndex; // 0x1EC
	private int m_nGachaLoadingResIndex; // 0x1F0
	private List<int> m_gachaLoadingIndexs; // 0x1F8
	private float m_fGachaLoadingAllTimer; // 0x200
	private float m_fGachaLoadingTimer; // 0x204
	private float m_fGachaLoadingStartVelocity; // 0x208
	private float m_fGachaLoadAddVelocity; // 0x20C
	private int m_nGachaLimitLoadingStartIndex; // 0x210
	private int m_nLastIndex; // 0x214
	public float[] testTimer; // 0x218
	public float[] testStartVelocity; // 0x220

	// Properties
	public static UIGachaLimitChestContentController.eUIGachaLimitChestState CurState { get; }

	// Methods

	// RVA: 0x31E879C Offset: 0x31E879C VA: 0x31E879C
	public static UIGachaLimitChestContentController.eUIGachaLimitChestState get_CurState() { }

	// RVA: 0x31E8824 Offset: 0x31E8824 VA: 0x31E8824 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x31E88A4 Offset: 0x31E88A4 VA: 0x31E88A4
	public void ClearRecordLastGachaID() { }

	// RVA: 0x31E890C Offset: 0x31E890C VA: 0x31E890C Slot: 68
	public override void OnShowContent() { }

	// RVA: 0x31E9F8C Offset: 0x31E9F8C VA: 0x31E9F8C
	private void RefreshCountDownLabel() { }

	// RVA: 0x31EA244 Offset: 0x31EA244 VA: 0x31EA244 Slot: 67
	public override void OnHideContent() { }

	// RVA: 0x31EA2B0 Offset: 0x31EA2B0 VA: 0x31EA2B0
	private void FillItemRenderer() { }

	// RVA: 0x31EA974 Offset: 0x31EA974 VA: 0x31EA974 Slot: 78
	public override UIWidget GetPreviewSceneBorder(uint gachaID) { }

	// RVA: 0x31EAA28 Offset: 0x31EAA28 VA: 0x31EAA28 Slot: 79
	public override FrontendPreviewType GetFrontendPreviewType(uint gachaID) { }

	// RVA: 0x31E9DA8 Offset: 0x31E9DA8 VA: 0x31E9DA8
	private void OnRewardToggleChanged() { }

	// RVA: 0x31EAAB0 Offset: 0x31EAAB0 VA: 0x31EAAB0
	private void PlayerLightningEffect() { }

	// RVA: 0x31EAC6C Offset: 0x31EAC6C VA: 0x31EAC6C
	private void OnClickNextBtn() { }

	// RVA: 0x31EACEC Offset: 0x31EACEC VA: 0x31EACEC
	private void OnClickSelectConfirmBtn() { }

	// RVA: 0x31EAF28 Offset: 0x31EAF28 VA: 0x31EAF28
	private void OnClickSelectReward(int index) { }

	// RVA: 0x31EA69C Offset: 0x31EA69C VA: 0x31EA69C
	private Transform GetSelectNodeByIndex(int index) { }

	// RVA: 0x31EA808 Offset: 0x31EA808 VA: 0x31EA808
	private Transform GetItemRendererNodeByIndex(int index) { }

	// RVA: 0x31EB280 Offset: 0x31EB280 VA: 0x31EB280
	public void SetItemPreview(BaseItemInfo info, bool needSkipAnim = false) { }

	// RVA: 0x31EB430 Offset: 0x31EB430 VA: 0x31EB430 Slot: 59
	protected override void InitGachaContentBuyBtn() { }

	// RVA: 0x31EB54C Offset: 0x31EB54C VA: 0x31EB54C
	private void RefreshShowItemPage(bool isShowItemPreview = true, bool isClickShowItem = true, bool needSkipAnim = false) { }

	// RVA: 0x31EBBB0 Offset: 0x31EBBB0 VA: 0x31EBBB0
	private void CloseItemRendererLightningEffect() { }

	// RVA: 0x31EBCC0 Offset: 0x31EBCC0 VA: 0x31EBCC0 Slot: 60
	protected override void OnRefreshUIView() { }

	// RVA: 0x31EC724 Offset: 0x31EC724 VA: 0x31EC724
	private void StateUpdate() { }

	// RVA: 0x31E8A18 Offset: 0x31E8A18 VA: 0x31E8A18
	private void SwitchState(UIGachaLimitChestContentController.eUIGachaLimitChestState state, bool isClickShowItem = true, bool needSkipAnim = false) { }

	// RVA: 0x31E9E68 Offset: 0x31E9E68 VA: 0x31E9E68
	private void CheckShowPrimeAccess() { }

	// RVA: 0x31EE39C Offset: 0x31EE39C VA: 0x31EE39C Slot: 88
	public override Transform GetPrimeCountDownPos() { }

	// RVA: 0x31EE404 Offset: 0x31EE404 VA: 0x31EE404 Slot: 89
	public override Transform GetNoPrimeTipsTrans() { }

	// RVA: 0x31EC338 Offset: 0x31EC338 VA: 0x31EC338
	private void RefreshPrimeShowState() { }

	// RVA: 0x31ED538 Offset: 0x31ED538 VA: 0x31ED538
	private void RefreshBuyNodeShowState(bool show) { }

	// RVA: 0x31EE46C Offset: 0x31EE46C VA: 0x31EE46C
	private void Update() { }

	// RVA: 0x31ED294 Offset: 0x31ED294 VA: 0x31ED294
	private void SetProbabilityAcitive(bool b) { }

	// RVA: 0x31EBF54 Offset: 0x31EBF54 VA: 0x31EBF54
	private void SetPageStartEffectState(bool show) { }

	// RVA: 0x31EBE14 Offset: 0x31EBE14 VA: 0x31EBE14
	private void SetBoxEffectState(bool show) { }

	// RVA: 0x31ED0C8 Offset: 0x31ED0C8 VA: 0x31ED0C8
	private Animator GetBoxEffectAnimator(bool ensureCreate = true) { }

	// RVA: 0x31EB900 Offset: 0x31EB900 VA: 0x31EB900
	private void OnClickShowItemRenderer(int index, bool needSkipAnim = false) { }

	// RVA: 0x31EC148 Offset: 0x31EC148 VA: 0x31EC148
	private void RefreshTitleCDN() { }

	// RVA: 0x31EB718 Offset: 0x31EB718 VA: 0x31EB718
	private void RefreshShowItemRenderer() { }

	// RVA: 0x31ED7EC Offset: 0x31ED7EC VA: 0x31ED7EC
	private void RefreshSelectRewardPage(UIGachaLimitChestContentController.eUIGachaLimitChestPageNum num, bool isClickItem = true) { }

	// RVA: 0x31EEC84 Offset: 0x31EEC84 VA: 0x31EEC84 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x31EF230 Offset: 0x31EF230 VA: 0x31EF230 Slot: 76
	public override void OnSplashCDNOpen() { }

	// RVA: 0x31EF2D0 Offset: 0x31EF2D0 VA: 0x31EF2D0 Slot: 77
	public override void OnSplashCDNClose() { }

	// RVA: 0x31EF3AC Offset: 0x31EF3AC VA: 0x31EF3AC Slot: 75
	public override void OnFullScreenAnimOver() { }

	// RVA: 0x31EF4C0 Offset: 0x31EF4C0 VA: 0x31EF4C0 Slot: 74
	public override void OnSkipFullScreenAnim() { }

	[IteratorStateMachine]
	// RVA: 0x31EF5D4 Offset: 0x31EF5D4 VA: 0x31EF5D4
	private IEnumerator OnRewardPopUpCloseNextFrame() { }

	// RVA: 0x31EF6B0 Offset: 0x31EF6B0 VA: 0x31EF6B0
	private void OnRewardPopWndClose() { }

	// RVA: 0x31EF74C Offset: 0x31EF74C VA: 0x31EF74C
	private void OnRareProbabilityClick() { }

	// RVA: 0x31EF7A8 Offset: 0x31EF7A8 VA: 0x31EF7A8
	private void ShowRareProbabilityTips(object[] param) { }

	// RVA: 0x31EFFA0 Offset: 0x31EFFA0 VA: 0x31EFFA0
	private void OnClickToggle2(UIToggleButton button) { }

	// RVA: 0x31F007C Offset: 0x31F007C VA: 0x31F007C
	private void OnClickToggle1(UIToggleButton button) { }

	// RVA: 0x31F0158 Offset: 0x31F0158 VA: 0x31F0158
	private void RefreshPreviewScene() { }

	// RVA: 0x31F0214 Offset: 0x31F0214 VA: 0x31F0214 Slot: 63
	public override void InitShowOptionalDownloadInfo(List<ResourceID> resList) { }

	// RVA: 0x31F04C4 Offset: 0x31F04C4 VA: 0x31F04C4
	private void StartShowItemLoadingEffectAni() { }

	// RVA: 0x31F05B8 Offset: 0x31F05B8 VA: 0x31F05B8
	public static ResourceID GetResourceID() { }

	// RVA: 0x31F0664 Offset: 0x31F0664 VA: 0x31F0664 Slot: 71
	public override void OnPurchaseResult(bool isSuccess) { }

	// RVA: 0x31EDC48 Offset: 0x31EDC48 VA: 0x31EDC48
	private void SetShowRewardSelectIndex(int index) { }

	// RVA: 0x31ED2F8 Offset: 0x31ED2F8 VA: 0x31ED2F8
	private void ExitGachaLoadingState() { }

	// RVA: 0x31EDDB8 Offset: 0x31EDDB8 VA: 0x31EDDB8
	private void EnterGachaLoadingState() { }

	// RVA: 0x31ECBC4 Offset: 0x31ECBC4 VA: 0x31ECBC4
	private void UpdateGachaLoadingState() { }

	// RVA: 0x31F0960 Offset: 0x31F0960 VA: 0x31F0960
	private void RefreshShowItemStat() { }

	// RVA: 0x31F0850 Offset: 0x31F0850 VA: 0x31F0850
	private void ShowDrawResult(UIModelGacha.GachaDrawType dType, bool enableAnim = true) { }

	// RVA: 0x31F0CC0 Offset: 0x31F0CC0 VA: 0x31F0CC0 Slot: 73
	public override void OnSkipAnim() { }

	// RVA: 0x31F0E2C Offset: 0x31F0E2C VA: 0x31F0E2C Slot: 82
	public override uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x31F0ED0 Offset: 0x31F0ED0 VA: 0x31F0ED0 Slot: 81
	public override void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x31F1020 Offset: 0x31F1020 VA: 0x31F1020 Slot: 90
	public void RefreshLuckySpinBtn() { }

	// RVA: 0x31F1154 Offset: 0x31F1154 VA: 0x31F1154 Slot: 91
	public void OpenRewardWnd() { }

	// RVA: 0x31F1318 Offset: 0x31F1318 VA: 0x31F1318
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x31F1528 Offset: 0x31F1528 VA: 0x31F1528
	private void <RefreshCountDownLabel>b__22_0() { }

	[CompilerGenerated]
	// RVA: 0x31F15E8 Offset: 0x31F15E8 VA: 0x31F15E8
	private void <RefreshTitleCDN>b__60_0() { }

	// RVA: 0x31F1690 Offset: 0x31F1690 VA: 0x31F1690
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x31F1698 Offset: 0x31F1698 VA: 0x31F1698
	public void <>iFixBaseProxy_OnShowContent() { }

	// RVA: 0x31F16A0 Offset: 0x31F16A0 VA: 0x31F16A0
	public void <>iFixBaseProxy_OnHideContent() { }

	// RVA: 0x31F16A8 Offset: 0x31F16A8 VA: 0x31F16A8
	public UIWidget <>iFixBaseProxy_GetPreviewSceneBorder(uint P0) { }

	// RVA: 0x31F16B0 Offset: 0x31F16B0 VA: 0x31F16B0
	public FrontendPreviewType <>iFixBaseProxy_GetFrontendPreviewType(uint P0) { }

	// RVA: 0x31F16B8 Offset: 0x31F16B8 VA: 0x31F16B8
	public Transform <>iFixBaseProxy_GetPrimeCountDownPos() { }

	// RVA: 0x31F16C0 Offset: 0x31F16C0 VA: 0x31F16C0
	public Transform <>iFixBaseProxy_GetNoPrimeTipsTrans() { }

	// RVA: 0x31F16C8 Offset: 0x31F16C8 VA: 0x31F16C8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x31F16D0 Offset: 0x31F16D0 VA: 0x31F16D0
	public void <>iFixBaseProxy_OnSplashCDNOpen() { }

	// RVA: 0x31F16D8 Offset: 0x31F16D8 VA: 0x31F16D8
	public void <>iFixBaseProxy_OnSplashCDNClose() { }

	// RVA: 0x31F16E0 Offset: 0x31F16E0 VA: 0x31F16E0
	public void <>iFixBaseProxy_OnFullScreenAnimOver() { }

	// RVA: 0x31F16E8 Offset: 0x31F16E8 VA: 0x31F16E8
	public void <>iFixBaseProxy_OnSkipFullScreenAnim() { }

	// RVA: 0x31F16F0 Offset: 0x31F16F0 VA: 0x31F16F0
	public void <>iFixBaseProxy_InitShowOptionalDownloadInfo(List<ResourceID> P0) { }

	// RVA: 0x31F16F8 Offset: 0x31F16F8 VA: 0x31F16F8
	public void <>iFixBaseProxy_OnPurchaseResult(bool P0) { }

	// RVA: 0x31F1700 Offset: 0x31F1700 VA: 0x31F1700
	public void <>iFixBaseProxy_OnSkipAnim() { }

	// RVA: 0x31F1708 Offset: 0x31F1708 VA: 0x31F1708
	public uint <>iFixBaseProxy_GetInterestedPropID(UIBaseModel P0) { }

	// RVA: 0x31F1710 Offset: 0x31F1710 VA: 0x31F1710
	public void <>iFixBaseProxy_OnDataChanged(UIBaseModel P0, uint P1, object[] P2) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum eUIGachaLimitChestState // TypeDefIndex: 20707
{

	// Fields
	public int value__; // 0x0
	public const UIGachaLimitChestContentController.eUIGachaLimitChestState eUIGachaLimitChestState_None = 0;
	public const UIGachaLimitChestContentController.eUIGachaLimitChestState eUIGachaLimitChestState_SelectAni = 1;
	public const UIGachaLimitChestContentController.eUIGachaLimitChestState eUIGachaLimitChestState_SelectPage1 = 2;
	public const UIGachaLimitChestContentController.eUIGachaLimitChestState eUIGachaLimitChestState_SelectPage2 = 3;
	public const UIGachaLimitChestContentController.eUIGachaLimitChestState eUIGachaLimitChestState_ShowItemComeOut = 4;
	public const UIGachaLimitChestContentController.eUIGachaLimitChestState eUIGachaLimitChestState_ShowPrize = 5;
	public const UIGachaLimitChestContentController.eUIGachaLimitChestState eUIGachaLimitChestState_ShowGachaLoading = 6;
	public const UIGachaLimitChestContentController.eUIGachaLimitChestState eUIGachaLimitChestState_ShowEffectIdle = 7;
	public const UIGachaLimitChestContentController.eUIGachaLimitChestState eUIGachaLimitChestState_ShowGachaLoadingEndEffect = 8;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum eUIGachaLimitChestPageNum // TypeDefIndex: 20708
{

	// Fields
	public int value__; // 0x0
	public const UIGachaLimitChestContentController.eUIGachaLimitChestPageNum eUIGachaLimitChestPageNum_1 = 0;
	public const UIGachaLimitChestContentController.eUIGachaLimitChestPageNum eUIGachaLimitChestPageNum_2 = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass79_0 // TypeDefIndex: 20709
{

	// Fields
	public UIGachaLimitChestContentController <>4__this; // 0x10
	public List<ResourceID> resList; // 0x18

	// Methods

	// RVA: 0x31F04BC Offset: 0x31F04BC VA: 0x31F04BC
	public void .ctor() { }

	// RVA: 0x31F1718 Offset: 0x31F1718 VA: 0x31F1718
	internal void <InitShowOptionalDownloadInfo>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <OnRewardPopUpCloseNextFrame>d__69 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20710
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIGachaLimitChestContentController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x31EF684 Offset: 0x31EF684 VA: 0x31EF684
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x31F1904 Offset: 0x31F1904 VA: 0x31F1904 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x31F1908 Offset: 0x31F1908 VA: 0x31F1908 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x31F1A08 Offset: 0x31F1A08 VA: 0x31F1A08 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x31F1A10 Offset: 0x31F1A10 VA: 0x31F1A10 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x31F1A50 Offset: 0x31F1A50 VA: 0x31F1A50 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
