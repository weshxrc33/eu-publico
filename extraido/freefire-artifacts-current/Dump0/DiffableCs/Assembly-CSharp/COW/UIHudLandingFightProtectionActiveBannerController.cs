// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudLandingFightProtectionActiveBannerController : UIBaseController, IScheduledNotification // TypeDefIndex: 21597
{

	// Fields
	private const float TrailFlyDuration = 1;
	private UIHudLandingFightProtectionActiveBannerView m_View; // 0xB0
	private GameObject m_TrailGo; // 0xB8

	// Methods

	// RVA: 0x36A9D84 Offset: 0x36A9D84 VA: 0x36A9D84
	public static ResourceID GetResourceID() { }

	// RVA: 0x36A9E38 Offset: 0x36A9E38 VA: 0x36A9E38 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x36A9FD4 Offset: 0x36A9FD4 VA: 0x36A9FD4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x36AA24C Offset: 0x36AA24C VA: 0x36AA24C Slot: 56
	public void Play(object viewData) { }

	// RVA: 0x36AA2D0 Offset: 0x36AA2D0 VA: 0x36AA2D0 Slot: 57
	public void Finish(bool interrupted, int durationMs) { }

	// RVA: 0x36AA374 Offset: 0x36AA374 VA: 0x36AA374
	private void PlayReviveIconFlyToProtectState() { }

	// RVA: 0x36AA820 Offset: 0x36AA820 VA: 0x36AA820
	private void OnTrailFlyFinished() { }

	// RVA: 0x36AA040 Offset: 0x36AA040 VA: 0x36AA040
	private void ReleaseTrail() { }

	// RVA: 0x36AA880 Offset: 0x36AA880 VA: 0x36AA880
	public void .ctor() { }

	// RVA: 0x36AA908 Offset: 0x36AA908 VA: 0x36AA908
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x36AA910 Offset: 0x36AA910 VA: 0x36AA910
	public void <>iFixBaseProxy_OnUIDestory() { }
}
