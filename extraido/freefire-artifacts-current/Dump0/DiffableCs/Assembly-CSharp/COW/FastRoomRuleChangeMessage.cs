// Dll : Assembly-CSharp.dll
// Namespace: COW
[ProtoContract]
public class FastRoomRuleChangeMessage : FastMessage // TypeDefIndex: 24864
{

	// Fields
	internal const string SkillType = "RoomSkillRestriction";
	internal const string RuleType = "RoomRulesChanged";
	internal const string OrdinaryExtraInfo = "{\"type\":\"RoomRuleDeltaV2\"}";
	internal const string CSSettingExtraInfo = "{\"type\":\"RoomCSSettingDeltaV1\"}";
	internal const string CSSettingLink = "room-cs-setting";
	private const string ChangeSeparator = "————————————";
	private const string CSEnabledKey = "T_56_D_CUSTOMROOM_TIPS2";
	private const string CSDisabledKey = "T_56_D_CUSTOMROOM_TIPS3";
	private const string CSModifiedKey = "T_56_D_CUSTOMROOM_TIPS4";
	private const uint LegacySnapshotVersion = 1;
	private const uint CompactPreviewVersion = 3;
	private const byte OrdinaryMessageVersion = 2;
	public uint version; // 0x18
	[ProtoMember(1)]
	public string reason; // 0x20
	[ProtoMember(2)]
	public RoomRuleSnapshot before; // 0x28
	[ProtoMember(3)]
	public RoomRuleSnapshot after; // 0x30
	[ProtoMember(4)]
	public bool preset_changed; // 0x38
	[ProtoMember(5)]
	public string preset_name; // 0x40
	[ProtoMember(6)]
	public string preset_loc_key; // 0x48
	[ProtoMember(7)]
	public List<string> preset_tags; // 0x50
	public int before_skill_count; // 0x58
	public int after_skill_count; // 0x5C
	public bool skill_changed; // 0x60
	public bool skill_all_selected; // 0x61
	public bool skill_show_allow; // 0x62
	public bool skill_all_allowed; // 0x63
	private const int SkillPreviewCount = 4;
	private static readonly Dictionary<UIModelCustomRoom.ECustomRoomGameSetting, string> ChatTitleKeys; // 0x0

	// Properties
	public int SkillDisplayCount { get; }

	// Methods

	// RVA: 0x4534E5C Offset: 0x4534E5C VA: 0x4534E5C
	internal static FastRoomRuleChangeMessage.CSSettingChange ParseCSSettingChange(string content) { }

	// RVA: 0x453512C Offset: 0x453512C VA: 0x453512C
	internal List<FastRoomRuleChangeMessage.CSSettingChange> GetCSSettingChanges() { }

	// RVA: 0x45354C8 Offset: 0x45354C8 VA: 0x45354C8
	public string SerializeOrdinaryForChat() { }

	// RVA: 0x4536FC8 Offset: 0x4536FC8 VA: 0x4536FC8
	private uint GetOrdinaryValue(UIModelCustomRoom.ECustomRoomGameSetting id) { }

	// RVA: 0x453725C Offset: 0x453725C VA: 0x453725C
	public static string DecodeOrdinaryForChat(string content) { }

	// RVA: 0x4538308 Offset: 0x4538308 VA: 0x4538308
	internal static string FitChangeSeparators(string text, UILabel label) { }

	// RVA: 0x45381A4 Offset: 0x45381A4 VA: 0x45381A4
	private static string GetOrdinaryValueText(UIModelCustomRoom.ECustomRoomGameSetting id, uint value) { }

	// RVA: 0x4538564 Offset: 0x4538564 VA: 0x4538564
	public string SerializeForChat() { }

	// RVA: 0x4538D0C Offset: 0x4538D0C VA: 0x4538D0C
	public static FastRoomRuleChangeMessage Create(RoomInfo previous, RoomInfo current) { }

	// RVA: 0x4536170 Offset: 0x4536170 VA: 0x4536170
	public bool HasSkillChange() { }

	[IDTag(2)]
	// RVA: 0x453922C Offset: 0x453922C VA: 0x453922C
	public bool ShouldShowSkillCard() { }

	[IDTag(1)]
	// RVA: 0x45392F8 Offset: 0x45392F8 VA: 0x45392F8
	internal bool ShouldShowSkillCard(out bool allSelected) { }

