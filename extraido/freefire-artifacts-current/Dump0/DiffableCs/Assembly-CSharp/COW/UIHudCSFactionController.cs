// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudCSFactionController : UIBaseController // TypeDefIndex: 16260
{

	// Fields
	private UIHudCSFactionView m_View; // 0xB0
	private uint m_DelayCallId; // 0xB8
	private uint m_DelayCallIdShow; // 0xBC
	private bool m_IsSetSelfTeamInfo; // 0xC0
	private bool m_IsSetOppoTeamInfo; // 0xC1
	private int m_LocalPlayerTeamId; // 0xC4
	private int m_OppoPlayerTeamId; // 0xC8
	private UIModelClanWarV2 m_ModelClanWarV2; // 0xD0
	private bool mLocalPlayerJoined; // 0xD8
	private bool mLoadingMaskClosed; // 0xD9
	private bool mCupMatchIntroFinish; // 0xDA
	private bool mFPPCSIntroFinish; // 0xDB
	private VisualInstanceHolder m_SurpriseShopContainer; // 0xE0

	// Methods

	// RVA: 0x1CB3B58 Offset: 0x1CB3B58 VA: 0x1CB3B58
	public static ResourceID GetResourceID() { }

	// RVA: 0x1CB3BFC Offset: 0x1CB3BFC VA: 0x1CB3BFC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1CB4994 Offset: 0x1CB4994 VA: 0x1CB4994 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1CB50FC Offset: 0x1CB50FC VA: 0x1CB50FC
	private void SetUIData() { }

	// RVA: 0x1CB6264 Offset: 0x1CB6264 VA: 0x1CB6264
	private void RefreshCSPeak() { }

	// RVA: 0x1CB65E4 Offset: 0x1CB65E4 VA: 0x1CB65E4
	private void RefreshCSPeakAVGPoints() { }

	// RVA: 0x1CB75D8 Offset: 0x1CB75D8 VA: 0x1CB75D8
	private int CalculateWeightedCSPeakPoints(List<int> playerPoints, UIModelCSPeakTournamentLadderMatch modelCSPeakTournament) { }

	// RVA: 0x1CB6D28 Offset: 0x1CB6D28 VA: 0x1CB6D28
	private void RefreshClanUIInfo(Player player) { }

	// RVA: 0x1CB59F8 Offset: 0x1CB59F8 VA: 0x1CB59F8
	private void SetODFaction(int localODFactionId, bool updateByFactionChange) { }

	// RVA: 0x1CB60E0 Offset: 0x1CB60E0 VA: 0x1CB60E0
	private bool IsFactionChangeRound() { }

	// RVA: 0x1CB7B48 Offset: 0x1CB7B48 VA: 0x1CB7B48
	private void OnODFactionChanged(int odFaction) { }

	// RVA: 0x1CB7C88 Offset: 0x1CB7C88 VA: 0x1CB7C88
	private void OnLocalPlayerJoin() { }

	// RVA: 0x1CB8120 Offset: 0x1CB8120 VA: 0x1CB8120
	private void OnPlayerJoin(uint playerID) { }

	// RVA: 0x1CB8530 Offset: 0x1CB8530 VA: 0x1CB8530
	private void OnCSPeakAVGNotify(uint playerID) { }

	// RVA: 0x1CB8590 Offset: 0x1CB8590 VA: 0x1CB8590
	private void OnLoadingMaskClosed() { }

	// RVA: 0x1CB85F0 Offset: 0x1CB85F0 VA: 0x1CB85F0
	private void OnCupMatchIntroFinish() { }

	// RVA: 0x1CB8650 Offset: 0x1CB8650 VA: 0x1CB8650
	private void OnFPPCSMatchIntroFinish() { }

	// RVA: 0x1CB7EC4 Offset: 0x1CB7EC4 VA: 0x1CB7EC4
	private void CheckStartDelayShow() { }

	// RVA: 0x1CB86B0 Offset: 0x1CB86B0 VA: 0x1CB86B0
	private bool CheckGameModeShowCSFaction() { }

	// RVA: 0x1CB889C Offset: 0x1CB889C VA: 0x1CB889C
	private void OnPhaseChanged(UiHudStartnewphaseContext ctx) { }

	// RVA: 0x1CB8A18 Offset: 0x1CB8A18 VA: 0x1CB8A18
	private void ShowAndPlaySound() { }

	// RVA: 0x1CB8DA4 Offset: 0x1CB8DA4 VA: 0x1CB8DA4
	private void OnSurpriseShopStateChanged(bool show) { }

	// RVA: 0x1CB4F4C Offset: 0x1CB4F4C VA: 0x1CB4F4C
	private void RefreshSurpriseShop(bool show) { }

	// RVA: 0x1CB8458 Offset: 0x1CB8458 VA: 0x1CB8458
	private bool IsTeamOnLeft(HMGPJFPFGNN pId) { }

	// RVA: 0x1CB4670 Offset: 0x1CB4670 VA: 0x1CB4670
	private void RefreshUISkinChange() { }

	// RVA: 0x1CB8E08 Offset: 0x1CB8E08 VA: 0x1CB8E08
	private void OnPlayerFFWSFlagChange(Player ctx) { }

	// RVA: 0x1CB9118 Offset: 0x1CB9118 VA: 0x1CB9118
	public void .ctor() { }

	// RVA: 0x1CB91A0 Offset: 0x1CB91A0 VA: 0x1CB91A0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1CB91A8 Offset: 0x1CB91A8 VA: 0x1CB91A8
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 16257
{

	// Fields
	public static readonly UIHudCSFactionController.<>c <>9; // 0x0
	public static Comparison<int> <>9__14_1; // 0x8

	// Methods

	// RVA: 0x1CB91B0 Offset: 0x1CB91B0 VA: 0x1CB91B0
	private static void .cctor() { }

	// RVA: 0x1CB9214 Offset: 0x1CB9214 VA: 0x1CB9214
	public void .ctor() { }

	// RVA: 0x1CB921C Offset: 0x1CB921C VA: 0x1CB921C
	internal int <CalculateWeightedCSPeakPoints>b__14_1(int a, int b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass14_0 // TypeDefIndex: 16258
{

	// Fields
	public List<int> playerPoints; // 0x10

	// Methods

	// RVA: 0x1CB7B38 Offset: 0x1CB7B38 VA: 0x1CB7B38
	public void .ctor() { }

	// RVA: 0x1CB9244 Offset: 0x1CB9244 VA: 0x1CB9244
	internal bool <CalculateWeightedCSPeakPoints>b__0(CSPeakPreTeamPointDesc x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass16_0 // TypeDefIndex: 16259
{

	// Fields
	public int localODFactionId; // 0x10

	// Methods

	// RVA: 0x1CB7B40 Offset: 0x1CB7B40 VA: 0x1CB7B40
	public void .ctor() { }

	// RVA: 0x1CB92AC Offset: 0x1CB92AC VA: 0x1CB92AC
	internal void <SetODFaction>b__0() { }
}
