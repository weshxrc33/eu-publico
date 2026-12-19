// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudThumbUpChatBtnController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 22138
{

	// Fields
	private UIHudThumbUpChatBtnView m_View; // 0xB0
	private uint m_ContinuousLikeNotClickLog; // 0xB8
	private uint m_QuickChatBtnDelayHide; // 0xBC
	private Coroutine m_MatchEndLikeBtnCo; // 0xC0
	private uint m_ShowRoundEndMvpBtnDelayCall; // 0xC8
	private uint m_HideWaitingPhaseThumbUpBtnDelayCall; // 0xCC
	private uint m_ShowWaitingPhaseThumbUpBtnDelayCall; // 0xD0
	private UIHudThumbUpChatBtnController.EThumbUpType m_ThumbUpType; // 0xD4
	private UIHudThumbUpChatBtnController.EThumbUpType m_ContinuousLikeReason; // 0xD8
	private HMGPJFPFGNN m_ContinuousLikePlayerID; // 0xE0
	private Player m_ThumbUpTarget; // 0xF8
	private HMGPJFPFGNN m_MVPPlayerID; // 0x100
	private bool m_AlreadyShowThumbUp; // 0x118
	private int m_ClickLikeKillThumbTimer; // 0x11C
	private float m_MatchEndLikeBtnTickTime; // 0x120
	private SpectateHighligntLike m_ThumbUpSpectateData; // 0x128
	private MCOMPNIAHBO m_CsRoundEndMsg; // 0x130
	private float m_CsRoundEndMvpBtnTickTime; // 0x138
	private Coroutine m_CsRoundEndMvpBtnCo; // 0x140
	private float m_WaitingPhaseBtnLeftTime; // 0x148
	private float m_WaitingPhaseBtnTickTime; // 0x14C
	private Coroutine m_WaitingPhaseBtnCo; // 0x150
	private Vector3 m_LikeKillQuickChatPos; // 0x158
	private uint m_CurKillPlayerID; // 0x164
	private const int VBADGE_LIKE_MAX_COUNT = 10;
	private int m_VBadgeLikeCount; // 0x168

	// Properties
	private UIHudQuickChatV2ComboController ComboCtrl { get; }
	private float DurationForEatingChicken { get; }

	// Methods

	// RVA: 0x3953290 Offset: 0x3953290 VA: 0x3953290
	private UIHudQuickChatV2ComboController get_ComboCtrl() { }

	// RVA: 0x3953358 Offset: 0x3953358 VA: 0x3953358
	private float get_DurationForEatingChicken() { }

	// RVA: 0x3953480 Offset: 0x3953480 VA: 0x3953480
	public static ResourceID GetResourceID() { }

	// RVA: 0x395352C Offset: 0x395352C VA: 0x395352C Slot: 12
	public override bool RecyleDontDestroy() { }

	// RVA: 0x395358C Offset: 0x395358C VA: 0x395358C
	public static bool DontDestroy() { }

	// RVA: 0x39535D8 Offset: 0x39535D8 VA: 0x39535D8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3953754 Offset: 0x3953754 VA: 0x3953754 Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x3953FD4 Offset: 0x3953FD4 VA: 0x3953FD4
	private void OnObserverTargetChanged(ObserverSwitchContext ctx) { }

	// RVA: 0x395435C Offset: 0x395435C VA: 0x395435C
	private bool CheckIsLocalObserver() { }

	// RVA: 0x39544DC Offset: 0x39544DC VA: 0x39544DC
	private bool CheckCanShow() { }

	// RVA: 0x39545A4 Offset: 0x39545A4 VA: 0x39545A4
	private void OnLocalPlayerRevive() { }

	// RVA: 0x395461C Offset: 0x395461C VA: 0x395461C
	private void OnShowThumbUpBtnInWaitingPhase(ShowThumbupbtnInWaitingPhaseContext ctx) { }

	// RVA: 0x3954E44 Offset: 0x3954E44 VA: 0x3954E44
	private void ConstructClickLikeLog() { }

	// RVA: 0x3955148 Offset: 0x3955148 VA: 0x3955148
	private void SendClickLikeLog(ulong getLikeAccountId, bool isFriend, int triggerType, int triggerReason, int likeCnt) { }

	// RVA: 0x3955240 Offset: 0x3955240 VA: 0x3955240
	private void OnClickThumbUpBtn() { }

	// RVA: 0x395495C Offset: 0x395495C VA: 0x395495C
	private void ShowWaitingPhaseThumbUpBtn(float leftTime) { }

	// RVA: 0x3956E44 Offset: 0x3956E44 VA: 0x3956E44
	private bool CheckIsObserverLikeType(UIHudThumbUpChatBtnController.EThumbUpType likeType) { }

	// RVA: 0x3956EBC Offset: 0x3956EBC VA: 0x3956EBC
	private void CacheObserverLikeMsg(HMGPJFPFGNN playerID, UIHudThumbUpChatBtnController.EThumbUpType likeType) { }

	// RVA: 0x3957220 Offset: 0x3957220 VA: 0x3957220
	private void OnHandlObserverLikeMsg(uint likeType, uint playerID) { }

	// RVA: 0x395731C Offset: 0x395731C VA: 0x395731C
	private void OnMatchEndShowObserveThumbUpBtnShow(string data) { }

	// RVA: 0x3957584 Offset: 0x3957584 VA: 0x3957584
	private void OnCabinWaitingEnd() { }

	// RVA: 0x39575E4 Offset: 0x39575E4 VA: 0x39575E4
	private void OnShowVBadgeCabinThumbUpBtn(bool isShow) { }

	// RVA: 0x3957840 Offset: 0x3957840 VA: 0x3957840
	private void OnVBadgeBroadcastBannerHide() { }

	// RVA: 0x39578B8 Offset: 0x39578B8 VA: 0x39578B8
	private void OnKillCamEntryShow() { }

	// RVA: 0x395792C Offset: 0x395792C VA: 0x395792C Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x39579B8 Offset: 0x39579B8 VA: 0x39579B8 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param1) { }

	// RVA: 0x3954A9C Offset: 0x3954A9C VA: 0x3954A9C
	private void ShowBtn() { }

	// RVA: 0x3959044 Offset: 0x3959044 VA: 0x3959044
	private void OnRoundResultShow(UiHudShowCsroundresultContext ctx) { }

	// RVA: 0x39592F0 Offset: 0x39592F0 VA: 0x39592F0
	private void OnCSNewPhaseStarted(UiHudStartnewphaseContext ctx) { }

	// RVA: 0x3959824 Offset: 0x3959824 VA: 0x3959824
	private void ShowRoundMvpWhenBattleBoardExist(float duaration) { }

	// RVA: 0x3959414 Offset: 0x3959414 VA: 0x3959414
	private void CsRoundEndShowMVPBtn() { }

	// RVA: 0x39599CC Offset: 0x39599CC VA: 0x39599CC Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x3959B84 Offset: 0x3959B84 VA: 0x3959B84 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3959BE8 Offset: 0x3959BE8 VA: 0x3959BE8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x39552B8 Offset: 0x39552B8 VA: 0x39552B8
	private void OnUIHudThumbUpChatBtnClick() { }

	// RVA: 0x395A010 Offset: 0x395A010 VA: 0x395A010 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x3958DD0 Offset: 0x3958DD0 VA: 0x3958DD0
	private void LikeKillBtnSetUp() { }

	// RVA: 0x3958BDC Offset: 0x3958BDC VA: 0x3958BDC
	private void QuickChatBtnSetUp() { }

	// RVA: 0x3959DF8 Offset: 0x3959DF8 VA: 0x3959DF8
	private void QuickChatBtnClickedView() { }

	// RVA: 0x395A138 Offset: 0x395A138 VA: 0x395A138
	private void OnQuickChatBtnTweenFinished() { }

	// RVA: 0x395A198 Offset: 0x395A198 VA: 0x395A198
	private void OnMatchEndLikeBtnScaleTweenFinished() { }

	// RVA: 0x395418C Offset: 0x395418C VA: 0x395418C
	private void QuickChatBtnHide() { }

	// RVA: 0x395A260 Offset: 0x395A260 VA: 0x395A260 Slot: 40
	public override void Hide() { }

	// RVA: 0x3958270 Offset: 0x3958270 VA: 0x3958270
	private void NotifyComboShow() { }

	// RVA: 0x395A358 Offset: 0x395A358 VA: 0x395A358
	private void NotifyComboHide() { }

	// RVA: 0x39584A8 Offset: 0x39584A8 VA: 0x39584A8
	private void MatchEndLikeBtnSetUp() { }

	[IteratorStateMachine]
	// RVA: 0x395A58C Offset: 0x395A58C VA: 0x395A58C
	private IEnumerator MatchEndLikeBtnTick() { }

	// RVA: 0x3959EF8 Offset: 0x3959EF8 VA: 0x3959EF8
	private void MatchEndLikeBtnClickedView() { }

	// RVA: 0x39587C4 Offset: 0x39587C4 VA: 0x39587C4
	private void RoundEndMvpBtnSetup() { }

	[IteratorStateMachine]
	// RVA: 0x3959904 Offset: 0x3959904 VA: 0x3959904
	private IEnumerator RoundEndMvpBtnTick(float duration = 0) { }

	[IteratorStateMachine]
	// RVA: 0x395A694 Offset: 0x395A694 VA: 0x395A694
	private IEnumerator WaitingPhaseBtnTick() { }

	// RVA: 0x3958A3C Offset: 0x3958A3C VA: 0x3958A3C
	private void VbadgeWaitingPhaseSetUp() { }

	// RVA: 0x395890C Offset: 0x395890C VA: 0x395890C
	private void WaitingPhaseSetUp() { }

	// RVA: 0x395A770 Offset: 0x395A770 VA: 0x395A770
	public void .ctor() { }

	// RVA: 0x395A838 Offset: 0x395A838 VA: 0x395A838
	public bool <>iFixBaseProxy_RecyleDontDestroy() { }

	// RVA: 0x395A840 Offset: 0x395A840 VA: 0x395A840
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x395A848 Offset: 0x395A848 VA: 0x395A848
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x395A850 Offset: 0x395A850 VA: 0x395A850
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x395A858 Offset: 0x395A858 VA: 0x395A858
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x395A860 Offset: 0x395A860 VA: 0x395A860
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x395A868 Offset: 0x395A868 VA: 0x395A868
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x395A870 Offset: 0x395A870 VA: 0x395A870
	public void <>iFixBaseProxy_Hide() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EClickLikeType // TypeDefIndex: 22132
{

	// Fields
	public int value__; // 0x0
	public const UIHudThumbUpChatBtnController.EClickLikeType None = 0;
	public const UIHudThumbUpChatBtnController.EClickLikeType AliveAndSameTeam = 1;
	public const UIHudThumbUpChatBtnController.EClickLikeType DeadObserver = 2;
	public const UIHudThumbUpChatBtnController.EClickLikeType FriendObserve = 3;
	public const UIHudThumbUpChatBtnController.EClickLikeType UGCAlive = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EThumbUpType // TypeDefIndex: 22133
{

	// Fields
	public int value__; // 0x0
	public const UIHudThumbUpChatBtnController.EThumbUpType None = 0;
	public const UIHudThumbUpChatBtnController.EThumbUpType FirstBlood = 1;
	public const UIHudThumbUpChatBtnController.EThumbUpType TripleKill = 2;
	public const UIHudThumbUpChatBtnController.EThumbUpType QuadraKill = 3;
	public const UIHudThumbUpChatBtnController.EThumbUpType MatchEndShowObserve = 4;
	public const UIHudThumbUpChatBtnController.EThumbUpType RoundEndMvp = 5;
	public const UIHudThumbUpChatBtnController.EThumbUpType WaitingPhase = 6;
	public const UIHudThumbUpChatBtnController.EThumbUpType HeadShotInTime = 7;
	public const UIHudThumbUpChatBtnController.EThumbUpType FinishHuntKillMission = 8;
	public const UIHudThumbUpChatBtnController.EThumbUpType AntiKillAfterBeHunt = 9;
	public const UIHudThumbUpChatBtnController.EThumbUpType KillPlayerByCar = 10;
	public const UIHudThumbUpChatBtnController.EThumbUpType VbadgeWaitingPhase = 11;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass41_0 // TypeDefIndex: 22134
{

	// Fields
	public UIHudThumbUpChatBtnController <>4__this; // 0x10
	public int thumbUpExistingTime; // 0x18

	// Methods

	// RVA: 0x3954954 Offset: 0x3954954 VA: 0x3954954
	public void .ctor() { }

	// RVA: 0x395A878 Offset: 0x395A878 VA: 0x395A878
	internal void <OnShowThumbUpBtnInWaitingPhase>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <MatchEndLikeBtnTick>d__76 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22135
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudThumbUpChatBtnController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x395A63C Offset: 0x395A63C VA: 0x395A63C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x395A89C Offset: 0x395A89C VA: 0x395A89C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x395A8A0 Offset: 0x395A8A0 VA: 0x395A8A0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x395A9A8 Offset: 0x395A9A8 VA: 0x395A9A8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x395A9B0 Offset: 0x395A9B0 VA: 0x395A9B0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x395A9F0 Offset: 0x395A9F0 VA: 0x395A9F0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RoundEndMvpBtnTick>d__79 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22136
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudThumbUpChatBtnController <>4__this; // 0x20
	public float duration; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x395A668 Offset: 0x395A668 VA: 0x395A668
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x395A9F8 Offset: 0x395A9F8 VA: 0x395A9F8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x395A9FC Offset: 0x395A9FC VA: 0x395A9FC Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x395AB50 Offset: 0x395AB50 VA: 0x395AB50 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x395AB58 Offset: 0x395AB58 VA: 0x395AB58 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x395AB98 Offset: 0x395AB98 VA: 0x395AB98 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <WaitingPhaseBtnTick>d__80 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22137
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudThumbUpChatBtnController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x395A744 Offset: 0x395A744 VA: 0x395A744
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x395ABA0 Offset: 0x395ABA0 VA: 0x395ABA0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x395ABA4 Offset: 0x395ABA4 VA: 0x395ABA4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x395ACBC Offset: 0x395ACBC VA: 0x395ACBC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x395ACC4 Offset: 0x395ACC4 VA: 0x395ACC4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x395AD04 Offset: 0x395AD04 VA: 0x395AD04 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
