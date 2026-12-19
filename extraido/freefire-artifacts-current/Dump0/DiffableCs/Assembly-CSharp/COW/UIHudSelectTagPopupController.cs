// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudSelectTagPopupController : UIPopupWindowController // TypeDefIndex: 22000
{

	// Fields
	private UIHudSelectTagPopupView m_View; // 0xF0
	private UIModelKolHud m_ModelKolHud; // 0xF8
	private int m_HudUploadIndex; // 0x100
	private int m_tagLimit; // 0x104
	private Dictionary<uint, UIHudSelectTagItemController> m_TagControllerList; // 0x108
	private List<uint> m_SelectedTags; // 0x110

	// Methods

	// RVA: 0x38BCF0C Offset: 0x38BCF0C VA: 0x38BCF0C
	public static ResourceID GetResourceID() { }

	// RVA: 0x38BCFC0 Offset: 0x38BCFC0 VA: 0x38BCFC0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x38BD4AC Offset: 0x38BD4AC VA: 0x38BD4AC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x38BD2C8 Offset: 0x38BD2C8 VA: 0x38BD2C8
	private void InitAllTags() { }

	// RVA: 0x38BD510 Offset: 0x38BD510 VA: 0x38BD510
	private void RefreshView() { }

	// RVA: 0x38BDA98 Offset: 0x38BDA98 VA: 0x38BDA98
	public void SetData(int hudUploadIndex) { }

	// RVA: 0x38BDC34 Offset: 0x38BDC34 VA: 0x38BDC34
	private void OnClickTag(uint index) { }

	// RVA: 0x38BDEE8 Offset: 0x38BDEE8 VA: 0x38BDEE8
	private void OnClickConfirm() { }

	// RVA: 0x38BE000 Offset: 0x38BE000 VA: 0x38BE000
	public void .ctor() { }

	// RVA: 0x38BE0E0 Offset: 0x38BE0E0 VA: 0x38BE0E0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x38BE0E8 Offset: 0x38BE0E8 VA: 0x38BE0E8
	public void <>iFixBaseProxy_OnUIDestory() { }
}
