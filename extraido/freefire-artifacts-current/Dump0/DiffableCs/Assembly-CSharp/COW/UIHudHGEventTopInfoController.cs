// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudHGEventTopInfoController : UIBaseController // TypeDefIndex: 17019
{

	// Fields
	private UIHudHGEventTopInfoView m_View; // 0xB0
	private UITimeLabelHelper m_TimeHelper; // 0xB8
	private UIHGTimingActiveEffectHelper m_TimingActiveEffectHelper; // 0xC0
	private UIFiveCountDownAnimHelper m_FinalCountDownHelper; // 0xC8
	private uint m_UIFXDelayCallID; // 0xD0

	// Methods

	// RVA: 0x20546BC Offset: 0x20546BC VA: 0x20546BC
	public static ResourceID GetResourceID() { }

	// RVA: 0x2054768 Offset: 0x2054768 VA: 0x2054768 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2054920 Offset: 0x2054920 VA: 0x2054920
	public void UpdateShowData(string iconResName, string eventDescKey, float endTimeSec = 0, bool isForceTimeRed = false, EUITimeUpdateStyle timeUpdateStyle = 3) { }

	// RVA: 0x2054DE4 Offset: 0x2054DE4 VA: 0x2054DE4
	private void CheckFiveCountDownState(float endTimeSec) { }

	// RVA: 0x2055004 Offset: 0x2055004 VA: 0x2055004
	private void Update() { }

	// RVA: 0x2054ED8 Offset: 0x2054ED8 VA: 0x2054ED8
	private void PlayeUIFX() { }

	// RVA: 0x2055098 Offset: 0x2055098 VA: 0x2055098
	private void CancelDelayCall() { }

	// RVA: 0x2055190 Offset: 0x2055190 VA: 0x2055190 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x20551FC Offset: 0x20551FC VA: 0x20551FC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x20552C8 Offset: 0x20552C8 VA: 0x20552C8
	private void <PlayeUIFX>b__10_0() { }

	// RVA: 0x20552F4 Offset: 0x20552F4 VA: 0x20552F4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x20552FC Offset: 0x20552FC VA: 0x20552FC
	public void <>iFixBaseProxy_OnUIDestory() { }
}
