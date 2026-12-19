// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIUGCHudWidgetAttributeSliderController : UIUGCHudWidgetAttributeController<int> // TypeDefIndex: 19451
{

	// Fields
	private UIUGCHudWidgetAttributeSliderView m_View; // 0xC8
	private int m_MinValue; // 0xD0
	private int m_MaxValue; // 0xD4
	private int m_Length; // 0xD8
	private bool m_IsAlpha; // 0xDC

	// Properties
	public bool IsAlpha { get; set; }
	public override int AttributeData { get; set; }

	// Methods

	// RVA: 0x2BB9F20 Offset: 0x2BB9F20 VA: 0x2BB9F20
	public bool get_IsAlpha() { }

	// RVA: 0x2BB9F80 Offset: 0x2BB9F80 VA: 0x2BB9F80
	public void set_IsAlpha(bool value) { }

	// RVA: 0x2BB9FE8 Offset: 0x2BB9FE8 VA: 0x2BB9FE8
	public static ResourceID GetResourceID() { }

	// RVA: 0x2BBA094 Offset: 0x2BBA094 VA: 0x2BBA094 Slot: 26
	protected override void OnUIInit() { }

	[IDTag(0)]
	// RVA: 0x2BBA32C Offset: 0x2BBA32C VA: 0x2BBA32C
	public void SetViewData(string title, int MinValue, int MaxValue, int step = 0) { }

	// RVA: 0x2BBA3FC Offset: 0x2BBA3FC VA: 0x2BBA3FC Slot: 56
	protected override UIUGCHudWidgetAttributeEnum GetAttributeEnum() { }

	// RVA: 0x2BBA45C Offset: 0x2BBA45C VA: 0x2BBA45C Slot: 63
	public override void InitAttribute(int data) { }

	// RVA: 0x2BBA5D0 Offset: 0x2BBA5D0 VA: 0x2BBA5D0 Slot: 61
	public override int get_AttributeData() { }

	// RVA: 0x2BBA630 Offset: 0x2BBA630 VA: 0x2BBA630 Slot: 62
	public override void set_AttributeData(int value) { }

	[IDTag(1)]
	// RVA: 0x2BBA6D0 Offset: 0x2BBA6D0 VA: 0x2BBA6D0
	public void SetViewData(string title) { }

	// RVA: 0x2BBA74C Offset: 0x2BBA74C VA: 0x2BBA74C
	private void OnSliderChanged() { }

	// RVA: 0x2BBA9BC Offset: 0x2BBA9BC VA: 0x2BBA9BC
	private void OnDragFinished() { }

	// RVA: 0x2BBAA1C Offset: 0x2BBAA1C VA: 0x2BBAA1C
	public void .ctor() { }

	// RVA: 0x2BBAA74 Offset: 0x2BBAA74 VA: 0x2BBAA74
	public void <>iFixBaseProxy_OnUIInit() { }
}
