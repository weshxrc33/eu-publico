// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudLandingFightProtectProgressController : UIBaseController, IScheduledNotification // TypeDefIndex: 21598
{

	// Fields
	private UIHudLandingFightProtectProgressView m_View; // 0xB0
	private UIColor[] m_TeammateColors; // 0xB8
	private UILabel[] m_TeammateLabels; // 0xC0
	private BitArrayBoolean m_Visible; // 0xC8
	private const uint ISVISIBLE_OTHER_NOT_IN_REVIVE_POINT = 1;
	private const uint ISVISIBLE_EXTERNAL_CONTROL = 2;

	// Methods

	// RVA: 0x36AA918 Offset: 0x36AA918 VA: 0x36AA918
	public static ResourceID GetResourceID() { }

	// RVA: 0x36AA9CC Offset: 0x36AA9CC VA: 0x36AA9CC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x36AAEDC Offset: 0x36AAEDC VA: 0x36AAEDC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x36AAF40 Offset: 0x36AAF40 VA: 0x36AAF40
	private void OnOtherEnterLeaveRevivePoint(bool enter) { }

	// RVA: 0x36AAE34 Offset: 0x36AAE34 VA: 0x36AAE34
	private void SetUIVisibility(uint flag, bool visible) { }

	// RVA: 0x36AAFB0 Offset: 0x36AAFB0 VA: 0x36AAFB0 Slot: 56
	public void Play(object viewData) { }

	// RVA: 0x36AB7A0 Offset: 0x36AB7A0 VA: 0x36AB7A0 Slot: 57
	public void Finish(bool interrupted, int durationMs) { }

	// RVA: 0x36AB2E0 Offset: 0x36AB2E0 VA: 0x36AB2E0
	public void RefreshUI(GEvent evt) { }

	// RVA: 0x36AB824 Offset: 0x36AB824 VA: 0x36AB824
	public void .ctor() { }

	// RVA: 0x36AB8E0 Offset: 0x36AB8E0 VA: 0x36AB8E0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x36AB8E8 Offset: 0x36AB8E8 VA: 0x36AB8E8
	public void <>iFixBaseProxy_OnUIDestory() { }
}
