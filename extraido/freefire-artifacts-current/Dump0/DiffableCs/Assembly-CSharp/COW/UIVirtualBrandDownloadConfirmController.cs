// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIVirtualBrandDownloadConfirmController : UISecondConfirmContoller, IUIModelDataChangeObserver // TypeDefIndex: 23992
{

	// Fields
	private uint m_BrandID; // 0x178
	private bool m_HasDownloadStarted; // 0x17C
	private UIModelVirtualBrand m_ModelVirtualBrand; // 0x180
	private UIModelOptionalDownload m_ModelDownload; // 0x188
	private UINewDownloadInfoController m_DownloadCtrl; // 0x190

	// Methods

	// RVA: 0x421E278 Offset: 0x421E278 VA: 0x421E278 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x421E394 Offset: 0x421E394 VA: 0x421E394
	public static ResourceID GetResourceID() { }

	// RVA: 0x421E440 Offset: 0x421E440 VA: 0x421E440
	public void SetConfirmData(uint id) { }

	// RVA: 0x421E7C0 Offset: 0x421E7C0 VA: 0x421E7C0
	private void SetDownloadController() { }

	// RVA: 0x421E99C Offset: 0x421E99C VA: 0x421E99C
	private void StartDownload() { }

	// RVA: 0x421EA30 Offset: 0x421EA30 VA: 0x421EA30
	private void UpdateLabel() { }

	// RVA: 0x421EAC0 Offset: 0x421EAC0 VA: 0x421EAC0 Slot: 80
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x421EB4C Offset: 0x421EB4C VA: 0x421EB4C Slot: 79
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x421EC34 Offset: 0x421EC34 VA: 0x421EC34
	public void .ctor() { }

	// RVA: 0x421EC3C Offset: 0x421EC3C VA: 0x421EC3C
	public void <>iFixBaseProxy_OnUIInit() { }
}
