// Dll : Unity.Timeline.dll
// Namespace: UnityEngine.Timeline
public class TimeNotificationBehaviour : PlayableBehaviour // TypeDefIndex: 43662
{

	// Fields
	private readonly List<TimeNotificationBehaviour.NotificationEntry> m_Notifications; // 0x10
	private double m_PreviousTime; // 0x18
	private bool m_NeedSortNotifications; // 0x20
	private Playable m_TimeSource; // 0x28

	// Properties
	public Playable timeSource { set; }

	// Methods

	// RVA: 0x8CFEC5C Offset: 0x8CFEC5C VA: 0x8CFEC5C
	public void set_timeSource(Playable value) { }

	// RVA: 0x8CFEC64 Offset: 0x8CFEC64 VA: 0x8CFEC64
	public static ScriptPlayable<TimeNotificationBehaviour> Create(PlayableGraph graph, double duration, DirectorWrapMode loopMode) { }

	// RVA: 0x8CFED8C Offset: 0x8CFED8C VA: 0x8CFED8C
	public void AddNotification(double time, INotification payload, NotificationFlags flags = 2) { }

	// RVA: 0x8CFEEC4 Offset: 0x8CFEEC4 VA: 0x8CFEEC4 Slot: 13
	public override void OnGraphStart(Playable playable) { }

	// RVA: 0x8CFF1B0 Offset: 0x8CFF1B0 VA: 0x8CFF1B0 Slot: 18
	public override void OnBehaviourPause(Playable playable, FrameData info) { }

	// RVA: 0x8CFF468 Offset: 0x8CFF468 VA: 0x8CFF468 Slot: 19
	public override void PrepareFrame(Playable playable, FrameData info) { }

	// RVA: 0x8CFF070 Offset: 0x8CFF070 VA: 0x8CFF070
	private void SortNotifications() { }

	// RVA: 0x8CFFAFC Offset: 0x8CFFAFC VA: 0x8CFFAFC
	private static bool CanRestoreNotification(TimeNotificationBehaviour.NotificationEntry e, FrameData info, double currentTime, double previousTime) { }

	// RVA: 0x8CFF8D4 Offset: 0x8CFF8D4 VA: 0x8CFF8D4
	private void TriggerNotificationsInRange(double start, double end, FrameData info, Playable playable, bool checkState) { }

	// RVA: 0x8CFF7CC Offset: 0x8CFF7CC VA: 0x8CFF7CC
	private void SyncDurationWithExternalSource(Playable playable) { }

	// RVA: 0x8CFF3D4 Offset: 0x8CFF3D4 VA: 0x8CFF3D4
	private static void Trigger_internal(Playable playable, PlayableOutput output, ref TimeNotificationBehaviour.NotificationEntry e) { }

	// RVA: 0x8CFFB84 Offset: 0x8CFFB84 VA: 0x8CFFB84
	private static void Restore_internal(ref TimeNotificationBehaviour.NotificationEntry e) { }

	// RVA: 0x8CFFBA4 Offset: 0x8CFFBA4 VA: 0x8CFFBA4
	public void .ctor() { }
}

// Dll : Unity.Timeline.dll
// Namespace: 
private struct NotificationEntry // TypeDefIndex: 43660
{

	// Fields
	public double time; // 0x0
	public INotification payload; // 0x8
	public bool notificationFired; // 0x10
	public NotificationFlags flags; // 0x12

	// Properties
	public bool triggerInEditor { get; }
	public bool prewarm { get; }
	public bool triggerOnce { get; }

	// Methods

	// RVA: 0x8CFFB98 Offset: 0x8CFFB98 VA: 0x8CFFB98
	public bool get_triggerInEditor() { }

	// RVA: 0x8CFFB8C Offset: 0x8CFFB8C VA: 0x8CFFB8C
	public bool get_prewarm() { }

	// RVA: 0x8CFF1A4 Offset: 0x8CFF1A4 VA: 0x8CFF1A4
	public bool get_triggerOnce() { }
}

// Dll : Unity.Timeline.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 43661
{

	// Fields
	public static readonly TimeNotificationBehaviour.<>c <>9; // 0x0
	public static Comparison<TimeNotificationBehaviour.NotificationEntry> <>9__12_0; // 0x8

	// Methods

	// RVA: 0x8CFFC90 Offset: 0x8CFFC90 VA: 0x8CFFC90
	private static void .cctor() { }

	// RVA: 0x8CFFCF4 Offset: 0x8CFFCF4 VA: 0x8CFFCF4
	public void .ctor() { }

	// RVA: 0x8CFFCFC Offset: 0x8CFFCFC VA: 0x8CFFCFC
	internal int <SortNotifications>b__12_0(TimeNotificationBehaviour.NotificationEntry x, TimeNotificationBehaviour.NotificationEntry y) { }
}
