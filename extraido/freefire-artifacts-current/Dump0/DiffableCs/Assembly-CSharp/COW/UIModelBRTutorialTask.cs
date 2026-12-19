// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelBRTutorialTask : UIBaseModel // TypeDefIndex: 25462
{

	// Fields
	public const uint PropID_TaskStateChanged = 2;
	public const uint PropID_TaskCompleted = 4;
	private const int RequiredEquipmentLevel = 3;
	private const float FinalTaskPhaseSwitchDelay = 1.2;
	private readonly BRTutorialTaskConfig m_TaskConfig; // 0x20
	private readonly HashSet<uint> m_CompletedTasks; // 0x28
	private readonly HashSet<uint> m_PendingCompletedTasks; // 0x30
	private uint m_CurrentPhaseId; // 0x38
	private uint m_PendingPhaseSwitchDelayId; // 0x3C
	private uint m_PendingPhaseSwitchFromPhaseId; // 0x40
	private uint m_PendingPhaseSwitchToPhaseId; // 0x44
	private bool m_IsTaskFeatureActive; // 0x48
	private bool m_IsEventRegistered; // 0x49
	private EventDispatcher m_RegisteredEventDispatcher; // 0x50

	// Methods

	// RVA: 0x46E73F0 Offset: 0x46E73F0 VA: 0x46E73F0 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x46E7450 Offset: 0x46E7450 VA: 0x46E7450
	public string GetPhaseTitle(uint phaseId) { }

	// RVA: 0x46E74C0 Offset: 0x46E74C0 VA: 0x46E74C0
	public string GetTaskDescription(uint taskId) { }

	// RVA: 0x46E7530 Offset: 0x46E7530 VA: 0x46E7530
	public bool TryMatchTrigger(EBRTutorialTaskTriggerType triggerType, out uint taskId) { }

	// RVA: 0x46E75B8 Offset: 0x46E75B8 VA: 0x46E75B8
	public bool TryGetTaskAgentLink(uint taskId, out uint agentLink) { }

	// RVA: 0x46E7640 Offset: 0x46E7640 VA: 0x46E7640
	public int GetTaskProgressCount(uint taskId) { }

	// RVA: 0x46E7788 Offset: 0x46E7788 VA: 0x46E7788
	private static int GetEquippedPrimaryWeaponCount() { }

	// RVA: 0x46E793C Offset: 0x46E793C VA: 0x46E793C
	public bool TryGetCurrentPhaseContent(List<uint> uncompletedTasks, out uint phaseId) { }

	// RVA: 0x46E7C04 Offset: 0x46E7C04 VA: 0x46E7C04 Slot: 4
	public override void Init() { }

	// RVA: 0x46E7D04 Offset: 0x46E7D04 VA: 0x46E7D04 Slot: 11
	protected override void OnCleanup() { }

	// RVA: 0x46E7D7C Offset: 0x46E7D7C VA: 0x46E7D7C Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x46E7DF4 Offset: 0x46E7DF4 VA: 0x46E7DF4
	public void OnLocalMapMarkChanged(ODCBFLLAEKD markPointType) { }

	// RVA: 0x46E8AF4 Offset: 0x46E8AF4 VA: 0x46E8AF4
	private void OnTreasuryStateUpdated(UiUpdateTreasuryStateContext ctx) { }

	// RVA: 0x46E8228 Offset: 0x46E8228 VA: 0x46E8228
	private bool TryMatchLocalMapMarkTask(ODCBFLLAEKD markPointType, out uint taskId) { }

	// RVA: 0x46E90DC Offset: 0x46E90DC VA: 0x46E90DC
	public void ResetForMatchStart() { }

	// RVA: 0x46E922C Offset: 0x46E922C VA: 0x46E922C
	public void StartTaskFeature() { }

	// RVA: 0x46E913C Offset: 0x46E913C VA: 0x46E913C
	private void ResetTaskState() { }

	// RVA: 0x46EA2D0 Offset: 0x46EA2D0 VA: 0x46EA2D0
	private void OnLocalPlayerLanding() { }

	// RVA: 0x46EA46C Offset: 0x46EA46C VA: 0x46EA46C
	private void OnBigMapVisibilityChange(bool isVisible) { }

	// RVA: 0x46EA764 Offset: 0x46EA764 VA: 0x46EA764
	private void OnEquipmentEquipStateChanged(GEvent data) { }

	// RVA: 0x46EABA8 Offset: 0x46EABA8 VA: 0x46EABA8
	private void OnInGameShopBuyResult(int buyResult) { }

	// RVA: 0x46E9C70 Offset: 0x46E9C70 VA: 0x46E9C70
	private void CheckEquipmentTaskCompletion() { }

	// RVA: 0x46EAB40 Offset: 0x46EAB40 VA: 0x46EAB40
	private static bool IsEquipmentTaskSlot(PBJFPNMNEIK slot) { }

	// RVA: 0x46E782C Offset: 0x46E782C VA: 0x46E782C
	private static AACOHFNEAJJ GetLocalInventoryManager() { }

	// RVA: 0x46EAFFC Offset: 0x46EAFFC VA: 0x46EAFFC
	private static int GetEquippedItemLevel(AACOHFNEAJJ inventoryManager, PBJFPNMNEIK slot) { }

	// RVA: 0x46EAF94 Offset: 0x46EAF94 VA: 0x46EAF94
	private static bool IsSuccessfulInGameShopBuyResult(JPFEEMCJEEO result) { }

	// RVA: 0x46E8D58 Offset: 0x46E8D58 VA: 0x46E8D58
	private void CompleteTutorialTaskByTrigger(EBRTutorialTaskTriggerType triggerType) { }

	// RVA: 0x46E82CC Offset: 0x46E82CC VA: 0x46E82CC
	private void CompleteTutorialTask(uint taskId) { }

	// RVA: 0x46EB87C Offset: 0x46EB87C VA: 0x46EB87C
	private void SetTaskPhase(uint phaseId) { }

	// RVA: 0x46EB6C0 Offset: 0x46EB6C0 VA: 0x46EB6C0
	private void SchedulePhaseSwitch(uint nextPhaseId, float delaySeconds) { }

	// RVA: 0x46EBCC4 Offset: 0x46EBCC4 VA: 0x46EBCC4
	private void RequestPhaseSwitch(uint nextPhaseId) { }

	// RVA: 0x46EBF10 Offset: 0x46EBF10 VA: 0x46EBF10
	private void OnPhaseSwitchReady(uint id, uint id1) { }

	// RVA: 0x46EC384 Offset: 0x46EC384 VA: 0x46EC384
	private static bool TryGetPhaseSwitchEventData(uint from, uint next, out uint fromPhaseId, out uint nextPhaseId) { }

	// RVA: 0x46E9E4C Offset: 0x46E9E4C VA: 0x46E9E4C
	private void CancelPendingPhaseSwitch() { }

	// RVA: 0x46EB5D8 Offset: 0x46EB5D8 VA: 0x46EB5D8
	private bool ShouldWaitForLandingBeforePhaseSwitch(uint nextPhaseId) { }

	// RVA: 0x46EB08C Offset: 0x46EB08C VA: 0x46EB08C
	private bool ShouldIgnoreOutOfPhaseTaskCompletion(uint taskId) { }

	// RVA: 0x46EC40C Offset: 0x46EC40C VA: 0x46EC40C
	private bool IsPostLandingPhase(uint phaseId) { }

	// RVA: 0x46E9668 Offset: 0x46E9668 VA: 0x46E9668
	private uint GetPostLandingPhaseOrInvalid() { }

	// RVA: 0x46E96E8 Offset: 0x46E96E8 VA: 0x46E96E8
	private bool TrySwitchToPostLandingPhase() { }

	// RVA: 0x46E94C8 Offset: 0x46E94C8 VA: 0x46E94C8
	public static bool IsLocalPlayerLanded() { }

	// RVA: 0x46EB3B8 Offset: 0x46EB3B8 VA: 0x46EB3B8
	private bool AreAllPhaseTasksCompleted(uint phaseId) { }

	// RVA: 0x46E8EF4 Offset: 0x46E8EF4 VA: 0x46E8EF4
	private bool IsTaskInPhase(uint phaseId, uint taskId) { }

	// RVA: 0x46EB948 Offset: 0x46EB948 VA: 0x46EB948
	private void CompletePendingTasksForCurrentPhase() { }

	// RVA: 0x46E98C8 Offset: 0x46E98C8 VA: 0x46E98C8
	private void RegisterGameEvents() { }

	// RVA: 0x46E9F34 Offset: 0x46E9F34 VA: 0x46E9F34
	private void UnregisterGameEvents() { }

	// RVA: 0x46E7C7C Offset: 0x46E7C7C VA: 0x46E7C7C
	private void ResetState() { }

	// RVA: 0x46EC498 Offset: 0x46EC498 VA: 0x46EC498
	public void .ctor() { }

	// RVA: 0x46EC584 Offset: 0x46EC584 VA: 0x46EC584
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x46EC58C Offset: 0x46EC58C VA: 0x46EC58C
	public void <>iFixBaseProxy_OnCleanup() { }

	// RVA: 0x46EC594 Offset: 0x46EC594 VA: 0x46EC594
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass43_0 // TypeDefIndex: 25461
{

	// Fields
	public UIModelBRTutorialTask <>4__this; // 0x10
	public uint nextPhaseId; // 0x18

	// Methods

	// RVA: 0x46EBCBC Offset: 0x46EBCBC VA: 0x46EBCBC
	public void .ctor() { }

	// RVA: 0x46EC59C Offset: 0x46EC59C VA: 0x46EC59C
	internal void <SchedulePhaseSwitch>b__0() { }
}
