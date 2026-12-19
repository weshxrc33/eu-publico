// Dll : Assembly-CSharp.dll
// Namespace: COW
public class CRangeData : IModeEditComponentData // TypeDefIndex: 25181
{

	// Fields
	[CompilerGenerated]
	private GeneralComponentData <GeneralData>k__BackingField; // 0x10
	public ModeVariableBinding floatPrecision; // 0x18
	public ModeVariableBinding maxValue; // 0x20
	public ModeVariableBinding minValue; // 0x28
	public ModeVariableBinding step; // 0x30
	public ModeVariableBinding value; // 0x38
	public string unitKey; // 0x40
	public bool IsFloat; // 0x48

	// Properties
	public GeneralComponentData GeneralData { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x45D58D8 Offset: 0x45D58D8 VA: 0x45D58D8 Slot: 4
	public GeneralComponentData get_GeneralData() { }

	[CompilerGenerated]
	// RVA: 0x45D58E0 Offset: 0x45D58E0 VA: 0x45D58E0 Slot: 5
	public void set_GeneralData(GeneralComponentData value) { }

	// RVA: 0x45D58E8 Offset: 0x45D58E8 VA: 0x45D58E8 Slot: 6
	public bool FromJsonData(UIModeEditData.EditDataContext context, JsonData jsonData) { }

	// RVA: 0x45D5F5C Offset: 0x45D5F5C VA: 0x45D5F5C
	public void .ctor() { }
}
