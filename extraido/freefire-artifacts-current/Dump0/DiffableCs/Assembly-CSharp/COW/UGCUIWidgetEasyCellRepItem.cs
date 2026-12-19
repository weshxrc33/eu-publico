// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCUIWidgetEasyCellRepItem // TypeDefIndex: 14158
{

	// Fields
	public const int PROP_ID_TRIGGERBUTTON = -500000;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<string> OnTriggerButtonChangeEvent; // 0x18
	[CompilerGenerated]
	private string <TriggerButton>k__BackingField; // 0x20
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x28

	// Properties
	public string TriggerButton { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x77B0790 Offset: 0x77B0790 VA: 0x77B0790
	public string get_TriggerButton() { }

	[CompilerGenerated]
	// RVA: 0x77B0798 Offset: 0x77B0798 VA: 0x77B0798
	private void set_TriggerButton(string value) { }

	[CompilerGenerated]
	// RVA: 0x77B07A0 Offset: 0x77B07A0 VA: 0x77B07A0
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x77B07A8 Offset: 0x77B07A8 VA: 0x77B07A8
	private void set_UGCEntityID(string value) { }

	// RVA: 0x77B07B0 Offset: 0x77B07B0 VA: 0x77B07B0
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x77B092C Offset: 0x77B092C VA: 0x77B092C
	public void OnDestroy() { }

	// RVA: 0x77B0A24 Offset: 0x77B0A24 VA: 0x77B0A24
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
