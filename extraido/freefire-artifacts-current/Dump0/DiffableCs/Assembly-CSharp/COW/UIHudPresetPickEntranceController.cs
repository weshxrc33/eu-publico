// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudPresetPickEntranceController : UIBaseController // TypeDefIndex: 21833
{

	// Fields
	private UIHudPresetPickEntranceView m_View; // 0xB0
	private Dictionary<int, string> m_PresetIconNameMap; // 0xB8
	private bool m_HasAutoOpenPresetPick; // 0xC0

	// Methods

	// RVA: 0x3800DF8 Offset: 0x3800DF8 VA: 0x3800DF8
	public static ResourceID GetResourceID() { }

	// RVA: 0x3800EAC Offset: 0x3800EAC VA: 0x3800EAC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x380127C Offset: 0x380127C VA: 0x380127C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3801404 Offset: 0x3801404 VA: 0x3801404 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x3801120 Offset: 0x3801120 VA: 0x3801120
	private void InitPresetIconNameMap() { }

	// RVA: 0x38016B4 Offset: 0x38016B4 VA: 0x38016B4
	private void RefreshPresetInfo(bool needRefreshUIFX) { }

	// RVA: 0x3801928 Offset: 0x3801928 VA: 0x3801928
	private void RefreshPresetIDView(int presetID) { }

	// RVA: 0x3801A60 Offset: 0x3801A60 VA: 0x3801A60
	private void OnEntranceBtnClick() { }

	// RVA: 0x3801524 Offset: 0x3801524 VA: 0x3801524
	public bool ShowTutorial() { }

	// RVA: 0x3801BC0 Offset: 0x3801BC0 VA: 0x3801BC0
	public void OnCSShopHide() { }

	// RVA: 0x3801608 Offset: 0x3801608 VA: 0x3801608
	private void TryAutoOpenPresetPick() { }

	// RVA: 0x380133C Offset: 0x380133C VA: 0x380133C
	private void StopCurrentTutorial() { }

	// RVA: 0x3801C38 Offset: 0x3801C38 VA: 0x3801C38
	public void .ctor() { }

	// RVA: 0x3801CF0 Offset: 0x3801CF0 VA: 0x3801CF0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3801CF8 Offset: 0x3801CF8 VA: 0x3801CF8
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x3801D00 Offset: 0x3801D00 VA: 0x3801D00
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
