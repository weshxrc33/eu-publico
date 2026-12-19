// Dll : Assembly-CSharp.dll
// Namespace: COW
public class CTableContainerData : IModeEditComponentData // TypeDefIndex: 25175
{

	// Fields
	[CompilerGenerated]
	private GeneralComponentData <GeneralData>k__BackingField; // 0x10
	public string subLabelKey; // 0x18
	public ModeVariableBinding autoBgExtension; // 0x20
	public ModeVariableBinding bgExtension; // 0x28
	public List<IModeEditComponentData> items; // 0x30

	// Properties
	public GeneralComponentData GeneralData { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x45D4A78 Offset: 0x45D4A78 VA: 0x45D4A78 Slot: 4
	public GeneralComponentData get_GeneralData() { }

	[CompilerGenerated]
	// RVA: 0x45D4A80 Offset: 0x45D4A80 VA: 0x45D4A80 Slot: 5
	public void set_GeneralData(GeneralComponentData value) { }

	// RVA: 0x45D4A88 Offset: 0x45D4A88 VA: 0x45D4A88 Slot: 6
	public bool FromJsonData(UIModeEditData.EditDataContext context, JsonData jsonData) { }

	// RVA: 0x45D4E14 Offset: 0x45D4E14 VA: 0x45D4E14
	public void .ctor() { }
}
