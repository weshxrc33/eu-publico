// Dll : Assembly-CSharp.dll
// Namespace: COW
public class RoomParams // TypeDefIndex: 25837
{

	// Fields
	public uint configID; // 0x10
	public uint group; // 0x14
	public uint member; // 0x18
	public uint spectator; // 0x1C
	public uint levellimit; // 0x20
	public string name; // 0x28
	public string code; // 0x30
	public bool enableSpectate; // 0x38
	public uint roomType; // 0x3C
	public uint visualStyle; // 0x40
	public uint setting; // 0x44
	public uint setting2; // 0x48
	public uint setting3; // 0x4C
	public bool emulatorCheck; // 0x50
	public bool contestantRoleCheck; // 0x51
	public bool roomDataInherit; // 0x52
	public string workshopCode; // 0x58
	public long workshopUpldateTime; // 0x60
	public uint workshopSrc; // 0x68
	public uint ugcScene; // 0x6C
	public byte[] customParams; // 0x70
	public bool afkPunish; // 0x78
	public bool soloActiveSkill; // 0x79
	public int scoreVisible; // 0x7C
	public int OBSwitchSeatEnable; // 0x80
	public bool enable_score_board; // 0x84
	public bool show_win; // 0x85
	public byte[] roomPreviewSettings; // 0x88
	public bool enableLimitedEventGameplay; // 0x90
	public bool enable_skill_bp; // 0x91
	public bool honorChallenge; // 0x92
	public RoomSkillRestriction skillRestriction; // 0x98
	public ulong presetId; // 0xA0
	public string presetName; // 0xA8
	public bool isRoomPresetModified; // 0xB0
	public readonly List<RoomPresetTag> presetTags; // 0xB8
	public EInventory.ItemSubType limitedCardType; // 0xC0

	// Methods

	// RVA: 0x47F3DBC Offset: 0x47F3DBC VA: 0x47F3DBC
	public void .ctor() { }
}
