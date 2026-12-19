// Dll : Assembly-CSharp.dll
// Namespace: COW
public static class CustomRoomSettingHelper // TypeDefIndex: 24793
{

	// Fields
	private static readonly List<RoomSettingField> RegisteredFields; // 0x0
	public static readonly RoomSettingField HideKillInfo; // 0x8
	public static readonly RoomSettingField UnLimitedAmmo; // 0x10
	public static readonly RoomSettingField NoFallDamage; // 0x18
	public static readonly RoomSettingField NoLoadOut; // 0x20
	public static readonly RoomSettingField NoAirDrop; // 0x28
	public static readonly RoomSettingField NoSkill; // 0x30
	public static readonly RoomSettingField NoVehicles; // 0x38
	public static readonly RoomSettingField UnLimitedThrowables; // 0x40
	public static readonly RoomSettingField HP; // 0x48
	public static readonly RoomSettingField EP; // 0x50
	public static readonly RoomSettingField MoveSpeed; // 0x58
	public static readonly RoomSettingField JumpHeight; // 0x60
	public static readonly RoomSettingField AccTotalStats; // 0x68
	public static readonly RoomSettingField CSRound; // 0x70
	public static readonly RoomSettingField CSInitEco; // 0x78
	public static readonly RoomSettingField NoPowerGun; // 0x80
	public static readonly RoomSettingField HideEnemyCloth; // 0x88
	public static readonly RoomSettingField NoUAV; // 0x90
	public static readonly RoomSettingField NoBomb; // 0x98
	public static readonly RoomSettingField Replay; // 0xA0
	public static readonly RoomSettingField NoZeppelin; // 0xA8
	public static readonly RoomSettingField NoHud; // 0xB0
	public static readonly RoomSettingField FriendDmg; // 0xB8
	public static readonly RoomSettingField FightClubRound; // 0xC0
	public static readonly RoomSettingField Revive; // 0xC8
	public static readonly RoomSettingField InGameChat; // 0xD0
	public static readonly RoomSettingField ShopFlow; // 0xD8
	public static readonly RoomSettingField UseRandomMap; // 0xE0
	public static readonly RoomSettingField NoAuxAim; // 0xE8
	public static readonly RoomSettingField AutoRevival; // 0xF0
	public static readonly RoomSettingField SaveZoneSpeed; // 0xF8
	public static readonly RoomSettingField SaveZoneDamage; // 0x100
	public static readonly RoomSettingField SpecialCSEnv; // 0x108
	public static readonly RoomSettingField GameMission; // 0x110
	public static readonly RoomSettingField BackPackLogo; // 0x118
	public static readonly RoomSettingField GlobalMission; // 0x120
	public static readonly RoomSettingField FightReplay; // 0x128
	public static readonly RoomSettingField AirdropType; // 0x130
	public static readonly RoomSettingField NoHotZone; // 0x138
	public static readonly RoomSettingField MoveSafeZone; // 0x140
	public static readonly RoomSettingField HeadShotOnly; // 0x148
	public static readonly RoomSettingField DoubleKillScore; // 0x150
	public static readonly RoomSettingField BRWeaponBox; // 0x158
	public static readonly RoomSettingField PrivilegeVoice; // 0x160
	public static readonly RoomSettingField ItemGenerator; // 0x168
	public static readonly RoomSettingField DropList; // 0x170
	public static readonly RoomSettingField GameAffix; // 0x178
	public static readonly RoomSettingField BanPick; // 0x180
	public static readonly RoomSettingField ShowWin; // 0x188
	public static readonly RoomSettingField TakePhoto; // 0x190
	public static readonly RoomSettingField CustomSkillRestriction; // 0x198
	public static readonly RoomSettingField Weather; // 0x1A0
	public static readonly RoomSettingField AFKPunish; // 0x1A8
	public static readonly RoomSettingField SoloActiveSkill; // 0x1B0
	public static readonly RoomSettingField PrivilegeScoreBoard; // 0x1B8
	public static readonly RoomSettingField GunRestriction; // 0x1C0
	private static readonly IList<RoomSettingField> Fields; // 0x1C8
	private static readonly Dictionary<int, RoomSettingField> FieldsBySetting; // 0x1D0
	internal static readonly IList<RoomSettingField> PreviewFields; // 0x1D8

	// Methods

	// RVA: 0x44F2D78 Offset: 0x44F2D78 VA: 0x44F2D78
	private static RoomSettingField Define(RoomSettingField field) { }

	// RVA: 0x44F2EAC Offset: 0x44F2EAC VA: 0x44F2EAC
	private static IList<RoomSettingField> BuildPackedFields() { }

	// RVA: 0x44F3240 Offset: 0x44F3240 VA: 0x44F3240
	private static Dictionary<int, RoomSettingField> BuildFieldsBySetting() { }

	// RVA: 0x44F348C Offset: 0x44F348C VA: 0x44F348C
	private static IList<RoomSettingField> BuildPreviewFields() { }

