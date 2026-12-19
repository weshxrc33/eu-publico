// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudSelectTagItemController : UIEasyListItemController // TypeDefIndex: 21999
{

	// Fields
	private UIHudSelectTagItemView m_View; // 0xC8
	[CompilerGenerated]
	private uint <m_TagID>k__BackingField; // 0xD0
	private bool m_IsSelected; // 0xD4

	// Properties
	public uint m_TagID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x38BC758 Offset: 0x38BC758 VA: 0x38BC758
	public uint get_m_TagID() { }

	[CompilerGenerated]
	// RVA: 0x38BC760 Offset: 0x38BC760 VA: 0x38BC760
	private void set_m_TagID(uint value) { }

	// RVA: 0x38BC768 Offset: 0x38BC768 VA: 0x38BC768
	public static ResourceID GetResourceID() { }

	// RVA: 0x38BC81C Offset: 0x38BC81C VA: 0x38BC81C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x38BCA78 Offset: 0x38BCA78 VA: 0x38BCA78 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x38BCBB0 Offset: 0x38BCBB0 VA: 0x38BCBB0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x38BCC14 Offset: 0x38BCC14 VA: 0x38BCC14
	public void OnTagClick() { }

	// RVA: 0x38BCD68 Offset: 0x38BCD68 VA: 0x38BCD68
	public void SetSelected(bool isSelected) { }

	// RVA: 0x38BCDF4 Offset: 0x38BCDF4 VA: 0x38BCDF4
	public void SetDisabled() { }

	// RVA: 0x38BCE74 Offset: 0x38BCE74 VA: 0x38BCE74
	public void SetEnabled() { }

	// RVA: 0x38BCEF4 Offset: 0x38BCEF4 VA: 0x38BCEF4
	public void .ctor() { }

	// RVA: 0x38BCEFC Offset: 0x38BCEFC VA: 0x38BCEFC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x38BCF04 Offset: 0x38BCF04 VA: 0x38BCF04
	public void <>iFixBaseProxy_OnUIDestory() { }
}
