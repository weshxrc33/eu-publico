// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIPolicyPopupController : UIPopupSpecialWindowController // TypeDefIndex: 22977
{

	// Fields
	private const string URL = "https://www.garena.sg/privacy";
	private UIPolicyPopupView m_View; // 0xF0
	private Action m_OnOK; // 0xF8
	private Action m_OnCancel; // 0x100

	// Methods

	// RVA: 0x3D59710 Offset: 0x3D59710 VA: 0x3D59710
	public static ResourceID GetResourceID() { }

	// RVA: 0x3D597BC Offset: 0x3D597BC VA: 0x3D597BC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3D59B28 Offset: 0x3D59B28 VA: 0x3D59B28 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3D59BAC Offset: 0x3D59BAC VA: 0x3D59BAC
	public void SetUIData(UIPolicyPopupController.Config config) { }

	// RVA: 0x3D59D18 Offset: 0x3D59D18 VA: 0x3D59D18
	private void OnBtnOKClick() { }

	// RVA: 0x3D59DA4 Offset: 0x3D59DA4 VA: 0x3D59DA4
	private void OnBtnCancelClick() { }

	// RVA: 0x3D59E30 Offset: 0x3D59E30 VA: 0x3D59E30
	private void OnCheckChanged() { }

	// RVA: 0x3D59F14 Offset: 0x3D59F14 VA: 0x3D59F14
	private void OnURLClick() { }

	// RVA: 0x3D59FD8 Offset: 0x3D59FD8 VA: 0x3D59FD8 Slot: 78
	public override void OnBackButtonClick() { }

	// RVA: 0x3D5A060 Offset: 0x3D5A060 VA: 0x3D5A060
	public void .ctor() { }

	// RVA: 0x3D5A068 Offset: 0x3D5A068 VA: 0x3D5A068
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3D5A070 Offset: 0x3D5A070 VA: 0x3D5A070
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x3D5A078 Offset: 0x3D5A078 VA: 0x3D5A078
	public void <>iFixBaseProxy_OnBackButtonClick() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class Config // TypeDefIndex: 22976
{

	// Fields
	public string Title; // 0x10
	public string Content; // 0x18
	public string Tips; // 0x20
	public string OKTxt; // 0x28
	public string CancelTxt; // 0x30
	public Action OnOk; // 0x38
	public Action OnCancel; // 0x40
	public bool InitChecked; // 0x48
	public bool URLHide; // 0x49

	// Methods

	// RVA: 0x3D5A080 Offset: 0x3D5A080 VA: 0x3D5A080
	public void .ctor() { }
}
