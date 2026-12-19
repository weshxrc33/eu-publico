// Dll : Assembly-CSharp.dll
// Namespace: COW
public class RoomPresetRecord // TypeDefIndex: 25033
{

	// Fields
	public ulong PresetId; // 0x10
	public ERoomPresetKind Kind; // 0x18
	public ulong OwnerId; // 0x20
	public string DisplayName; // 0x28
	public string NameLocKey; // 0x30
	public readonly List<RoomPresetTag> Tags; // 0x38
	public RoomCreateReq Rules; // 0x40
	public RoomSkillRestriction SkillRestriction; // 0x48
	public ulong Revision; // 0x50
	public long CreatedAt; // 0x58
	public long UpdatedAt; // 0x60
	public uint SourceSystemPresetId; // 0x68
	public uint SourceContentVersion; // 0x6C
	public ERoomPresetOrigin Origin; // 0x70

	// Methods

	// RVA: 0x4586A9C Offset: 0x4586A9C VA: 0x4586A9C
	public static ulong MakePresetId(uint gameMode, uint slotId) { }

	[IDTag(1)]
	// RVA: 0x4586B00 Offset: 0x4586B00 VA: 0x4586B00
	public static void NormalizeRules(RoomCreateReq rules) { }

	[IDTag(0)]
	// RVA: 0x4586B9C Offset: 0x4586B9C VA: 0x4586B9C
	public static void NormalizeRules(RoomCreateReq rules, RoomCreateRuleDataManager config) { }

	// RVA: -1 Offset: -1
	private static void NormalizeOption<T>(ref uint settings, RoomSettingField field, IList<T> options, Func<T, uint> getKey) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7998E74 Offset: 0x7998E74 VA: 0x7998E74
	|-RoomPresetRecord.NormalizeOption<object>
	|
	|-RVA: 0x79992C8 Offset: 0x79992C8 VA: 0x79992C8
	|-RoomPresetRecord.NormalizeOption<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x4587614 Offset: 0x4587614 VA: 0x4587614
	public string GetDisplayName() { }

	// RVA: 0x4587700 Offset: 0x4587700 VA: 0x4587700
	public RoomPresetRecord Clone() { }

	// RVA: 0x4587F90 Offset: 0x4587F90 VA: 0x4587F90
	public static RoomPresetTag MakeTag(string name, ERoomPresetTagColor color, bool isSystemTag = false) { }

	// RVA: 0x458805C Offset: 0x458805C VA: 0x458805C
	public static RoomPresetRecord FromRoomInfo(RoomInfo info) { }

	// RVA: 0x45885A0 Offset: 0x45885A0 VA: 0x45885A0
	public bool HasSameRoomContent(RoomPresetRecord other) { }

	// RVA: 0x4587AB4 Offset: 0x4587AB4 VA: 0x4587AB4
	public static RoomPresetTag CloneTag(RoomPresetTag source) { }

	// RVA: 0x4588BF4 Offset: 0x4588BF4 VA: 0x4588BF4
	public static ERoomPresetTagColor ParseTagColor(string color, ERoomPresetTagColor defaultColor = 3) { }

	// RVA: 0x4587B28 Offset: 0x4587B28 VA: 0x4587B28
	public static RoomCreateReq CloneRules(RoomCreateReq source) { }

	// RVA: 0x4588820 Offset: 0x4588820 VA: 0x4588820
	public static bool HasSameRules(RoomCreateReq a, RoomCreateReq b, bool ignoreCreationOnlySettings = false, bool ignoreMaxMemberNum = false) { }

	// RVA: 0x4589A2C Offset: 0x4589A2C VA: 0x4589A2C
	public static bool HasValidSpecialSettings(RoomCreateReq rules) { }

	// RVA: 0x4588DD0 Offset: 0x4588DD0 VA: 0x4588DD0
	internal static bool SameCSSettings(byte[] a, byte[] b, bool zones, bool compareStore = true, bool compareEco = true) { }

	// RVA: 0x4587984 Offset: 0x4587984 VA: 0x4587984
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 25032
{

	// Fields
	public static readonly RoomPresetRecord.<>c <>9; // 0x0
	public static Func<HPConfigInfo, uint> <>9__16_0; // 0x8
	public static Func<EPConfigInfo, uint> <>9__16_1; // 0x10
	public static Func<SpeedConfigInfo, uint> <>9__16_2; // 0x18
	public static Func<JumpHeightConfigInfo, uint> <>9__16_3; // 0x20
	public static Func<RoundNumConfigInfo, uint> <>9__16_4; // 0x28
	public static Func<InitCoinConfigInfo, uint> <>9__16_5; // 0x30
	public static Func<RoundNumConfigInfo, uint> <>9__16_6; // 0x38
	public static Func<ReviveConfigInfo, uint> <>9__16_7; // 0x40
	public static Func<MatchStartBuffConfig, uint> <>9__16_8; // 0x48
	public static Func<RoomCreateRuleHPEPData, uint> <>9__16_9; // 0x50

	// Methods

	// RVA: 0x4589B80 Offset: 0x4589B80 VA: 0x4589B80
	private static void .cctor() { }

	// RVA: 0x4589BE4 Offset: 0x4589BE4 VA: 0x4589BE4
	public void .ctor() { }

	// RVA: 0x4589BEC Offset: 0x4589BEC VA: 0x4589BEC
	internal uint <NormalizeRules>b__16_0(HPConfigInfo item) { }

	// RVA: 0x4589C04 Offset: 0x4589C04 VA: 0x4589C04
	internal uint <NormalizeRules>b__16_1(EPConfigInfo item) { }

	// RVA: 0x4589C1C Offset: 0x4589C1C VA: 0x4589C1C
	internal uint <NormalizeRules>b__16_2(SpeedConfigInfo item) { }

	// RVA: 0x4589C34 Offset: 0x4589C34 VA: 0x4589C34
	internal uint <NormalizeRules>b__16_3(JumpHeightConfigInfo item) { }

	// RVA: 0x4589C4C Offset: 0x4589C4C VA: 0x4589C4C
	internal uint <NormalizeRules>b__16_4(RoundNumConfigInfo item) { }

	// RVA: 0x4589C64 Offset: 0x4589C64 VA: 0x4589C64
	internal uint <NormalizeRules>b__16_5(InitCoinConfigInfo item) { }

	// RVA: 0x4589C7C Offset: 0x4589C7C VA: 0x4589C7C
	internal uint <NormalizeRules>b__16_6(RoundNumConfigInfo item) { }

	// RVA: 0x4589C94 Offset: 0x4589C94 VA: 0x4589C94
	internal uint <NormalizeRules>b__16_7(ReviveConfigInfo item) { }

	// RVA: 0x4589CAC Offset: 0x4589CAC VA: 0x4589CAC
	internal uint <NormalizeRules>b__16_8(MatchStartBuffConfig item) { }

	// RVA: 0x4589CC4 Offset: 0x4589CC4 VA: 0x4589CC4
	internal uint <NormalizeRules>b__16_9(RoomCreateRuleHPEPData item) { }
}
