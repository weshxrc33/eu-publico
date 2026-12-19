// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCTeleportDoorRepItem // TypeDefIndex: 14132
{

	// Fields
	public const int PROP_ID_ISAUTOTELEPORT = -57000;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<bool> OnIsAutoTeleportChangeEvent; // 0x18
	[CompilerGenerated]
	private bool <IsAutoTeleport>k__BackingField; // 0x20
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x28

	// Properties
	public bool IsAutoTeleport { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x77A51EC Offset: 0x77A51EC VA: 0x77A51EC
	public bool get_IsAutoTeleport() { }

	[CompilerGenerated]
	// RVA: 0x77A51F4 Offset: 0x77A51F4 VA: 0x77A51F4
	private void set_IsAutoTeleport(bool value) { }

	[CompilerGenerated]
	// RVA: 0x77A51FC Offset: 0x77A51FC VA: 0x77A51FC
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x77A5204 Offset: 0x77A5204 VA: 0x77A5204
	private void set_UGCEntityID(string value) { }

	// RVA: 0x77A520C Offset: 0x77A520C VA: 0x77A520C
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x77A5368 Offset: 0x77A5368 VA: 0x77A5368
	public void OnDestroy() { }

	// RVA: 0x77A5460 Offset: 0x77A5460 VA: 0x77A5460
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
