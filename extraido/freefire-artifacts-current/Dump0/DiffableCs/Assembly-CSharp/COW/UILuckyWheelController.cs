// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILuckyWheelController : UINavigationController, IUIModelDataChangeObserver, IEasyList // TypeDefIndex: 22669
{

	// Fields
	public const uint CDNSUBTYPETITLE = 1;
	public const uint CDNSUBTYPEBG = 2;
	public const uint CDNSUBTYPESHARETITLE = 3;
	public const uint CDNSUBTYPELOBBYCDNICON = 22;
	private UILuckyWheelView m_View; // 0x128
	private UIModelLuckyWheel m_Model; // 0x130
	private UIModelCDNAd m_CDNModel; // 0x138
	private UICountDownController m_CountDownCtrl; // 0x140
	private List<Transform> m_AwardContainerList; // 0x148
	private List<UILuckWheelRewardPoolItemController> m_RewardPoolItemControllerList; // 0x150
	private List<UILuckyWheelItemController> m_WheelItemControllerList; // 0x158
	private List<GameObject> m_GlowObjList; // 0x160
	public bool NeedResetWheel; // 0x168
	private bool m_IsRefreshing; // 0x169
	private bool m_IsInPreview; // 0x16A
	private uint m_DrawBtnDelayCall; // 0x16C
	private uint m_RefreshBtnDelayCall; // 0x170
	private uint m_RefreshRewardPoolDiscountDelayCall; // 0x174
	private Coroutine m_RefreshCoroutine; // 0x178
	private GameObject m_CommonLoadingGO; // 0x180
	private bool m_DescReady; // 0x188
	private bool m_InfoReady; // 0x189
	private bool m_ContentLoaded; // 0x18A
	private UILuckyWheelController.RateCurve m_Curve; // 0x190
	private List<UILuckyWheelController.RewardIdx> m_RewardIdxList; // 0x198
	private int m_CurRewardIdx; // 0x1A0
	private int m_IterationCounter; // 0x1A4
	private uint m_CircleDC; // 0x1A8
	private const int FAKE_CIRCLE_CNT = 2;
	private const int TURNTABLE_REWARD_CNT = 8;
	private const float GET_REWARD_SHOW_SECOND = 1;
	private const float FAST_ROUND_CD_SECOND = 0.05;

	// Methods

	// RVA: 0x3C06D34 Offset: 0x3C06D34 VA: 0x3C06D34
	public static ResourceID GetResourceID() { }

	// RVA: 0x3C06DE0 Offset: 0x3C06DE0 VA: 0x3C06DE0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3C0868C Offset: 0x3C0868C VA: 0x3C0868C Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x3C08E1C Offset: 0x3C08E1C VA: 0x3C08E1C Slot: 71
	protected override bool NeedWaitDataReady() { }

	// RVA: 0x3C08E7C Offset: 0x3C08E7C VA: 0x3C08E7C Slot: 64
	protected override void OnWaitDataReady() { }

	// RVA: 0x3C090BC Offset: 0x3C090BC VA: 0x3C090BC Slot: 67
	protected override void OnOnDataReady() { }

	// RVA: 0x3C0929C Offset: 0x3C0929C VA: 0x3C0929C Slot: 58
	public override void OnNavigationClosed() { }

	// RVA: 0x3C09368 Offset: 0x3C09368 VA: 0x3C09368 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3C0949C Offset: 0x3C0949C VA: 0x3C0949C
	private void ProcessAnimEvt(string data) { }

	// RVA: 0x3C07D64 Offset: 0x3C07D64 VA: 0x3C07D64
	private void SetCDNTitle() { }

	// RVA: 0x3C07B64 Offset: 0x3C07B64 VA: 0x3C07B64
	private void SetBGCDN() { }

	// RVA: 0x3C08BD8 Offset: 0x3C08BD8 VA: 0x3C08BD8
	private void RefreshUI() { }

	// RVA: 0x3C0A854 Offset: 0x3C0A854 VA: 0x3C0A854
	private void RefreshRefreshBtnState() { }

	// RVA: 0x3C09BF8 Offset: 0x3C09BF8 VA: 0x3C09BF8
	private void SetFinishedLuckyWheelView() { }

	// RVA: 0x3C0A710 Offset: 0x3C0A710 VA: 0x3C0A710
	private void RefreshPreviewRewardPoolItem() { }

	// RVA: 0x3C0A2F0 Offset: 0x3C0A2F0 VA: 0x3C0A2F0
	private void RefreshCurrentDiscount() { }

	// RVA: 0x3C0AD40 Offset: 0x3C0AD40 VA: 0x3C0AD40
	private void RefreshDiscountAfterDraw() { }

	// RVA: 0x3C0B0C0 Offset: 0x3C0B0C0 VA: 0x3C0B0C0
	private void ShowRewardPoolDiscount() { }

	// RVA: 0x3C07100 Offset: 0x3C07100 VA: 0x3C07100
	private void InitView() { }

	// RVA: 0x3C08940 Offset: 0x3C08940 VA: 0x3C08940
	private void ResetVfx() { }

	// RVA: 0x3C08A5C Offset: 0x3C08A5C VA: 0x3C08A5C
	private void ResetRewardPoolItemVfx() { }

	// RVA: 0x3C071F8 Offset: 0x3C071F8 VA: 0x3C071F8
	private void AddEventDelegate() { }

	// RVA: 0x3C0B1D0 Offset: 0x3C0B1D0 VA: 0x3C0B1D0
	private void SkipAnimation() { }

	// RVA: 0x3C0744C Offset: 0x3C0744C VA: 0x3C0744C
	private void InitAwardContainer() { }

	// RVA: 0x3C078E0 Offset: 0x3C078E0 VA: 0x3C078E0
	private void InitItemControllers() { }

	// RVA: 0x3C07FE0 Offset: 0x3C07FE0 VA: 0x3C07FE0
	private void InitGlowObjects() { }

	// RVA: 0x3C084AC Offset: 0x3C084AC VA: 0x3C084AC
	private void InitRewardPoolItemControllers() { }

	// RVA: 0x3C0B59C Offset: 0x3C0B59C VA: 0x3C0B59C Slot: 76
	protected override void OnHelpButtonClick() { }

	// RVA: 0x3C09E8C Offset: 0x3C09E8C VA: 0x3C09E8C
	private void RefreshDrawBtnState() { }

	// RVA: 0x3C0AA14 Offset: 0x3C0AA14 VA: 0x3C0AA14
	private void RefreshRightPanelVfx() { }

	// RVA: 0x3C09FDC Offset: 0x3C09FDC VA: 0x3C09FDC
	private void RefreshRewardPoolBtnState() { }

	// RVA: 0x3C0B6C0 Offset: 0x3C0B6C0 VA: 0x3C0B6C0
	private void RefreshViewAfterBuyItem() { }

	// RVA: 0x3C096D0 Offset: 0x3C096D0 VA: 0x3C096D0
	private void RefreshRewardPoolItem(bool needRefreshAnim = false) { }

	// RVA: 0x3C098C8 Offset: 0x3C098C8 VA: 0x3C098C8
	private void RefreshWheelItem() { }

	// RVA: 0x3C0BB60 Offset: 0x3C0BB60 VA: 0x3C0BB60
	private void OnDrawBtnClick() { }

	// RVA: 0x3C0BEF8 Offset: 0x3C0BEF8 VA: 0x3C0BEF8
	private void OnRewardPoolBtnClick() { }

	// RVA: 0x3C0BCD8 Offset: 0x3C0BCD8 VA: 0x3C0BCD8
	private void OnRewardPoolPreviewCloseBtnClick() { }

	// RVA: 0x3C0C000 Offset: 0x3C0C000 VA: 0x3C0C000
	private void OnPrperbilityClick() { }

	// RVA: 0x3C0C118 Offset: 0x3C0C118 VA: 0x3C0C118
	private void OnRefreshRewardPoolBtnClick() { }

	// RVA: 0x3C0C86C Offset: 0x3C0C86C VA: 0x3C0C86C
	private void SetNoNeedConfirmRefreshRewardPool(bool flag) { }

	// RVA: 0x3C0C710 Offset: 0x3C0C710 VA: 0x3C0C710
	private void RequestRefreshRewardPool() { }

	// RVA: 0x3C09AC4 Offset: 0x3C09AC4 VA: 0x3C09AC4
	private void PlayResetWheelAnimation() { }

	// RVA: 0x3BFF4F0 Offset: 0x3BFF4F0 VA: 0x3BFF4F0
	public void PlayDrawBntHintAnimaation() { }

	// RVA: 0x3C0B434 Offset: 0x3C0B434 VA: 0x3C0B434
	private void ShowResult() { }

	// RVA: 0x3C0CB78 Offset: 0x3C0CB78 VA: 0x3C0CB78
	private void PlayShowDiscountVfx() { }

	// RVA: 0x3C0CA60 Offset: 0x3C0CA60 VA: 0x3C0CA60
	private void PlayDrawResultAnimation() { }

	// RVA: 0x3C0CCFC Offset: 0x3C0CCFC VA: 0x3C0CCFC
	private void PlayRefreshRewardPoolVfx() { }

	// RVA: 0x3C0CE14 Offset: 0x3C0CE14 VA: 0x3C0CE14
	private void RefreshTime() { }

	// RVA: 0x3C0D0C8 Offset: 0x3C0D0C8 VA: 0x3C0D0C8
	public void SetCurrentDiscountLabel(CSLuckyWheelDiscountDesc discount) { }

	[IteratorStateMachine]
	// RVA: 0x3C0D2D4 Offset: 0x3C0D2D4 VA: 0x3C0D2D4
	private IEnumerator IERefreshRewardPool() { }

	// RVA: 0x3C08CA0 Offset: 0x3C08CA0 VA: 0x3C08CA0
	private void ResetAnimation() { }

	// RVA: 0x3C0D3B0 Offset: 0x3C0D3B0 VA: 0x3C0D3B0 Slot: 79
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x3C0D490 Offset: 0x3C0D490 VA: 0x3C0D490 Slot: 80
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x3C0D500 Offset: 0x3C0D500 VA: 0x3C0D500 Slot: 77
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3C0DA34 Offset: 0x3C0DA34 VA: 0x3C0DA34 Slot: 78
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3C0D92C Offset: 0x3C0D92C VA: 0x3C0D92C
	public void Circle(uint id) { }

	// RVA: 0x3C088B8 Offset: 0x3C088B8 VA: 0x3C088B8
	private void EnableInterfaceMask(bool v) { }

	// RVA: 0x3C0E1B8 Offset: 0x3C0E1B8 VA: 0x3C0E1B8
	private void SetOutstand(int idx, UILuckyWheelItemController.ViewStage stage) { }

	// RVA: 0x3C0C8DC Offset: 0x3C0C8DC VA: 0x3C0C8DC
	private void ResetGlowItem() { }

	// RVA: 0x3C0DE78 Offset: 0x3C0DE78 VA: 0x3C0DE78
	private void DoCircle() { }

	// RVA: 0x3C0E588 Offset: 0x3C0E588 VA: 0x3C0E588
	private float RateSample(int curIterationCounter) { }

	// RVA: 0x3C0E7A0 Offset: 0x3C0E7A0 VA: 0x3C0E7A0
	private float RateCelling(float rate) { }

	// RVA: 0x3C0E6B4 Offset: 0x3C0E6B4 VA: 0x3C0E6B4
	private bool IsInFirstCircle(int curIdx) { }

	// RVA: 0x3C0E39C Offset: 0x3C0E39C VA: 0x3C0E39C
	private UILuckyWheelController.CircleStage GetCircleStage(int curIterationCounter) { }

	// RVA: 0x3C0E868 Offset: 0x3C0E868 VA: 0x3C0E868
	private int RandomFindIdx(uint id) { }

	// RVA: 0x3C0B238 Offset: 0x3C0B238 VA: 0x3C0B238
	private void Reset() { }

	// RVA: 0x3C0DB3C Offset: 0x3C0DB3C VA: 0x3C0DB3C
	private void GenRewardIndexList(uint id) { }

	// RVA: 0x3C0DD90 Offset: 0x3C0DD90 VA: 0x3C0DD90
	private void BuildFirstLapRateCurve() { }

	// RVA: 0x3C0EC58 Offset: 0x3C0EC58 VA: 0x3C0EC58
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3C0EEA8 Offset: 0x3C0EEA8 VA: 0x3C0EEA8
	private void <SetCDNTitle>b__32_0() { }

	[CompilerGenerated]
	// RVA: 0x3C0EED4 Offset: 0x3C0EED4 VA: 0x3C0EED4
	private void <OnDrawBtnClick>b__57_0() { }

	[CompilerGenerated]
	// RVA: 0x3C0EED8 Offset: 0x3C0EED8 VA: 0x3C0EED8
	private void <RequestRefreshRewardPool>b__63_0() { }

	// RVA: 0x3C0EF1C Offset: 0x3C0EF1C VA: 0x3C0EF1C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3C0EF24 Offset: 0x3C0EF24 VA: 0x3C0EF24
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x3C0EF2C Offset: 0x3C0EF2C VA: 0x3C0EF2C
	public bool <>iFixBaseProxy_NeedWaitDataReady() { }

	// RVA: 0x3C0EF34 Offset: 0x3C0EF34 VA: 0x3C0EF34
	public void <>iFixBaseProxy_OnWaitDataReady() { }

	// RVA: 0x3C0EF3C Offset: 0x3C0EF3C VA: 0x3C0EF3C
	public void <>iFixBaseProxy_OnOnDataReady() { }

	// RVA: 0x3C0EF44 Offset: 0x3C0EF44 VA: 0x3C0EF44
	public void <>iFixBaseProxy_OnNavigationClosed() { }

	// RVA: 0x3C0EF4C Offset: 0x3C0EF4C VA: 0x3C0EF4C
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x3C0EF54 Offset: 0x3C0EF54 VA: 0x3C0EF54
	public void <>iFixBaseProxy_OnHelpButtonClick() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum CircleStage // TypeDefIndex: 22664
{

	// Fields
	public int value__; // 0x0
	public const UILuckyWheelController.CircleStage NORMAL_RUNNING = 0;
	public const UILuckyWheelController.CircleStage GET_REWARD = 1;
	public const UILuckyWheelController.CircleStage END = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class RewardIdx // TypeDefIndex: 22665
{

	// Fields
	public int idx; // 0x10
	public int iterationIdx; // 0x14

	// Methods

	// RVA: 0x3C0EC50 Offset: 0x3C0EC50 VA: 0x3C0EC50
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class RateCurve // TypeDefIndex: 22666
{

	// Fields
	public float a; // 0x10
	public int powers; // 0x14
	public float endY; // 0x18

	// Methods

	// RVA: 0x3C0EE94 Offset: 0x3C0EE94 VA: 0x3C0EE94
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass61_0 // TypeDefIndex: 22667
{

	// Fields
	public UILuckyWheelController <>4__this; // 0x10
	public UISecondConfirmContoller secondConfirmCtrl; // 0x18

	// Methods

	// RVA: 0x3C0C708 Offset: 0x3C0C708 VA: 0x3C0C708
	public void .ctor() { }

	// RVA: 0x3C0EF5C Offset: 0x3C0EF5C VA: 0x3C0EF5C
	internal void <OnRefreshRewardPoolBtnClick>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <IERefreshRewardPool>d__72 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22668
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UILuckyWheelController <>4__this; // 0x20
	private List<CSLuckyWheelShopItemDesc> <currentRewardList>5__2; // 0x28
	private int <i>5__3; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3C0D384 Offset: 0x3C0D384 VA: 0x3C0D384
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3C0EF94 Offset: 0x3C0EF94 VA: 0x3C0EF94 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3C0EF98 Offset: 0x3C0EF98 VA: 0x3C0EF98 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3C0F244 Offset: 0x3C0F244 VA: 0x3C0F244 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3C0F24C Offset: 0x3C0F24C VA: 0x3C0F24C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3C0F28C Offset: 0x3C0F28C VA: 0x3C0F28C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
