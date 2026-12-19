// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIUGCHudWidgetAttributeOverflowController : UIUGCHudWidgetAttributeController<UIUGCHudWidgetAttributeOverflowController.OverflowData> // TypeDefIndex: 19450
{

	// Fields
	private UIUGCHudWidgetAttributeOverflowView m_View; // 0xC8
	private List<string> m_DropdownOptions; // 0xD0

	// Properties
	public override UIUGCHudWidgetAttributeOverflowController.OverflowData AttributeData { get; set; }

	// Methods

	// RVA: 0x2BB9154 Offset: 0x2BB9154 VA: 0x2BB9154
	public static ResourceID GetResourceID() { }

	// RVA: 0x2BB9208 Offset: 0x2BB9208 VA: 0x2BB9208 Slot: 56
	protected override UIUGCHudWidgetAttributeEnum GetAttributeEnum() { }

	// RVA: 0x2BB9268 Offset: 0x2BB9268 VA: 0x2BB9268 Slot: 61
	public override UIUGCHudWidgetAttributeOverflowController.OverflowData get_AttributeData() { }

	// RVA: 0x2BB92C8 Offset: 0x2BB92C8 VA: 0x2BB92C8 Slot: 62
	public override void set_AttributeData(UIUGCHudWidgetAttributeOverflowController.OverflowData value) { }

	// RVA: 0x2BB9454 Offset: 0x2BB9454 VA: 0x2BB9454 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2BB9698 Offset: 0x2BB9698 VA: 0x2BB9698 Slot: 63
	public override void InitAttribute(UIUGCHudWidgetAttributeOverflowController.OverflowData data) { }

	// RVA: 0x2BB9754 Offset: 0x2BB9754 VA: 0x2BB9754
	private void OnDropdownValueChanged(int value) { }

	// RVA: 0x2BB982C Offset: 0x2BB982C VA: 0x2BB982C
	public void SetLabelOverflow(int attribute, UGCHudLabel label) { }

	// RVA: 0x2BB9A2C Offset: 0x2BB9A2C VA: 0x2BB9A2C
	public void .ctor() { }

	// RVA: 0x2BB9D74 Offset: 0x2BB9D74 VA: 0x2BB9D74
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum OverflowEnum // TypeDefIndex: 19448
{

	// Fields
	public int value__; // 0x0
	public const UIUGCHudWidgetAttributeOverflowController.OverflowEnum Shrink = 0;
	public const UIUGCHudWidgetAttributeOverflowController.OverflowEnum Clamp = 1;
	public const UIUGCHudWidgetAttributeOverflowController.OverflowEnum Ellipsis = 2;
	public const UIUGCHudWidgetAttributeOverflowController.OverflowEnum Freely = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class OverflowData : IEquatable<UIUGCHudWidgetAttributeOverflowController.OverflowData> // TypeDefIndex: 19449
{

	// Fields
	public int attributeValue; // 0x10

	// Methods

	// RVA: 0x2BB9D7C Offset: 0x2BB9D7C VA: 0x2BB9D7C
	public static UIUGCHudWidgetAttributeOverflowController.OverflowData Create(int overflow, bool ellipsis) { }

	// RVA: 0x2BB93DC Offset: 0x2BB93DC VA: 0x2BB93DC Slot: 4
	public bool Equals(UIUGCHudWidgetAttributeOverflowController.OverflowData other) { }

	// RVA: 0x2BB9E9C Offset: 0x2BB9E9C VA: 0x2BB9E9C
	public static int GetAttributeValue(int overflow, bool ellipsis) { }

	// RVA: 0x2BB9824 Offset: 0x2BB9824 VA: 0x2BB9824
	public void .ctor() { }
}
