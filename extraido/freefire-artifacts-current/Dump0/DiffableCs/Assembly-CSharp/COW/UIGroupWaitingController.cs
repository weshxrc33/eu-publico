// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGroupWaitingController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 21033
{

	// Fields
	public bool NeedResetPos; // 0xAA
	private UIGroupWaitingView m_View; // 0xB0
	private UIGroupWaitingDropItem m_DragDropItem; // 0xB8
	private UIModelGroup m_ModelGroup; // 0xC0
	private UIModelMapOpeningInfo m_ModelMap; // 0xC8
	private float m_CDTime; // 0xD0
	private bool m_IsInRemindCD; // 0xD4
	private bool m_IsAllReady; // 0xD5
	private bool m_IsUsedInGame; // 0xD6
	private bool m_IsSingleInHCMode; // 0xD7
	private int m_LastGroupCnt; // 0xD8
	private bool m_NeedRefreshGrid; // 0xDC
	private List<UIGroupMemberWaitingItemController> m_GroupMemberCtrls; // 0xE0
	private Coroutine m_ShowQuickBtnCoroutine; // 0xE8
	private GameObject m_RemindPlayShot; // 0xF0
	private UINewDownloadInfoController m_DownloadCtrl; // 0xF8
	public bool m_IsDuelMode; // 0x100
	private bool m_HideNotAllReadyStateForBRReview; // 0x101
	private bool m_IsHiddenByBRReviewFilter; // 0x102
	private Vector2 m_InGameObserverDefaultPixelOffset; // 0x104
	private const float InGameObserverScoreAvoidOffsetY = -55;

	// Methods

	// RVA: 0x338FFA0 Offset: 0x338FFA0 VA: 0x338FFA0
	public static ResourceID GetResourceID() { }

	// RVA: 0x339004C Offset: 0x339004C VA: 0x339004C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x339058C Offset: 0x339058C VA: 0x339058C Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x33907C4 Offset: 0x33907C4 VA: 0x33907C4 Slot: 39
	public override void Show() { }

	// RVA: 0x33908FC Offset: 0x33908FC VA: 0x33908FC Slot: 40
	public override void Hide() { }

	// RVA: 0x3390658 Offset: 0x3390658 VA: 0x3390658
	private void ChangeUseSpecialCameraRenderHangOutUI(bool isUse) { }

	// RVA: 0x3390964 Offset: 0x3390964 VA: 0x3390964 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3390A28 Offset: 0x3390A28 VA: 0x3390A28 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x3391558 Offset: 0x3391558 VA: 0x3391558
	public void InitViewAndEventDelegate(bool isUsedInGame) { }

	// RVA: 0x3391344 Offset: 0x3391344 VA: 0x3391344
	private void RefreshReturnBtnView() { }

	// RVA: 0x3391E8C Offset: 0x3391E8C VA: 0x3391E8C
	private void SetVibrate(EGroup.RemindType remindType) { }

	// RVA: 0x3390EB0 Offset: 0x3390EB0 VA: 0x3390EB0
	private void SetNoticeBtnView() { }

	// RVA: 0x3392268 Offset: 0x3392268 VA: 0x3392268
	private void SetQuickBtnView(EGroup.RemindType remindType) { }

	// RVA: 0x3392854 Offset: 0x3392854 VA: 0x3392854
	private void SetWaitingView(bool isLeader) { }

	// RVA: 0x3392D6C Offset: 0x3392D6C VA: 0x3392D6C
	public void SetGroupInfoView(int groupCnt, int readyCnt, bool isLeader, bool duelMode = false) { }

	// RVA: 0x3393254 Offset: 0x3393254 VA: 0x3393254
	public void SetLobbyGroupInfoView() { }

	// RVA: 0x3393928 Offset: 0x3393928 VA: 0x3393928
	public void UpdateByAllReadyState(bool byTcpEvent = false) { }

	// RVA: 0x3391AE8 Offset: 0x3391AE8 VA: 0x3391AE8
	private void InitDragDropItem(bool forceEnable = false) { }

	// RVA: 0x3391CBC Offset: 0x3391CBC VA: 0x3391CBC
	private void SetDragDropItemEnabled(bool enable) { }

	// RVA: 0x3391A2C Offset: 0x3391A2C VA: 0x3391A2C
	private bool ShouldEnableInGameObserverDrag() { }

	// RVA: 0x3393CB8 Offset: 0x3393CB8 VA: 0x3393CB8
	private bool ShouldApplyInGameObserverDefaultPositionOffset() { }

	// RVA: 0x3391250 Offset: 0x3391250 VA: 0x3391250
	private void ResetInGameObserverDragPositionIfNeeded() { }

	// RVA: 0x3393DA0 Offset: 0x3393DA0 VA: 0x3393DA0
	private void ApplyInGameObserverDefaultPositionOffsetIfNeeded() { }

	// RVA: 0x339049C Offset: 0x339049C VA: 0x339049C
	private void RecordInGameObserverDefaultPosition() { }

	// RVA: 0x3393EB0 Offset: 0x3393EB0 VA: 0x3393EB0
	private void RestoreInGameObserverDefaultPosition() { }

	// RVA: 0x3393B68 Offset: 0x3393B68 VA: 0x3393B68
	private Vector2 GetBound() { }

	// RVA: 0x3390CA4 Offset: 0x3390CA4 VA: 0x3390CA4
	private void AdjustQuickBtnTrans() { }

	// RVA: 0x3394030 Offset: 0x3394030 VA: 0x3394030
	private void OnRemindSuccess() { }

	// RVA: 0x33940C0 Offset: 0x33940C0 VA: 0x33940C0
	private void OnGetRemind(int data) { }

	// RVA: 0x3393AC0 Offset: 0x3393AC0 VA: 0x3393AC0
	public void SetAllReadyRemind(bool byTcpEvent = false) { }

	// RVA: 0x3394224 Offset: 0x3394224 VA: 0x3394224
	private void OnWholeBtnClick() { }

	// RVA: 0x33947FC Offset: 0x33947FC VA: 0x33947FC
	private void Update() { }

	// RVA: 0x33949EC Offset: 0x33949EC VA: 0x33949EC
	private void OnNoticeBtnClick() { }

	// RVA: 0x3394D88 Offset: 0x3394D88 VA: 0x3394D88
	private void OnQuickBtnClick() { }

	// RVA: 0x3392020 Offset: 0x3392020 VA: 0x3392020
	private bool NeedNoticeLeader() { }

	// RVA: 0x3392190 Offset: 0x3392190 VA: 0x3392190
	private bool NeedNoticeMember() { }

	[IteratorStateMachine]
	// RVA: 0x3392764 Offset: 0x3392764 VA: 0x3392764
	private IEnumerator SetButtonCoolDown(UIButton btn, float delayTime, bool needHide) { }

	// RVA: 0x33920B8 Offset: 0x33920B8 VA: 0x33920B8
	private void ShowNoticeBtnCD(bool show) { }

	// RVA: 0x3394FDC Offset: 0x3394FDC VA: 0x3394FDC
	public void SetPanelDepth(int depth) { }

	// RVA: 0x3395050 Offset: 0x3395050 VA: 0x3395050
	public bool IsDragging() { }

	// RVA: 0x33951A4 Offset: 0x33951A4 VA: 0x33951A4
	public bool IsShowingAllReadyState() { }

	// RVA: 0x3395288 Offset: 0x3395288 VA: 0x3395288
	public void SetHideNotAllReadyStateForBRReview(bool hideNotAllReadyState) { }

	// RVA: 0x3390830 Offset: 0x3390830 VA: 0x3390830
	private void ApplyBRReviewVisibilityFilter() { }

	// RVA: 0x3394C5C Offset: 0x3394C5C VA: 0x3394C5C
	private void SendMsgToLobby() { }

	// RVA: 0x3392C70 Offset: 0x3392C70 VA: 0x3392C70
	private bool IsOpenHippoCrisisLobby() { }

	// RVA: 0x339265C Offset: 0x339265C VA: 0x339265C
	private bool IsInHippoCrisisMode() { }

	// RVA: 0x339348C Offset: 0x339348C VA: 0x339348C
	private void RefreshDownloadState() { }

	[IDTag(1)]
	// RVA: 0x33952FC Offset: 0x33952FC VA: 0x33952FC
	private void OnLeaveGroup(GroupDismissNtfContext ctx) { }

	[IDTag(0)]
	// RVA: 0x33953C8 Offset: 0x33953C8 VA: 0x33953C8
	private void OnLeaveGroup(GroupLeaveNtfContext ctx) { }

	// RVA: 0x3395624 Offset: 0x3395624 VA: 0x3395624
	private void OnTeammatesDisplayStatChange() { }

	// RVA: 0x3395788 Offset: 0x3395788 VA: 0x3395788 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3395684 Offset: 0x3395684 VA: 0x3395684
	private void RefreshGroupInfoView() { }

	// RVA: 0x33958C4 Offset: 0x33958C4 VA: 0x33958C4
	private void RefreshGroupInfoViewInFriendObserver() { }

	// RVA: 0x33959F0 Offset: 0x33959F0 VA: 0x33959F0 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3395AAC Offset: 0x3395AAC VA: 0x3395AAC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3395BAC Offset: 0x3395BAC VA: 0x3395BAC
	private void <InitDragDropItem>b__38_0() { }

	// RVA: 0x3395BB0 Offset: 0x3395BB0 VA: 0x3395BB0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3395BB8 Offset: 0x3395BB8 VA: 0x3395BB8
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x3395BC0 Offset: 0x3395BC0 VA: 0x3395BC0
	public void <>iFixBaseProxy_Show() { }

	// RVA: 0x3395BC8 Offset: 0x3395BC8 VA: 0x3395BC8
	public void <>iFixBaseProxy_Hide() { }

	// RVA: 0x3395BD0 Offset: 0x3395BD0 VA: 0x3395BD0
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x3395BD8 Offset: 0x3395BD8 VA: 0x3395BD8
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass67_0 // TypeDefIndex: 21031
{

	// Fields
	public UIGroupWaitingController <>4__this; // 0x10
	public uint reDefId; // 0x18

	// Methods

	// RVA: 0x33952F4 Offset: 0x33952F4 VA: 0x33952F4
	public void .ctor() { }

	// RVA: 0x3395BE0 Offset: 0x3395BE0 VA: 0x3395BE0
	internal void <RefreshDownloadState>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <SetButtonCoolDown>d__57 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 21032
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public float delayTime; // 0x20
	public UIGroupWaitingController <>4__this; // 0x28
	public bool needHide; // 0x30
	public UIButton btn; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3394FB0 Offset: 0x3394FB0 VA: 0x3394FB0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3395DE4 Offset: 0x3395DE4 VA: 0x3395DE4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3395DE8 Offset: 0x3395DE8 VA: 0x3395DE8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3395F0C Offset: 0x3395F0C VA: 0x3395F0C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3395F14 Offset: 0x3395F14 VA: 0x3395F14 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3395F54 Offset: 0x3395F54 VA: 0x3395F54 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
