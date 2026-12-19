// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIPPTOPController : UIPopupWindowController // TypeDefIndex: 23016
{

	// Fields
	private UIPPTOPView m_View; // 0xF0
	private string m_PrivacyURL; // 0xF8
	private string m_ServiceURL; // 0x100
	private bool m_IsAgreed; // 0x108

	// Methods

	// RVA: 0x3D74BC8 Offset: 0x3D74BC8 VA: 0x3D74BC8
	public static ResourceID GetResourceID() { }

	// RVA: 0x3D74C74 Offset: 0x3D74C74 VA: 0x3D74C74 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3D74F5C Offset: 0x3D74F5C VA: 0x3D74F5C
	public void SetData(bool privacyShow, bool serviceShow, string privacyURL, string serviceURL) { }

	// RVA: 0x3D7509C Offset: 0x3D7509C VA: 0x3D7509C
	private void OnBtnPrivacyClick() { }

	// RVA: 0x3D75150 Offset: 0x3D75150 VA: 0x3D75150
	private void OnBtnServiceClick() { }

	// RVA: 0x3D75204 Offset: 0x3D75204 VA: 0x3D75204
	private void OnBtnAgreeClick() { }

	// RVA: 0x3D75360 Offset: 0x3D75360 VA: 0x3D75360 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3D75468 Offset: 0x3D75468 VA: 0x3D75468
	public void .ctor() { }

	// RVA: 0x3D75470 Offset: 0x3D75470 VA: 0x3D75470
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3D75478 Offset: 0x3D75478 VA: 0x3D75478
	public void <>iFixBaseProxy_OnUIClose() { }
}
