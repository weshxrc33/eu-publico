// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIRoomCheckSliderTemplateController : UIBaseController // TypeDefIndex: 23299
{

	// Fields
	private UIRoomCheckSliderTemplateView m_View; // 0xB0
	private int m_DataID; // 0xB8
	private int m_MinValue; // 0xBC
	private int m_MaxValue; // 0xC0
	private int m_Interval; // 0xC4
	private int m_CurValue; // 0xC8
	private Action<int> m_SliderCB; // 0xD0
	private Action<bool> m_ToggeleCB; // 0xD8

	// Properties
	public int DataID { get; }

	// Methods

	// RVA: 0x3F01A70 Offset: 0x3F01A70 VA: 0x3F01A70
	public int get_DataID() { }

	// RVA: 0x3F01AD0 Offset: 0x3F01AD0 VA: 0x3F01AD0
	public static ResourceID GetResourceID() { }

	// RVA: 0x3F01B7C Offset: 0x3F01B7C VA: 0x3F01B7C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3F01EB8 Offset: 0x3F01EB8 VA: 0x3F01EB8 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3F01F3C Offset: 0x3F01F3C VA: 0x3F01F3C
	public void SetSlider(int dataID, string key, int max, int min, int interval, int def, bool toggleVal, bool showToggle = true) { }

	// RVA: 0x3F02158 Offset: 0x3F02158 VA: 0x3F02158
	public void SetCallBack(Action<int> sliderCB, Action<bool> toggleCB) { }

	// RVA: 0x3F021EC Offset: 0x3F021EC VA: 0x3F021EC
	public void ResetCallBack() { }

	// RVA: 0x3F02264 Offset: 0x3F02264 VA: 0x3F02264
	private void OnToggleChanged() { }

	// RVA: 0x3F022FC Offset: 0x3F022FC VA: 0x3F022FC
	private void OnSliderChanged() { }

	// RVA: 0x3F0250C Offset: 0x3F0250C VA: 0x3F0250C
	private void OnPlusClick() { }

	// RVA: 0x3F02668 Offset: 0x3F02668 VA: 0x3F02668
	private void OnMinusClick() { }

	// RVA: 0x3F027C8 Offset: 0x3F027C8 VA: 0x3F027C8
	public void SetToggleWithoutNotify(bool val) { }

	// RVA: 0x3F02848 Offset: 0x3F02848 VA: 0x3F02848
	public void .ctor() { }

	// RVA: 0x3F028D8 Offset: 0x3F028D8 VA: 0x3F028D8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3F028E0 Offset: 0x3F028E0 VA: 0x3F028E0
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
