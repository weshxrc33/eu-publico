// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCSpawnBoxRepItem // TypeDefIndex: 14119
{

	// Fields
	public const int PROP_ID_SPAWNPOINTCOUNT = -2510000;
	public const int PROP_ID_TEAMINDEX = -2510001;
	public const int PROP_ID_TEAMSEQ = -2510002;
	public const int PROP_ID_ISMOVEMENTLOCKED = -2510003;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<int> OnSpawnPointCountChangeEvent; // 0x18
	public Action<int> OnTeamIndexChangeEvent; // 0x20
	public Action<bool> OnIsMovementLockedChangeEvent; // 0x28
	[CompilerGenerated]
	private int <SpawnPointCount>k__BackingField; // 0x30
	[CompilerGenerated]
	private int <TeamIndex>k__BackingField; // 0x34
	[CompilerGenerated]
	private bool <IsMovementLocked>k__BackingField; // 0x38
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x40

	// Properties
	public int SpawnPointCount { get; set; }
	public int TeamIndex { get; set; }
	public bool IsMovementLocked { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x77A0A00 Offset: 0x77A0A00 VA: 0x77A0A00
	public int get_SpawnPointCount() { }

	[CompilerGenerated]
	// RVA: 0x77A0A08 Offset: 0x77A0A08 VA: 0x77A0A08
	private void set_SpawnPointCount(int value) { }

	[CompilerGenerated]
	// RVA: 0x77A0A10 Offset: 0x77A0A10 VA: 0x77A0A10
	public int get_TeamIndex() { }

	[CompilerGenerated]
	// RVA: 0x77A0A18 Offset: 0x77A0A18 VA: 0x77A0A18
	private void set_TeamIndex(int value) { }

	[CompilerGenerated]
	// RVA: 0x77A0A20 Offset: 0x77A0A20 VA: 0x77A0A20
	public bool get_IsMovementLocked() { }

	[CompilerGenerated]
	// RVA: 0x77A0A28 Offset: 0x77A0A28 VA: 0x77A0A28
	private void set_IsMovementLocked(bool value) { }

	[CompilerGenerated]
	// RVA: 0x77A0A30 Offset: 0x77A0A30 VA: 0x77A0A30
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x77A0A38 Offset: 0x77A0A38 VA: 0x77A0A38
	private void set_UGCEntityID(string value) { }

	// RVA: 0x77A0A40 Offset: 0x77A0A40 VA: 0x77A0A40
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x77A0BF4 Offset: 0x77A0BF4 VA: 0x77A0BF4
	public void OnDestroy() { }

	// RVA: 0x77A0D0C Offset: 0x77A0D0C VA: 0x77A0D0C
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
