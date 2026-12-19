// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIhudBossOniPopupViewData : IScheduledNotificationFactory // TypeDefIndex: 21169
{

	// Fields
	public bool Hold; // 0x10
	public string TitleKey; // 0x18
	public string ContentKey; // 0x20
	public BossOniPopupType BossType; // 0x28
	public bool IsOpeningNotification; // 0x2C

	// Methods

	// RVA: 0x343E27C Offset: 0x343E27C VA: 0x343E27C Slot: 4
	public bool CanReuse(UIBaseController controller) { }

	// RVA: 0x343E358 Offset: 0x343E358 VA: 0x343E358 Slot: 5
	public UIBaseController Create(UIScheduledNotificationTask task) { }

	// RVA: 0x343E430 Offset: 0x343E430 VA: 0x343E430
	public void .ctor() { }
}
