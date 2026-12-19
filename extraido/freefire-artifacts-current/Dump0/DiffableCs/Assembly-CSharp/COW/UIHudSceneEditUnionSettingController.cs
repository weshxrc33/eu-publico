// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudSceneEditUnionSettingController : UIBaseController // TypeDefIndex: 18820
{

	// Fields
	private UIHudSceneEditUnionSettingView m_View; // 0xB0
	[CompilerGenerated]
	private Action<bool> onSelected; // 0xB8
	[CompilerGenerated]
	private Action onReposition; // 0xC0

	// Properties
	public UIWidget BG { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x28F5CD0 Offset: 0x28F5CD0 VA: 0x28F5CD0
	public void add_onSelected(Action<bool> value) { }

	[CompilerGenerated]
	// RVA: 0x2902C54 Offset: 0x2902C54 VA: 0x2902C54
	public void remove_onSelected(Action<bool> value) { }

	[CompilerGenerated]
	// RVA: 0x2902D08 Offset: 0x2902D08 VA: 0x2902D08
	public void add_onReposition(Action value) { }

	[CompilerGenerated]
	// RVA: 0x2902DAC Offset: 0x2902DAC VA: 0x2902DAC
	public void remove_onReposition(Action value) { }

	// RVA: 0x2902E50 Offset: 0x2902E50 VA: 0x2902E50
	public static ResourceID GetResourceID() { }

	// RVA: 0x2902F04 Offset: 0x2902F04 VA: 0x2902F04 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x28F5AD8 Offset: 0x28F5AD8 VA: 0x28F5AD8
	public void SetViewData(string title, bool selected, string tips) { }

	// RVA: 0x28FACA4 Offset: 0x28FACA4 VA: 0x28FACA4
	public UIWidget get_BG() { }

	// RVA: 0x28F5C54 Offset: 0x28F5C54 VA: 0x28F5C54
	public void AddChild(Transform child) { }

	// RVA: 0x28F8E24 Offset: 0x28F8E24 VA: 0x28F8E24
	public void Reposition() { }

	// RVA: 0x2903214 Offset: 0x2903214 VA: 0x2903214
	private void OnClickToggle() { }

	// RVA: 0x29032E0 Offset: 0x29032E0 VA: 0x29032E0
	private void OnReposition() { }

	// RVA: 0x2903468 Offset: 0x2903468 VA: 0x2903468
	public void .ctor() { }

	// RVA: 0x29034F0 Offset: 0x29034F0 VA: 0x29034F0
	public void <>iFixBaseProxy_OnUIInit() { }
}
