// Dll : Assembly-CSharp.dll
// Namespace: COW
public class MapConfigData : CSVBaseData // TypeDefIndex: 11665
{

	// Fields
	public const uint DEFAULT_MAP_ID = 1;
	public uint ConfigID; // 0x10
	public ResourceID[] MapConfigDepAbs; // 0x18
	public const uint PRE_STUDY_MODE_ID_MIN = 230;
	public const uint PRE_STUDY_MODE_ID_MAX = 255;
	public string OpeningSoundID; // 0x20
	public ResourceID[] ModeDepConfigResIDs; // 0x28
	public string MapBgSpriteName; // 0x30
	public string[] ModeDepAbFakeResArrayString; // 0x38
	public string MapName; // 0x40
	public float MapStartPosZ; // 0x48
	public ResourceID ShowPositionResourceID; // 0x4C
	public ResourceID BigMapBgResourceID; // 0x50
	public float MapHeight; // 0x54
	public uint MapID; // 0x58
	public uint LevelVisualStyle; // 0x5C
	public uint DownloadOptionalReDefId; // 0x60
	public float MapWidth; // 0x64
	public ResourceID mapab_tex_ref_ios; // 0x68
	public ResourceID ModeMapResourceID; // 0x6C
	public float MapStartPosX; // 0x70
	public uint ModeID; // 0x74
	public uint DLCDownloadOptionalReDefId; // 0x78
	public ResourceID MapResourceID; // 0x7C
	public bool IsNoSafeZone; // 0x80
	public bool IsNoJumping; // 0x81
	public bool IsUseSplitMiniMap; // 0x82
	public bool DisableUGCSwitchScene; // 0x83
	public bool ModeNeedCheck; // 0x84
	public bool IsCraftland; // 0x85

	// Properties
	public ResourceID MapABTexRefInfoID { get; }

	// Methods

	// RVA: 0x4CBA4F0 Offset: 0x4CBA4F0 VA: 0x4CBA4F0
	public ResourceID get_MapABTexRefInfoID() { }

	// RVA: 0x4CBA548 Offset: 0x4CBA548 VA: 0x4CBA548 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4CBA5A4 Offset: 0x4CBA5A4 VA: 0x4CBA5A4 Slot: 5
	public override bool AfterParseData() { }

	// RVA: 0x4CBA730 Offset: 0x4CBA730 VA: 0x4CBA730 Slot: 13
	public override void PostDeserializeData() { }

	// RVA: 0x4CBA7F4 Offset: 0x4CBA7F4 VA: 0x4CBA7F4 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x4CB1748 Offset: 0x4CB1748 VA: 0x4CB1748
	public static uint MakeConfigID(uint map_id, uint mode_id) { }

	// RVA: 0x4CBB0F4 Offset: 0x4CBB0F4 VA: 0x4CBB0F4
	public static uint GetMapIDFromConfigID(uint configID) { }

	// RVA: 0x4CBB158 Offset: 0x4CBB158 VA: 0x4CBB158
	public static uint GetModeIDFromConfigID(uint configID) { }

	// RVA: 0x4CBB1C4 Offset: 0x4CBB1C4 VA: 0x4CBB1C4 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x4CBB5AC Offset: 0x4CBB5AC VA: 0x4CBB5AC
	public void .ctor() { }

	// RVA: 0x4CBB634 Offset: 0x4CBB634 VA: 0x4CBB634
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4CBB680 Offset: 0x4CBB680 VA: 0x4CBB680
	public bool <>iFixBaseProxy_AfterParseData() { }

	// RVA: 0x4CBB688 Offset: 0x4CBB688 VA: 0x4CBB688
	public void <>iFixBaseProxy_PostDeserializeData() { }

	// RVA: 0x4CBB690 Offset: 0x4CBB690 VA: 0x4CBB690
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }

	// RVA: 0x4CBB698 Offset: 0x4CBB698 VA: 0x4CBB698
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
