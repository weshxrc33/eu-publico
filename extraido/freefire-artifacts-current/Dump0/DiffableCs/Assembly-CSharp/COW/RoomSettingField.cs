// Dll : Assembly-CSharp.dll
// Namespace: COW
public sealed class RoomSettingField // TypeDefIndex: 24791
{

	// Fields
	public readonly RoomSettingWord Word; // 0x10
	public readonly uint Start; // 0x14
	public readonly uint Mask; // 0x18
	public readonly bool Inverted; // 0x1C
	public readonly UIModelCustomRoom.ECustomRoomGameSetting Setting; // 0x20
	public readonly string TitleKey; // 0x28
	[CompilerGenerated]
	private bool <IncludeInPreview>k__BackingField; // 0x30
	[CompilerGenerated]
	private string <ControlTitleKey>k__BackingField; // 0x38
	[CompilerGenerated]
	private string <HelpKey>k__BackingField; // 0x40
	[CompilerGenerated]
	private Func<bool, string> <ControlOptionKey>k__BackingField; // 0x48
	[CompilerGenerated]
	private Func<uint, string> <ValueKey>k__BackingField; // 0x50
	[CompilerGenerated]
	private Func<RoomRuleSnapshot, string> <SnapshotText>k__BackingField; // 0x58
	[CompilerGenerated]
	private Func<RoomRuleSnapshot, bool> <SnapshotEnabled>k__BackingField; // 0x60
	[CompilerGenerated]
	private bool <UseYesNo>k__BackingField; // 0x68
	[CompilerGenerated]
	private bool <ExcludeFromCS>k__BackingField; // 0x69
	private readonly Func<RoomRuleSnapshot, uint> snapshotReader; // 0x70
	private readonly bool snapshotIsBoolean; // 0x78

