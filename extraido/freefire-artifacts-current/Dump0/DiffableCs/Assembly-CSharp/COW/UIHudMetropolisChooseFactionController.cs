// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudMetropolisChooseFactionController : UIBaseController // TypeDefIndex: 17950
{

	// Fields
	private UIHudMetropolisChooseFactionView m_View; // 0xB0
	private IJMOAKEGACF m_SelectFaction; // 0xB8
	private bool m_ForceChooseFaction; // 0xBC
	private UIModelMetropolis m_ModelMetropolis; // 0xC0

	// Methods

	// RVA: 0x2501390 Offset: 0x2501390 VA: 0x2501390
	public static ResourceID GetResourceID() { }

	// RVA: 0x250143C Offset: 0x250143C VA: 0x250143C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x25018C8 Offset: 0x25018C8 VA: 0x25018C8 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x2501C10 Offset: 0x2501C10 VA: 0x2501C10
	private void OnFactionCountUpdate(UiMetropolisFactionCountUpdateContext ctx) { }

	// RVA: 0x25019F8 Offset: 0x25019F8 VA: 0x25019F8
	private void RefreshFactionVisiable() { }

	// RVA: 0x2501CA4 Offset: 0x2501CA4 VA: 0x2501CA4
	private void OnClickToPoliceBtn() { }

	// RVA: 0x2501F84 Offset: 0x2501F84 VA: 0x2501F84
	private void OnClickToCriminalBtn() { }

	// RVA: 0x2502264 Offset: 0x2502264 VA: 0x2502264
	private void OnClickConfirmBtn() { }

	// RVA: 0x2502564 Offset: 0x2502564 VA: 0x2502564
	private void OnClickCloseBtn() { }

	// RVA: 0x25025EC Offset: 0x25025EC VA: 0x25025EC
	public void SetForceChooseFaction(bool forceChooseFaction) { }

	// RVA: 0x2502654 Offset: 0x2502654 VA: 0x2502654
	public void .ctor() { }

	// RVA: 0x25026EC Offset: 0x25026EC VA: 0x25026EC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x25026F4 Offset: 0x25026F4 VA: 0x25026F4
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
