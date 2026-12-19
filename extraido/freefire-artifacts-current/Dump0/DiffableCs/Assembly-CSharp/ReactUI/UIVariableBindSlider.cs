// Dll : Assembly-CSharp.dll
// Namespace: ReactUI
[AddComponentMenu("ReactUI/UI/Bind/Variable Bind Slider")]
[RequireComponent]
public sealed class UIVariableBindSlider : UIEventBind // TypeDefIndex: 2517
{

	// Fields
	[VariableName]
	[SerializeField()]
	private string valueBind; // 0x68
	[SerializeField]
	public float minValue; // 0x70
	[SerializeField]
	public float maxValue; // 0x74
	private UISlider m_slider; // 0x78
	[SerializeField]
	public UIInput RefInput; // 0x80
	private bool m_isRegisterRefInputEvent; // 0x88
	private UIVariable m_sliderVariable; // 0x90
	private float m_targetSliderValue; // 0x98
	private bool m_isInTween; // 0x9C
	[SerializeField]
	[EventName]
	private string eventName; // 0xA0
	private SignalDelegateList m_delegateList; // 0xA8
	private bool m_isChangingRefInput; // 0xB0
	private bool m_isChangingSliderFromRefInput; // 0xB1

	// Methods

	// RVA: 0x2327DFC Offset: 0x2327DFC VA: 0x2327DFC
	private float userValue2SliderValue(float value) { }

	// RVA: 0x2327E28 Offset: 0x2327E28 VA: 0x2327E28
	private float sliderValue2UserValue(float value) { }

	// RVA: 0x2327E3C Offset: 0x2327E3C VA: 0x2327E3C
	private SignalDelegateList GetDelegateList() { }

	// RVA: 0x2327E94 Offset: 0x2327E94 VA: 0x2327E94 Slot: 10
	protected override void RefreshBind() { }

	// RVA: 0x2327EC4 Offset: 0x2327EC4 VA: 0x2327EC4
	private void OnSliderFinished() { }

	// RVA: 0x232826C Offset: 0x232826C VA: 0x232826C
	private void checkRefInput() { }

	// RVA: 0x2328140 Offset: 0x2328140 VA: 0x2328140
	private void applyValueToRefInput() { }

	// RVA: 0x23283AC Offset: 0x23283AC VA: 0x23283AC
	private void OnRefInputValueChanged() { }

	// RVA: 0x232857C Offset: 0x232857C VA: 0x232857C Slot: 6
	protected override void BindVariables() { }

	// RVA: 0x2328908 Offset: 0x2328908 VA: 0x2328908 Slot: 7
	protected override void UnbindVariables() { }

	// RVA: 0x232878C Offset: 0x232878C VA: 0x232878C
	private void InitSliderValue() { }

	// RVA: 0x2328B2C Offset: 0x2328B2C VA: 0x2328B2C
	private void RefreshSliderValue() { }

	// RVA: 0x2328CB4 Offset: 0x2328CB4 VA: 0x2328CB4
	private void Awake() { }

	// RVA: 0x2328E34 Offset: 0x2328E34 VA: 0x2328E34
	public void .ctor() { }
}
