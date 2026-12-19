// Dll : Assembly-CSharp.dll
// Namespace: COW
public class ModifierRPNCal : IModeVariableBindingModifier // TypeDefIndex: 25201
{

	// Fields
	public List<ModeVariable> ModeVariables; // 0x10
	public List<string> Elements; // 0x18

	// Methods

	// RVA: 0x45DA208 Offset: 0x45DA208 VA: 0x45DA208 Slot: 4
	public bool FromJsonData(ModeVariables contextVariables, JsonData jsonData) { }

	// RVA: 0x45DA6A4 Offset: 0x45DA6A4 VA: 0x45DA6A4 Slot: 5
	public void AddDataChanged(Action callback) { }

	// RVA: 0x45DA8DC Offset: 0x45DA8DC VA: 0x45DA8DC Slot: 6
	public void RemoveDataChanged(Action callback) { }

	// RVA: 0x45DAAD4 Offset: 0x45DAAD4 VA: 0x45DAAD4 Slot: 7
	public void CleanDataChanged() { }

	// RVA: 0x45DAC58 Offset: 0x45DAC58 VA: 0x45DAC58
	public ModeVariable Cal() { }

	// RVA: 0x45DBE48 Offset: 0x45DBE48 VA: 0x45DBE48
	public void .ctor() { }
}
