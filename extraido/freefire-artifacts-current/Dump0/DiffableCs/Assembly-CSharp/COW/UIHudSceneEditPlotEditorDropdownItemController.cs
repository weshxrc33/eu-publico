// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudSceneEditPlotEditorDropdownItemController : UIBaseController // TypeDefIndex: 18782
{

	// Fields
	private UIHudSceneEditPlotEditorDropdownItemView m_View; // 0xB0
	private UIHudSceneEditPlotEditorDropdownItemController.EOptionType m_OptionType; // 0xB8

	// Methods

	// RVA: 0x28E0D00 Offset: 0x28E0D00 VA: 0x28E0D00
	public static ResourceID GetResourceID() { }

	// RVA: 0x28E0DAC Offset: 0x28E0DAC VA: 0x28E0DAC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x28E0548 Offset: 0x28E0548 VA: 0x28E0548
	public void SetViewData(UIHudSceneEditPlotEditorDropdownItemController.EOptionType optionType, string content) { }

	// RVA: 0x28E09A0 Offset: 0x28E09A0 VA: 0x28E09A0
	public void ModifyWidth(float width) { }

	// RVA: 0x28E06DC Offset: 0x28E06DC VA: 0x28E06DC
	public void SetCallback(EventDelegate.Callback callback) { }

	// RVA: 0x28E0810 Offset: 0x28E0810 VA: 0x28E0810
	public void SetSelected(bool value) { }

	// RVA: 0x28E0F48 Offset: 0x28E0F48 VA: 0x28E0F48
	public void .ctor() { }

	// RVA: 0x28E0FD0 Offset: 0x28E0FD0 VA: 0x28E0FD0
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EOptionType // TypeDefIndex: 18781
{

	// Fields
	public int value__; // 0x0
	public const UIHudSceneEditPlotEditorDropdownItemController.EOptionType Normal = 0;
	public const UIHudSceneEditPlotEditorDropdownItemController.EOptionType New = 1;
}
