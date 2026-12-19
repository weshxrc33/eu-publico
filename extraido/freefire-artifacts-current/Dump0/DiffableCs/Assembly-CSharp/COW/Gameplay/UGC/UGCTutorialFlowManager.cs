// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCTutorialFlowManager // TypeDefIndex: 33230
{

	// Fields
	private const string TASK_COMPLETE_HINT_LOC_KEY = "T_54_XJ_NEWBIE_TASK_COMP";
	private UGCTutorialSequenceData m_SequenceData; // 0x10
	private UGCTutorialGuideManager m_GuideManager; // 0x18
	private UGCTutorialRestrictionManager m_RestrictionManager; // 0x20
	private UGCTutorialAtomicTaskBase m_CurrentAtomicTask; // 0x28
	private int m_LevelIndex; // 0x30
	private int m_TaskIndex; // 0x34
	private int m_AtomicIndex; // 0x38
	private bool m_IsRunning; // 0x3C
	private bool m_IsSequenceComplete; // 0x3D
	private bool m_AvoidSendEventLog; // 0x3E
	private bool m_TaskAcceptLogged; // 0x3F
	private float m_TaskAcceptedRealtime; // 0x40
	private float m_TaskAccumulatedDialogueSec; // 0x44
	private bool m_InDialoguePhase; // 0x48
	private float m_DialoguePhaseStartRealtime; // 0x4C
	private int m_DelayDialogue; // 0x50
	private uint m_TaskCompletePresentationDelayCallId; // 0x54
	private bool m_IsWaitingTaskCompletePresentation; // 0x58
	private Dictionary<string, UGCTutorialContextData> m_ContextStore; // 0x60

	// Properties
	public UGCTutorialGuideManager GuideManager { get; }
	public UGCTutorialRestrictionManager RestrictionManager { get; }
	public bool IsRunning { get; }
	public int CurrentLevelIndex { get; }
	public int CurrentTaskIndex { get; }
	public int CurrentAtomicIndex { get; }
	public int DelayDialogue { get; set; }
	public bool AvoidSendEventLog { get; set; }

	// Methods

	// RVA: 0x58C7FC8 Offset: 0x58C7FC8 VA: 0x58C7FC8
	public UGCTutorialGuideManager get_GuideManager() { }

	// RVA: 0x58C8028 Offset: 0x58C8028 VA: 0x58C8028
	public UGCTutorialRestrictionManager get_RestrictionManager() { }

	// RVA: 0x58C8088 Offset: 0x58C8088 VA: 0x58C8088
	public bool get_IsRunning() { }

	// RVA: 0x58C80E8 Offset: 0x58C80E8 VA: 0x58C80E8
	public int get_CurrentLevelIndex() { }

	// RVA: 0x58C8148 Offset: 0x58C8148 VA: 0x58C8148
	public int get_CurrentTaskIndex() { }

	// RVA: 0x58C81A8 Offset: 0x58C81A8 VA: 0x58C81A8
	public int get_CurrentAtomicIndex() { }

	// RVA: 0x58C8208 Offset: 0x58C8208 VA: 0x58C8208
	public int get_DelayDialogue() { }

	// RVA: 0x58C8268 Offset: 0x58C8268 VA: 0x58C8268
	public void set_DelayDialogue(int value) { }

	// RVA: 0x58C82D0 Offset: 0x58C82D0 VA: 0x58C82D0
	public bool get_AvoidSendEventLog() { }

	// RVA: 0x58C8330 Offset: 0x58C8330 VA: 0x58C8330
	public void set_AvoidSendEventLog(bool value) { }

	// RVA: 0x58C8398 Offset: 0x58C8398 VA: 0x58C8398
	public void Init(UGCTutorialSequenceData data) { }

	// RVA: 0x58C8B54 Offset: 0x58C8B54 VA: 0x58C8B54
	public void StartFlow() { }

	// RVA: 0x58C946C Offset: 0x58C946C VA: 0x58C946C
	public void Dispose() { }

	// RVA: 0x58C90E8 Offset: 0x58C90E8 VA: 0x58C90E8
	private void StartCurrentAtomicTask() { }

	// RVA: 0x58C9EB8 Offset: 0x58C9EB8 VA: 0x58C9EB8
	private void CacheCurrentLevelConfigForLoading() { }

	// RVA: 0x58C9FC0 Offset: 0x58C9FC0 VA: 0x58C9FC0
	private void ApplyCameraPoseForCurrentTask(UGCTutorialAtomicTaskData atomicData) { }

	// RVA: 0x58CA584 Offset: 0x58CA584 VA: 0x58CA584
	private void ApplyCameraPose(UGCTutorialCameraPoseData pose, string taskId) { }

	// RVA: 0x58CAB1C Offset: 0x58CAB1C VA: 0x58CAB1C
	private bool TryParseCameraMode(string value, out KAOLGHLDAKI mode) { }

	// RVA: 0x58CAE5C Offset: 0x58CAE5C VA: 0x58CAE5C
	private bool TryParseCameraProjection(string value, out AJKAEGHPPCJ projection) { }

	// RVA: 0x58CB09C Offset: 0x58CB09C VA: 0x58CB09C
	private bool StringEquals(string a, string b) { }

	// RVA: 0x58CB124 Offset: 0x58CB124 VA: 0x58CB124
	private void OnAllBlockingGuidesComplete() { }

	// RVA: 0x58CBDA4 Offset: 0x58CBDA4 VA: 0x58CBDA4
	private void OnAtomicTaskComplete() { }

	[IDTag(1)]
	// RVA: 0x58CB618 Offset: 0x58CB618 VA: 0x58CB618
	private void AdvanceToNext() { }

	[IDTag(0)]
	// RVA: 0x58CC3D4 Offset: 0x58CC3D4 VA: 0x58CC3D4
	private void AdvanceToNext(UGCTutorialAtomicTaskData completedData) { }

	// RVA: 0x58CC648 Offset: 0x58CC648 VA: 0x58CC648
	private bool HasNextTaskInCurrentLevel() { }

	// RVA: 0x58CC6BC Offset: 0x58CC6BC VA: 0x58CC6BC
	private bool ShouldSkipTaskCompletePresentation(UGCTutorialAtomicTaskData completedData) { }

	// RVA: 0x58CC9B8 Offset: 0x58CC9B8 VA: 0x58CC9B8
	private void StartTaskCompletePresentation() { }

	// RVA: 0x58CCDE0 Offset: 0x58CCDE0 VA: 0x58CCDE0
	private void FinishTaskCompletePresentation() { }

	// RVA: 0x58C97D8 Offset: 0x58C97D8 VA: 0x58C97D8
	private void CancelTaskCompletePresentationDelay() { }

	// RVA: 0x58CCE6C Offset: 0x58CCE6C VA: 0x58CCE6C
	private void CancelTaskCompletePresentationDelayOnly() { }

	// RVA: 0x58CC778 Offset: 0x58CC778 VA: 0x58CC778
	private void CompleteCurrentTaskAndAdvance() { }

	// RVA: 0x58CD38C Offset: 0x58CD38C VA: 0x58CD38C
	private void OnLevelComplete() { }

	// RVA: 0x58C9D20 Offset: 0x58C9D20 VA: 0x58C9D20
	private void OnSequenceComplete() { }

	// RVA: 0x58C8CA0 Offset: 0x58C8CA0 VA: 0x58C8CA0
	private void ApplyLevelDefaultTab() { }

	// RVA: 0x58CD2F4 Offset: 0x58CD2F4 VA: 0x58CD2F4
	private void SaveProgress() { }

	// RVA: 0x58CCD44 Offset: 0x58CCD44 VA: 0x58CCD44
	private void NotifyTaskCompleteHintChanged() { }

	// RVA: 0x58CA06C Offset: 0x58CA06C VA: 0x58CA06C
	private void NotifyTaskHintChanged() { }

	// RVA: 0x58CD50C Offset: 0x58CD50C VA: 0x58CD50C
	private string GetLocalizedHint(string locKey) { }

	// RVA: 0x58CD604 Offset: 0x58CD604 VA: 0x58CD604
	private void DispatchTaskHintChanged(string hint, bool isTaskComplete) { }

	// RVA: 0x58CA3B4 Offset: 0x58CA3B4 VA: 0x58CA3B4
	private UGCTutorialLevelData GetLevelData(int levelIndex) { }

	// RVA: 0x58CA494 Offset: 0x58CA494 VA: 0x58CA494
	private UGCTutorialTaskData GetTaskData(int levelIndex, int taskIndex) { }

	// RVA: 0x58C9C14 Offset: 0x58C9C14 VA: 0x58C9C14
	private UGCTutorialAtomicTaskData GetAtomicTaskData(int levelIndex, int taskIndex, int atomicIndex) { }

	// RVA: 0x58CD708 Offset: 0x58CD708 VA: 0x58CD708
	public UGCTutorialAtomicTaskData GetCurrentAtomicTask() { }

	// RVA: 0x58CD770 Offset: 0x58CD770 VA: 0x58CD770
	public UGCTutorialAtomicTaskData GetNextAtomicTaskData() { }

	// RVA: 0x58CC0EC Offset: 0x58CC0EC VA: 0x58CC0EC
	private void CollectOutputContext(UGCTutorialAtomicTaskBase task) { }

	// RVA: 0x58C9E18 Offset: 0x58C9E18 VA: 0x58C9E18
	private void OnTaskAccepted() { }

	// RVA: 0x58CD070 Offset: 0x58CD070 VA: 0x58CD070
	private void OnTaskCompleted() { }

	// RVA: 0x58C9840 Offset: 0x58C9840 VA: 0x58C9840
	private void SendMidExitEventLogIfNeeded() { }

	// RVA: 0x58CDB04 Offset: 0x58CDB04 VA: 0x58CDB04
	private void OnDialoguePhaseStart() { }

	// RVA: 0x58CD944 Offset: 0x58CD944 VA: 0x58CD944
	private void OnDialoguePhaseEnd() { }

	// RVA: 0x58CD9D8 Offset: 0x58CD9D8 VA: 0x58CD9D8
	private uint ComputeCurrentTaskDurationSeconds() { }

	// RVA: 0x58CD7DC Offset: 0x58CD7DC VA: 0x58CD7DC
	private string GetCurrentLevelIdString() { }

	// RVA: 0x58CD890 Offset: 0x58CD890 VA: 0x58CD890
	private string GetCurrentTaskIdString() { }

	// RVA: 0x58CB67C Offset: 0x58CB67C VA: 0x58CB67C
	private void InjectInputContext(UGCTutorialAtomicTaskBase task, UGCTutorialAtomicTaskData data) { }

	// RVA: 0x58CDB88 Offset: 0x58CDB88 VA: 0x58CDB88
	public void .ctor() { }
}
