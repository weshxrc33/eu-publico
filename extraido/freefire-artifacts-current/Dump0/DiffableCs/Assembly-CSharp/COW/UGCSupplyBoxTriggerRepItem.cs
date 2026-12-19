// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCSupplyBoxTriggerRepItem // TypeDefIndex: 14126
{

	// Fields
	public const int PROP_ID_MODEL = -2506000;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<int> OnModelChangeEvent; // 0x18
	[CompilerGenerated]
	private int <Model>k__BackingField; // 0x20
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x28

	// Properties
	public int Model { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x77A2D9C Offset: 0x77A2D9C VA: 0x77A2D9C
	public int get_Model() { }

	[CompilerGenerated]
	// RVA: 0x77A2DA4 Offset: 0x77A2DA4 VA: 0x77A2DA4
	private void set_Model(int value) { }

	[CompilerGenerated]
	// RVA: 0x77A2DAC Offset: 0x77A2DAC VA: 0x77A2DAC
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x77A2DB4 Offset: 0x77A2DB4 VA: 0x77A2DB4
	private void set_UGCEntityID(string value) { }

	// RVA: 0x77A2DBC Offset: 0x77A2DBC VA: 0x77A2DBC
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x77A2F1C Offset: 0x77A2F1C VA: 0x77A2F1C
	public void OnDestroy() { }

	// RVA: 0x77A3014 Offset: 0x77A3014 VA: 0x77A3014
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
