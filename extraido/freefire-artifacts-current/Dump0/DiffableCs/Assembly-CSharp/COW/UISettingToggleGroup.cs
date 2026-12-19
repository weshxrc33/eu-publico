// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UISettingToggleGroup : MonoBehaviour // TypeDefIndex: 24497
{

	// Fields
	public UIToggle[] m_Toggles; // 0x20
	public int[] m_Contents; // 0x28
	public UILabel[] m_Labels; // 0x30
	public string m_SettingKey; // 0x38
	public int m_DefaultContent; // 0x40
	public bool isReloadingWorks; // 0x44
	private bool isInitShow; // 0x45
	private UIToggleValue[] m_ToggleValueItems; // 0x48
	public OnToggleGroupValueChange OnToggleValueChange; // 0x50
	public UILabel m_LocTitle; // 0x58
	public UILabel m_OnLabel; // 0x60
	public UILabel m_OffLabel; // 0x68
	public Color OnColor; // 0x70
	public Color OffColor; // 0x80
	private bool m_HasInit; // 0x90

	// Methods

	// RVA: 0x440F27C Offset: 0x440F27C VA: 0x440F27C
	private void Awake() { }

	// RVA: 0x440F5C8 Offset: 0x440F5C8 VA: 0x440F5C8
	private void OnEnable() { }

	// RVA: 0x440F7C4 Offset: 0x440F7C4 VA: 0x440F7C4
	private void Start() { }

	// RVA: 0x440F824 Offset: 0x440F824 VA: 0x440F824
	public void SetTogglesGroup() { }

	// RVA: 0x440F908 Offset: 0x440F908 VA: 0x440F908
	private void OnValueChange() { }

	// RVA: 0x440FF5C Offset: 0x440FF5C VA: 0x440FF5C
	public void ResetForRecycle() { }

	// RVA: 0x440FFC4 Offset: 0x440FFC4 VA: 0x440FFC4
	public void SetToggleValue(int value) { }

	// RVA: 0x4410230 Offset: 0x4410230 VA: 0x4410230
	public void .ctor() { }
}
