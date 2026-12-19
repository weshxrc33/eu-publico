// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIRuleInputSlidableNumericSettingControllerV3 : UIBaseController, IUIRuleBindVar // TypeDefIndex: 18575
{

	// Fields
	protected UIRuleInputSlidableNumericSettingV2View m_View; // 0xB0
	private Action m_ValueChangeCallback; // 0xB8
	private FieldInfo m_FieldInfo; // 0xC0
	public CInputSliderData Data; // 0xC8
	private bool m_IsSliderChangedInternally; // 0xD0
	protected string unitText; // 0xD8
	public int ValueChangeCount; // 0xE0
	public UIModeEditGeneralComponentHelper GeneralHelper; // 0xE8
	private static readonly Color32 m_GrayColor; // 0x0

	// Methods

	// RVA: 0x280BB84 Offset: 0x280BB84 VA: 0x280BB84
	private void Update() { }

	// RVA: 0x280BBE4 Offset: 0x280BBE4 VA: 0x280BBE4
	public static ResourceID GetResourceID() { }

	// RVA: 0x280BC90 Offset: 0x280BC90 VA: 0x280BC90
	protected void OnEnable() { }

	// RVA: 0x280C73C Offset: 0x280C73C VA: 0x280C73C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x280CB54 Offset: 0x280CB54 VA: 0x280CB54 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x280CCA8 Offset: 0x280CCA8 VA: 0x280CCA8
	public void SetViewData(CInputSliderData data, float width, UIModeEditGeneralComponentHelper parentGeneralHelper) { }

	// RVA: 0x280D178 Offset: 0x280D178 VA: 0x280D178
	public void SetValueChangeCallback(Action callback) { }

	// RVA: 0x280D0F4 Offset: 0x280D0F4 VA: 0x280D0F4
	protected void OnValueChanged() { }

	// RVA: 0x280BFEC Offset: 0x280BFEC VA: 0x280BFEC
	protected void OnValueChangedInertnal() { }

	// RVA: 0x280BD4C Offset: 0x280BD4C VA: 0x280BD4C
	protected void SetFloatValue(float newValue) { }

	// RVA: 0x280BECC Offset: 0x280BECC VA: 0x280BECC
	protected void SetIntValue(int newValue) { }

	// RVA: 0x280D874 Offset: 0x280D874 VA: 0x280D874
	private void UpdateValueText() { }

	// RVA: 0x280DA2C Offset: 0x280DA2C VA: 0x280DA2C
	private void OnInputFieldChange() { }

	// RVA: 0x280D604 Offset: 0x280D604 VA: 0x280D604
	protected void OnSliderChanged() { }

	// RVA: 0x280DB30 Offset: 0x280DB30 VA: 0x280DB30
	private void Log() { }

	// RVA: 0x280DE44 Offset: 0x280DE44 VA: 0x280DE44
	private void OnMaskClick() { }

	// RVA: 0x280DFB0 Offset: 0x280DFB0 VA: 0x280DFB0 Slot: 56
	public int GetModeVariableID() { }

	// RVA: 0x280E038 Offset: 0x280E038 VA: 0x280E038 Slot: 58
	public virtual UIWidget GetBindWidget() { }

	// RVA: 0x280D1E8 Offset: 0x280D1E8 VA: 0x280D1E8
	private void UpdateChangeState(bool canChange) { }

	// RVA: 0x280E0A0 Offset: 0x280E0A0 VA: 0x280E0A0
	public void .ctor() { }

	// RVA: 0x280E128 Offset: 0x280E128 VA: 0x280E128
	private static void .cctor() { }

	// RVA: 0x280E17C Offset: 0x280E17C VA: 0x280E17C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x280E184 Offset: 0x280E184 VA: 0x280E184
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
