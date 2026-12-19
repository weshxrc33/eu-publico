// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIRuleInputSlidableNumericSettingControllerV2 : UIBaseController, IUIRuleBindVar // TypeDefIndex: 18574
{

	// Fields
	protected UIRuleInputSlidableNumericSettingV2View m_View; // 0xB0
	private Action m_ValueChangeCallback; // 0xB8
	private FieldInfo m_FieldInfo; // 0xC0
	public CRangeData Data; // 0xC8
	private bool m_IsSliderChangedInternally; // 0xD0
	protected string unitText; // 0xD8
	public int ValueChangeCount; // 0xE0
	public UIModeEditGeneralComponentHelper GeneralHelper; // 0xE8
	private static readonly Color32 m_GrayColor; // 0x0

	// Methods

	// RVA: 0x2809378 Offset: 0x2809378 VA: 0x2809378
	private void Update() { }

	// RVA: 0x28093D8 Offset: 0x28093D8 VA: 0x28093D8
	public static ResourceID GetResourceID() { }

	// RVA: 0x2809484 Offset: 0x2809484 VA: 0x2809484
	protected void OnEnable() { }

	// RVA: 0x280A090 Offset: 0x280A090 VA: 0x280A090 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x280A4A8 Offset: 0x280A4A8 VA: 0x280A4A8 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x280A5E8 Offset: 0x280A5E8 VA: 0x280A5E8
	public void SetViewData(CRangeData data, float width, UIModeEditGeneralComponentHelper parentGeneralHelper) { }

	// RVA: 0x280AA98 Offset: 0x280AA98 VA: 0x280AA98
	public void SetValueChangeCallback(Action callback) { }

	// RVA: 0x280AA14 Offset: 0x280AA14 VA: 0x280AA14
	protected void OnValueChanged() { }

	// RVA: 0x28097A8 Offset: 0x28097A8 VA: 0x28097A8
	protected void OnValueChangedInertnal() { }

	// RVA: 0x2809544 Offset: 0x2809544 VA: 0x2809544
	protected void SetFloatValue(float newValue) { }

	// RVA: 0x28096A8 Offset: 0x28096A8 VA: 0x28096A8
	protected void SetIntValue(int newValue) { }

	// RVA: 0x280B268 Offset: 0x280B268 VA: 0x280B268
	private void UpdateValueText() { }

	// RVA: 0x280B424 Offset: 0x280B424 VA: 0x280B424
	private void OnInputFieldChange() { }

	// RVA: 0x280AF24 Offset: 0x280AF24 VA: 0x280AF24
	protected void OnSliderChanged() { }

	// RVA: 0x280B528 Offset: 0x280B528 VA: 0x280B528
	private void Log() { }

	// RVA: 0x280B83C Offset: 0x280B83C VA: 0x280B83C
	private void OnMaskClick() { }

	// RVA: 0x280B9A8 Offset: 0x280B9A8 VA: 0x280B9A8 Slot: 56
	public int GetModeVariableID() { }

	// RVA: 0x280BA30 Offset: 0x280BA30 VA: 0x280BA30 Slot: 58
	public virtual UIWidget GetBindWidget() { }

	// RVA: 0x280AB08 Offset: 0x280AB08 VA: 0x280AB08
	private void UpdateChangeState(bool canChange) { }

	// RVA: 0x280BA98 Offset: 0x280BA98 VA: 0x280BA98
	public void .ctor() { }

	// RVA: 0x280BB20 Offset: 0x280BB20 VA: 0x280BB20
	private static void .cctor() { }

	// RVA: 0x280BB74 Offset: 0x280BB74 VA: 0x280BB74
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x280BB7C Offset: 0x280BB7C VA: 0x280BB7C
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
