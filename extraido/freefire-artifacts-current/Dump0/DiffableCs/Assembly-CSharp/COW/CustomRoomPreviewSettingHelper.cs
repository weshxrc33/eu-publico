// Dll : Assembly-CSharp.dll
// Namespace: COW
public class CustomRoomPreviewSettingHelper : SingletonModule<CustomRoomPreviewSettingHelper> // TypeDefIndex: 24789
{

	// Fields
	private Dictionary<uint, List<uint>> m_SpecialModeGameSettingPriorityDict; // 0x18
	private List<uint> m_CommonModeGameSettingPriority; // 0x20
	private Dictionary<uint, bool> m_GameSettingSwitch; // 0x28
	private Dictionary<uint, string> m_CustomRoomGameSettingTitle; // 0x30
	private bool m_IsInitialized; // 0x38

	// Methods

	// RVA: 0x44EE018 Offset: 0x44EE018 VA: 0x44EE018
	public static List<UIRoomBaseController.RoomGameSettingData> SortByRoomSettingType(List<UIRoomBaseController.RoomGameSettingData> settings, UIModelCustomRoom model, uint gameMode) { }

	// RVA: 0x44EE334 Offset: 0x44EE334 VA: 0x44EE334 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x44EEDDC Offset: 0x44EEDDC VA: 0x44EEDDC Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x44EEEDC Offset: 0x44EEEDC VA: 0x44EEEDC
	private void EnsureInitialized() { }

	// RVA: 0x44EE394 Offset: 0x44EE394 VA: 0x44EE394
	private void InitModeGameSetting() { }

	// RVA: 0x44EEF50 Offset: 0x44EEF50 VA: 0x44EEF50
	public void InitCustomRoomSettingTitle() { }

	[IDTag(0)]
	// RVA: 0x44EF4FC Offset: 0x44EF4FC VA: 0x44EF4FC
	public Dictionary<uint, string> GenerateCustomRoomGameSettingDict(RoomInfo roomInfo) { }

	[IDTag(2)]
	// RVA: 0x44EFB9C Offset: 0x44EFB9C VA: 0x44EFB9C
	public Dictionary<uint, string> GenerateCustomRoomGameSettingDict(RoomCreateReq req) { }

	[IDTag(1)]
	// RVA: 0x44EFD80 Offset: 0x44EFD80 VA: 0x44EFD80
	public Dictionary<uint, string> GenerateCustomRoomGameSettingDict(RoomBasicInfo basicInfo) { }

	// RVA: 0x44EFF38 Offset: 0x44EFF38 VA: 0x44EFF38
	private void InitRegionSwitch(ERoom.Type roomType) { }

	// RVA: 0x44F0260 Offset: 0x44F0260 VA: 0x44F0260
	public List<UIRoomBaseController.RoomGameSettingData> PrepareGameSettingDataForCurrentRoom(RoomInfo roomInfo) { }

	// RVA: 0x44F0B2C Offset: 0x44F0B2C VA: 0x44F0B2C
	public List<UIRoomBaseController.RoomGameSettingData> PrepareGameSettingDataForBasicRoomInfo(RoomBasicInfo roomInfo, RoomPreviewSettings previewConfig) { }

	// RVA: 0x44F0384 Offset: 0x44F0384 VA: 0x44F0384
	private List<UIRoomBaseController.RoomGameSettingData> PrepareGameSettingDataInternal(uint gameMode, Dictionary<uint, string> gameSettingDict, uint roomSetting2, uint roomSetting = 0, uint roomSetting3 = 0, RoomPreviewSettings previewConfig, bool currentAFKOpen = false, uint currentVisualStyle = 0) { }

	// RVA: 0x44F1060 Offset: 0x44F1060 VA: 0x44F1060
	public RoomPreviewSettings GetRoomPreviewSettings(RoomBasicInfo roomInfo) { }

	// RVA: 0x44F1344 Offset: 0x44F1344 VA: 0x44F1344
	private void UpdateRoomPreviewSettings(RoomPreviewSettings settingDetail, RoomBasicInfo roomInfo) { }

	// RVA: 0x44F1A78 Offset: 0x44F1A78 VA: 0x44F1A78
	public byte[] GetRoomPreviewSettingsBytes(RoomPreviewSettings data, RoomSkillRestriction restriction) { }

	// RVA: 0x44F0EC0 Offset: 0x44F0EC0 VA: 0x44F0EC0
	private bool IsSettingEqualsToDefault(uint gameSetting, uint roomSetting, uint roomSetting2, uint roomSetting3, RoomPreviewSettings previewConfig, bool currentAFKOpen, uint currentVisualStyle) { }

	// RVA: 0x44F1E44 Offset: 0x44F1E44 VA: 0x44F1E44
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass0_0 // TypeDefIndex: 24787
{

	// Fields
	public uint gameMode; // 0x10
	public Dictionary<uint, int> order; // 0x18

	// Methods

	// RVA: 0x44EE32C Offset: 0x44EE32C VA: 0x44EE32C
	public void .ctor() { }

	// RVA: 0x44F1E9C Offset: 0x44F1E9C VA: 0x44F1E9C
	internal bool <SortByRoomSettingType>b__0(UIRoomBaseController.RoomGameSettingData data) { }

	// RVA: 0x44F1F2C Offset: 0x44F1F2C VA: 0x44F1F2C
	internal int <SortByRoomSettingType>b__1(UIRoomBaseController.RoomGameSettingData data) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass19_0 // TypeDefIndex: 24788
{

	// Fields
	public uint drop; // 0x10

	// Methods

	// RVA: 0x44F18E0 Offset: 0x44F18E0 VA: 0x44F18E0
	public void .ctor() { }

	// RVA: 0x44F1FEC Offset: 0x44F1FEC VA: 0x44F1FEC
	internal bool <UpdateRoomPreviewSettings>b__0(DropListConfigInfo e) { }
}
