// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIhudBossOniPopupController : UIBaseController, IScheduledNotification // TypeDefIndex: 21171
{

	// Fields
	private UIhudBossOniPopupView m_View; // 0xB0
	private uint m_DelayCall; // 0xB8
	private string m_DefaultTitle; // 0xC0
	private string m_DefaultContent; // 0xC8

	// Methods

	// RVA: 0x343E438 Offset: 0x343E438 VA: 0x343E438
	public static ResourceID GetResourceID() { }

	// RVA: 0x343E4E4 Offset: 0x343E4E4 VA: 0x343E4E4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x343E6D0 Offset: 0x343E6D0 VA: 0x343E6D0 Slot: 56
	public void Play(object viewData) { }

	// RVA: 0x343EBF0 Offset: 0x343EBF0 VA: 0x343EBF0 Slot: 57
	public void Finish(bool interrupted, int durationMs) { }

	// RVA: 0x343ED6C Offset: 0x343ED6C VA: 0x343ED6C Slot: 32
	protected override void OnUIDestory() { }

	[IDTag(1)]
	// RVA: 0x343EE24 Offset: 0x343EE24 VA: 0x343EE24
	public void SetData(float time, int bossType = 0) { }

	[IDTag(2)]
	// RVA: 0x343EF7C Offset: 0x343EF7C VA: 0x343EF7C
	public void SetData(bool hold, string titleKey, string contentKey, int bossType = 0) { }

	[IDTag(0)]
	// RVA: 0x343E9AC Offset: 0x343E9AC VA: 0x343E9AC
	public void SetData(int bossType) { }

	// RVA: 0x343F104 Offset: 0x343F104 VA: 0x343F104
	public void .ctor() { }

	// RVA: 0x343F18C Offset: 0x343F18C VA: 0x343F18C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x343F194 Offset: 0x343F194 VA: 0x343F194
	public void <>iFixBaseProxy_OnUIDestory() { }
}
