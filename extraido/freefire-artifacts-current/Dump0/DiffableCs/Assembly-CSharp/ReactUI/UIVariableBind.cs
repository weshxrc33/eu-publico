// Dll : Assembly-CSharp.dll
// Namespace: ReactUI
[ExecuteInEditMode]
public abstract class UIVariableBind : MonoBehaviour // TypeDefIndex: 2491
{

	// Fields
	[SerializeField]
	[Tooltip("The variable table for this bind.")]
	private UIVariableTable variableTable; // 0x20
	private bool isInited; // 0x28
	private UIVariableTable bindTable; // 0x30
	[CompilerGenerated]
	private UIVariableTable <VariableTable>k__BackingField; // 0x38
	private static string _markCustomParentVariableTable; // 0x0

	// Properties
	public UIVariableTable VariableTable { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x231C5A8 Offset: 0x231C5A8 VA: 0x231C5A8
	public UIVariableTable get_VariableTable() { }

	[CompilerGenerated]
	// RVA: 0x231C5B0 Offset: 0x231C5B0 VA: 0x231C5B0
	private void set_VariableTable(UIVariableTable value) { }

	// RVA: 0x23186EC Offset: 0x23186EC VA: 0x23186EC Slot: 4
	internal virtual void Init() { }

	// RVA: 0x23187E0 Offset: 0x23187E0 VA: 0x23187E0
	public UIVariable FindVariable(string name) { }

	// RVA: 0x231C698 Offset: 0x231C698 VA: 0x231C698
	private UIVariableTable FindCustomParentTable(string name) { }

	// RVA: 0x2318518 Offset: 0x2318518 VA: 0x2318518 Slot: 5
	protected virtual void OnDestroy() { }

	// RVA: 0x231C850 Offset: 0x231C850 VA: 0x231C850 Slot: 6
	protected virtual void BindVariables() { }

	// RVA: 0x231C854 Offset: 0x231C854 VA: 0x231C854 Slot: 7
	protected virtual void UnbindVariables() { }

	// RVA: 0x2318598 Offset: 0x2318598 VA: 0x2318598 Slot: 8
	protected virtual void Awake() { }

	// RVA: 0x2318194 Offset: 0x2318194 VA: 0x2318194 Slot: 9
	protected virtual void OnValidate() { }

	// RVA: 0x231C5B8 Offset: 0x231C5B8 VA: 0x231C5B8
	private void FindVarTable() { }

	// RVA: 0x2318AF8 Offset: 0x2318AF8 VA: 0x2318AF8
	protected void .ctor() { }

	// RVA: 0x231C858 Offset: 0x231C858 VA: 0x231C858
	private static void .cctor() { }
}
