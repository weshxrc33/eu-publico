// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class UGCModuleSocial : IUGCModule // TypeDefIndex: 38477
{

	// Fields
	private const string MODULE_SOCIAL_EDIT_DATA_KEY = "ModuleSocialEditData";
	private UGCRuntime m_ugcRuntime; // 0x10
	private bool m_HasModuleSocialEditData; // 0x18
	private bool m_ChatEnabled; // 0x19
	private bool m_ChatEntryButtonEnabled; // 0x1A
	private bool m_VoiceToTextEnabled; // 0x1B
	private bool m_ShowSocialChooseBoxSwitch; // 0x1C
	private CKFBBAJLOBP m_ModuleSocialEditData; // 0x20
	private bool m_ShowDefaultUnlockedStickerTabs; // 0x28
	private bool m_StickerEnabled; // 0x29
	private readonly List<UGCChatStickerTabData> m_CustomStickerTabList; // 0x30
	private readonly Dictionary<ulong, ChatStickerData> m_CustomStickerLookup; // 0x38
	private bool m_ShowDefaultFastMessages; // 0x40
	private bool m_FastMessageEnabled; // 0x41
	private readonly List<UGCChatFastMessageData> m_CustomFastMessageList; // 0x48
	private UGCLogicEntity m_ChatHudEntity; // 0x50
	private List<object> m_ChatHudStickerTabs; // 0x58
	private List<object> m_ChatHudFastMessages; // 0x60

	// Properties
	public bool ChatEnabled { get; }
	public bool HasModuleSocialEditData { get; }
	public bool ChatEntryButtonEnabled { get; }
	public bool ShowDefaultUnlockedStickerTabs { get; }
	public bool VoiceToTextEnabled { get; }
	public bool ShowSocialChooseBoxSwitch { get; }
	public bool StickerEnabled { get; }
	public IReadOnlyList<UGCChatStickerTabData> CustomStickerTabList { get; }
	public bool ShowDefaultFastMessages { get; }
	public bool FastMessageEnabled { get; }
	public IReadOnlyList<UGCChatFastMessageData> CustomFastMessageList { get; }

	// Methods

	// RVA: 0x6FF7200 Offset: 0x6FF7200 VA: 0x6FF7200
	public bool get_ChatEnabled() { }

	// RVA: 0x6FF7260 Offset: 0x6FF7260 VA: 0x6FF7260
	public bool get_HasModuleSocialEditData() { }

	// RVA: 0x6FF72B8 Offset: 0x6FF72B8 VA: 0x6FF72B8
	public bool get_ChatEntryButtonEnabled() { }

	// RVA: 0x6FF7334 Offset: 0x6FF7334 VA: 0x6FF7334
	public bool get_ShowDefaultUnlockedStickerTabs() { }

	// RVA: 0x6FF7394 Offset: 0x6FF7394 VA: 0x6FF7394
	public bool get_VoiceToTextEnabled() { }

	// RVA: 0x6FF7418 Offset: 0x6FF7418 VA: 0x6FF7418
	public bool get_ShowSocialChooseBoxSwitch() { }

	// RVA: 0x6FF7470 Offset: 0x6FF7470 VA: 0x6FF7470
	public static bool ShouldShowSocialChooseBox(UGCRuntime runtime) { }

	// RVA: 0x6FF75D8 Offset: 0x6FF75D8 VA: 0x6FF75D8
	public void ApplyLegacySocialChooseBoxSwitch(bool enabled) { }

	// RVA: 0x6FF7654 Offset: 0x6FF7654 VA: 0x6FF7654
	public bool get_StickerEnabled() { }

	// RVA: 0x6FF76D8 Offset: 0x6FF76D8 VA: 0x6FF76D8
	public IReadOnlyList<UGCChatStickerTabData> get_CustomStickerTabList() { }

	// RVA: 0x6FF7738 Offset: 0x6FF7738 VA: 0x6FF7738
	public bool get_ShowDefaultFastMessages() { }

	// RVA: 0x6FF7798 Offset: 0x6FF7798 VA: 0x6FF7798
	public bool get_FastMessageEnabled() { }

	// RVA: 0x6FF781C Offset: 0x6FF781C VA: 0x6FF781C
	public IReadOnlyList<UGCChatFastMessageData> get_CustomFastMessageList() { }

	// RVA: 0x6FF787C Offset: 0x6FF787C VA: 0x6FF787C Slot: 4
	public void Init(object[] args) { }

	// RVA: 0x6FF78E0 Offset: 0x6FF78E0 VA: 0x6FF78E0 Slot: 5
	public void LoadParameters(Dictionary<object, object> parameters) { }

	// RVA: 0x6FF853C Offset: 0x6FF853C VA: 0x6FF853C
	private static bool TryParseModuleSocialEditData(string json, out CKFBBAJLOBP editData, out string error) { }

	// RVA: 0x6FF8CFC Offset: 0x6FF8CFC VA: 0x6FF8CFC
	private static bool TryReadQuickMessages(JsonData root, List<CKFBBAJLOBP.KINHKIDDKHG> output, out string error) { }

	// RVA: 0x6FF904C Offset: 0x6FF904C VA: 0x6FF904C
	private static bool TryReadStickerTabs(JsonData root, List<CKFBBAJLOBP.PMFMFPBMPFG> output, out string error) { }

	// RVA: 0x6FF895C Offset: 0x6FF895C VA: 0x6FF895C
	private static bool TryReadOptionalBoolean(JsonData parent, string key, string path, ref bool value, out string error) { }

	// RVA: 0x6FF9780 Offset: 0x6FF9780 VA: 0x6FF9780
	private static bool TryReadOptionalUInt(JsonData parent, string key, string path, ref uint value, out string error) { }

	// RVA: 0x6FF98FC Offset: 0x6FF98FC VA: 0x6FF98FC
	private static bool TryReadOptionalString(JsonData parent, string key, string path, ref string value, out string error) { }

	// RVA: 0x6FF9610 Offset: 0x6FF9610 VA: 0x6FF9610
	private static bool TryReadOptionalArray(JsonData parent, string key, out JsonData value, out string error) { }

	// RVA: 0x6FF8ACC Offset: 0x6FF8ACC VA: 0x6FF8ACC
	private static bool TryReadOptionalSwitchType(JsonData parent, string key, ref CKFBBAJLOBP.IIIMNPKEAOJ value, out string error) { }

	// RVA: 0x6FF9A78 Offset: 0x6FF9A78 VA: 0x6FF9A78
	private static bool TryReadInteger(JsonData data, out long value) { }

	// RVA: 0x6FF9BE4 Offset: 0x6FF9BE4 VA: 0x6FF9BE4 Slot: 6
	public void Destroy() { }

	// RVA: 0x6FF9E20 Offset: 0x6FF9E20 VA: 0x6FF9E20
	public UGCModuleSocial Create(UGCRuntime ugcRuntime) { }

	// RVA: 0x6FF7F0C Offset: 0x6FF7F0C VA: 0x6FF7F0C
	public void SetModuleSocialEditData(CKFBBAJLOBP editData, string origin) { }

	// RVA: 0x6FFAEE8 Offset: 0x6FFAEE8 VA: 0x6FFAEE8
	public void SetCustomStickerTabs(IEnumerable<UGCChatStickerTabData> stickerTabs) { }

	// RVA: 0x6FFBA40 Offset: 0x6FFBA40 VA: 0x6FFBA40
	public void ClearCustomStickerTabs() { }

	[IDTag(0)]
	// RVA: 0x6FFBB08 Offset: 0x6FFBB08 VA: 0x6FFBB08
	public bool TryGetCustomStickerData(uint itemID, uint stickerID, out ChatStickerData stickerData) { }

	[IDTag(1)]
	// RVA: 0x6FFBC6C Offset: 0x6FFBC6C VA: 0x6FFBC6C
	public bool TryGetCustomStickerData(string stickerMessage, out ChatStickerData stickerData) { }

	// RVA: 0x6FFBF24 Offset: 0x6FFBF24 VA: 0x6FFBF24
	public void SetCustomFastMessages(IEnumerable<UGCChatFastMessageData> fastMessages) { }

	// RVA: 0x6FFA788 Offset: 0x6FFA788 VA: 0x6FFA788
	private void ApplyFastMessageEditData(CKFBBAJLOBP editData) { }

	// RVA: 0x6FFAAB4 Offset: 0x6FFAAB4 VA: 0x6FFAAB4
	private void ApplyStickerEditData(CKFBBAJLOBP editData) { }

	// RVA: 0x6FFB500 Offset: 0x6FFB500 VA: 0x6FFB500
	private UGCChatStickerTabData NormalizeStickerTab(UGCChatStickerTabData sourceTab) { }

	// RVA: 0x6FFB854 Offset: 0x6FFB854 VA: 0x6FFB854
	private void RebuildCustomStickerLookup() { }

	// RVA: 0x6FFBC08 Offset: 0x6FFBC08 VA: 0x6FFBC08
	private static ulong GetStickerLookupKey(uint itemID, uint stickerID) { }

	// RVA: 0x6FFBD20 Offset: 0x6FFBD20 VA: 0x6FFBD20
	private static bool TryParseStickerMessage(string stickerMessage, out uint itemID, out uint stickerID) { }

	// RVA: 0x6FFC35C Offset: 0x6FFC35C VA: 0x6FFC35C
	private void AddOrReplaceFastMessage(List<UGCChatFastMessageData> fastMessageList, UGCChatFastMessageData fastMessage) { }

	// RVA: 0x6FFC58C Offset: 0x6FFC58C VA: 0x6FFC58C
	public UGCLogicEntity GetOrCreateChatHud() { }

	// RVA: 0x6FF382C Offset: 0x6FF382C VA: 0x6FF382C
	public List<object> GetChatHudStickerTabs() { }

	// RVA: 0x6FF388C Offset: 0x6FF388C VA: 0x6FF388C
	public List<object> GetChatHudFastMessages() { }

	// RVA: 0x6FF3A34 Offset: 0x6FF3A34 VA: 0x6FF3A34
	public bool SetChatHudStickerTabs(List<object> value) { }

	// RVA: 0x6FF3B50 Offset: 0x6FF3B50 VA: 0x6FF3B50
	public bool SetChatHudFastMessages(List<object> value) { }

	// RVA: 0x6FF9F9C Offset: 0x6FF9F9C VA: 0x6FF9F9C
	private void InitChatHudLists(CKFBBAJLOBP editData) { }

	// RVA: 0x6FFC840 Offset: 0x6FFC840 VA: 0x6FFC840
	private void LogChatHudListError(string property, string error) { }

	// RVA: 0x6FFC9B0 Offset: 0x6FFC9B0 VA: 0x6FFC9B0
	private void NotifyChatHudSettingsChanged() { }

	// RVA: 0x6FF9D30 Offset: 0x6FF9D30 VA: 0x6FF9D30
	private void ClearChatHud() { }

	// RVA: 0x6FFCB64 Offset: 0x6FFCB64 VA: 0x6FFCB64
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass53_0 // TypeDefIndex: 38475
{

	// Fields
	public UGCChatStickerTabData normalizedStickerTab; // 0x10

	// Methods

	// RVA: 0x6FFB4F8 Offset: 0x6FFB4F8 VA: 0x6FFB4F8
	public void .ctor() { }

	// RVA: 0x6FFCD28 Offset: 0x6FFCD28 VA: 0x6FFCD28
	internal bool <SetCustomStickerTabs>b__0(UGCChatStickerTabData tab) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass64_0 // TypeDefIndex: 38476
{

	// Fields
	public UGCChatFastMessageData fastMessage; // 0x10

	// Methods

	// RVA: 0x6FFC584 Offset: 0x6FFC584 VA: 0x6FFC584
	public void .ctor() { }

	// RVA: 0x6FFCD58 Offset: 0x6FFCD58 VA: 0x6FFCD58
	internal bool <AddOrReplaceFastMessage>b__0(UGCChatFastMessageData data) { }
}
