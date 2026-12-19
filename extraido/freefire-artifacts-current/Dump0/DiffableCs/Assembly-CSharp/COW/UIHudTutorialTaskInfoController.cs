// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudTutorialTaskInfoController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 22180
{

	// Fields
	private const uint InvalidPhaseId = 0;
	private static readonly Color MainGoalDangerColor; // 0x0
	private UIHudTutorialTaskInfoView m_View; // 0xB0
	private UIModelBRTutorialTask m_TutorialTaskModel; // 0xB8
	private readonly List<HudTutorialTaskPayload> m_ActiveTasks; // 0xC0
	private readonly List<UIHudTutorialTaskItemController> m_TaskItemControllers; // 0xC8
	private readonly Queue<uint> m_PendingCompletionTasks; // 0xD0
	private readonly List<uint> m_UncompletedTaskBuffer; // 0xD8
	private int m_CompletionPresentationVersion; // 0xE0
	private bool m_EnableHud; // 0xE4
	private bool m_PickupListBlocksGoals; // 0xE5
	private bool m_BigMapBlocksGoals; // 0xE6
	private bool m_IsPlayingCompletion; // 0xE7
	private uint m_PlayingCompletionTaskId; // 0xE8
	private uint m_InterruptedCompletionTaskId; // 0xEC
	private bool m_AutoCollapseAfterCompletionBatch; // 0xF0
	private bool m_UserExpanded; // 0xF1
	private bool m_PhasePanelClosedAfterAllTasksCompleted; // 0xF2
	private Color m_MainLabelDefaultColor; // 0xF4
	private string m_LocMainInSafe; // 0x108
	private string m_LocMainOutside; // 0x110
	private uint m_AutoCollapseDelayId; // 0x118
	private uint m_CurrentPhaseId; // 0x11C
	private uint m_PendingPhaseSwitchFromPhaseId; // 0x120
	private uint m_PendingPhaseSwitchToPhaseId; // 0x124

	// Methods

	// RVA: 0x3995130 Offset: 0x3995130 VA: 0x3995130
	public static ResourceID GetResourceID() { }

	// RVA: 0x39951DC Offset: 0x39951DC VA: 0x39951DC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3995C88 Offset: 0x3995C88 VA: 0x3995C88 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3996100 Offset: 0x3996100 VA: 0x3996100
	public void SetHudEnabled(bool enabled) { }

	// RVA: 0x3997160 Offset: 0x3997160 VA: 0x3997160
	public void SetPhaseContent(uint phaseId, IList<uint> taskIds) { }

	// RVA: 0x399802C Offset: 0x399802C VA: 0x399802C
	public void MarkTaskCompleted(uint taskId) { }

	// RVA: 0x399874C Offset: 0x399874C VA: 0x399874C
	private bool HasPendingTaskCompletions() { }

	// RVA: 0x39987F8 Offset: 0x39987F8 VA: 0x39987F8
	private bool ShouldDeferPhaseSwitch() { }

	// RVA: 0x399587C Offset: 0x399587C VA: 0x399587C
	private void RefreshFromTaskModel() { }

	// RVA: 0x39989E8 Offset: 0x39989E8 VA: 0x39989E8
	private void OnPhaseSwitchRequest(uint id, uint id1) { }

	// RVA: 0x3996AFC Offset: 0x3996AFC VA: 0x3996AFC
	private void TryDispatchPendingPhaseSwitchReady() { }

	// RVA: 0x3995E64 Offset: 0x3995E64 VA: 0x3995E64
	private void ClearPendingPhaseSwitchRequest() { }

	// RVA: 0x3998C94 Offset: 0x3998C94 VA: 0x3998C94
	private static bool TryGetPhaseSwitchEventData(uint from, uint next, out uint fromPhaseId, out uint nextPhaseId) { }

	// RVA: 0x3998D24 Offset: 0x3998D24 VA: 0x3998D24
	private void SetExpanded(bool expanded) { }

	// RVA: 0x3999354 Offset: 0x3999354 VA: 0x3999354
	private void OnClickToggleExpand() { }

	// RVA: 0x399942C Offset: 0x399942C VA: 0x399942C
	private bool HasPhaseContent() { }

	// RVA: 0x3998E44 Offset: 0x3998E44 VA: 0x3998E44
	private bool ShouldShowPhasePanel() { }

	// RVA: 0x39994BC Offset: 0x39994BC VA: 0x39994BC
	private void OnBigMapVisibilityChange(bool visible) { }

	// RVA: 0x39995FC Offset: 0x39995FC VA: 0x39995FC
	private void OnEnterPickupArea(GEvent data) { }

	// RVA: 0x399972C Offset: 0x399972C VA: 0x399972C
	private void OnExitPickupArea() { }

	// RVA: 0x3999664 Offset: 0x3999664 VA: 0x3999664
	private void SyncPickupListBlockState() { }

	// RVA: 0x399978C Offset: 0x399978C VA: 0x399978C
	private bool IsPickupListPanelShowing() { }

	// RVA: 0x3999934 Offset: 0x3999934 VA: 0x3999934
	private void OnSafeZoneCheckDamageChange(bool needShowDamage) { }

	// RVA: 0x3999ADC Offset: 0x3999ADC VA: 0x3999ADC
	private void OnGoalGateChanged() { }

	// RVA: 0x3998968 Offset: 0x3998968 VA: 0x3998968
	private bool IsGoalBlocked() { }

	// RVA: 0x3999C00 Offset: 0x3999C00 VA: 0x3999C00
	private void InterruptCurrentCompletionAnimation() { }

	// RVA: 0x39998B0 Offset: 0x39998B0 VA: 0x39998B0
	private void SetPickupListBlockState(bool blocksGoals) { }

	// RVA: 0x3999578 Offset: 0x3999578 VA: 0x3999578
	private void SetBigMapBlockState(bool blocksGoals) { }

	// RVA: 0x3999DD0 Offset: 0x3999DD0 VA: 0x3999DD0
	private bool CanPlayTaskCompletion() { }

	// RVA: 0x39963B8 Offset: 0x39963B8 VA: 0x39963B8
	private void ApplyGoalVisibility() { }

	// RVA: 0x3997CB0 Offset: 0x3997CB0 VA: 0x3997CB0
	private void ApplyPhasePanelLayout() { }

	// RVA: 0x3999EAC Offset: 0x3999EAC VA: 0x3999EAC
	private void RefreshMainGoalFromSafeZone() { }

	// RVA: 0x3999A70 Offset: 0x3999A70 VA: 0x3999A70
	private void ApplyMainGoalSafeZoneState(bool inSafe) { }

	// RVA: 0x3999F90 Offset: 0x3999F90 VA: 0x3999F90
	private static bool ComputeLocalPlayerInSafeZone() { }

	// RVA: 0x399A15C Offset: 0x399A15C VA: 0x399A15C
	private void ApplyMainGoalVisual(bool inSafeZone) { }

	// RVA: 0x3997A14 Offset: 0x3997A14 VA: 0x3997A14
	private void RefreshTaskList() { }

	// RVA: 0x399A754 Offset: 0x399A754 VA: 0x399A754
	private void RepositionTaskList() { }

	// RVA: 0x3998F98 Offset: 0x3998F98 VA: 0x3998F98
	private void SetGameObjectActiveAndRepositionInfo(GameObject target, bool active) { }

	// RVA: 0x3998338 Offset: 0x3998338 VA: 0x3998338
	private bool HasActiveTask(uint taskId) { }

	// RVA: 0x3998464 Offset: 0x3998464 VA: 0x3998464
	private void QueueTaskCompletion(uint taskId) { }

	// RVA: 0x39964C0 Offset: 0x39964C0 VA: 0x39964C0
	private void TryPlayNextTaskCompletion() { }

	// RVA: 0x399ACF4 Offset: 0x399ACF4 VA: 0x399ACF4
	private void PlayTaskCompletionAtIndex(int index) { }

	// RVA: 0x399B22C Offset: 0x399B22C VA: 0x399B22C
	private void RefreshActiveTaskProgress(int index) { }

	// RVA: 0x399B488 Offset: 0x399B488 VA: 0x399B488
	private void FinishTaskCompletion(uint taskId, int version) { }

	// RVA: 0x3997DD0 Offset: 0x3997DD0 VA: 0x3997DD0
	private void TryHidePhasePanelAfterAllTasksCompleted() { }

	// RVA: 0x399A854 Offset: 0x399A854 VA: 0x399A854
	private void RemoveCompletedTaskFromHud(uint taskId) { }

	// RVA: 0x399BA34 Offset: 0x399BA34 VA: 0x399BA34
	private void TryAutoCollapseAfterCompletionBatch() { }

	// RVA: 0x3996304 Offset: 0x3996304 VA: 0x3996304
	private void ClearCompletionPresentationState() { }

	// RVA: 0x3999C90 Offset: 0x3999C90 VA: 0x3999C90
	private void StopTaskItemCompletionSequences() { }

	// RVA: 0x399A428 Offset: 0x399A428 VA: 0x399A428
	private void EnsureTaskItemCount(int targetCount) { }

	// RVA: 0x3995F80 Offset: 0x3995F80 VA: 0x3995F80
	private void ClearTaskItems() { }

	// RVA: 0x39990C4 Offset: 0x39990C4 VA: 0x39990C4
	private void ApplyTaskListExpandedState(bool expanded, bool animateExpand) { }

	// RVA: 0x399C070 Offset: 0x399C070 VA: 0x399C070
	private void ResetScrollViewPosition() { }

	// RVA: 0x3995BBC Offset: 0x3995BBC VA: 0x3995BBC
	private void BindTaskListDragViewIgnorePlayerInput() { }

	// RVA: 0x399BAF4 Offset: 0x399BAF4 VA: 0x399BAF4
	private void ScheduleAutoCollapse() { }

	// RVA: 0x3995EC4 Offset: 0x3995EC4 VA: 0x3995EC4
	private void CancelAutoCollapseDelay() { }

	// RVA: 0x399C158 Offset: 0x399C158 VA: 0x399C158 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x399C2A8 Offset: 0x399C2A8 VA: 0x399C2A8 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x39978B8 Offset: 0x39978B8 VA: 0x39978B8
	private object[] GetDescriptionFormatArgs(uint taskId) { }

	// RVA: 0x399C334 Offset: 0x399C334 VA: 0x399C334
	public void .ctor() { }

	// RVA: 0x399C53C Offset: 0x399C53C VA: 0x399C53C
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x399C590 Offset: 0x399C590 VA: 0x399C590
	private void <ScheduleAutoCollapse>b__79_0() { }

	// RVA: 0x399C59C Offset: 0x399C59C VA: 0x399C59C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x399C5A4 Offset: 0x399C5A4 VA: 0x399C5A4
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass63_0 // TypeDefIndex: 22176
{

	// Fields
	public uint taskId; // 0x10

	// Methods

	// RVA: 0x399A84C Offset: 0x399A84C VA: 0x399A84C
	public void .ctor() { }

	// RVA: 0x399C5AC Offset: 0x399C5AC VA: 0x399C5AC
	internal bool <HasActiveTask>b__0(HudTutorialTaskPayload t) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass65_0 // TypeDefIndex: 22177
{

	// Fields
	public uint taskId; // 0x10

	// Methods

	// RVA: 0x399ACEC Offset: 0x399ACEC VA: 0x399ACEC
	public void .ctor() { }

	// RVA: 0x399C5D0 Offset: 0x399C5D0 VA: 0x399C5D0
	internal bool <TryPlayNextTaskCompletion>b__0(HudTutorialTaskPayload t) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass66_0 // TypeDefIndex: 22178
{

	// Fields
	public uint taskId; // 0x10
	public UIHudTutorialTaskInfoController <>4__this; // 0x18
	public int version; // 0x20

	// Methods

	// RVA: 0x399B224 Offset: 0x399B224 VA: 0x399B224
	public void .ctor() { }

	// RVA: 0x399C5F4 Offset: 0x399C5F4 VA: 0x399C5F4
	internal bool <PlayTaskCompletionAtIndex>b__0(HudTutorialTaskPayload t) { }

	// RVA: 0x399C618 Offset: 0x399C618 VA: 0x399C618
	internal void <PlayTaskCompletionAtIndex>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass70_0 // TypeDefIndex: 22179
{

	// Fields
	public uint taskId; // 0x10

	// Methods

	// RVA: 0x399BAEC Offset: 0x399BAEC VA: 0x399BAEC
	public void .ctor() { }

	// RVA: 0x399C63C Offset: 0x399C63C VA: 0x399C63C
	internal bool <RemoveCompletedTaskFromHud>b__0(HudTutorialTaskPayload t) { }
}
