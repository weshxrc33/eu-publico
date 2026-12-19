// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UINotificationQueueScheduler // TypeDefIndex: 27582
{

	// Fields
	private readonly int m_MaxPendingTaskCount; // 0x10
	private float m_NextNotificationTime; // 0x14
	private float m_CurrentNotificationStartTime; // 0x18
	private IScheduledNotification m_CurrentNotification; // 0x20
	private UIScheduledNotificationTask m_CurrentTask; // 0x28
	private readonly UniqueIDGenerator m_IDGenerator; // 0x30
	private readonly List<UIScheduledNotificationTask> m_PendingTasks; // 0x38
	private readonly LinkedList<UIBaseController> m_CachedNotificationCtrls; // 0x40
	[CompilerGenerated]
	private bool <IsClearing>k__BackingField; // 0x48

	// Properties
	public bool IsClearing { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x4E57054 Offset: 0x4E57054 VA: 0x4E57054
	public bool get_IsClearing() { }

	[CompilerGenerated]
	// RVA: 0x4E5705C Offset: 0x4E5705C VA: 0x4E5705C
	private void set_IsClearing(bool value) { }

	// RVA: 0x4E57064 Offset: 0x4E57064 VA: 0x4E57064
	private UIBaseController AllocNotification(UIScheduledNotificationTask task) { }

	// RVA: 0x4E57724 Offset: 0x4E57724 VA: 0x4E57724
	private void CollectNotification(UIBaseController controller) { }

	// RVA: 0x4E577C4 Offset: 0x4E577C4 VA: 0x4E577C4
	private void FinishCurrentNotification(bool interrupted) { }

	// RVA: 0x4E57AF4 Offset: 0x4E57AF4 VA: 0x4E57AF4
	private void InterruptCurrentForReplacement() { }

	// RVA: 0x4E57D60 Offset: 0x4E57D60 VA: 0x4E57D60
	private void RemoveSupersededPendingTasks(EUINotificationPriority priority) { }

	// RVA: 0x4E57EDC Offset: 0x4E57EDC VA: 0x4E57EDC
	private int GetPendingTaskInsertIndex(EUINotificationPriority priority) { }

	// RVA: 0x4E57CB4 Offset: 0x4E57CB4 VA: 0x4E57CB4
	private void InsertPendingTask(UIScheduledNotificationTask task, int insertIndex) { }

	// RVA: 0x4E5806C Offset: 0x4E5806C VA: 0x4E5806C
	private EUINotificationPriority GetHighestPendingPriority() { }

	// RVA: 0x4E58134 Offset: 0x4E58134 VA: 0x4E58134
	private bool TryPopPendingHead(out UIScheduledNotificationTask task) { }

	// RVA: 0x4E58250 Offset: 0x4E58250 VA: 0x4E58250
	private bool TryStartNotification(UIScheduledNotificationTask task, float gameTime) { }

	// RVA: 0x4E58848 Offset: 0x4E58848 VA: 0x4E58848
	private bool TryStartPendingHead(float gameTime) { }

	// RVA: 0x4E58974 Offset: 0x4E58974 VA: 0x4E58974
	private static bool CanInterrupt(EUINotificationPriority priority, UIScheduledNotificationTask currentTask) { }

	// RVA: 0x4E58008 Offset: 0x4E58008 VA: 0x4E58008
	private static bool IsHigherPriority(EUINotificationPriority lhs, EUINotificationPriority rhs) { }

	// RVA: 0x4E57C50 Offset: 0x4E57C50 VA: 0x4E57C50
	private static bool IsHigherOrEqualPriority(EUINotificationPriority lhs, EUINotificationPriority rhs) { }

	// RVA: 0x4E58A74 Offset: 0x4E58A74 VA: 0x4E58A74
	private static bool IsLowerPriority(EUINotificationPriority lhs, EUINotificationPriority rhs) { }

	// RVA: 0x4E58AE0 Offset: 0x4E58AE0 VA: 0x4E58AE0
	private static EUINotificationPriority HigherPriority(EUINotificationPriority lhs, EUINotificationPriority rhs) { }

	// RVA: -1 Offset: -1
	public bool Prewarm<T>(object viewData) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79E66E8 Offset: 0x79E66E8 VA: 0x79E66E8
	|-UINotificationQueueScheduler.Prewarm<object>
	*/

	// RVA: 0x4E58B98 Offset: 0x4E58B98 VA: 0x4E58B98
	public void Tick(float gameTime, float deltaTime) { }

	// RVA: 0x4E58D90 Offset: 0x4E58D90 VA: 0x4E58D90
	public bool TryGetRemainingTime(IScheduledNotification notification, out float remainingSeconds) { }

	// RVA: 0x4E58EA4 Offset: 0x4E58EA4 VA: 0x4E58EA4
	public bool TryRenew(EUINotificationID notificationID, float durationSecs) { }

	// RVA: -1 Offset: -1
	public uint PlayCommonBigEvent<T>(object viewData, float durationSecs, EUINotificationPriority priority, float minExitTimeSecs = 0.5, bool forcePlay = false, Transform parent, EUINotificationID notificationID = 0, Action onPlay, bool replayOnInterrupt = false) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79E65A0 Offset: 0x79E65A0 VA: 0x79E65A0
	|-UINotificationQueueScheduler.PlayCommonBigEvent<object>
	*/

	// RVA: -1 Offset: -1
	public uint Play<T>(object viewData, float durationSecs, EUINotificationPriority priority, float minExitTimeSecs = 0.5, bool forcePlay = false, Transform parent, Vector3 localPosition, EUIAnchor anchor = 9, EUINotificationID notificationID = 0, Action onPlay, bool replayOnInterrupt = false) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79E60D4 Offset: 0x79E60D4 VA: 0x79E60D4
	|-UINotificationQueueScheduler.Play<object>
	*/

	// RVA: 0x4E59040 Offset: 0x4E59040 VA: 0x4E59040
	public bool Contains(uint uniqueID) { }

	// RVA: 0x4E59184 Offset: 0x4E59184 VA: 0x4E59184
	public bool Remove(uint uniqueID) { }

	// RVA: -1 Offset: -1
	public int RemoveAll<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79E6E88 Offset: 0x79E6E88 VA: 0x79E6E88
	|-UINotificationQueueScheduler.RemoveAll<object>
	*/

	// RVA: 0x4E59394 Offset: 0x4E59394 VA: 0x4E59394
	public void Clear() { }

	// RVA: 0x4E594B0 Offset: 0x4E594B0 VA: 0x4E594B0
	public void CleanCache() { }

	// RVA: 0x4E596DC Offset: 0x4E596DC VA: 0x4E596DC
	public void .ctor() { }
}
