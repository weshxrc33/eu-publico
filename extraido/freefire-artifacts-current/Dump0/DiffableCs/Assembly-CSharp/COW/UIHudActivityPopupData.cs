// Dll : Assembly-CSharp.dll
// Namespace: COW
internal sealed class UIHudActivityPopupData : IScheduledNotificationFactory // TypeDefIndex: 21085
{

	// Fields
	public ResourceID StyleResourceID; // 0x10
	public string Message; // 0x18
	public ResourceID Icon; // 0x20
	public int Depth; // 0x24
	public float Duration; // 0x28
	public int YOffset; // 0x2C
	public bool HideIconIfInvalid; // 0x30
	public string BroadcastKey; // 0x38

	// Methods

	// RVA: 0x33DBFA8 Offset: 0x33DBFA8 VA: 0x33DBFA8 Slot: 4
	public bool CanReuse(UIBaseController controller) { }

	// RVA: 0x33DC118 Offset: 0x33DC118 VA: 0x33DC118 Slot: 5
	public UIBaseController Create(UIScheduledNotificationTask task) { }

	// RVA: 0x33DC41C Offset: 0x33DC41C VA: 0x33DC41C
	public void .ctor() { }
}
