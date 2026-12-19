// Dll : Assembly-CSharp.dll
// Namespace: COW
public class RecommendRoomDataManager : SingletonModule<RecommendRoomDataManager> // TypeDefIndex: 24983
{

	// Fields
	private RecommendRoomData m_RecommendRoomData; // 0x18

	// Properties
	private RecommendRoomData RecommendRoomData { get; }

	// Methods

	// RVA: 0x4577BF8 Offset: 0x4577BF8 VA: 0x4577BF8
	private RecommendRoomData get_RecommendRoomData() { }

	// RVA: 0x4577D60 Offset: 0x4577D60 VA: 0x4577D60 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x4577DBC Offset: 0x4577DBC VA: 0x4577DBC Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x4577E18 Offset: 0x4577E18 VA: 0x4577E18
	public bool IsHotRoomType(uint roomType) { }

	// RVA: 0x4577F04 Offset: 0x4577F04 VA: 0x4577F04
	public bool IsNewRoomType(uint roomType) { }

	// RVA: 0x4577FF0 Offset: 0x4577FF0 VA: 0x4577FF0
	public bool IsHotGameMode(uint gameMode) { }

	// RVA: 0x45780DC Offset: 0x45780DC VA: 0x45780DC
	public bool IsHotRoomSetting(UIModelCustomRoom.ECustomRoomGameSetting roomGameSetting) { }

	// RVA: 0x45781FC Offset: 0x45781FC VA: 0x45781FC
	public bool IsNewRoomSetting(UIModelCustomRoom.ECustomRoomGameSetting roomGameSetting) { }

	// RVA: 0x457831C Offset: 0x457831C VA: 0x457831C
	public bool IsPrivilegeRoomSetting(UIModelCustomRoom.ECustomRoomGameSetting roomGameSetting) { }

	// RVA: 0x457843C Offset: 0x457843C VA: 0x457843C
	public bool NeedShowTag(UIModelCustomRoom.ECustomRoomGameSetting roomGameSetting) { }

	// RVA: 0x45784D8 Offset: 0x45784D8 VA: 0x45784D8
	public bool IsNewGameMode(uint gameMode) { }

	// RVA: 0x45785C4 Offset: 0x45785C4 VA: 0x45785C4
	public bool IsNewPreset(uint presetId) { }

	// RVA: 0x45786D8 Offset: 0x45786D8 VA: 0x45786D8
	public void .ctor() { }
}
