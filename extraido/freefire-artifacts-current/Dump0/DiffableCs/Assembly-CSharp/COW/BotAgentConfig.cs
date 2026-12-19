// Dll : Assembly-CSharp.dll
// Namespace: COW
public class BotAgentConfig : SingletonModule<BotAgentConfig> // TypeDefIndex: 13728
{

	// Fields
	private const uint CS_ID_OFFSET = 10000000;
	private static readonly HashSet<uint> CS_IVALID_GAME_MODES; // 0x0
	private static readonly HashSet<uint> BR_IVALID_GAME_MODES; // 0x8
	private bool m_HasDataGot; // 0x12
	private Dictionary<uint, BotAgentActionData> m_AutoActionDataDic; // 0x18
	private Dictionary<uint, BotAgentActionData> m_ManualActionDataDic; // 0x20
	private Dictionary<uint, BotAgentActionData> m_DragActionDataDic; // 0x28
	private HashSet<uint> m_ValidInMatch; // 0x30
	private HashSet<uint> m_ValidInBRMatch; // 0x38
	private HashSet<uint> m_ValidInCSMatch; // 0x40
	private EBotAgentActionSource m_ForceSourceType; // 0x48
	private const string BOTAGENT_SEND_ACCOUNT_IDS = "BOTAGENT_SEND_ACCOUNT_IDS";
	private const string BOTAGENT_SEND_ACCOUNT_TIMES = "BOTAGENT_SEND_ACCOUNT_TIMES";
	private const string BOTAGENT_ACTION_TRIGGERED = "BOTAGENT_ACTION_TRIGGERED";

	// Methods

	// RVA: 0x68ECA50 Offset: 0x68ECA50 VA: 0x68ECA50 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x68ECAA4 Offset: 0x68ECAA4 VA: 0x68ECAA4 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x68ECD2C Offset: 0x68ECD2C VA: 0x68ECD2C
	public void RequestBotAgentData() { }

	// RVA: 0x68ECB04 Offset: 0x68ECB04 VA: 0x68ECB04
	private void ClearDicData() { }

	// RVA: 0x68ED9BC Offset: 0x68ED9BC VA: 0x68ED9BC
	private void ProcessBotAgentData(CSAIBotAgentDescRes res) { }

	// RVA: 0x68EE790 Offset: 0x68EE790 VA: 0x68EE790
	private List<BotAgentECADesc> ConvertCSECAListToBR(List<CSBotAgentECADesc> csEcaList) { }

	// RVA: 0x68EEAE8 Offset: 0x68EEAE8 VA: 0x68EEAE8
	private List<BotAgentPromptDesc> ConvertCSPromptListToBR(List<CSBotAgentPromptDesc> csPromptList) { }

	// RVA: 0x68EDDF0 Offset: 0x68EDDF0 VA: 0x68EDDF0
	private void ProcessBotAgentECAList(List<BotAgentECADesc> ecaList, List<BotAgentPromptDesc> promptList, string localLang, uint memoryLevel, EBotAgentConfigSource configSource, uint idOffset = 0) { }

	// RVA: 0x68F0520 Offset: 0x68F0520 VA: 0x68F0520
	private bool ValidateIDRange(uint originalID, EBotAgentConfigSource configSource) { }

	// RVA: 0x68F0CB4 Offset: 0x68F0CB4 VA: 0x68F0CB4
	private bool ValidateCDNUrlFormat(string cdnUrl, uint configID, string action, out string localizedUrl, string localLang) { }

	// RVA: 0x68F06DC Offset: 0x68F06DC VA: 0x68F06DC
	private bool ValidateConfigForModeType(BotAgentActionData data, EBotAgentConfigSource configSource) { }

	// RVA: 0x68EEEC4 Offset: 0x68EEEC4 VA: 0x68EEEC4
	private void CalValidInMatch() { }

	// RVA: 0x68F0BEC Offset: 0x68F0BEC VA: 0x68F0BEC
	private bool IsValidForSourceData(BotAgentPromptDesc sourceData, EBotAgentActionSource sourceType) { }

	// RVA: 0x68F0FCC Offset: 0x68F0FCC VA: 0x68F0FCC
	public bool IsValidInMatch(uint matchMode, uint gameMode, uint groupMode) { }

	// RVA: 0x68F0EFC Offset: 0x68F0EFC VA: 0x68F0EFC
	private uint MakeMatchKey(uint matchMode, uint gameMode, uint groupMode) { }

