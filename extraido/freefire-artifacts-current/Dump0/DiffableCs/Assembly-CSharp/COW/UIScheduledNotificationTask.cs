// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIScheduledNotificationTask // TypeDefIndex: 27585
{

	// Fields
	public readonly uint UniqueID; // 0x10
	public readonly Type ControllerType; // 0x18
	public readonly EUINotificationPriority Priority; // 0x20
	public readonly float MinExitTimeSecs; // 0x24
	public readonly bool ForcePlay; // 0x28
	public readonly bool ReplayOnInterrupt; // 0x29
	public readonly Transform Parent; // 0x30
	public readonly Vector3 LocalPosition; // 0x38
	public readonly EUIAnchor Anchor; // 0x44
	public readonly object ViewData; // 0x48
	[CompilerGenerated]
	private float <DurationSecs>k__BackingField; // 0x50
	public readonly EUINotificationID NotificationID; // 0x54
	public readonly Action OnPlay; // 0x58

	// Properties
	public float DurationSecs { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x4E59864 Offset: 0x4E59864 VA: 0x4E59864
	public float get_DurationSecs() { }

	[CompilerGenerated]
	// RVA: 0x4E5986C Offset: 0x4E5986C VA: 0x4E5986C
	internal void set_DurationSecs(float value) { }

	// RVA: 0x4E59874 Offset: 0x4E59874 VA: 0x4E59874
	public void .ctor(uint uniqueID, Type controllerType, object viewData, float durationSecs, EUINotificationPriority priority, float minExitTimeSecs, bool forcePlay, Transform parent, Vector3 localPosition, EUIAnchor anchor, EUINotificationID notificationID = 0, Action onPlay, bool replayOnInterrupt = false) { }

	// RVA: 0x4E59980 Offset: 0x4E59980 VA: 0x4E59980 Slot: 3
	public override string ToString() { }

	// RVA: 0x4E59CD4 Offset: 0x4E59CD4 VA: 0x4E59CD4
	public string <>iFixBaseProxy_ToString() { }
}
