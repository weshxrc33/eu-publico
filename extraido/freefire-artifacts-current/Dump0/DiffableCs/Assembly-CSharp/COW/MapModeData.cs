// Dll : Assembly-CSharp.dll
// Namespace: COW
public class MapModeData : IComparable<MapModeData>, IEventContext // TypeDefIndex: 26536
{

	// Fields
	public uint match_mode; // 0x10
	public uint game_mode; // 0x14
	public uint map_mode; // 0x18
	public uint info_id; // 0x1C
	public string bg_sprite; // 0x20
	public bool is_new; // 0x28
	public bool force_autoMatch; // 0x29
	public uint config_id; // 0x2C
	public uint level_visual_style; // 0x30
	public List<int> difficulty; // 0x38
	public uint sort_id; // 0x40
	public uint tag; // 0x44
	public string visualMapUrl; // 0x48
	public string visualMapUrl02; // 0x50
	public string tutorialUrl; // 0x58
	public string tutorialUrlCSSpecialMatch; // 0x60
	public string awardUrl; // 0x68
	public bool IsSpecialMode; // 0x70
	public bool IsMapRandom; // 0x71
	public string match_mode_image; // 0x78
	public bool IsLiveOpen; // 0x80
	public uint LiveEffectsID; // 0x84
	public bool MAXOnly; // 0x88
	public uint DownloadOptionalReDefId; // 0x8C
	public uint DLCDownloadOptionalReDefId; // 0x90
	public uint RoomID; // 0x94
	public uint DropID; // 0x98
	public string name; // 0xA0

	// Methods

	// RVA: 0x4AD63C4 Offset: 0x4AD63C4 VA: 0x4AD63C4
	public void .ctor() { }

	// RVA: 0x4AD6450 Offset: 0x4AD6450 VA: 0x4AD6450
	public void .ctor(uint matchMode, uint gameMode, uint mapMode, string spriteName, uint sortId) { }

	// RVA: 0x4AD6554 Offset: 0x4AD6554 VA: 0x4AD6554 Slot: 4
	public int CompareTo(MapModeData other) { }

	// RVA: 0x4AD6648 Offset: 0x4AD6648 VA: 0x4AD6648
	public static MapModeData op_Implicit(MapOpeningInfo openInfo) { }
}
