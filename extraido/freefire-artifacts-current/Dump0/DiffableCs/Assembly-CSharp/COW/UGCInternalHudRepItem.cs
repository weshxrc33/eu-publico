// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCInternalHudRepItem // TypeDefIndex: 14024
{

	// Fields
	public const int PROP_ID_DEPTH = -21000;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<int> OnDepthChangeEvent; // 0x18
	[CompilerGenerated]
	private int <Depth>k__BackingField; // 0x20
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x28

	// Properties
	public int Depth { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x724F5D8 Offset: 0x724F5D8 VA: 0x724F5D8
	public int get_Depth() { }

	[CompilerGenerated]
	// RVA: 0x724F5E0 Offset: 0x724F5E0 VA: 0x724F5E0
	private void set_Depth(int value) { }

	[CompilerGenerated]
	// RVA: 0x724F5E8 Offset: 0x724F5E8 VA: 0x724F5E8
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x724F5F0 Offset: 0x724F5F0 VA: 0x724F5F0
	private void set_UGCEntityID(string value) { }

	// RVA: 0x724F5F8 Offset: 0x724F5F8 VA: 0x724F5F8
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x724F754 Offset: 0x724F754 VA: 0x724F754
	public void OnDestroy() { }

	// RVA: 0x724F84C Offset: 0x724F84C VA: 0x724F84C
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