	// RVA: 0x68F02A4 Offset: 0x68F02A4 VA: 0x68F02A4
	public uint GetUserType() { }

	// RVA: 0x68F10F8 Offset: 0x68F10F8 VA: 0x68F10F8
	public bool IsBotAgentSettingUIEnabled(bool isInGame) { }

	// RVA: 0x68F12E4 Offset: 0x68F12E4 VA: 0x68F12E4
	public bool IsBotAgentSettingUIEnabledBR(bool isInGame) { }

	// RVA: 0x68F14D0 Offset: 0x68F14D0 VA: 0x68F14D0
	public bool IsBotAgentSettingUIEnabledCS(bool isInGame) { }

	// RVA: 0x68ECF9C Offset: 0x68ECF9C VA: 0x68ECF9C
	public bool IsBotAgentEnabledBySys() { }

	// RVA: 0x68F124C Offset: 0x68F124C VA: 0x68F124C
	public bool IsBotAgentDataValid() { }

	// RVA: 0x68F1438 Offset: 0x68F1438 VA: 0x68F1438
	public bool IsBotAgentDataValidBR() { }

	// RVA: 0x68F1624 Offset: 0x68F1624 VA: 0x68F1624
	public bool IsBotAgentDataValidCS() { }

	// RVA: 0x68F16BC Offset: 0x68F16BC VA: 0x68F16BC
	public List<BotAgentActionData> GetAllAutoBotAgentDatas(bool filter) { }

	// RVA: 0x68F1ACC Offset: 0x68F1ACC VA: 0x68F1ACC
	public List<BotAgentActionData> GetAllManualBotAgentDatas() { }

	// RVA: 0x68F1E8C Offset: 0x68F1E8C VA: 0x68F1E8C
	public List<BotAgentActionData> GetAllDragBotAgentDatas() { }

	// RVA: 0x68F2208 Offset: 0x68F2208 VA: 0x68F2208
	public List<BotAgentActionData> GetAllIdleTipBotAgentDatas() { }

	// RVA: 0x68F25C8 Offset: 0x68F25C8 VA: 0x68F25C8
	public BotAgentActionData GetActionDataByActionID(uint type) { }

	// RVA: 0x68ED4CC Offset: 0x68ED4CC VA: 0x68ED4CC
	private void CheckAndSendEventLogPerDay() { }

	// RVA: 0x68F03A8 Offset: 0x68F03A8 VA: 0x68F03A8
	public bool HasAccountTriggered(uint actionID) { }

	// RVA: 0x68F2684 Offset: 0x68F2684 VA: 0x68F2684
	public void SetAccountTriggered(uint actionID) { }

	// RVA: 0x68F27F4 Offset: 0x68F27F4 VA: 0x68F27F4
	public void OnUserLevelUp(uint newLevel) { }

	// RVA: 0x68F29C8 Offset: 0x68F29C8 VA: 0x68F29C8
	private List<BotAgentECADesc> ProcessTestCSECAData() { }

	// RVA: 0x68F2A70 Offset: 0x68F2A70 VA: 0x68F2A70
	private List<BotAgentPromptDesc> ProcessTestCSECAPrompt() { }

	// RVA: 0x68F2B18 Offset: 0x68F2B18 VA: 0x68F2B18
	public void .ctor() { }

	// RVA: 0x68F2B70 Offset: 0x68F2B70 VA: 0x68F2B70
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x68F2C94 Offset: 0x68F2C94 VA: 0x68F2C94
	private void <RequestBotAgentData>b__13_0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass18_0 // TypeDefIndex: 13726
{

	// Fields
	public string localLang; // 0x10
	public Predicate<BotAgentPromptDesc> <>9__1; // 0x18

	// Methods

	// RVA: 0x68F0294 Offset: 0x68F0294 VA: 0x68F0294
	public void .ctor() { }

	// RVA: 0x68F2D48 Offset: 0x68F2D48 VA: 0x68F2D48
	internal bool <ProcessBotAgentECAList>b__1(BotAgentPromptDesc d) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass18_1 // TypeDefIndex: 13727
{

	// Fields
	public BotAgentECADesc action; // 0x10

	// Methods

	// RVA: 0x68F029C Offset: 0x68F029C VA: 0x68F029C
	public void .ctor() { }

	// RVA: 0x68F2D6C Offset: 0x68F2D6C VA: 0x68F2D6C
	internal bool <ProcessBotAgentECAList>b__0(BotAgentPromptDesc e) { }
}
