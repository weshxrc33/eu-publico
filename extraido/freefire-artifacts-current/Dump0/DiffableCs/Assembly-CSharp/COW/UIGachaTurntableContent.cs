// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGachaTurntableContent : UIGachaContentBase // TypeDefIndex: 20818
{

	// Fields
	private UIGachaTurntableContentView m_View; // 0x138
	private List<UIGachaTurntableContent.RewardIdx> m_RewardIdxList; // 0x140
	private List<GameObject> m_ItemPosList; // 0x148
	private List<UIGachaTurntableItemController> m_ItemCtrlList; // 0x150
	private List<UIGachaExtraListItemController> m_ExtraList; // 0x158
	private int m_CurRewardIdx; // 0x160
	private int m_IterationCounter; // 0x164
	private uint m_CircleDC; // 0x168
	private bool m_IsSingleCircle; // 0x16C
	private bool m_IsSkip; // 0x16D
	private const int FAKE_CIRCLE_CNT = 3;
	private const int TURNTABLE_REWARD_CNT = 12;
	private const float GET_REWARD_SHOW_SECOND = 1;
	private const float FAST_ROUND_CD_SECOND = 0.05;
	private UICountDownController m_CountDownCtrl; // 0x170
	private UIGachaTurntableContent.RateCurve m_Curve; // 0x178
	private List<UIGachaTurntableContent.PropsUI> m_PropsUIs; // 0x180
	private float m_ItemAnimCheckTime; // 0x188
	private int m_NextItemIndex; // 0x18C
	private bool m_CanPlayItemAnim; // 0x190
	private int m_ItemAnimInterval; // 0x194

	// Properties
	public bool IsSkip { get; set; }

	// Methods

	// RVA: 0x32899A0 Offset: 0x32899A0 VA: 0x32899A0
	public void set_IsSkip(bool value) { }

	// RVA: 0x3289A08 Offset: 0x3289A08 VA: 0x3289A08
	public bool get_IsSkip() { }

	// RVA: 0x3289A68 Offset: 0x3289A68 VA: 0x3289A68
	public static ResourceID GetResourceID() { }

	// RVA: 0x3289B14 Offset: 0x3289B14 VA: 0x3289B14 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x328A9E4 Offset: 0x328A9E4 VA: 0x328A9E4 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x328AA48 Offset: 0x328AA48 VA: 0x328AA48 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x328ACCC Offset: 0x328ACCC VA: 0x328ACCC Slot: 68
	public override void OnShowContent() { }

	// RVA: 0x328AF00 Offset: 0x328AF00 VA: 0x328AF00
	private void Update() { }

	// RVA: 0x328B070 Offset: 0x328B070 VA: 0x328B070
	private void ResetItemAnim() { }

	// RVA: 0x328B234 Offset: 0x328B234 VA: 0x328B234 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x328B2DC Offset: 0x328B2DC VA: 0x328B2DC Slot: 59
	protected override void InitGachaContentBuyBtn() { }

	// RVA: 0x328B3E0 Offset: 0x328B3E0 VA: 0x328B3E0
	private void ProcessAnimEvt(string data) { }

	// RVA: 0x328B580 Offset: 0x328B580 VA: 0x328B580 Slot: 60
	protected override void OnRefreshUIView() { }

	// RVA: 0x328ADC4 Offset: 0x328ADC4 VA: 0x328ADC4
	private void CheckCanShowPrimeAccess() { }

	// RVA: 0x328C7D8 Offset: 0x328C7D8 VA: 0x328C7D8 Slot: 88
	public override Transform GetPrimeCountDownPos() { }

	// RVA: 0x328C840 Offset: 0x328C840 VA: 0x328C840 Slot: 89
	public override Transform GetNoPrimeTipsTrans() { }

	// RVA: 0x328C400 Offset: 0x328C400 VA: 0x328C400
	private void RefreshPrimeShowState() { }

	// RVA: 0x328BD20 Offset: 0x328BD20 VA: 0x328BD20
	private void RefreshCountDownLabel() { }

	// RVA: 0x328C8A8 Offset: 0x328C8A8 VA: 0x328C8A8 Slot: 71
	public override void OnPurchaseResult(bool isSuccess) { }

	// RVA: 0x328CAD0 Offset: 0x328CAD0 VA: 0x328CAD0 Slot: 78
	public override UIWidget GetPreviewSceneBorder(uint gachaID) { }

	// RVA: 0x328CB40 Offset: 0x328CB40 VA: 0x328CB40 Slot: 73
	public override void OnSkipAnim() { }

	// RVA: 0x328C9EC Offset: 0x328C9EC VA: 0x328C9EC
	public void Circle(GachaResultInfo info) { }

	// RVA: 0x328A1E0 Offset: 0x328A1E0 VA: 0x328A1E0
	private void AssembleTurntable() { }

	// RVA: 0x328D794 Offset: 0x328D794 VA: 0x328D794
	private void ShowExtraPreviewWnd(UiGachaOpenextrapreviewwndContext ctx) { }

	// RVA: 0x328C02C Offset: 0x328C02C VA: 0x328C02C
	private void RefreshExtraRewardList(uint chestID) { }

	// RVA: 0x328D06C Offset: 0x328D06C VA: 0x328D06C
	private void GenRewardIndexList(GachaResultInfo info) { }

	// RVA: 0x328D950 Offset: 0x328D950 VA: 0x328D950
	private int RandomFindIdx(ExchangedAward award) { }

	// RVA: 0x328D340 Offset: 0x328D340 VA: 0x328D340
	private void BuildFirstLapRateCurve() { }

	// RVA: 0x328DCB4 Offset: 0x328DCB4 VA: 0x328DCB4
	private float RateSample(int curIterationCounter) { }

	// RVA: 0x328DECC Offset: 0x328DECC VA: 0x328DECC
	private float RateCelling(float rate) { }

	// RVA: 0x328D544 Offset: 0x328D544 VA: 0x328D544
	private void DoCircle() { }

	// RVA: 0x328E140 Offset: 0x328E140 VA: 0x328E140
	private void SetOutstand(int idx, UIGachaTurntableItemController.ViewStage stage) { }

	// RVA: 0x328DF54 Offset: 0x328DF54 VA: 0x328DF54
	private UIGachaTurntableContent.CircleStage GetCircleStage(int curIterationCounter) { }

	// RVA: 0x328CE64 Offset: 0x328CE64 VA: 0x328CE64
	private void Reset() { }

	// RVA: 0x328E334 Offset: 0x328E334 VA: 0x328E334
	private void ShowResultView() { }

	// RVA: 0x328CC74 Offset: 0x328CC74 VA: 0x328CC74
	private void ShowDrawResult(UIModelGacha.GachaDrawType dType, bool enableAnim = true) { }

	// RVA: 0x328E48C Offset: 0x328E48C VA: 0x328E48C
	private void OnHatchingDoorClick() { }

	// RVA: 0x328E988 Offset: 0x328E988 VA: 0x328E988
	private void OnRareProbabilityClick() { }

	// RVA: 0x328E9FC Offset: 0x328E9FC VA: 0x328E9FC
	private void ShowRareProbabilityTips(object[] param) { }

	// RVA: 0x328D410 Offset: 0x328D410 VA: 0x328D410
	private void EnableInterfaceMask(bool v) { }

	// RVA: 0x328DDE0 Offset: 0x328DDE0 VA: 0x328DDE0
	private bool IsInFirstCircle(int curIdx) { }

	// RVA: 0x328B4A0 Offset: 0x328B4A0 VA: 0x328B4A0
	private void PlayTurntableShowSound() { }

	// RVA: 0x328ED20 Offset: 0x328ED20 VA: 0x328ED20
	private void DEBUG_ID(GachaResultInfo info) { }

	// RVA: 0x328F10C Offset: 0x328F10C VA: 0x328F10C
	private void DEBUG_IDX() { }

	// RVA: 0x328F2A8 Offset: 0x328F2A8 VA: 0x328F2A8
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x328F428 Offset: 0x328F428 VA: 0x328F428
	private void <RefreshCountDownLabel>b__43_0() { }

	[CompilerGenerated]
	// RVA: 0x328F4B8 Offset: 0x328F4B8 VA: 0x328F4B8
	private void <ShowResultView>b__60_0() { }

	// RVA: 0x328F538 Offset: 0x328F538 VA: 0x328F538
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x328F540 Offset: 0x328F540 VA: 0x328F540
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x328F548 Offset: 0x328F548 VA: 0x328F548
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x328F550 Offset: 0x328F550 VA: 0x328F550
	public void <>iFixBaseProxy_OnShowContent() { }

	// RVA: 0x328F558 Offset: 0x328F558 VA: 0x328F558
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x328F560 Offset: 0x328F560 VA: 0x328F560
	public Transform <>iFixBaseProxy_GetPrimeCountDownPos() { }

	// RVA: 0x328F568 Offset: 0x328F568 VA: 0x328F568
	public Transform <>iFixBaseProxy_GetNoPrimeTipsTrans() { }

	// RVA: 0x328F570 Offset: 0x328F570 VA: 0x328F570
	public void <>iFixBaseProxy_OnPurchaseResult(bool P0) { }

	// RVA: 0x328F578 Offset: 0x328F578 VA: 0x328F578
	public UIWidget <>iFixBaseProxy_GetPreviewSceneBorder(uint P0) { }

	// RVA: 0x328F580 Offset: 0x328F580 VA: 0x328F580
	public void <>iFixBaseProxy_OnSkipAnim() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum CircleStage // TypeDefIndex: 20812
{

	// Fields
	public int value__; // 0x0
	public const UIGachaTurntableContent.CircleStage NORMAL_RUNNING = 0;
	public const UIGachaTurntableContent.CircleStage GET_REWARD = 1;
	public const UIGachaTurntableContent.CircleStage END = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class RewardIdx // TypeDefIndex: 20813
{

	// Fields
	public int idx; // 0x10
	public int iterationIdx; // 0x14

	// Methods

	// RVA: 0x328F588 Offset: 0x328F588 VA: 0x328F588
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class RateCurve // TypeDefIndex: 20814
{

	// Fields
	public float a; // 0x10
	public int powers; // 0x14
	public float endY; // 0x18

	// Methods

	// RVA: 0x328F590 Offset: 0x328F590 VA: 0x328F590
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class PropsUI // TypeDefIndex: 20815
{

	// Fields
	public UIEventListener eventListener; // 0x10
	public UISprite icon; // 0x18
	public UILabel count; // 0x20

	// Methods

	// RVA: 0x328F5A8 Offset: 0x328F5A8 VA: 0x328F5A8
	public void SetActive(bool value) { }

	// RVA: 0x328F668 Offset: 0x328F668 VA: 0x328F668
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 20816
{

	// Fields
	public static readonly UIGachaTurntableContent.<>c <>9; // 0x0
	public static Predicate<GachaShowItem> <>9__38_0; // 0x8

	// Methods

	// RVA: 0x328F670 Offset: 0x328F670 VA: 0x328F670
	private static void .cctor() { }

	// RVA: 0x328F6D4 Offset: 0x328F6D4 VA: 0x328F6D4
	public void .ctor() { }

	// RVA: 0x328F6DC Offset: 0x328F6DC VA: 0x328F6DC
	internal bool <OnRefreshUIView>b__38_0(GachaShowItem e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass38_0 // TypeDefIndex: 20817
{

	// Fields
	public CSSharedItemData itemData; // 0x10

	// Methods

	// RVA: 0x328F6FC Offset: 0x328F6FC VA: 0x328F6FC
	public void .ctor() { }

	// RVA: 0x328F704 Offset: 0x328F704 VA: 0x328F704
	internal void <OnRefreshUIView>b__1(GameObject e) { }
}
