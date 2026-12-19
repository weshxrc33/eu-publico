// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHUDUGC_RoundTransitionController : UIHUDUGC_InternalHudController // TypeDefIndex: 19658
{

	// Fields
	private UIHUDUGC_RoundTransitionView m_View; // 0xC8
	private UGCRoundTransitionHudRepItem m_ViewData; // 0xD0
	private int m_MyScoreCached; // 0xD8
	private int m_OppoScoreCached; // 0xDC
	private float m_Time; // 0xE0
	private bool m_ScoreAnimTick; // 0xE4
	private List<GameObject> m_IncomeItemList; // 0xE8
	private int leftScoreOldValue; // 0xF0
	private int rightScoreOldValue; // 0xF4

	// Methods

	// RVA: 0x2CA2254 Offset: 0x2CA2254 VA: 0x2CA2254
	public static ResourceID GetResourceID() { }

	// RVA: 0x2CA2300 Offset: 0x2CA2300 VA: 0x2CA2300 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2CA25A0 Offset: 0x2CA25A0 VA: 0x2CA25A0 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2CA2620 Offset: 0x2CA2620 VA: 0x2CA2620 Slot: 58
	public override void SetEntityID(string entityID) { }

	// RVA: 0x2CA2CB0 Offset: 0x2CA2CB0 VA: 0x2CA2CB0 Slot: 59
	public override void DestroyEntity() { }

	// RVA: 0x2CA2D40 Offset: 0x2CA2D40 VA: 0x2CA2D40 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x2CA3070 Offset: 0x2CA3070 VA: 0x2CA3070
	private void Update() { }

	// RVA: 0x2CA3118 Offset: 0x2CA3118 VA: 0x2CA3118
	private void ShowScores() { }

	// RVA: 0x2CA300C Offset: 0x2CA300C VA: 0x2CA300C
	private void ResetScoreAnimation() { }

	// RVA: 0x2CA33CC Offset: 0x2CA33CC VA: 0x2CA33CC
	private void OnOpenStateChanged(bool cur) { }

	// RVA: 0x2CA343C Offset: 0x2CA343C VA: 0x2CA343C
	private void OnTransitionStageChanged(int cur) { }

	// RVA: 0x2CA3508 Offset: 0x2CA3508 VA: 0x2CA3508
	private void OnLeftTeamScoreChanged(int cur) { }

	// RVA: 0x2CA35AC Offset: 0x2CA35AC VA: 0x2CA35AC
	private void OnRightTeamScoreChanged(int cur) { }

	// RVA: 0x2CA3650 Offset: 0x2CA3650 VA: 0x2CA3650
	private void OnLeftTeamNameChanged(string cur) { }

	// RVA: 0x2CA373C Offset: 0x2CA373C VA: 0x2CA373C
	private void OnRightTeamNameChanged(string cur) { }

	// RVA: 0x2CA3828 Offset: 0x2CA3828 VA: 0x2CA3828
	private void OnLeftIconSpriteNameChanged(string cur) { }

	// RVA: 0x2CA38F0 Offset: 0x2CA38F0 VA: 0x2CA38F0
	private void OnRightIconSpriteNameChanged(string cur) { }

	// RVA: 0x2CA39B8 Offset: 0x2CA39B8 VA: 0x2CA39B8
	private void OnResultTypeChanged(int cur) { }

	// RVA: 0x2CA3A70 Offset: 0x2CA3A70 VA: 0x2CA3A70
	private void OnWinLocChanged(string cur) { }

	// RVA: 0x2CA3BCC Offset: 0x2CA3BCC VA: 0x2CA3BCC
	private void OnLoseLocChanged(string cur) { }

	// RVA: 0x2CA3D28 Offset: 0x2CA3D28 VA: 0x2CA3D28
	private void OnRoundIncomeTitleChanged(string cur) { }

	// RVA: 0x2CA3DF4 Offset: 0x2CA3DF4 VA: 0x2CA3DF4
	private void OnRoundIncomeChanged(int cur) { }

	// RVA: 0x2CA3E94 Offset: 0x2CA3E94 VA: 0x2CA3E94
	private void OnRoundIncomeDetailTitleListChanged(List<object> cur) { }

	// RVA: 0x2CA3EF8 Offset: 0x2CA3EF8 VA: 0x2CA3EF8
	private void OnRoundIncomeDetailListChanged(List<object> cur) { }

	// RVA: 0x2CA444C Offset: 0x2CA444C VA: 0x2CA444C
	private void OnMVPChanged(string cur) { }

	// RVA: 0x2CA44E4 Offset: 0x2CA44E4 VA: 0x2CA44E4
	private void OnNextRoundIndexChanged(int cur) { }

	// RVA: 0x2CA460C Offset: 0x2CA460C VA: 0x2CA460C
	private void OnIsMatchPointChanged(bool cur) { }

	// RVA: 0x2CA476C Offset: 0x2CA476C VA: 0x2CA476C
	private void OnIsLastRoundChanged(bool cur) { }

	// RVA: 0x2CA488C Offset: 0x2CA488C VA: 0x2CA488C
	public void .ctor() { }

	// RVA: 0x2CA4918 Offset: 0x2CA4918 VA: 0x2CA4918
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2CA4920 Offset: 0x2CA4920 VA: 0x2CA4920
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x2CA4928 Offset: 0x2CA4928 VA: 0x2CA4928
	public void <>iFixBaseProxy_SetEntityID(string P0) { }

	// RVA: 0x2CA4930 Offset: 0x2CA4930 VA: 0x2CA4930
	public void <>iFixBaseProxy_DestroyEntity() { }

	// RVA: 0x2CA4938 Offset: 0x2CA4938 VA: 0x2CA4938
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EResultType // TypeDefIndex: 19655
{

	// Fields
	public int value__; // 0x0
	public const UIHUDUGC_RoundTransitionController.EResultType Win = 1;
	public const UIHUDUGC_RoundTransitionController.EResultType Lose = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum ETransitionStage // TypeDefIndex: 19656
{

	// Fields
	public int value__; // 0x0
	public const UIHUDUGC_RoundTransitionController.ETransitionStage CurRound = 0;
	public const UIHUDUGC_RoundTransitionController.ETransitionStage NextRound = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private struct RoundIncomeData // TypeDefIndex: 19657
{

	// Fields
	public string title; // 0x0
	public int incomeValue; // 0x8
}
