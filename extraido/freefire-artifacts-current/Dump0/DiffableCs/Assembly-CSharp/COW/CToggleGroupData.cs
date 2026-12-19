// Dll : Assembly-CSharp.dll
// Namespace: COW
public class CToggleGroupData : IModeEditComponentData // TypeDefIndex: 25179
{

	// Fields
	[CompilerGenerated]
	private GeneralComponentData <GeneralData>k__BackingField; // 0x10
	public ModeVariableBinding value; // 0x18
	public List<CToggleGroupData.ToggleItem> items; // 0x20

	// Properties
	public GeneralComponentData GeneralData { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x45D51E8 Offset: 0x45D51E8 VA: 0x45D51E8 Slot: 4
	public GeneralComponentData get_GeneralData() { }

	[CompilerGenerated]
	// RVA: 0x45D51F0 Offset: 0x45D51F0 VA: 0x45D51F0 Slot: 5
	public void set_GeneralData(GeneralComponentData value) { }

	// RVA: 0x45D51F8 Offset: 0x45D51F8 VA: 0x45D51F8 Slot: 6
	public bool FromJsonData(UIModeEditData.EditDataContext context, JsonData jsonData) { }

	// RVA: 0x45D5658 Offset: 0x45D5658 VA: 0x45D5658
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ToggleItem // TypeDefIndex: 25178
{

	// Fields
	public string labelKey; // 0x10
	public ModeVariableBinding value; // 0x18
	public int index; // 0x20

	// Methods

	// RVA: 0x45D5650 Offset: 0x45D5650 VA: 0x45D5650
	public void .ctor() { }
}
