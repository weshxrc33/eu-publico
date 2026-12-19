// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIUGCHudWidgetAttributeTransformItemController : UIBaseController // TypeDefIndex: 19464
{

	// Fields
	private UIUGCHudWidgetAttributeTransformItemView m_View; // 0xB0
	private int m_CurrentValue; // 0xB8
	private UIUGCHudWidgetAttributeTransformItemController.TransformEnum m_TransformEnum; // 0xBC
	public Action onValueChanged; // 0xC0

	// Properties
	public int Value { get; set; }

	// Methods

	// RVA: 0x2BC1180 Offset: 0x2BC1180 VA: 0x2BC1180
	public static ResourceID GetResourceID() { }

	// RVA: 0x2BC122C Offset: 0x2BC122C VA: 0x2BC122C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2BBFDC4 Offset: 0x2BBFDC4 VA: 0x2BBFDC4
	public int get_Value() { }

	// RVA: 0x2BC1608 Offset: 0x2BC1608 VA: 0x2BC1608
	public void set_Value(int value) { }

	// RVA: 0x2BBEF0C Offset: 0x2BBEF0C VA: 0x2BBEF0C
	public void SetTransformEnum(UIUGCHudWidgetAttributeTransformItemController.TransformEnum transformEnum) { }

	// RVA: 0x2BBEEA0 Offset: 0x2BBEEA0 VA: 0x2BBEEA0
	public void SetData(int cur) { }

	// RVA: 0x2BC16C0 Offset: 0x2BC16C0 VA: 0x2BC16C0
	private void RefreshContent() { }

	// RVA: 0x2BC1794 Offset: 0x2BC1794 VA: 0x2BC1794
	private void OnMinusBtnClick() { }

	// RVA: 0x2BC1844 Offset: 0x2BC1844 VA: 0x2BC1844
	private void OnAddBtnClick() { }

	// RVA: 0x2BC18F4 Offset: 0x2BC18F4 VA: 0x2BC18F4
	private void OnInputChanged() { }

	// RVA: 0x2BC1950 Offset: 0x2BC1950 VA: 0x2BC1950
	private void OnInputSubmit() { }

	// RVA: 0x2BC19F0 Offset: 0x2BC19F0 VA: 0x2BC19F0
	public void .ctor() { }

	// RVA: 0x2BC1A78 Offset: 0x2BC1A78 VA: 0x2BC1A78
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum TransformEnum // TypeDefIndex: 19463
{

	// Fields
	public int value__; // 0x0
	public const UIUGCHudWidgetAttributeTransformItemController.TransformEnum X = 0;
	public const UIUGCHudWidgetAttributeTransformItemController.TransformEnum Y = 1;
	public const UIUGCHudWidgetAttributeTransformItemController.TransformEnum Width = 2;
	public const UIUGCHudWidgetAttributeTransformItemController.TransformEnum Height = 3;
	public const UIUGCHudWidgetAttributeTransformItemController.TransformEnum Angle = 4;
}
