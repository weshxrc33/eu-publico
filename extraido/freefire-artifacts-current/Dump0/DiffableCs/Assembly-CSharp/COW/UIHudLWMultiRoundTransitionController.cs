// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIHudLWMultiRoundTransitionController : UIBaseController // TypeDefIndex: 17603
{

	// Fields
	private MKFIGJCPPEJ mGame; // 0xB0
	private UIHudLWMultiRoundTransitionView m_View; // 0xB8
	private Dictionary<byte, UIHudLWMultiRoundItemController> m_RoundTeamCtrls; // 0xC0
	private Dictionary<byte, TweenPosition> m_RankItemTweens; // 0xC8
	private GLJHFEHLHLP[] m_CacheScoreDatas; // 0xD0
	private int[] m_RoundAddScore; // 0xD8
	private HMGPJFPFGNN m_MvpPlayerId; // 0xE0
	private int m_PlayingAniCount; // 0xF8
	private bool m_InitGridFlag; // 0xFC
	private float m_Time; // 0x100
	private uint m_DelayCallId; // 0x104
	private bool m_RoundTeamKill; // 0x108
	private bool m_HasGetResult; // 0x109
	private byte m_SelfTeamId; // 0x10A
	private Transform[] m_Roots; // 0x110
	private UIListAnimQueueItem[] m_AnimQueueItems; // 0x118
	private RoundChangeStep m_RoundChangeStep; // 0x120
	private string m_RoundEnd; // 0x128
	private string m_RoundNext; // 0x130
	private LWRankScoreSortData[] m_SortRankCache; // 0x138

	// Methods

	// RVA: 0x237C08C Offset: 0x237C08C VA: 0x237C08C
	public static ResourceID GetResourceID() { }

	// RVA: 0x237C138 Offset: 0x237C138 VA: 0x237C138 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x237C7EC Offset: 0x237C7EC VA: 0x237C7EC
	private void OnPlayerJoin(uint playerID) { }

	// RVA: 0x237C9C0 Offset: 0x237C9C0 VA: 0x237C9C0 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x237D004 Offset: 0x237D004 VA: 0x237D004
	private void CheckAnimationEnd() { }

	// RVA: 0x237DA14 Offset: 0x237DA14 VA: 0x237DA14
	private void ShowResult() { }

	// RVA: 0x237DB48 Offset: 0x237DB48 VA: 0x237DB48
	private void ShowScores() { }

	// RVA: 0x237E0C4 Offset: 0x237E0C4 VA: 0x237E0C4
	private void PlayScoreChange() { }

	// RVA: 0x237E414 Offset: 0x237E414 VA: 0x237E414
	private void PlayUpDownAnimtion() { }

	// RVA: 0x237D1C4 Offset: 0x237D1C4 VA: 0x237D1C4
	private void OnRoundItemSetRank() { }

	// RVA: 0x237E894 Offset: 0x237E894 VA: 0x237E894
	private void OnRankChanged(byte teamId, int newRank, int oldRank, UIHudLWMultiRoundItemController item) { }

	// RVA: 0x237EC60 Offset: 0x237EC60 VA: 0x237EC60
	private Vector3 GetRankItemPos(int oldRank, int newrank) { }

	// RVA: 0x237ECF4 Offset: 0x237ECF4 VA: 0x237ECF4
	private void PlayTweenPosition(TweenPosition tweenPos, Vector3 from, Vector3 to, float duration, EventDelegate.Callback end) { }

	// RVA: 0x237EE88 Offset: 0x237EE88 VA: 0x237EE88
	private void OnTotalAnimFinished() { }

	// RVA: 0x237D748 Offset: 0x237D748 VA: 0x237D748
	private void RoundItemAnimationEnd(bool close) { }

	// RVA: 0x237EB20 Offset: 0x237EB20 VA: 0x237EB20
	private void RoundAnimationEnd(bool isPlayed) { }

	// RVA: 0x237F0C0 Offset: 0x237F0C0 VA: 0x237F0C0
	private void ShowMvp() { }

	// RVA: 0x237F308 Offset: 0x237F308 VA: 0x237F308
	private void SetTeamKill(bool flag) { }

	// RVA: 0x237F370 Offset: 0x237F370 VA: 0x237F370
	private void HideScoreContainer() { }

	// RVA: 0x237DE3C Offset: 0x237DE3C VA: 0x237DE3C
	private void InitGridItems() { }

	// RVA: 0x237F434 Offset: 0x237F434 VA: 0x237F434
	private void SetTeamInfo(byte tid, List<HMGPJFPFGNN> playerids, Transform parent) { }

	// RVA: 0x237CFA0 Offset: 0x237CFA0 VA: 0x237CFA0
	private void ResetScoreAnimation() { }

	// RVA: 0x237F6F0 Offset: 0x237F6F0 VA: 0x237F6F0
	private void RefreshMatchPointNode() { }

	// RVA: 0x237F810 Offset: 0x237F810 VA: 0x237F810
	public void OnRoundResultShow(MCOMPNIAHBO msg) { }

	// RVA: 0x237F994 Offset: 0x237F994 VA: 0x237F994
	private void OnGameZoneIndexChanged(UiSafezoneChangedContext ctx) { }

	// RVA: 0x237FBD8 Offset: 0x237FBD8 VA: 0x237FBD8
	private void OnNewPhaseEnter(UiHudStartnewphaseContext ctx) { }

	// RVA: 0x237FD78 Offset: 0x237FD78 VA: 0x237FD78
	private void OnMatchPoint() { }

	// RVA: 0x237FDD8 Offset: 0x237FDD8 VA: 0x237FDD8
	private void OnScoreChanged() { }

	// RVA: 0x237FE50 Offset: 0x237FE50 VA: 0x237FE50
	private void OnAddScoreChanged(PlayerScoreChangedContext ctx) { }

	// RVA: 0x237CCBC Offset: 0x237CCBC VA: 0x237CCBC
	private void SetUIVisibleByStep(AnimationStep step) { }

	// RVA: 0x237FF48 Offset: 0x237FF48 VA: 0x237FF48
	public void ShowTest(int cmd) { }

	// RVA: 0x237FFAC Offset: 0x237FFAC VA: 0x237FFAC
	public void .ctor() { }

	// RVA: 0x2380060 Offset: 0x2380060 VA: 0x2380060
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2380068 Offset: 0x2380068 VA: 0x2380068
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 17602
{

	// Fields
	public static readonly UIHudLWMultiRoundTransitionController.<>c <>9; // 0x0
	public static Comparison<LWRankScoreSortData> <>9__29_0; // 0x8

	// Methods

	// RVA: 0x2380070 Offset: 0x2380070 VA: 0x2380070
	private static void .cctor() { }

	// RVA: 0x23800D4 Offset: 0x23800D4 VA: 0x23800D4
	public void .ctor() { }

	// RVA: 0x23800DC Offset: 0x23800DC VA: 0x23800DC
	internal int <OnRoundItemSetRank>b__29_0(LWRankScoreSortData a, LWRankScoreSortData b) { }
}
