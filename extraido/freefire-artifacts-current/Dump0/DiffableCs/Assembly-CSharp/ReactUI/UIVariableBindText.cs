// Dll : Assembly-CSharp.dll
// Namespace: ReactUI
[AddComponentMenu("ReactUI/UI/Bind/Variable Bind Text")]
public sealed class UIVariableBindText : UIVariableBind // TypeDefIndex: 2520
{

	// Fields
	[SerializeField]
	[Delayed]
	[TextArea(2, 10)]
	private string format; // 0x40
	[VariableName]
	[SerializeField(true, 85, -16299, , )]
	private string[] paramBinds; // 0x48
	[SerializeField]
	private bool setTextNotKey; // 0x50
	private UILabel unityText; // 0x58
	private UIVariable[] m_bindVariable; // 0x60
	[SerializeField]
	private string sepForArrayValue; // 0x68

	// Properties
	public string Format { get; set; }

	// Methods

	// RVA: 0x2329E18 Offset: 0x2329E18 VA: 0x2329E18
	public string get_Format() { }

	// RVA: 0x2329E20 Offset: 0x2329E20 VA: 0x2329E20
	public void set_Format(string value) { }

	// RVA: 0x232A5BC Offset: 0x232A5BC VA: 0x232A5BC Slot: 6
	protected override void BindVariables() { }

	// RVA: 0x232A8A0 Offset: 0x232A8A0 VA: 0x232A8A0 Slot: 7
	protected override void UnbindVariables() { }

	// RVA: 0x2329E80 Offset: 0x2329E80 VA: 0x2329E80
	private void RefreshText() { }

	// RVA: 0x232AB08 Offset: 0x232AB08 VA: 0x232AB08
	private void Awake() { }

	// RVA: 0x232AB84 Offset: 0x232AB84 VA: 0x232AB84
	public void .ctor() { }
}
