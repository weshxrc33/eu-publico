// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHud2NBGPBigItemsAcquiredBannerNotificationController : UIBaseController, IScheduledNotification // TypeDefIndex: 14653
{

	// Fields
	private const string m_LoadNotificationVfxEventName = "LoadNotificationUIFX";
	private UIHud2NBGPBigItemsAcquiredBannerNotificationView m_View; // 0xB0
	private NBGP2BigItemsConfig m_ViewData; // 0xB8
	private VisualInstanceHolder m_VfxHolder; // 0xC0

	// Methods

	// RVA: 0x167B748 Offset: 0x167B748 VA: 0x167B748
	public static ResourceID GetResourceID() { }

	// RVA: 0x167B7EC Offset: 0x167B7EC VA: 0x167B7EC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x167BA7C Offset: 0x167BA7C VA: 0x167BA7C
	private void OnAnimEventOccurred(string data) { }

	// RVA: 0x167BC9C Offset: 0x167BC9C VA: 0x167BC9C
	private void TryReleaseVfxHolder(bool warning) { }

	// RVA: 0x167B974 Offset: 0x167B974 VA: 0x167B974
	private void SetupDefaultState() { }

	// RVA: 0x167BE7C Offset: 0x167BE7C VA: 0x167BE7C
	private void Populate(NBGP2BigItemsConfig configData) { }

	// RVA: 0x167BB38 Offset: 0x167BB38 VA: 0x167BB38
	private void LoadNotificationVFX() { }

	// RVA: 0x167BFF0 Offset: 0x167BFF0 VA: 0x167BFF0 Slot: 56
	public void Play(object viewData) { }

	// RVA: 0x167C1EC Offset: 0x167C1EC VA: 0x167C1EC Slot: 57
	public void Finish(bool interrupted, int durationMs) { }

	// RVA: 0x167C32C Offset: 0x167C32C VA: 0x167C32C
	public void .ctor() { }

	// RVA: 0x167C3B4 Offset: 0x167C3B4 VA: 0x167C3B4
	public void <>iFixBaseProxy_OnUIInit() { }
}
