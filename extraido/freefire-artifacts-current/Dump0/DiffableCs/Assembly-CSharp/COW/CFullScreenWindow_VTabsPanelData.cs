// Dll : Assembly-CSharp.dll
// Namespace: COW
public class CFullScreenWindow_VTabsPanelData : IModeEditComponentData // TypeDefIndex: 25170
{

	// Fields
	[CompilerGenerated]
	private GeneralComponentData <GeneralData>k__BackingField; // 0x10
	public ModeVariableBinding itemIndex; // 0x18
	public List<CFullScreenWindow_VTabsPanelData.TabItem> items; // 0x20

	// Properties
	public GeneralComponentData GeneralData { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x45D3C44 Offset: 0x45D3C44 VA: 0x45D3C44 Slot: 4
	public GeneralComponentData get_GeneralData() { }

	[CompilerGenerated]
	// RVA: 0x45D3C4C Offset: 0x45D3C4C VA: 0x45D3C4C Slot: 5
	public void set_GeneralData(GeneralComponentData value) { }

	// RVA: 0x45D3C54 Offset: 0x45D3C54 VA: 0x45D3C54 Slot: 6
	public bool FromJsonData(UIModeEditData.EditDataContext context, JsonData jsonData) { }

	// RVA: 0x45D4130 Offset: 0x45D4130 VA: 0x45D4130
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class TabItem // TypeDefIndex: 25169
{

	// Fields
	public string labelKey; // 0x10
	public IModeEditComponentData contentComponent; // 0x18
	public ModeVariableBinding enabled; // 0x20

	// Methods

	// RVA: 0x45D4128 Offset: 0x45D4128 VA: 0x45D4128
	public void .ctor() { }
}
