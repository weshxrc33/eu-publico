// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCBagRepItem // TypeDefIndex: 13931
{

	// Fields
	public const int PROP_ID_EXTRABAGCAPACITY = -173000;
	public const int PROP_ID_PRIORITIZEPLAYERSKIN = -173001;
	public const int PROP_ID_SKINID = -173002;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<int> OnExtraBagCapacityChangeEvent; // 0x18
	public Action<bool> OnPrioritizePlayerSkinChangeEvent; // 0x20
	public Action<int> OnSkinIDChangeEvent; // 0x28
	[CompilerGenerated]
	private int <ExtraBagCapacity>k__BackingField; // 0x30
	[CompilerGenerated]
	private bool <PrioritizePlayerSkin>k__BackingField; // 0x34
	[CompilerGenerated]
	private int <SkinID>k__BackingField; // 0x38
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x40

	// Properties
	public int ExtraBagCapacity { get; set; }
	public bool PrioritizePlayerSkin { get; set; }
	public int SkinID { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x6EAD41C Offset: 0x6EAD41C VA: 0x6EAD41C
	public int get_ExtraBagCapacity() { }

	[CompilerGenerated]
	// RVA: 0x6EAD424 Offset: 0x6EAD424 VA: 0x6EAD424
	private void set_ExtraBagCapacity(int value) { }

	[CompilerGenerated]
	// RVA: 0x6EAD42C Offset: 0x6EAD42C VA: 0x6EAD42C
	public bool get_PrioritizePlayerSkin() { }

	[CompilerGenerated]
	// RVA: 0x6EAD434 Offset: 0x6EAD434 VA: 0x6EAD434
	private void set_PrioritizePlayerSkin(bool value) { }

	[CompilerGenerated]
	// RVA: 0x6EAD43C Offset: 0x6EAD43C VA: 0x6EAD43C
	public int get_SkinID() { }

	[CompilerGenerated]
	// RVA: 0x6EAD444 Offset: 0x6EAD444 VA: 0x6EAD444
	private void set_SkinID(int value) { }

	[CompilerGenerated]
	// RVA: 0x6EAD44C Offset: 0x6EAD44C VA: 0x6EAD44C
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x6EAD454 Offset: 0x6EAD454 VA: 0x6EAD454
	private void set_UGCEntityID(string value) { }

	// RVA: 0x6EAD45C Offset: 0x6EAD45C VA: 0x6EAD45C
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x6EAD610 Offset: 0x6EAD610 VA: 0x6EAD610
	public void OnDestroy() { }

	// RVA: 0x6EAD728 Offset: 0x6EAD728 VA: 0x6EAD728
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