	[IDTag(0)]
	// RVA: 0x4536374 Offset: 0x4536374 VA: 0x4536374
	private bool ShouldShowSkillCard(out bool allSelected, bool hasSkillChange) { }

	// RVA: 0x4539370 Offset: 0x4539370 VA: 0x4539370
	public RoomSkillRestrictionDisplay GetSkillDisplay() { }

	// RVA: 0x4539478 Offset: 0x4539478 VA: 0x4539478
	public int get_SkillDisplayCount() { }

	// RVA: 0x45371C8 Offset: 0x45371C8 VA: 0x45371C8
	private bool AllowsAllSkills(bool allSelected) { }

	// RVA: 0x4539528 Offset: 0x4539528 VA: 0x4539528
	public static bool IsMessage(MessageInfo info) { }

	// RVA: 0x453982C Offset: 0x453982C VA: 0x453982C
	public static FastRoomRuleChangeMessage Parse(string json) { }

	// RVA: 0x4539F5C Offset: 0x4539F5C VA: 0x4539F5C
	public string GetSummary() { }

	// RVA: 0x45364A4 Offset: 0x45364A4 VA: 0x45364A4
	private List<UIRoomBaseController.RoomGameSettingData> GetLines() { }

	[IDTag(2)]
	// RVA: 0x453A9B0 Offset: 0x453A9B0 VA: 0x453A9B0
	public string GetLineText() { }

	[IDTag(1)]
	// RVA: 0x453AA4C Offset: 0x453AA4C VA: 0x453AA4C
	internal string GetLineText(bool showSkillCard, bool allSelected) { }

	[IDTag(0)]
	// RVA: 0x453A164 Offset: 0x453A164 VA: 0x453A164
	private string GetLineText(bool showSkillCard, bool allSelected, bool hasSkillChange) { }

	// RVA: 0x453A798 Offset: 0x453A798 VA: 0x453A798
	private void AddChangedSettingLine(List<UIRoomBaseController.RoomGameSettingData> lines, RoomSettingField field) { }

	// RVA: 0x453A598 Offset: 0x453A598 VA: 0x453A598
	private static void AddLine(List<UIRoomBaseController.RoomGameSettingData> lines, UIModelCustomRoom.ECustomRoomGameSetting id, string value) { }

	// RVA: 0x45384BC Offset: 0x45384BC VA: 0x45384BC
	private static string OnOff(bool enabled) { }

	// RVA: 0x4539198 Offset: 0x4539198 VA: 0x4539198
	public void .ctor() { }

	// RVA: 0x453AADC Offset: 0x453AADC VA: 0x453AADC
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
internal sealed class CSSettingChange // TypeDefIndex: 24861
{

	// Fields
	public string TextKey; // 0x10
	public UICreateRoomSettingCSAdController.CSRoomSettingType SettingType; // 0x18
	public bool StoreAndEco; // 0x1C

	// Methods

	// RVA: 0x453ADD4 Offset: 0x453ADD4 VA: 0x453ADD4
	public string GetText() { }

	// RVA: 0x453B120 Offset: 0x453B120 VA: 0x453B120
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Flags]
private enum SnapshotFlags // TypeDefIndex: 24862
{

	// Fields
	public byte value__; // 0x0
	public const FastRoomRuleChangeMessage.SnapshotFlags None = 0;
	public const FastRoomRuleChangeMessage.SnapshotFlags AFKPunish = 1;
	public const FastRoomRuleChangeMessage.SnapshotFlags SoloActiveSkill = 2;
	public const FastRoomRuleChangeMessage.SnapshotFlags SkillBanPick = 4;
	public const FastRoomRuleChangeMessage.SnapshotFlags ScoreBoard = 8;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 24863
{

	// Fields
	public static readonly FastRoomRuleChangeMessage.<>c <>9; // 0x0
	public static Predicate<UIRoomBaseController.RoomGameSettingData> <>9__32_0; // 0x8

	// Methods

	// RVA: 0x453B128 Offset: 0x453B128 VA: 0x453B128
	private static void .cctor() { }

	// RVA: 0x453B18C Offset: 0x453B18C VA: 0x453B18C
	public void .ctor() { }

	// RVA: 0x453B194 Offset: 0x453B194 VA: 0x453B194
	internal bool <SerializeOrdinaryForChat>b__32_0(UIRoomBaseController.RoomGameSettingData line) { }
}
