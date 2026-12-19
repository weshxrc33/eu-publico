// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudWL26_GPBannerNotificationController : UIBaseController, IScheduledNotification // TypeDefIndex: 24074
{

	// Fields
	private const string InAnimationName = "UIFX_UIHudWL26_GPBannerNotification_In";
	private const string OutAnimationName = "UIFX_UIHudWL26_GPBannerNotification_Out";
	private UIHudWL26_GPBannerNotificationView m_View; // 0xB0
	private float m_OutAnimationLength; // 0xB8
	private bool m_IsPlaying; // 0xBC
	private bool m_HasPlayedOutAnimation; // 0xBD

	// Methods

	// RVA: 0x426D500 Offset: 0x426D500 VA: 0x426D500
	public static ResourceID GetResourceID() { }

	// RVA: 0x426D5B4 Offset: 0x426D5B4 VA: 0x426D5B4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x426D7A4 Offset: 0x426D7A4 VA: 0x426D7A4
	private void SetupDefaultState() { }

	// RVA: 0x426D8AC Offset: 0x426D8AC VA: 0x426D8AC Slot: 56
	public void Play(object viewData) { }

	// RVA: 0x426DB3C Offset: 0x426DB3C VA: 0x426DB3C
	private void Update() { }

	// RVA: 0x426DC68 Offset: 0x426DC68 VA: 0x426DC68 Slot: 57
	public void Finish(bool interrupted, int durationMs) { }

	// RVA: 0x426DCE4 Offset: 0x426DCE4 VA: 0x426DCE4
	public void .ctor() { }

	// RVA: 0x426DD6C Offset: 0x426DD6C VA: 0x426DD6C
	public void <>iFixBaseProxy_OnUIInit() { }
}