	// Properties
	public bool IncludeInPreview { get; set; }
	public string ControlTitleKey { get; set; }
	public string HelpKey { get; set; }
	public Func<bool, string> ControlOptionKey { get; set; }
	public Func<uint, string> ValueKey { get; set; }
	public Func<RoomRuleSnapshot, string> SnapshotText { get; set; }
	public Func<RoomRuleSnapshot, bool> SnapshotEnabled { get; set; }
	public bool UseYesNo { get; set; }
	public bool ExcludeFromCS { get; set; }
	public bool IsPacked { get; }
	public bool IsBoolean { get; }
	public UIModelCustomRoom.ERoomSettingControlType ControlType { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x44F2010 Offset: 0x44F2010 VA: 0x44F2010
	public bool get_IncludeInPreview() { }

	[CompilerGenerated]
	// RVA: 0x44F2018 Offset: 0x44F2018 VA: 0x44F2018
	internal void set_IncludeInPreview(bool value) { }

	[CompilerGenerated]
	// RVA: 0x44F2020 Offset: 0x44F2020 VA: 0x44F2020
	public string get_ControlTitleKey() { }

	[CompilerGenerated]
	// RVA: 0x44F2028 Offset: 0x44F2028 VA: 0x44F2028
	internal void set_ControlTitleKey(string value) { }

	[CompilerGenerated]
	// RVA: 0x44F2030 Offset: 0x44F2030 VA: 0x44F2030
	public string get_HelpKey() { }

	[CompilerGenerated]
	// RVA: 0x44F2038 Offset: 0x44F2038 VA: 0x44F2038
	internal void set_HelpKey(string value) { }

	[CompilerGenerated]
	// RVA: 0x44F2040 Offset: 0x44F2040 VA: 0x44F2040
	public Func<bool, string> get_ControlOptionKey() { }

	[CompilerGenerated]
	// RVA: 0x44F2048 Offset: 0x44F2048 VA: 0x44F2048
	internal void set_ControlOptionKey(Func<bool, string> value) { }

	[CompilerGenerated]
	// RVA: 0x44F2050 Offset: 0x44F2050 VA: 0x44F2050
	public Func<uint, string> get_ValueKey() { }

	[CompilerGenerated]
	// RVA: 0x44F2058 Offset: 0x44F2058 VA: 0x44F2058
	internal void set_ValueKey(Func<uint, string> value) { }

	[CompilerGenerated]
	// RVA: 0x44F2060 Offset: 0x44F2060 VA: 0x44F2060
	public Func<RoomRuleSnapshot, string> get_SnapshotText() { }

	[CompilerGenerated]
	// RVA: 0x44F2068 Offset: 0x44F2068 VA: 0x44F2068
	internal void set_SnapshotText(Func<RoomRuleSnapshot, string> value) { }

	[CompilerGenerated]
	// RVA: 0x44F2070 Offset: 0x44F2070 VA: 0x44F2070
	public Func<RoomRuleSnapshot, bool> get_SnapshotEnabled() { }

	[CompilerGenerated]
	// RVA: 0x44F2078 Offset: 0x44F2078 VA: 0x44F2078
	internal void set_SnapshotEnabled(Func<RoomRuleSnapshot, bool> value) { }

	[CompilerGenerated]
	// RVA: 0x44F2080 Offset: 0x44F2080 VA: 0x44F2080
	public bool get_UseYesNo() { }

	[CompilerGenerated]
	// RVA: 0x44F2088 Offset: 0x44F2088 VA: 0x44F2088
	internal void set_UseYesNo(bool value) { }

	[CompilerGenerated]
	// RVA: 0x44F2090 Offset: 0x44F2090 VA: 0x44F2090
	public bool get_ExcludeFromCS() { }

	[CompilerGenerated]
	// RVA: 0x44F2098 Offset: 0x44F2098 VA: 0x44F2098
	internal void set_ExcludeFromCS(bool value) { }

	// RVA: 0x44F20A0 Offset: 0x44F20A0 VA: 0x44F20A0
	public bool get_IsPacked() { }

	// RVA: 0x44F2100 Offset: 0x44F2100 VA: 0x44F2100
	public bool get_IsBoolean() { }

	// RVA: 0x44F21B4 Offset: 0x44F21B4 VA: 0x44F21B4
	public UIModelCustomRoom.ERoomSettingControlType get_ControlType() { }

	// RVA: 0x44F2244 Offset: 0x44F2244 VA: 0x44F2244
	internal void .ctor(RoomSettingWord word, uint start, uint end, bool inverted, UIModelCustomRoom.ECustomRoomGameSetting setting, string titleKey) { }

	// RVA: 0x44F23CC Offset: 0x44F23CC VA: 0x44F23CC
	internal void .ctor(RoomSettingWord word, uint bit, bool inverted, UIModelCustomRoom.ECustomRoomGameSetting setting, string titleKey) { }

	// RVA: 0x44F23E0 Offset: 0x44F23E0 VA: 0x44F23E0
	internal void .ctor(UIModelCustomRoom.ECustomRoomGameSetting setting, string titleKey, Func<RoomRuleSnapshot, uint> reader, bool isBoolean) { }

	// RVA: 0x44F245C Offset: 0x44F245C VA: 0x44F245C
	private void ThrowUnpacked() { }

	[IDTag(0)]
	// RVA: 0x44F0C58 Offset: 0x44F0C58 VA: 0x44F0C58
	public uint Read(uint word) { }

	[IDTag(0)]
	// RVA: 0x44F19E0 Offset: 0x44F19E0 VA: 0x44F19E0
	public uint Write(uint word, uint value) { }

	[IDTag(0)]
	// RVA: 0x44F25A4 Offset: 0x44F25A4 VA: 0x44F25A4
	public bool IsEnabled(uint word) { }

	[IDTag(0)]
	// RVA: 0x44F18E8 Offset: 0x44F18E8 VA: 0x44F18E8
	public uint SetEnabled(uint word, bool enabled) { }

	[IDTag(1)]
	// RVA: 0x44F2668 Offset: 0x44F2668 VA: 0x44F2668
	public uint Read(uint first, uint second, uint third) { }

	[IDTag(2)]
	// RVA: 0x44F2828 Offset: 0x44F2828 VA: 0x44F2828
	public uint Read(RoomRuleSnapshot room) { }

	[IDTag(1)]
	// RVA: 0x44F28F4 Offset: 0x44F28F4 VA: 0x44F28F4
	public bool IsEnabled(uint first, uint second, uint third) { }

	// RVA: 0x44F29D4 Offset: 0x44F29D4 VA: 0x44F29D4
	public bool HasChanged(uint before, uint after) { }

	[IDTag(1)]
	// RVA: 0x44F2A64 Offset: 0x44F2A64 VA: 0x44F2A64
	public void Write(ref uint first, ref uint second, ref uint third, uint value) { }

	[IDTag(1)]
	// RVA: 0x44F2CC8 Offset: 0x44F2CC8 VA: 0x44F2CC8
	public void SetEnabled(ref uint first, ref uint second, ref uint third, bool enabled) { }

	// RVA: 0x44F279C Offset: 0x44F279C VA: 0x44F279C
	private uint SelectWord(uint first, uint second, uint third) { }
}
