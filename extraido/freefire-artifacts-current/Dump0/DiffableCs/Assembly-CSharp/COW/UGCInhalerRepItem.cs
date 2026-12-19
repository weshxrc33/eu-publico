// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCInhalerRepItem // TypeDefIndex: 14023
{

	// Fields
	public const int PROP_ID_ENERGY = -354000;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<int> OnEnergyChangeEvent; // 0x18
	[CompilerGenerated]
	private int <Energy>k__BackingField; // 0x20
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x28

	// Properties
	public int Energy { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x724F258 Offset: 0x724F258 VA: 0x724F258
	public int get_Energy() { }

	[CompilerGenerated]
	// RVA: 0x724F260 Offset: 0x724F260 VA: 0x724F260
	private void set_Energy(int value) { }

	[CompilerGenerated]
	// RVA: 0x724F268 Offset: 0x724F268 VA: 0x724F268
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x724F270 Offset: 0x724F270 VA: 0x724F270
	private void set_UGCEntityID(string value) { }

	// RVA: 0x724F278 Offset: 0x724F278 VA: 0x724F278
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x724F3D8 Offset: 0x724F3D8 VA: 0x724F3D8
	public void OnDestroy() { }

	// RVA: 0x724F4D0 Offset: 0x724F4D0 VA: 0x724F4D0
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