	// RVA: 0x44F0CE8 Offset: 0x44F0CE8 VA: 0x44F0CE8
	public static bool TryGetField(UIModelCustomRoom.ECustomRoomGameSetting setting, out RoomSettingField field) { }

	// RVA: 0x44F2360 Offset: 0x44F2360 VA: 0x44F2360
	public static uint GetMask(uint start, uint end) { }

	// RVA: 0x44F3854 Offset: 0x44F3854 VA: 0x44F3854
	public static void ExpandChangedFields(ref uint first, ref uint second, ref uint third) { }

	// RVA: 0x44F3AC4 Offset: 0x44F3AC4 VA: 0x44F3AC4
	public static string GetTitleKey(UIModelCustomRoom.ECustomRoomGameSetting setting) { }

	// RVA: 0x44EF3EC Offset: 0x44EF3EC VA: 0x44EF3EC
	public static string GetTitle(UIModelCustomRoom.ECustomRoomGameSetting setting) { }

	// RVA: 0x44F3BBC Offset: 0x44F3BBC VA: 0x44F3BBC
	public static string OnOff(bool enabled) { }

	// RVA: 0x44F3C7C Offset: 0x44F3C7C VA: 0x44F3C7C
	public static string GetControlTitleKey(RoomSettingField field) { }

	// RVA: 0x44F3D00 Offset: 0x44F3D00 VA: 0x44F3D00
	public static string GetControlOptionKey(RoomSettingField field, bool enabled) { }

	// RVA: 0x44F0DB8 Offset: 0x44F0DB8 VA: 0x44F0DB8
	public static bool IsSettingApplicable(uint gameMode, UIModelCustomRoom.ECustomRoomGameSetting setting) { }

	// RVA: 0x44F3DF4 Offset: 0x44F3DF4 VA: 0x44F3DF4
	public static bool TryGetBoolean(RoomRuleSnapshot room, UIModelCustomRoom.ECustomRoomGameSetting setting, out bool enabled) { }

	// RVA: 0x44F3FDC Offset: 0x44F3FDC VA: 0x44F3FDC
	public static bool TryGetOptionText(RoomRuleSnapshot room, UIModelCustomRoom.ECustomRoomGameSetting setting, out string text, bool useYesNo = false) { }

	// RVA: 0x44F4380 Offset: 0x44F4380 VA: 0x44F4380
	public static string GetOptionKeyOrText(RoomSettingField field, uint value) { }

	// RVA: 0x44F426C Offset: 0x44F426C VA: 0x44F426C
	public static string GetOptionText(RoomSettingField field, uint value) { }

	// RVA: 0x44EF6DC Offset: 0x44EF6DC VA: 0x44EF6DC
	public static Dictionary<uint, string> GetPreviewTexts(RoomRuleSnapshot room) { }

	// RVA: 0x44F1C80 Offset: 0x44F1C80 VA: 0x44F1C80
	public static bool IsSameValue(UIModelCustomRoom.ECustomRoomGameSetting setting, uint first, uint second, uint third, uint otherFirst, uint otherSecond, uint otherThird) { }

	// RVA: 0x44F44C0 Offset: 0x44F44C0 VA: 0x44F44C0
	public static bool TryGetRoundText(RoomRuleSnapshot room, out string text) { }

	// RVA: 0x44F46C4 Offset: 0x44F46C4 VA: 0x44F46C4
	public static bool TryGetSpecialRoundCount(RoomRuleSnapshot room, out int rounds) { }

