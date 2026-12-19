// Dll : Assembly-CSharp.dll
// Namespace: COW
public class RoomPresetEditSession // TypeDefIndex: 25028
{

	// Fields
	public ERoomPresetOrigin Origin; // 0x10
	public ulong BasePresetId; // 0x18
	public ulong BasePresetRevision; // 0x20
	public ulong BaseRoomRevision; // 0x28
	public uint ReservedCreateSlot; // 0x30
	public string Name; // 0x38
	public readonly List<RoomPresetTag> Tags; // 0x40
	public RoomCreateReq Rules; // 0x48
	public RoomSkillRestriction SkillRestriction; // 0x50
	[CompilerGenerated]
	private bool <RulesDirty>k__BackingField; // 0x58
	[CompilerGenerated]
	private bool <MetadataDirty>k__BackingField; // 0x59

	// Properties
	public bool RulesDirty { get; set; }
	public bool MetadataDirty { get; set; }
	public bool IsDirty { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x4585E68 Offset: 0x4585E68 VA: 0x4585E68
	public bool get_RulesDirty() { }

	[CompilerGenerated]
	// RVA: 0x4585E70 Offset: 0x4585E70 VA: 0x4585E70
	public void set_RulesDirty(bool value) { }

	[CompilerGenerated]
	// RVA: 0x4585E78 Offset: 0x4585E78 VA: 0x4585E78
	public bool get_MetadataDirty() { }

	[CompilerGenerated]
	// RVA: 0x4585E80 Offset: 0x4585E80 VA: 0x4585E80
	public void set_MetadataDirty(bool value) { }

	// RVA: 0x4585E88 Offset: 0x4585E88 VA: 0x4585E88
	public bool get_IsDirty() { }

	// RVA: 0x4585F00 Offset: 0x4585F00 VA: 0x4585F00
	public RoomPresetEditSession Clone() { }

	// RVA: 0x45861EC Offset: 0x45861EC VA: 0x45861EC
	public void UpdateSavedContentFromCurrentEdits() { }

	// RVA: 0x4586244 Offset: 0x4586244 VA: 0x4586244
	public void InitFromPreset(RoomPresetRecord record) { }

	// RVA: 0x45864B8 Offset: 0x45864B8 VA: 0x45864B8
	public void InitFromSystemDrop(DropListConfigInfo dropInfo, RoomCreateReq defaultReq) { }

	// RVA: 0x4586974 Offset: 0x4586974 VA: 0x4586974
	public void Clear() { }

	// RVA: 0x4586120 Offset: 0x4586120 VA: 0x4586120
	public void .ctor() { }
}
