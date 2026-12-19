// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIMysteryShopLuckyTaskController : UIPopupWindowController, IEasyList, IUIModelDataChangeObserver // TypeDefIndex: 18082
{

	// Fields
	private UIMysteryShopLuckyTaskView m_View; // 0xF0
	private UIModelMysteryShop m_Model; // 0xF8
	private UIMysteryShopLuckyShareController m_LuckyShareCtrl; // 0x100
	private UIMysteryShopButtonController m_DrawButtonCtrl; // 0x108
	private UIMysteryShopButtonController m_StopButtonCtrl; // 0x110
	private UIMysteryShopButtonController m_ShareButtonCtrl; // 0x118
	private UIMysteryShopButtonController m_GoShopButtonCtrl; // 0x120
	private UIMysteryShopNumberController m_SameDiscountNumberCtrl; // 0x128
	private UIMysteryShopNumberController m_BiggerDiscountNumberCtrl; // 0x130
	private UIMysteryShopNumberController m_CurrentDiscountNumberCtrl; // 0x138
	private AudioResource m_RandomStateLoopAudioSource; // 0x140
	private UIMysteryShopLuckyTaskController.ContainerVisualState m_SameDiscountOriginalState; // 0x148
	private UIMysteryShopLuckyTaskController.ContainerVisualState m_SingleContainerOriginalState; // 0x164
	private UIMysteryShopLuckyTaskController.ContainerVisualState m_CurrentDiscountOriginalState; // 0x180
	private UIMysteryShopLuckyTaskController.ContainerVisualState m_BiggerDiscountOriginalState; // 0x19C
	private readonly List<UIMysteryShopLuckyTaskItemController.ViewData> m_TaskViewDataList; // 0x1B8
	private const float TaskItemTiltAngle = 60;
	private const float TaskItemTiltOffsetScale = 0.08;
	private float m_LastTaskScrollOffsetY; // 0x1C0
	private bool m_IsTaskListInitialized; // 0x1C4
	private UIMysteryShopLuckyTaskController.EDrawState m_DrawState; // 0x1C8
	private bool m_HasRequestedDrawResult; // 0x1CC
	private bool m_HasExecutedRedraw; // 0x1CD
	private bool m_ShowResultWithoutStopAnim; // 0x1CE
	private uint m_LeftDiscount; // 0x1D0
	private CSGetMysteryLuckyDrawNewRes m_PendingDrawResult; // 0x1D8
	private uint m_StopPresentationDelayCall; // 0x1E0
	private uint m_ShareReportDelayCall; // 0x1E4
	private bool m_HasPendingShareReport; // 0x1E8
	private const float StopPresentationDuration = 0.25;
	private const float ShareReportDelaySeconds = 2;
	private const float TaskCompletionSaoguangDelaySeconds = 0.5;
	private const float TaskCompletionNextDelaySeconds = 0.3;
	private const float PopupEnterAnimationFallbackSeconds = 0.5;
	private const string SameDrawAnimationName = "UIFX_MSHOP_General_DrawContainer_Same";
	private const string BiggerDrawAnimationName = "UIFX_MSHOP_General_DrawContainer_Bigger";
	private readonly List<UIMysteryShopLuckyTaskController.TaskCompletionAnimationEntry> m_TaskCompletionAnimationQueue; // 0x1F0
	private UIMysteryShopLuckyTaskItemController m_CurrentTaskCompletionItem; // 0x1F8
	private int m_TaskCompletionAnimationIndex; // 0x200
	private uint m_TaskCompletionAnimationDelayCall; // 0x204
	private uint m_PopupEnterAnimationDelayCall; // 0x208
	private uint m_TaskCompletionChanceCount; // 0x20C
	private bool m_IsPlayingTaskCompletionAnimations; // 0x210
	private bool m_HasOpenedPopup; // 0x211
	private bool m_IsPopupEnterAnimationFinished; // 0x212
	private Action m_OnCloseCallback; // 0x218

	// Methods

	// RVA: 0x261B860 Offset: 0x261B860 VA: 0x261B860
	public static ResourceID GetResourceID() { }

	// RVA: 0x261B914 Offset: 0x261B914 VA: 0x261B914
	public void SetCloseCallback(Action callback) { }

	// RVA: 0x261B984 Offset: 0x261B984 VA: 0x261B984 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x261CA84 Offset: 0x261CA84 VA: 0x261CA84 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x261D17C Offset: 0x261D17C VA: 0x261D17C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x261D214 Offset: 0x261D214 VA: 0x261D214 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x261D2BC Offset: 0x261D2BC VA: 0x261D2BC Slot: 73
	public override void OnPopupWindowListChange() { }

	// RVA: 0x261D3DC Offset: 0x261D3DC VA: 0x261D3DC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x261C5B0 Offset: 0x261C5B0 VA: 0x261C5B0
	private void InitTaskEasyList() { }

	// RVA: 0x261C67C Offset: 0x261C67C VA: 0x261C67C
	private void InitCdn() { }

	// RVA: 0x261C9B8 Offset: 0x261C9B8 VA: 0x261C9B8
	private void RefreshByModel() { }

	// RVA: 0x261D9E8 Offset: 0x261D9E8 VA: 0x261D9E8
	private void RefreshCommonLabels(CSGetMysteryShopInfoNewRes info) { }

	// RVA: 0x261DAF0 Offset: 0x261DAF0 VA: 0x261DAF0
	private void ShowShareOnlyState(CSGetMysteryShopInfoNewRes info) { }

	// RVA: 0x261DE20 Offset: 0x261DE20 VA: 0x261DE20
	private void ShowInitDrawState(CSGetMysteryShopInfoNewRes info) { }

	// RVA: 0x261EC80 Offset: 0x261EC80 VA: 0x261EC80
	private void ShowDrawingState() { }

	// RVA: 0x261F238 Offset: 0x261F238 VA: 0x261F238
	private void ShowWaitingResultState(bool showResultWithoutStopAnim) { }

	// RVA: 0x261F414 Offset: 0x261F414 VA: 0x261F414
	private void OnStopPresentationFinished() { }

	// RVA: 0x261F4C8 Offset: 0x261F4C8 VA: 0x261F4C8
	private void TryShowPendingDrawResult() { }

	// RVA: 0x261F550 Offset: 0x261F550 VA: 0x261F550
	private void ShowResult(CSGetMysteryLuckyDrawNewRes result) { }

	// RVA: 0x261EB94 Offset: 0x261EB94 VA: 0x261EB94
	private void RefreshDrawTipVisibility() { }

	// RVA: 0x261E174 Offset: 0x261E174 VA: 0x261E174
	private void RefreshLeftTimes(CSGetMysteryShopInfoNewRes info) { }

	// RVA: 0x261E1F8 Offset: 0x261E1F8 VA: 0x261E1F8
	private void RefreshTaskTip(CSGetMysteryShopInfoNewRes info) { }

	// RVA: 0x261E55C Offset: 0x261E55C VA: 0x261E55C
	private void RefreshTaskList(bool enableInteraction) { }

	// RVA: 0x261CC04 Offset: 0x261CC04 VA: 0x261CC04
	private void TryStartTaskCompletionAnimations() { }

	// RVA: 0x2620068 Offset: 0x2620068 VA: 0x2620068
	private bool HasPlayableTaskCompletionAnimations() { }

	// RVA: 0x2620238 Offset: 0x2620238 VA: 0x2620238
	private void HideTaskCompletionAnimationControls() { }

	// RVA: 0x2620738 Offset: 0x2620738 VA: 0x2620738 Slot: 63
	protected override void OnTweenAnimationFinish() { }

	// RVA: 0x26207A4 Offset: 0x26207A4 VA: 0x26207A4
	private void OnPopupEnterAnimationFinished() { }

	// RVA: 0x26204E8 Offset: 0x26204E8 VA: 0x26204E8
	private void PlayNextTaskCompletionAnimation() { }

	// RVA: 0x2620F5C Offset: 0x2620F5C VA: 0x2620F5C
	private void PlayTaskCompletionFly() { }

	// RVA: 0x2620C70 Offset: 0x2620C70 VA: 0x2620C70
	private void OnTaskCompletionFlyFinished() { }

	// RVA: 0x2620850 Offset: 0x2620850 VA: 0x2620850
	private void FinishTaskCompletionAnimations() { }

	// RVA: 0x2620364 Offset: 0x2620364 VA: 0x2620364
	private void SetTaskItemInteractionEnabled(bool enabled) { }

	// RVA: 0x261FC28 Offset: 0x261FC28 VA: 0x261FC28
	private void SetLeftTimesText(uint chance) { }

	// RVA: 0x261D78C Offset: 0x261D78C VA: 0x261D78C
	private void ClearTaskCompletionAnimationDelayCall() { }

	// RVA: 0x261D848 Offset: 0x261D848 VA: 0x261D848
	private void ClearPopupEnterAnimationDelayCall() { }

	// RVA: 0x262146C Offset: 0x262146C VA: 0x262146C
	private void PlayDrawButtonSaoguang() { }

	// RVA: 0x2621770 Offset: 0x2621770 VA: 0x2621770
	private void LateUpdate() { }

	// RVA: 0x261FE10 Offset: 0x261FE10 VA: 0x261FE10
	private void RefreshTaskItemTiltByScrollOffset(bool forceRefresh) { }

	// RVA: 0x261FD54 Offset: 0x261FD54 VA: 0x261FD54
	private float GetTaskItemBaseOffsetX(int taskCount) { }

	// RVA: 0x26218AC Offset: 0x26218AC VA: 0x26218AC
	private void RefreshLuckyTaskUpdateInfo() { }

	// RVA: 0x261EA98 Offset: 0x261EA98 VA: 0x261EA98
	private bool IsTaskListLocked() { }

	// RVA: 0x261EB24 Offset: 0x261EB24 VA: 0x261EB24
	private void SetDrawButtonEnabled(bool enabled) { }

	// RVA: 0x261C800 Offset: 0x261C800 VA: 0x261C800
	private void SetTaskMaskActive(bool active, bool showTaskLimitLabel = true) { }

	// RVA: 0x261D6D0 Offset: 0x261D6D0 VA: 0x261D6D0
	private void ClearStopPresentationDelayCall() { }

	// RVA: 0x261E3FC Offset: 0x261E3FC VA: 0x261E3FC
	private void SetSameRightDiscountVisible(bool visible) { }

	// RVA: 0x261E4C0 Offset: 0x261E4C0 VA: 0x261E4C0
	private void SetDiscountSaoguangVisible(bool visible) { }

	// RVA: 0x261C420 Offset: 0x261C420 VA: 0x261C420
	private UIMysteryShopLuckyTaskController.ContainerVisualState GetContainerVisualState(GameObject container) { }

	// RVA: 0x261EF68 Offset: 0x261EF68 VA: 0x261EF68
	private void RestoreDiscountContainerVisualStates() { }

	// RVA: 0x2621BCC Offset: 0x2621BCC VA: 0x2621BCC
	private void RestoreContainerVisualState(GameObject container, UIMysteryShopLuckyTaskController.ContainerVisualState state) { }

	// RVA: 0x2621D34 Offset: 0x2621D34 VA: 0x2621D34
	private void OnBtnDrawClick() { }

	// RVA: 0x2621EC8 Offset: 0x2621EC8 VA: 0x2621EC8
	private void OnBtnStopClick() { }

	// RVA: 0x2622180 Offset: 0x2622180 VA: 0x2622180
	private void OnCloseAreaClick() { }

	// RVA: 0x2622030 Offset: 0x2622030 VA: 0x2622030
	private void RequestDrawResult(bool showResultWithoutStopAnim) { }

	// RVA: 0x261F098 Offset: 0x261F098 VA: 0x261F098
	private void PlayRandomStateSound() { }

	// RVA: 0x261D564 Offset: 0x261D564 VA: 0x261D564
	private void StopRandomStateSound(bool playStopSound) { }

	// RVA: 0x2622204 Offset: 0x2622204 VA: 0x2622204
	private void HandleDrawResult(CSGetMysteryLuckyDrawNewRes result) { }

	// RVA: 0x26222CC Offset: 0x26222CC VA: 0x26222CC
	private void OnBtnShareClick() { }

	// RVA: 0x26227F4 Offset: 0x26227F4 VA: 0x26227F4
	private void OnTaskGo(MysteryShopTask taskData) { }

	// RVA: 0x262290C Offset: 0x262290C VA: 0x262290C
	private void OnTaskShare(MysteryShopTask taskData) { }

	// RVA: 0x2622418 Offset: 0x2622418 VA: 0x2622418
	private bool ShareCurrentDiscount() { }

	// RVA: 0x262298C Offset: 0x262298C VA: 0x262298C
	private void ScheduleShareReport() { }

	// RVA: 0x261D904 Offset: 0x261D904 VA: 0x261D904
	private void ReportPendingShareImmediately() { }

	// RVA: 0x2622AB4 Offset: 0x2622AB4 VA: 0x2622AB4 Slot: 81
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2622B40 Offset: 0x2622B40 VA: 0x2622B40 Slot: 80
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2622CD8 Offset: 0x2622CD8 VA: 0x2622CD8 Slot: 78
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x2622DB8 Offset: 0x2622DB8 VA: 0x2622DB8 Slot: 79
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x2622E28 Offset: 0x2622E28 VA: 0x2622E28
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2622F10 Offset: 0x2622F10 VA: 0x2622F10
	private void <InitCdn>b__58_0() { }

	[CompilerGenerated]
	// RVA: 0x2622F84 Offset: 0x2622F84 VA: 0x2622F84
	private void <ShareCurrentDiscount>b__109_0() { }

	// RVA: 0x2622FB4 Offset: 0x2622FB4 VA: 0x2622FB4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2622FBC Offset: 0x2622FBC VA: 0x2622FBC
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2622FC4 Offset: 0x2622FC4 VA: 0x2622FC4
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x2622FCC Offset: 0x2622FCC VA: 0x2622FCC
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x2622FD4 Offset: 0x2622FD4 VA: 0x2622FD4
	public void <>iFixBaseProxy_OnPopupWindowListChange() { }

	// RVA: 0x2622FDC Offset: 0x2622FDC VA: 0x2622FDC
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x2622FE4 Offset: 0x2622FE4 VA: 0x2622FE4
	public void <>iFixBaseProxy_OnTweenAnimationFinish() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EDrawState // TypeDefIndex: 18079
{

	// Fields
	public int value__; // 0x0
	public const UIMysteryShopLuckyTaskController.EDrawState Init = 0;
	public const UIMysteryShopLuckyTaskController.EDrawState Drawing = 1;
	public const UIMysteryShopLuckyTaskController.EDrawState WaitingResult = 2;
	public const UIMysteryShopLuckyTaskController.EDrawState Result = 3;
	public const UIMysteryShopLuckyTaskController.EDrawState ShareOnly = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private struct ContainerVisualState // TypeDefIndex: 18080
{

	// Fields
	public Vector3 LocalScale; // 0x0
	public Vector3 LocalPosition; // 0xC
	public float Alpha; // 0x18
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class TaskCompletionAnimationEntry // TypeDefIndex: 18081
{

	// Fields
	public MysteryShopTask TaskData; // 0x10
	public int ListIndex; // 0x18

	// Methods

	// RVA: 0x262035C Offset: 0x262035C VA: 0x262035C
	public void .ctor() { }
}
