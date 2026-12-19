// Dll : Assembly-CSharp.dll
// Namespace: COW
public class CHTabsPanelData : IModeEditComponentData // TypeDefIndex: 25173
{

	// Fields
	[CompilerGenerated]
	private GeneralComponentData <GeneralData>k__BackingField; // 0x10
	public ModeVariableBinding unselectable; // 0x18
	public ModeVariableBinding itemIndex; // 0x20
	public ModeVariableBinding subType; // 0x28
	public List<CHTabsPanelData.TabItem> items; // 0x30

	// Properties
	public GeneralComponentData GeneralData { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x45D4138 Offset: 0x45D4138 VA: 0x45D4138 Slot: 4
	public GeneralComponentData get_GeneralData() { }

	[CompilerGenerated]
	// RVA: 0x45D4140 Offset: 0x45D4140 VA: 0x45D4140 Slot: 5
	public void set_GeneralData(GeneralComponentData value) { }

	// RVA: 0x45D4148 Offset: 0x45D4148 VA: 0x45D4148 Slot: 6
	public bool FromJsonData(UIModeEditData.EditDataContext context, JsonData jsonData) { }

	// RVA: 0x45D46C8 Offset: 0x45D46C8 VA: 0x45D46C8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum SubTypeEnum // TypeDefIndex: 25171
{

	// Fields
	public int value__; // 0x0
	public const CHTabsPanelData.SubTypeEnum TabsContent = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class TabItem // TypeDefIndex: 25172
{

	// Fields
	public string labelKey; // 0x10
	public string subLabelKey; // 0x18
	public IModeEditComponentData contentComponent; // 0x20
	public bool IsHidden; // 0x28

	// Methods

	// RVA: 0x45D46C0 Offset: 0x45D46C0 VA: 0x45D46C0
	public void .ctor() { }
}
