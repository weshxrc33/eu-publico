// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIFlashStoreActivityGroupTitleController : UIBaseController // TypeDefIndex: 16693
{

	// Fields
	private uint m_FlashStoreActivityID; // 0xAC
	private uint m_ActivityGroupID; // 0xB0
	private EActivity.ActivityType m_ActivityType; // 0xB4
	private UIFlashStoreActivityGroupTitleView m_View; // 0xB8

	// Methods

	// RVA: 0x1EEAD84 Offset: 0x1EEAD84 VA: 0x1EEAD84
	public static ResourceID GetResourceID() { }

	// RVA: 0x1EEAE30 Offset: 0x1EEAE30 VA: 0x1EEAE30 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1EEAFC0 Offset: 0x1EEAFC0 VA: 0x1EEAFC0
	private void SetupDefaultState() { }

	// RVA: 0x1EEB0A0 Offset: 0x1EEB0A0 VA: 0x1EEB0A0
	private static bool IsCountdownNeeded(EActivity.ActivityType activityType) { }

	// RVA: 0x1EEB108 Offset: 0x1EEB108 VA: 0x1EEB108
	private ulong GetCountdownTargetTime() { }

	// RVA: 0x1EEB24C Offset: 0x1EEB24C VA: 0x1EEB24C
	private static string GetActivityTypeTitleKey(EActivity.ActivityType activityType) { }

	// RVA: 0x1EEB430 Offset: 0x1EEB430 VA: 0x1EEB430
	private void RefreshCountdown() { }

	// RVA: 0x1EEB6E4 Offset: 0x1EEB6E4 VA: 0x1EEB6E4
	public UIFlashStoreActivityGroupTitleController SetViewData(uint activityType, uint flashStoreActivityID, uint activityGroupID) { }

	// RVA: 0x1EEB7F0 Offset: 0x1EEB7F0 VA: 0x1EEB7F0
	public void .ctor() { }

	// RVA: 0x1EEB878 Offset: 0x1EEB878 VA: 0x1EEB878
	public void <>iFixBaseProxy_OnUIInit() { }
}
