// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIPrimePrivilegeBannerController : UIBaseController // TypeDefIndex: 18296
{

	// Fields
	private UIPrimePrivilegeBannerView m_View; // 0xB0
	private UIBaseProfileInfoController m_ProfilePreview; // 0xB8
	private UIModelCollection m_ModelCollection; // 0xC0
	private GameObject m_PrimeAvatarFrame; // 0xC8
	private uint m_HeadID; // 0xD0
	private uint m_BannerID; // 0xD4

	// Methods

	// RVA: 0x26F92C0 Offset: 0x26F92C0 VA: 0x26F92C0
	public static ResourceID GetResourceID() { }

	// RVA: 0x26F936C Offset: 0x26F936C VA: 0x26F936C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x26F95F4 Offset: 0x26F95F4 VA: 0x26F95F4
	public void UpdateHeadPicAndBanner(uint headID, uint bannerId) { }

	// RVA: 0x26F96D0 Offset: 0x26F96D0 VA: 0x26F96D0
	public void UpdataHeadPic(uint headID) { }

	// RVA: 0x26F97D4 Offset: 0x26F97D4 VA: 0x26F97D4
	public void UpdateBriefBanner(uint bannerId) { }

	// RVA: 0x26F98A4 Offset: 0x26F98A4 VA: 0x26F98A4
	public void UpdatePersonalProfileAndAvatarFrame() { }

	// RVA: 0x26F995C Offset: 0x26F995C VA: 0x26F995C
	public void .ctor() { }

	// RVA: 0x26F99E4 Offset: 0x26F99E4 VA: 0x26F99E4
	public void <>iFixBaseProxy_OnUIInit() { }
}
