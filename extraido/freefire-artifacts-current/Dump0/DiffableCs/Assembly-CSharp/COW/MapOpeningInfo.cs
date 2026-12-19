// Dll : Assembly-CSharp.dll
// Namespace: COW
public class MapOpeningInfo // TypeDefIndex: 26537
{

	// Fields
	public MapConfigData MapConfigData; // 0x10
	public DateTime StartTimeInDay; // 0x18
	public uint[] Weekdays; // 0x20
	public DateTime EndTimeInDay; // 0x28
	public string Tips; // 0x30
	public uint MatchMode; // 0x38
	public uint InfoUniqueID; // 0x3C
	public bool IsNew; // 0x40
	public bool IsPermanent; // 0x41
	public bool ForceAutoMatch; // 0x42
	public uint LevelVisualStyle; // 0x44
	public uint[] playerCounts; // 0x48
	public bool IntraTeamDuel; // 0x50
	public DateTime ConfigStartTime; // 0x58
	public DateTime ConfigEndTime; // 0x60
	public uint SortId; // 0x68
	public List<int> difficulty; // 0x70
	public uint tag; // 0x78
	public string visualMapUrl; // 0x80
	public string visualMapUrl02; // 0x88
	public string tutorialUrl; // 0x90
	public string tutorialUrlCSSpecialMatch; // 0x98
	public string awardUrl; // 0xA0
	public string[] version; // 0xA8
	public bool is_random; // 0xB0
	public string match_mode_image; // 0xB8
	public bool is_force_random; // 0xC0
	public bool is_live_open; // 0xC1
	public uint live_effects_id; // 0xC4
	public bool max_only; // 0xC8
	public uint bubbleId; // 0xCC
	public uint RoomID; // 0xD0
	public uint DropID; // 0xD4
	public string name; // 0xD8
	public bool IsUGCOpen; // 0xE0
	public string UGCWorkshopCode; // 0xE8
	public string UGCMapUrl; // 0xF0
	private DateTime m_Date; // 0xF8

	// Methods

	// RVA: 0x4AD6830 Offset: 0x4AD6830 VA: 0x4AD6830
	public static MapOpeningInfo op_Implicit(GameOpeningInfoDesc desc) { }

	// RVA: 0x4AD7710 Offset: 0x4AD7710 VA: 0x4AD7710
	public void .ctor() { }
}
