// Dll : Assembly-CSharp.dll
// Namespace: ReactUI
[AddComponentMenu("ReactUI/UI/Bind/UI Variable Table")]
public sealed class UIVariableTable : MonoBehaviour // TypeDefIndex: 2522
{

	// Fields
	[SerializeField]
	private UIVariable[] variables; // 0x20
	private Dictionary<string, UIVariable> m_varMap; // 0x28
	private UIMapVariableTable mapVarTable; // 0x30

	// Properties
	public UIVariable[] AllVariables { get; }
	public UIMapVariableTable MapVarTable { get; }
	public UIVariable[] Variables { get; }

	// Methods

	// RVA: 0x232AC24 Offset: 0x232AC24 VA: 0x232AC24
	public UIVariable[] get_AllVariables() { }

	// RVA: 0x232AC2C Offset: 0x232AC2C VA: 0x232AC2C
	public UIMapVariableTable get_MapVarTable() { }

	// RVA: 0x232AD14 Offset: 0x232AD14 VA: 0x232AD14
	public UIVariable[] get_Variables() { }

	// RVA: 0x232AD1C Offset: 0x232AD1C VA: 0x232AD1C
	private Dictionary<string, UIVariable> GetVariableMap() { }

	// RVA: 0x231C7B0 Offset: 0x231C7B0 VA: 0x231C7B0
	public UIVariable FindVariable(string name) { }

	// RVA: 0x232AFBC Offset: 0x232AFBC VA: 0x232AFBC
	public void AddDefaultVariable() { }

	// RVA: 0x232B180 Offset: 0x232B180 VA: 0x232B180
	public string[] GetVariableNames() { }

	// RVA: 0x232B3B0 Offset: 0x232B3B0 VA: 0x232B3B0
	public void Sort() { }

	// RVA: 0x231A2F8 Offset: 0x231A2F8 VA: 0x231A2F8
	public UIVariable GetVariable(int index) { }

	// RVA: 0x232B4E0 Offset: 0x232B4E0 VA: 0x232B4E0
	private static void InitVariableMap(Transform trans) { }

	// RVA: 0x232B81C Offset: 0x232B81C VA: 0x232B81C
	private static void DeepInitVariableBind(Transform trans) { }

	// RVA: 0x232BBB8 Offset: 0x232BBB8 VA: 0x232BBB8
	private void Awake() { }

	// RVA: 0x232BC90 Offset: 0x232BC90 VA: 0x232BC90
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 2521
{

	// Fields
	public static readonly UIVariableTable.<>c <>9; // 0x0
	public static Comparison<UIVariable> <>9__13_0; // 0x8

	// Methods

	// RVA: 0x232BC98 Offset: 0x232BC98 VA: 0x232BC98
	private static void .cctor() { }

	// RVA: 0x232BCFC Offset: 0x232BCFC VA: 0x232BCFC
	public void .ctor() { }

	// RVA: 0x232BD04 Offset: 0x232BD04 VA: 0x232BD04
	internal int <Sort>b__13_0(UIVariable P_0, UIVariable P_1) { }
}
