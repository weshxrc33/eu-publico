// Dll : Assembly-CSharp.dll
// Namespace: COW
public class CVScrollTableContainerData : IModeEditComponentData // TypeDefIndex: 25174
{

	// Fields
	[CompilerGenerated]
	private GeneralComponentData <GeneralData>k__BackingField; // 0x10
	public ModeVariableBinding height; // 0x18
	public ModeVariableBinding visibleHeight; // 0x20
	public ModeVariableBinding enableDragging; // 0x28
	public List<IModeEditComponentData> items; // 0x30

	// Properties
	public GeneralComponentData GeneralData { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x45D46D0 Offset: 0x45D46D0 VA: 0x45D46D0 Slot: 4
	public GeneralComponentData get_GeneralData() { }

	[CompilerGenerated]
	// RVA: 0x45D46D8 Offset: 0x45D46D8 VA: 0x45D46D8 Slot: 5
	public void set_GeneralData(GeneralComponentData value) { }

	// RVA: 0x45D46E0 Offset: 0x45D46E0 VA: 0x45D46E0 Slot: 6
	public bool FromJsonData(UIModeEditData.EditDataContext context, JsonData jsonData) { }

	// RVA: 0x45D4A70 Offset: 0x45D4A70 VA: 0x45D4A70
	public void .ctor() { }
}
