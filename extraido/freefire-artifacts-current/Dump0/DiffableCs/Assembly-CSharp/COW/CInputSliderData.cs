// Dll : Assembly-CSharp.dll
// Namespace: COW
public class CInputSliderData : IModeEditComponentData // TypeDefIndex: 25190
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
	// RVA: 0x45D7978 Offset: 0x45D7978 VA: 0x45D7978 Slot: 4
	public GeneralComponentData get_GeneralData() { }

	[CompilerGenerated]
	// RVA: 0x45D7980 Offset: 0x45D7980 VA: 0x45D7980 Slot: 5
	public void set_GeneralData(GeneralComponentData value) { }

	// RVA: 0x45D6DB4 Offset: 0x45D6DB4 VA: 0x45D6DB4 Slot: 6
	public bool FromJsonData(UIModeEditData.EditDataContext context, JsonData jsonData) { }

	// RVA: 0x45D72AC Offset: 0x45D72AC VA: 0x45D72AC
	public void .ctor() { }
}
