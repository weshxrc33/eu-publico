// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class UICheckboxButton : UIButton // TypeDefIndex: 39342
{

	// Fields
	public bool IsDefualtChecked; // 0x128
	public GameObject CheckedObject; // 0x130
	public GameObject UnCheckedObject; // 0x138
	[HideInInspector]
	public OnCheckboxValueChanged OnValueChanged; // 0x140
	public OnCheckboxValueChangedNtf OnValueChangedNotifyGroup; // 0x148
	public List<EventDelegate> onValueChange; // 0x150
	private bool m_IsChecked; // 0x158

	// Properties
	public bool IsChecked { get; set; }

	// Methods

	// RVA: 0x72DB194 Offset: 0x72DB194 VA: 0x72DB194
	public bool get_IsChecked() { }

	// RVA: 0x72DB19C Offset: 0x72DB19C VA: 0x72DB19C
	public void set_IsChecked(bool value) { }

	// RVA: 0x72DB2CC Offset: 0x72DB2CC VA: 0x72DB2CC
	private void Start() { }

	// RVA: 0x72DB384 Offset: 0x72DB384 VA: 0x72DB384
	private void Awake() { }

	// RVA: 0x72DB38C Offset: 0x72DB38C VA: 0x72DB38C
	private void OnCheckBoxTicked() { }

	// RVA: 0x72DB448 Offset: 0x72DB448 VA: 0x72DB448
	public void .ctor() { }
}
