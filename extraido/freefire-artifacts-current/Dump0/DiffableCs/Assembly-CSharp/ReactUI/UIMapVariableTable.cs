// Dll : Assembly-CSharp.dll
// Namespace: ReactUI
[RequireComponent]
public sealed class UIMapVariableTable : MonoBehaviour // TypeDefIndex: 2489
{

	// Fields
	[SerializeField]
	private UIMapVariable[] mapVariables; // 0x20
	private UIVariableTable varTable; // 0x28

	// Properties
	public UIMapVariable[] Variables { get; }
	public UIVariableTable VarTable { get; }

	// Methods

	// RVA: 0x231BC44 Offset: 0x231BC44 VA: 0x231BC44
	public UIMapVariable[] get_Variables() { }

	// RVA: 0x231BC4C Offset: 0x231BC4C VA: 0x231BC4C
	public UIVariableTable get_VarTable() { }

	// RVA: 0x231BD34 Offset: 0x231BD34 VA: 0x231BD34
	public void Init() { }

	// RVA: 0x231BDFC Offset: 0x231BDFC VA: 0x231BDFC
	private void OnEnable() { }

	// RVA: 0x231BE9C Offset: 0x231BE9C VA: 0x231BE9C
	private void OnDestroy() { }

	// RVA: 0x231BEF8 Offset: 0x231BEF8 VA: 0x231BEF8
	public UIMapVariable GetMapVariable(int index) { }

	// RVA: 0x231BF2C Offset: 0x231BF2C VA: 0x231BF2C
	public void SetSrcValue(int srcIdx, int mapVarIdx) { }

	// RVA: 0x231BF8C Offset: 0x231BF8C VA: 0x231BF8C
	public void AddDefaultVariable() { }

	// RVA: 0x231C158 Offset: 0x231C158 VA: 0x231C158
	public void .ctor() { }
}
