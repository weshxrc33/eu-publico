// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIPeakWeekLeaderboardController : UINavigationController, IUIModelDataChangeObserver // TypeDefIndex: 18189
{

	// Fields
	private UIPeakWeekLeaderboardView m_View; // 0x128
	private GameObject m_GlaiveObj; // 0x130
	private UIMaleAvatar m_FirstRankAvatar; // 0x138
	private UIMaleAvatar m_SecondRankAvatar; // 0x140
	private UIMaleAvatar m_ThirdRankAvatar; // 0x148
	private UIModelAvatarProfile m_ModelAvatarProfile; // 0x150
	private UIModelCSPeakTournamentLadderMatch m_ModelCSPeakTournamentLadderMatch; // 0x158
	private UIModelCollectionCustom m_ModelCollectionCustom; // 0x160
	private string m_CheckTimeStr; // 0x168
	private Coroutine m_CoTryShowPreviewAvatar; // 0x170
	private UIPeakWeekLeaderboardItemController[] m_LeaderboardItemList; // 0x178
	private GameObject m_GoMixCamera; // 0x180

	// Methods

	// RVA: 0x26759C8 Offset: 0x26759C8 VA: 0x26759C8
	public static ResourceID GetResourceID() { }

	// RVA: 0x2675A7C Offset: 0x2675A7C VA: 0x2675A7C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2676008 Offset: 0x2676008 VA: 0x2676008 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x2676228 Offset: 0x2676228 VA: 0x2676228
	private void RefreshTitle() { }

	// RVA: 0x2676700 Offset: 0x2676700 VA: 0x2676700
	private void RefreshView() { }

	// RVA: 0x2676948 Offset: 0x2676948 VA: 0x2676948
	private void RefreshTime() { }

	// RVA: 0x2677A08 Offset: 0x2677A08 VA: 0x2677A08
	private void ShowCongratulationWnd() { }

	// RVA: 0x2676E30 Offset: 0x2676E30 VA: 0x2676E30
	private void RefreshLeaderboardBox() { }

	// RVA: 0x2676F00 Offset: 0x2676F00 VA: 0x2676F00
	private void RefreshLeaderboardItem(int index, LeaderBoardInfo info) { }

	[IteratorStateMachine]
	// RVA: 0x2677954 Offset: 0x2677954 VA: 0x2677954
	private IEnumerator TryShowPreviewAvatar() { }

	// RVA: 0x2677E0C Offset: 0x2677E0C VA: 0x2677E0C
	private void ShowLoading(int rank, bool show) { }

	// RVA: 0x2677FFC Offset: 0x2677FFC VA: 0x2677FFC
	private bool ShowAvatar(int rank, ulong accountID) { }

	// RVA: 0x2679A0C Offset: 0x2679A0C VA: 0x2679A0C
	private void InitKingsglaive() { }

	// RVA: 0x2679C78 Offset: 0x2679C78 VA: 0x2679C78
	private void SetPreviewAvatarVisible(int rank, bool visible) { }

	// RVA: 0x2679580 Offset: 0x2679580 VA: 0x2679580
	private void InitCamera() { }

	// RVA: 0x2679EB0 Offset: 0x2679EB0 VA: 0x2679EB0
	private void SetCameraFovAccordingToResolution(Camera camera) { }

	// RVA: 0x2679FE8 Offset: 0x2679FE8 VA: 0x2679FE8 Slot: 58
	public override void OnNavigationClosed() { }

	// RVA: 0x267A328 Offset: 0x267A328 VA: 0x267A328
	private void OnCloseBtnClick() { }

	// RVA: 0x267A3E8 Offset: 0x267A3E8 VA: 0x267A3E8 Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x267A65C Offset: 0x267A65C VA: 0x267A65C Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x267A750 Offset: 0x267A750 VA: 0x267A750
	private void OnShareBtnClick() { }

	// RVA: 0x267A918 Offset: 0x267A918 VA: 0x267A918
	private void OnGoToLeaderboardBtnClick() { }

	// RVA: 0x267AD00 Offset: 0x267AD00 VA: 0x267AD00
	private void onTipsBtnClick() { }

	// RVA: 0x267B00C Offset: 0x267B00C VA: 0x267B00C
	private void OnSeasonFinalSettlementBtnClick() { }

	// RVA: 0x267B188 Offset: 0x267B188 VA: 0x267B188 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x267B21C Offset: 0x267B21C VA: 0x267B21C Slot: 77
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x267B5D4 Offset: 0x267B5D4 VA: 0x267B5D4 Slot: 78
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x267B690 Offset: 0x267B690 VA: 0x267B690
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x267B758 Offset: 0x267B758 VA: 0x267B758
	private void <RefreshTime>b__16_0() { }

	// RVA: 0x267B778 Offset: 0x267B778 VA: 0x267B778
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x267B780 Offset: 0x267B780 VA: 0x267B780
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x267B788 Offset: 0x267B788 VA: 0x267B788
	public void <>iFixBaseProxy_OnNavigationClosed() { }

	// RVA: 0x267B790 Offset: 0x267B790 VA: 0x267B790
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x267B798 Offset: 0x267B798 VA: 0x267B798
	public void <>iFixBaseProxy_AfterScreenshot() { }

	// RVA: 0x267B7A0 Offset: 0x267B7A0 VA: 0x267B7A0
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <TryShowPreviewAvatar>d__20 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 18188
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIPeakWeekLeaderboardController <>4__this; // 0x20
	private List<ulong> <needRequestAccountIds>5__2; // 0x28
	private int <i>5__3; // 0x30
	private ulong <accountID>5__4; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x267B7A8 Offset: 0x267B7A8 VA: 0x267B7A8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x267B7D4 Offset: 0x267B7D4 VA: 0x267B7D4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x267B7D8 Offset: 0x267B7D8 VA: 0x267B7D8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x267BA48 Offset: 0x267BA48 VA: 0x267BA48 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x267BA50 Offset: 0x267BA50 VA: 0x267BA50 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x267BA90 Offset: 0x267BA90 VA: 0x267BA90 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