	// RVA: 0x44F4B74 Offset: 0x44F4B74 VA: 0x44F4B74
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 24792
{

	// Fields
	public static readonly CustomRoomSettingHelper.<>c <>9; // 0x0
	public static Comparison<RoomSettingField> <>9__63_0; // 0x8

	// Methods

	// RVA: 0x44F6DEC Offset: 0x44F6DEC VA: 0x44F6DEC
	private static void .cctor() { }

	// RVA: 0x44F6E50 Offset: 0x44F6E50 VA: 0x44F6E50
	public void .ctor() { }

	// RVA: 0x44F6E58 Offset: 0x44F6E58 VA: 0x44F6E58
	internal int <BuildPreviewFields>b__63_0(RoomSettingField left, RoomSettingField right) { }

	// RVA: 0x44F6EF4 Offset: 0x44F6EF4 VA: 0x44F6EF4
	internal bool <.cctor>b__81_0(RoomRuleSnapshot room) { }

	// RVA: 0x44F6F18 Offset: 0x44F6F18 VA: 0x44F6F18
	internal string <.cctor>b__81_1(RoomRuleSnapshot room) { }

	// RVA: 0x44F6F58 Offset: 0x44F6F58 VA: 0x44F6F58
	internal string <.cctor>b__81_2(bool enabled) { }

	// RVA: 0x44F6FC4 Offset: 0x44F6FC4 VA: 0x44F6FC4
	internal string <.cctor>b__81_3(uint value) { }

	// RVA: 0x44F7028 Offset: 0x44F7028 VA: 0x44F7028
	internal string <.cctor>b__81_4(uint value) { }

	// RVA: 0x44F708C Offset: 0x44F708C VA: 0x44F708C
	internal string <.cctor>b__81_5(uint value) { }

	// RVA: 0x44F70F0 Offset: 0x44F70F0 VA: 0x44F70F0
	internal string <.cctor>b__81_6(uint value) { }

	// RVA: 0x44F7154 Offset: 0x44F7154 VA: 0x44F7154
	internal string <.cctor>b__81_7(uint value) { }

	// RVA: 0x44F71B8 Offset: 0x44F71B8 VA: 0x44F71B8
	internal string <.cctor>b__81_8(RoomRuleSnapshot room) { }

	// RVA: 0x44F7238 Offset: 0x44F7238 VA: 0x44F7238
	internal string <.cctor>b__81_9(uint value) { }

	// RVA: 0x44F729C Offset: 0x44F729C VA: 0x44F729C
	internal string <.cctor>b__81_10(RoomRuleSnapshot room) { }

	// RVA: 0x44F7388 Offset: 0x44F7388 VA: 0x44F7388
	internal string <.cctor>b__81_11(uint value) { }

	// RVA: 0x44F73EC Offset: 0x44F73EC VA: 0x44F73EC
	internal string <.cctor>b__81_12(uint value) { }

	// RVA: 0x44F7450 Offset: 0x44F7450 VA: 0x44F7450
	internal string <.cctor>b__81_13(uint value) { }

	// RVA: 0x44F74BC Offset: 0x44F74BC VA: 0x44F74BC
	internal string <.cctor>b__81_14(bool enabled) { }

	// RVA: 0x44F7528 Offset: 0x44F7528 VA: 0x44F7528
	internal string <.cctor>b__81_15(uint value) { }

	// RVA: 0x44F7594 Offset: 0x44F7594 VA: 0x44F7594
	internal string <.cctor>b__81_16(bool enabled) { }

	// RVA: 0x44F7600 Offset: 0x44F7600 VA: 0x44F7600
	internal string <.cctor>b__81_17(uint value) { }

	// RVA: 0x44F766C Offset: 0x44F766C VA: 0x44F766C
	internal string <.cctor>b__81_18(bool enabled) { }

	// RVA: 0x44F76D8 Offset: 0x44F76D8 VA: 0x44F76D8
	internal string <.cctor>b__81_19(uint value) { }

	// RVA: 0x44F773C Offset: 0x44F773C VA: 0x44F773C
	internal string <.cctor>b__81_20(uint value) { }

	// RVA: 0x44F77A8 Offset: 0x44F77A8 VA: 0x44F77A8
	internal string <.cctor>b__81_21(uint value) { }

	// RVA: 0x44F7814 Offset: 0x44F7814 VA: 0x44F7814
	internal string <.cctor>b__81_22(uint value) { }

	// RVA: 0x44F7878 Offset: 0x44F7878 VA: 0x44F7878
	internal string <.cctor>b__81_23(uint value) { }

	// RVA: 0x44F78E4 Offset: 0x44F78E4 VA: 0x44F78E4
	internal string <.cctor>b__81_24(bool enabled) { }

	// RVA: 0x44F7950 Offset: 0x44F7950 VA: 0x44F7950
	internal bool <.cctor>b__81_25(RoomRuleSnapshot room) { }

	// RVA: 0x44F7968 Offset: 0x44F7968 VA: 0x44F7968
	internal string <.cctor>b__81_26(RoomRuleSnapshot room) { }

	// RVA: 0x44F79DC Offset: 0x44F79DC VA: 0x44F79DC
	internal uint <.cctor>b__81_27(RoomRuleSnapshot room) { }

	// RVA: 0x44F79F4 Offset: 0x44F79F4 VA: 0x44F79F4
	internal bool <.cctor>b__81_28(RoomRuleSnapshot room) { }

	// RVA: 0x44F7A14 Offset: 0x44F7A14 VA: 0x44F7A14
	internal string <.cctor>b__81_29(RoomRuleSnapshot room) { }

	// RVA: 0x44F7A30 Offset: 0x44F7A30 VA: 0x44F7A30
	internal string <.cctor>b__81_30(bool enabled) { }

	// RVA: 0x44F7A9C Offset: 0x44F7A9C VA: 0x44F7A9C
	internal uint <.cctor>b__81_31(RoomRuleSnapshot room) { }

	// RVA: 0x44F7AB4 Offset: 0x44F7AB4 VA: 0x44F7AB4
	internal uint <.cctor>b__81_32(RoomRuleSnapshot room) { }

	// RVA: 0x44F7ACC Offset: 0x44F7ACC VA: 0x44F7ACC
	internal uint <.cctor>b__81_33(RoomRuleSnapshot room) { }

	// RVA: 0x44F7AE4 Offset: 0x44F7AE4 VA: 0x44F7AE4
	internal uint <.cctor>b__81_34(RoomRuleSnapshot room) { }
}
