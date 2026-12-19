// Dll : Assembly-CSharp.dll
// Namespace: COW
public class CSafeZoneData : IModeEditComponentData // TypeDefIndex: 25186
{

	// Fields
	public CInputSliderData RangeData; // 0x10
	public ModeVariableBinding maxCircleSize; // 0x18
	public ModeVariableBinding minCircleSize; // 0x20

	// Properties
	public GeneralComponentData GeneralData { get; set; }

	// Methods

	// RVA: 0x45D6B6C Offset: 0x45D6B6C VA: 0x45D6B6C Slot: 4
	public GeneralComponentData get_GeneralData() { }

	// RVA: 0x45D6BD4 Offset: 0x45D6BD4 VA: 0x45D6BD4 Slot: 5
	public void set_GeneralData(GeneralComponentData value) { }

	// RVA: 0x45D6C48 Offset: 0x45D6C48 VA: 0x45D6C48 Slot: 6
	public bool FromJsonData(UIModeEditData.EditDataContext context, JsonData jsonData) { }

	// RVA: 0x45D7234 Offset: 0x45D7234 VA: 0x45D7234
	public void .ctor() { }
}
