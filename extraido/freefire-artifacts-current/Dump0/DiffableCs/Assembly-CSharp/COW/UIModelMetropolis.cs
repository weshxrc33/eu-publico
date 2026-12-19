// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIModelMetropolis : UIBaseModel // TypeDefIndex: 26653
{

	// Fields
	private List<FMetroVehicleData> m_VehicleList; // 0x20
	private Dictionary<uint, FMetroVehicleData> m_VehicleMap; // 0x28
	private List<FMetroFlightData> m_FlightList; // 0x30
	private Dictionary<uint, FMetroFlightData> m_FlightMap; // 0x38
	private Dictionary<uint, List<FMetroWeaponData>> m_WeaponList; // 0x40
	private Dictionary<uint, FMetroWeaponData> m_WeaponMap; // 0x48
	private List<FMetroWeaponData> m_PoliceCollectWeaponList; // 0x50
	private List<FMetroWeaponData> m_CriminalCollectWeaponList; // 0x58
	private uint m_DrawItemID; // 0x60
	private uint m_DrawCount; // 0x64
	private bool m_IsDrawFromBonus; // 0x68
	private uint m_PackageLevel; // 0x6C
	private uint m_DailyBonusCount; // 0x70
	private bool m_CoinLimit; // 0x74
	private uint m_GymIndex; // 0x78
	private uint m_GymGuessPlayer; // 0x7C
	private uint m_GymGuessValue; // 0x80
	private List<FMetropolisMessageData> m_PoliceMessageChannel; // 0x88
	private List<FMetropolisMessageData> m_CriminalMessageChannel; // 0x90
	private List<FMetropolisMessageData> m_WorldMessageChannel; // 0x98
	private FMetropolisMessageData m_LastestMessage; // 0xA0
	private Dictionary<uint, bool> m_ChatChannelMute; // 0xA8
	private Dictionary<uint, int> m_ChatChannelScroll; // 0xB0
	private Dictionary<int, int> m_FactionPlayerCount; // 0xB8
	private FMetropolisTrackMissionData m_TrackMissionData; // 0xC0
	private EventLogger.EventTypeMetropolisChatSummary m_ChatSummary; // 0xC8

	// Properties
	public List<FMetroWeaponData> PoliceCollectWeaponList { get; }
	public List<FMetroWeaponData> CriminalCollectWeaponList { get; }
	public uint DrawItemID { get; }
	public uint DrawCount { get; }
	public bool IsDrawFromBonus { get; set; }
	public uint PackageLevel { get; }
	public uint DailyBonusCount { get; }
	public bool CoinLimit { get; }
	public uint GymIndex { get; }
	public uint GymGuessPlayer { get; }
	public uint GymGuessValue { get; }
	public List<FMetropolisMessageData> PoliceMessageChannel { get; }
	public List<FMetropolisMessageData> CriminalMessageChannel { get; }
	public List<FMetropolisMessageData> WorldMessageChannel { get; }
	public FMetropolisMessageData LastestMessage { get; }
	private Dictionary<uint, bool> ChatChannelMute { get; }
	private Dictionary<uint, int> ChatChannelScroll { get; }
	private Dictionary<int, int> FactionPlayerCount { get; }
	public FMetropolisTrackMissionData TrackMissionData { get; }

	// Methods

	// RVA: 0x4AF27C0 Offset: 0x4AF27C0 VA: 0x4AF27C0 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4AF2820 Offset: 0x4AF2820 VA: 0x4AF2820
	public List<FMetroWeaponData> get_PoliceCollectWeaponList() { }

	// RVA: 0x4AF2880 Offset: 0x4AF2880 VA: 0x4AF2880
	public List<FMetroWeaponData> get_CriminalCollectWeaponList() { }

	// RVA: 0x4AF28E0 Offset: 0x4AF28E0 VA: 0x4AF28E0
	public uint get_DrawItemID() { }

	// RVA: 0x4AF2940 Offset: 0x4AF2940 VA: 0x4AF2940
	public uint get_DrawCount() { }

	// RVA: 0x4AF29A0 Offset: 0x4AF29A0 VA: 0x4AF29A0
	public bool get_IsDrawFromBonus() { }

	// RVA: 0x4AF29F8 Offset: 0x4AF29F8 VA: 0x4AF29F8
	public void set_IsDrawFromBonus(bool value) { }

	// RVA: 0x4AF2A58 Offset: 0x4AF2A58 VA: 0x4AF2A58
	public uint get_PackageLevel() { }

	// RVA: 0x4AF2AB8 Offset: 0x4AF2AB8 VA: 0x4AF2AB8
	public uint get_DailyBonusCount() { }

	// RVA: 0x4AF2B10 Offset: 0x4AF2B10 VA: 0x4AF2B10
	public bool get_CoinLimit() { }

	// RVA: 0x4AF2B70 Offset: 0x4AF2B70 VA: 0x4AF2B70
	public uint get_GymIndex() { }

	// RVA: 0x4AF2BD0 Offset: 0x4AF2BD0 VA: 0x4AF2BD0
	public uint get_GymGuessPlayer() { }

	// RVA: 0x4AF2C30 Offset: 0x4AF2C30 VA: 0x4AF2C30
	public uint get_GymGuessValue() { }

	// RVA: 0x4AF2C90 Offset: 0x4AF2C90 VA: 0x4AF2C90
	public List<FMetropolisMessageData> get_PoliceMessageChannel() { }

	// RVA: 0x4AF2CE8 Offset: 0x4AF2CE8 VA: 0x4AF2CE8
	public List<FMetropolisMessageData> get_CriminalMessageChannel() { }

	// RVA: 0x4AF2D40 Offset: 0x4AF2D40 VA: 0x4AF2D40
	public List<FMetropolisMessageData> get_WorldMessageChannel() { }

	// RVA: 0x4AF2D98 Offset: 0x4AF2D98 VA: 0x4AF2D98
	public FMetropolisMessageData get_LastestMessage() { }

	// RVA: 0x4AF2DF8 Offset: 0x4AF2DF8 VA: 0x4AF2DF8
	private Dictionary<uint, bool> get_ChatChannelMute() { }

	// RVA: 0x4AF2E50 Offset: 0x4AF2E50 VA: 0x4AF2E50
	private Dictionary<uint, int> get_ChatChannelScroll() { }

	// RVA: 0x4AF2EA8 Offset: 0x4AF2EA8 VA: 0x4AF2EA8
	private Dictionary<int, int> get_FactionPlayerCount() { }

	// RVA: 0x4AF2F00 Offset: 0x4AF2F00 VA: 0x4AF2F00
	public FMetropolisTrackMissionData get_TrackMissionData() { }

	// RVA: 0x4AF2F58 Offset: 0x4AF2F58 VA: 0x4AF2F58
	public void StartMatch() { }

	// RVA: 0x4AF42B0 Offset: 0x4AF42B0 VA: 0x4AF42B0
	public void EndMatch() { }

	// RVA: 0x4AF4500 Offset: 0x4AF4500 VA: 0x4AF4500
	public List<FMetroVehicleData> GetVehicleList() { }

	// RVA: 0x4AF4560 Offset: 0x4AF4560 VA: 0x4AF4560
	public List<FMetroFlightData> GetFlightList() { }

	// RVA: 0x4AF45C0 Offset: 0x4AF45C0 VA: 0x4AF45C0
	public List<FMetroWeaponData> GetWeaponList(LLKBKJNHFAO.EFGFICOOHDK type) { }

	// RVA: 0x4AF46A8 Offset: 0x4AF46A8 VA: 0x4AF46A8
	public FMetroWeaponData GetWeaponByID(uint weaponID) { }

	// RVA: 0x4AF4788 Offset: 0x4AF4788 VA: 0x4AF4788
	public void UpdateGymGuessing(uint index, uint guessPlayer, uint guessValue) { }

	// RVA: 0x4AF4818 Offset: 0x4AF4818 VA: 0x4AF4818
	public void UpdateGymIndex(uint index) { }

	// RVA: 0x4AF4884 Offset: 0x4AF4884 VA: 0x4AF4884
	public void UpdateMetropolisItemInfo(PLKIKFADMGH msg) { }

	// RVA: 0x4AF5820 Offset: 0x4AF5820 VA: 0x4AF5820
	public void UpdateLotteryDraw(uint drawItemID, uint drawCount, bool isBonus) { }

	// RVA: 0x4AF5910 Offset: 0x4AF5910 VA: 0x4AF5910
	public void AddCollectWeapon(int faction, FMetroWeaponData weapon) { }

	// RVA: 0x4AF5E74 Offset: 0x4AF5E74 VA: 0x4AF5E74
	public void RemoveCollectWeapon(int faction, FMetroWeaponData weapon) { }

	// RVA: 0x4AF6058 Offset: 0x4AF6058 VA: 0x4AF6058
	private void ReplaceCollectWeapon(FMetroWeaponData oldWeapon, FMetroWeaponData newWeapon) { }

	// RVA: 0x4AF3F10 Offset: 0x4AF3F10 VA: 0x4AF3F10
	private void GetCollectWeapon() { }

	// RVA: 0x4AF5C08 Offset: 0x4AF5C08 VA: 0x4AF5C08
	private void SaveCollectWeapon() { }

	// RVA: 0x4AF6348 Offset: 0x4AF6348 VA: 0x4AF6348
	public bool SaveSystemMessage(JBDJCKBNFFE evt) { }

	// RVA: 0x4AF6DC4 Offset: 0x4AF6DC4 VA: 0x4AF6DC4
	public void SaveChatMessage(List<ClientInGameChatMessage> messages) { }

	// RVA: 0x4AF65A4 Offset: 0x4AF65A4 VA: 0x4AF65A4
	private FMetropolisMessageData GetMessageFromChannel(EMetropolisChatChannel channel) { }

	// RVA: 0x4AF6A24 Offset: 0x4AF6A24 VA: 0x4AF6A24
	private void AddMessageToChannel(EMetropolisChatChannel channel, FMetropolisMessageData msg) { }

	// RVA: 0x4AF7424 Offset: 0x4AF7424 VA: 0x4AF7424
	public void MuteChannel(EMetropolisChatChannel channel, bool mute) { }

	// RVA: 0x4AF43C4 Offset: 0x4AF43C4 VA: 0x4AF43C4
	public bool IsChannelMute(EMetropolisChatChannel channel) { }

	// RVA: 0x4AF71F4 Offset: 0x4AF71F4 VA: 0x4AF71F4
	public void EnableScrollChannel(EMetropolisChatChannel channel, bool enableScroll) { }

	// RVA: 0x4AF773C Offset: 0x4AF773C VA: 0x4AF773C
	public bool IsEnableScroll(EMetropolisChatChannel channel) { }

	// RVA: 0x4AF781C Offset: 0x4AF781C VA: 0x4AF781C
	public List<FMetropolisMessageData> GetChannelMessageList(EMetropolisChatChannel channel) { }

	// RVA: 0x4AF7930 Offset: 0x4AF7930 VA: 0x4AF7930
	public int GetRecordScrollCount(EMetropolisChatChannel channel) { }

	// RVA: 0x4AF7A78 Offset: 0x4AF7A78 VA: 0x4AF7A78
	public void UpdateFactionPlayerCount(IJMOAKEGACF faction, byte oldValue, byte newValue) { }

	// RVA: 0x4AF7CF0 Offset: 0x4AF7CF0 VA: 0x4AF7CF0
	public int GetPoliceFactionPlayerCount() { }

	// RVA: 0x4AF7E1C Offset: 0x4AF7E1C VA: 0x4AF7E1C
	public int GetCriminalFactionPlayerCount() { }

	// RVA: 0x4AF33B8 Offset: 0x4AF33B8 VA: 0x4AF33B8
	private void InitVehicleData() { }

	// RVA: 0x4AF37C0 Offset: 0x4AF37C0 VA: 0x4AF37C0
	private void InitFlightData() { }

	// RVA: 0x4AF3BC8 Offset: 0x4AF3BC8 VA: 0x4AF3BC8
	private void InitWeaponData() { }

	// RVA: 0x4AF4F98 Offset: 0x4AF4F98 VA: 0x4AF4F98
	private void RefreshWeaponList() { }

	// RVA: 0x4AF80E0 Offset: 0x4AF80E0 VA: 0x4AF80E0
	public void LogAddChatUIClick() { }

	// RVA: 0x4AF8150 Offset: 0x4AF8150 VA: 0x4AF8150
	public void LogSendChatUIMessage(EMetropolisChatChannel channel) { }

	// RVA: 0x4AF767C Offset: 0x4AF767C VA: 0x4AF767C
	public void LogMuteChatChannel(EMetropolisChatChannel channel) { }

	// RVA: 0x4AF8348 Offset: 0x4AF8348 VA: 0x4AF8348
	public void .ctor() { }
}
