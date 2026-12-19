// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCAirDropRepItem // TypeDefIndex: 13919
{

	// Fields
	public const int PROP_ID_DROPITEMS = -356000;
	public const int PROP_ID_STARTDROPTIME = -356001;
	public const int PROP_ID_AIRDROPSTATE = -356002;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<Dictionary<object, object>> OnDropItemsChangeEvent; // 0x18
	public Action<int> OnStartDropTimeChangeEvent; // 0x20
	public Action<int> OnAirDropStateChangeEvent; // 0x28
	[CompilerGenerated]
	private Dictionary<object, object> <DropItems>k__BackingField; // 0x30
	[CompilerGenerated]
	private int <StartDropTime>k__BackingField; // 0x38
	[CompilerGenerated]
	private int <AirDropState>k__BackingField; // 0x3C
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x40

	// Properties
	public Dictionary<object, object> DropItems { get; set; }
	public int StartDropTime { get; set; }
	public int AirDropState { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x6DA2C4C Offset: 0x6DA2C4C VA: 0x6DA2C4C
	public Dictionary<object, object> get_DropItems() { }

	[CompilerGenerated]
	// RVA: 0x6DA2C54 Offset: 0x6DA2C54 VA: 0x6DA2C54
	private void set_DropItems(Dictionary<object, object> value) { }

	[CompilerGenerated]
	// RVA: 0x6DA2C5C Offset: 0x6DA2C5C VA: 0x6DA2C5C
	public int get_StartDropTime() { }

	[CompilerGenerated]
	// RVA: 0x6DA2C64 Offset: 0x6DA2C64 VA: 0x6DA2C64
	private void set_StartDropTime(int value) { }

	[CompilerGenerated]
	// RVA: 0x6DA2C6C Offset: 0x6DA2C6C VA: 0x6DA2C6C
	public int get_AirDropState() { }

	[CompilerGenerated]
	// RVA: 0x6DA2C74 Offset: 0x6DA2C74 VA: 0x6DA2C74
	private void set_AirDropState(int value) { }

	[CompilerGenerated]
	// RVA: 0x6DA2C7C Offset: 0x6DA2C7C VA: 0x6DA2C7C
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x6DA2C84 Offset: 0x6DA2C84 VA: 0x6DA2C84
	private void set_UGCEntityID(string value) { }

	// RVA: 0x6DA2C8C Offset: 0x6DA2C8C VA: 0x6DA2C8C
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x6DA2E50 Offset: 0x6DA2E50 VA: 0x6DA2E50
	public void OnDestroy() { }

	// RVA: 0x6DA2F68 Offset: 0x6DA2F68 VA: 0x6DA2F68
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
