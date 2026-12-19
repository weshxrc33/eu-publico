// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudUGCMultiTeamMatchResultController : UIHudMatchResultBaseController, IEasyList // TypeDefIndex: 17914
{

	// Fields
	private UIHudUGCMultiTeamMatchResultView m_View; // 0x498
	private uint m_DelayID; // 0x4A0
	private int[] m_RankToScoreRule; // 0x4A8

	// Methods

	// RVA: 0x24E16A8 Offset: 0x24E16A8 VA: 0x24E16A8
	public static ResourceID GetResourceID() { }

	// RVA: 0x24E1754 Offset: 0x24E1754 VA: 0x24E1754
	public void .ctor() { }

	// RVA: 0x24E1780 Offset: 0x24E1780 VA: 0x24E1780
	public bool IsSelfTeam(ulong teamIndex) { }

	// RVA: 0x24E1814 Offset: 0x24E1814 VA: 0x24E1814 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x24E1CB8 Offset: 0x24E1CB8 VA: 0x24E1CB8 Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x24E1E28 Offset: 0x24E1E28 VA: 0x24E1E28 Slot: 95
	protected override bool NeedCountDown() { }

	// RVA: 0x24E1E88 Offset: 0x24E1E88 VA: 0x24E1E88 Slot: 98
	protected override void AdjustCountDownLabelPos() { }

	// RVA: 0x24E1FC4 Offset: 0x24E1FC4 VA: 0x24E1FC4 Slot: 128
	protected override void OnShowAvatarInfoUI() { }

	// RVA: 0x24E20F4 Offset: 0x24E20F4 VA: 0x24E20F4 Slot: 125
	protected override void RefreshDetailUI(MatchStats stats) { }

	// RVA: 0x24E2628 Offset: 0x24E2628 VA: 0x24E2628 Slot: 126
	protected override void OnShowDetailUI(bool show) { }

	// RVA: 0x24E2348 Offset: 0x24E2348 VA: 0x24E2348
	private void SetMatch(UGCMatchStats matchStats) { }

	// RVA: 0x24E2A7C Offset: 0x24E2A7C VA: 0x24E2A7C Slot: 136
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x24E2D00 Offset: 0x24E2D00 VA: 0x24E2D00 Slot: 137
	public void CloseItemController(UIEasyListItemController itemController) { }

	[CompilerGenerated]
	// RVA: 0x24E2D70 Offset: 0x24E2D70 VA: 0x24E2D70
	private bool <RefreshDetailUI>b__11_0(UGCTeamStats item) { }

	[CompilerGenerated]
	// RVA: 0x24E2DA8 Offset: 0x24E2DA8 VA: 0x24E2DA8
	private bool <SetMatch>b__13_0(UGCTeamStats item) { }

	// RVA: 0x24E2DE0 Offset: 0x24E2DE0 VA: 0x24E2DE0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x24E2DE8 Offset: 0x24E2DE8 VA: 0x24E2DE8
	public void <>iFixBaseProxy_AfterScreenshot() { }

	// RVA: 0x24E2DF0 Offset: 0x24E2DF0 VA: 0x24E2DF0
	public bool <>iFixBaseProxy_NeedCountDown() { }

	// RVA: 0x24E2DF8 Offset: 0x24E2DF8 VA: 0x24E2DF8
	public void <>iFixBaseProxy_AdjustCountDownLabelPos() { }

	// RVA: 0x24E2E00 Offset: 0x24E2E00 VA: 0x24E2E00
	public void <>iFixBaseProxy_OnShowAvatarInfoUI() { }

	// RVA: 0x24E2E08 Offset: 0x24E2E08 VA: 0x24E2E08
	public void <>iFixBaseProxy_RefreshDetailUI(MatchStats P0) { }

	// RVA: 0x24E2E10 Offset: 0x24E2E10 VA: 0x24E2E10
	public void <>iFixBaseProxy_OnShowDetailUI(bool P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 17913
{

	// Fields
	public static readonly UIHudUGCMultiTeamMatchResultController.<>c <>9; // 0x0
	public static Action <>9__12_0; // 0x8
	public static Action <>9__12_1; // 0x10

	// Methods

	// RVA: 0x24E2E18 Offset: 0x24E2E18 VA: 0x24E2E18
	private static void .cctor() { }

	// RVA: 0x24E2E7C Offset: 0x24E2E7C VA: 0x24E2E7C
	public void .ctor() { }

	// RVA: 0x24E2E84 Offset: 0x24E2E84 VA: 0x24E2E84
	internal void <OnShowDetailUI>b__12_0() { }

	// RVA: 0x24E2F20 Offset: 0x24E2F20 VA: 0x24E2F20
	internal void <OnShowDetailUI>b__12_1() { }
}
