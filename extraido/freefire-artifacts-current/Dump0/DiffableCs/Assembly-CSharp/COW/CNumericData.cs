// Dll : Assembly-CSharp.dll
// Namespace: COW
public class CNumericData : IModeEditComponentData // TypeDefIndex: 25180
{

	// Fields
	[CompilerGenerated]
	private GeneralComponentData <GeneralData>k__BackingField; // 0x10
	public ModeVariableBinding maxValue; // 0x18
	public ModeVariableBinding minValue; // 0x20
	public ModeVariableBinding step; // 0x28
	public ModeVariableBinding value; // 0x30

	// Properties
	public GeneralComponentData GeneralData { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x45D5660 Offset: 0x45D5660 VA: 0x45D5660 Slot: 4
	public GeneralComponentData get_GeneralData() { }

	[CompilerGenerated]
	// RVA: 0x45D5668 Offset: 0x45D5668 VA: 0x45D5668 Slot: 5
	public void set_GeneralData(GeneralComponentData value) { }

	// RVA: 0x45D5670 Offset: 0x45D5670 VA: 0x45D5670 Slot: 6
	public bool FromJsonData(UIModeEditData.EditDataContext context, JsonData jsonData) { }

	// RVA: 0x45D58D0 Offset: 0x45D58D0 VA: 0x45D58D0
	public void .ctor() { }
}
