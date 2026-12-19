// Dll : Assembly-CSharp.dll
// Namespace: COW
public class CPopMenuData : IModeEditComponentData // TypeDefIndex: 25185
{

	// Fields
	[CompilerGenerated]
	private GeneralComponentData <GeneralData>k__BackingField; // 0x10
	public CPopMenuData.IntItems IntItemsDesc; // 0x18
	public List<CPopMenuData.PopMenuItem> items; // 0x20
	public ModeVariableBinding value; // 0x28
	public ModeVariableBinding width; // 0x30
	public ModeVariableBinding dirUp; // 0x38
	public ModeVariableBinding addDepth; // 0x40
	public ModeVariableBinding selectable; // 0x48
	public ModeVariableBinding HasPicker; // 0x50
	public ModeVariableBinding SubType; // 0x58
	public bool internalSelectable; // 0x60

	// Properties
	public GeneralComponentData GeneralData { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x45D5F64 Offset: 0x45D5F64 VA: 0x45D5F64 Slot: 4
	public GeneralComponentData get_GeneralData() { }

	[CompilerGenerated]
	// RVA: 0x45D5F6C Offset: 0x45D5F6C VA: 0x45D5F6C Slot: 5
	public void set_GeneralData(GeneralComponentData value) { }

	// RVA: 0x45D5F74 Offset: 0x45D5F74 VA: 0x45D5F74 Slot: 6
	public bool FromJsonData(UIModeEditData.EditDataContext context, JsonData jsonData) { }

	// RVA: 0x45D6AFC Offset: 0x45D6AFC VA: 0x45D6AFC
	public void ResetIntItemsAction() { }

	// RVA: 0x45D6850 Offset: 0x45D6850 VA: 0x45D6850
	public bool ResetIntItems() { }

	// RVA: 0x45D6B5C Offset: 0x45D6B5C VA: 0x45D6B5C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum SubTypeEnum // TypeDefIndex: 25182
{

	// Fields
	public int value__; // 0x0
	public const CPopMenuData.SubTypeEnum InfectionMode = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class PopMenuItem // TypeDefIndex: 25183
{

	// Fields
	public string labelKey; // 0x10
	public ModeVariableBinding value; // 0x18
	public int index; // 0x20

	// Methods

	// RVA: 0x45D6AF4 Offset: 0x45D6AF4 VA: 0x45D6AF4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class IntItems // TypeDefIndex: 25184
{

	// Fields
	public ModeVariableBinding start; // 0x10
	public ModeVariableBinding end; // 0x18

	// Methods

	// RVA: 0x45D6848 Offset: 0x45D6848 VA: 0x45D6848
	public void .ctor() { }
}
