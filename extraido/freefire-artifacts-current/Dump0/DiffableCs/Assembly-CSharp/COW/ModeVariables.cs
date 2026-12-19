// Dll : Assembly-CSharp.dll
// Namespace: COW
public class ModeVariables // TypeDefIndex: 25162
{

	// Fields
	public const int DefaultTeamNum = 2;
	public const int DefaultTeamMemberNum = 4;
	public const int ModeTemplateID = 1;
	public const int TeamNumID = 6;
	public const int TeamMemberNumID = 7;
	public const int FULL_CUSTOM_ROUND_NUM_ID = 8;
	public const int FULL_CUSTOM_ROUND_PREPARE_TIME_ID = 29;
	public const int FULL_CUSTOM_ROUND_TIME_ID = 9;
	public const int FULL_CUSTOM_ENABLE_MULTI_ROUND_ID = 27;
	public const int MIN_SPAWN_NUM_ID = 105;
	public const int CAT_HIDE_TIME_ID = 83;
	public const int MorphModeDisableTemplate = 134;
	public const int RecommendStartGameNumber = 135;
	public const int EnableHalfWayJoin = 136;
	public const int HalfWayJoinEffectTime = 137;
	public const int HalfWayJoinNumberLimit = 138;
	public const int HalfWayJoinNumber = 139;
	public const int EnableHalfWayJoinEffectTime = 140;
	public const int DisableDepthMap = 154;
	public const int EnableHackCheck = 157;
	public const int EnableQuickStartMatch = 175;
	public const int MinNumOfMatchStar = 82;
	public const int GameStartTime = 188;
	public const int GamePrepareTime = 189;
	public const int EnableSocialFriendList = 200;
	public const int EnableSocialDialogBox = 201;
	public const int EnableSocialPlayerDetail = 202;
	public const int EnableCheckPlayerMatchState = 203;
	private Dictionary<string, ModeVariable> m_Variables; // 0x10
	private Dictionary<int, ModeVariable> m_VariablesById; // 0x18
	private JDHHJPKPEFN m_CustomModeDataCache; // 0x20
	public int CurrentCustomModeTemplateIndexInBuildingData; // 0x28

	// Methods

	// RVA: 0x45C81E4 Offset: 0x45C81E4 VA: 0x45C81E4
	public bool IsEmpty() { }

	// RVA: 0x45C8280 Offset: 0x45C8280 VA: 0x45C8280
	public bool FromJsonData(JsonData jsonData) { }

	// RVA: 0x45C863C Offset: 0x45C863C VA: 0x45C863C
	public GOMNMIEHAGH ToProtoData() { }

	// RVA: 0x45C8AE0 Offset: 0x45C8AE0 VA: 0x45C8AE0
	private DIDBCEGCGII ToCSModeProtoData() { }

	// RVA: 0x45C8EA8 Offset: 0x45C8EA8 VA: 0x45C8EA8
	private OJNEKLLNEAI ToIntegralModeProtoData() { }

	// RVA: 0x45C92CC Offset: 0x45C92CC VA: 0x45C92CC
	private ECBJFECEEFJ ToPartyModeProtoData() { }

	// RVA: 0x45C9EF8 Offset: 0x45C9EF8 VA: 0x45C9EF8
	private ECALFFCDOJL ToGeneralProtoData() { }

	// RVA: 0x45C9578 Offset: 0x45C9578 VA: 0x45C9578
	private JDHHJPKPEFN ToCustomModeProtoData() { }

	// RVA: 0x45CB7C4 Offset: 0x45CB7C4 VA: 0x45CB7C4
	private void LogVariable(ModeVariable variable, bool logAllValues = false) { }

	// RVA: 0x45CB940 Offset: 0x45CB940 VA: 0x45CB940
	public bool FromProtoData(GOMNMIEHAGH protoData) { }

	// RVA: 0x45CEF08 Offset: 0x45CEF08 VA: 0x45CEF08
	private void CompatiblePublicVersion() { }

	// RVA: 0x45CBFD8 Offset: 0x45CBFD8 VA: 0x45CBFD8
	public bool FromCSModeProtoData(DIDBCEGCGII protoData, uint groupMode) { }

	// RVA: 0x45CC448 Offset: 0x45CC448 VA: 0x45CC448
	public bool FromIntegralModeProtoData(OJNEKLLNEAI protoData, uint groupMode) { }

	// RVA: 0x45CCA2C Offset: 0x45CCA2C VA: 0x45CCA2C
	public bool FromPartyModeProtoData(ECBJFECEEFJ protoData, uint groupMode) { }

	// RVA: 0x45CD800 Offset: 0x45CD800 VA: 0x45CD800
	public bool FromGeneralProtoData(ECALFFCDOJL protoData) { }

	// RVA: 0x45CCE24 Offset: 0x45CCE24 VA: 0x45CCE24
	public bool FromCustomModeProtoData(uint mapID, JDHHJPKPEFN protoData, uint templateID) { }

	// RVA: 0x45CF3D0 Offset: 0x45CF3D0 VA: 0x45CF3D0
	private void SetVariableValueFromCustomModeProtoData(ModeVariable variable, FBCBHAHEPON protoVar) { }

	// RVA: 0x45CFA84 Offset: 0x45CFA84 VA: 0x45CFA84
	public ModeVariable GetVariable(string name, bool needLog = true) { }

	// RVA: 0x45CFDB0 Offset: 0x45CFDB0 VA: 0x45CFDB0
	public void CopyFrom(ModeVariables variables) { }

	// RVA: 0x45D006C Offset: 0x45D006C VA: 0x45D006C
	public uint GetGameMode() { }

	// RVA: 0x45D02A0 Offset: 0x45D02A0 VA: 0x45D02A0
	public void SetGameModeWithTemplate(uint mode, uint template) { }

	// RVA: 0x45D06EC Offset: 0x45D06EC VA: 0x45D06EC
	public uint GetGroupMode() { }

	// RVA: 0x45D0B30 Offset: 0x45D0B30 VA: 0x45D0B30
	public uint GetTeamCount() { }

	// RVA: 0x45D0CB8 Offset: 0x45D0CB8 VA: 0x45D0CB8
	public uint GetUGCSocialFlag() { }

	// RVA: 0x45D0E8C Offset: 0x45D0E8C VA: 0x45D0E8C
	public int GetRecommendStartGameNumber() { }

	// RVA: 0x45D0F8C Offset: 0x45D0F8C VA: 0x45D0F8C
	public bool GetEnableHalfWayJoin() { }

	// RVA: 0x45D1098 Offset: 0x45D1098 VA: 0x45D1098
	public bool GetEnableHalfWayJoinEffectTime() { }

	// RVA: 0x45D11A4 Offset: 0x45D11A4 VA: 0x45D11A4
	public int GetHalfWayJoinEffectTime() { }

	// RVA: 0x45D12A4 Offset: 0x45D12A4 VA: 0x45D12A4
	public bool GetHalfWayJoinNumberLimit() { }

	// RVA: 0x45D13B0 Offset: 0x45D13B0 VA: 0x45D13B0
	public int GetHalfWayJoinNumber() { }

	// RVA: 0x45D14B0 Offset: 0x45D14B0 VA: 0x45D14B0
	public uint GetUGCModeTemplate() { }

	// RVA: 0x45D1638 Offset: 0x45D1638 VA: 0x45D1638
	public bool GetCustomModeTemplateIndexEnabled() { }

	// RVA: 0x45D1798 Offset: 0x45D1798 VA: 0x45D1798
	public bool GetCustomModeTeamNumSelectable() { }

	// RVA: 0x45CF6D4 Offset: 0x45CF6D4 VA: 0x45CF6D4
	public ModeVariable GetVariableById(int id) { }

	// RVA: 0x45CF24C Offset: 0x45CF24C VA: 0x45CF24C
	public void Save() { }

	// RVA: 0x45D0614 Offset: 0x45D0614 VA: 0x45D0614
	public void SaveMeta() { }

	// RVA: 0x45CBE4C Offset: 0x45CBE4C VA: 0x45CBE4C
	public void ResetToDefault() { }

	// RVA: 0x45D18F8 Offset: 0x45D18F8 VA: 0x45D18F8
	public void ResetToSaved() { }

	// RVA: 0x45D1A84 Offset: 0x45D1A84 VA: 0x45D1A84
	public bool CheckIsChanged() { }

	// RVA: 0x45D1C4C Offset: 0x45D1C4C VA: 0x45D1C4C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ClassicGameModeIndex // TypeDefIndex: 25159
{

	// Fields
	public int value__; // 0x0
	public const ModeVariables.ClassicGameModeIndex CS = 0;
	public const ModeVariables.ClassicGameModeIndex TDM = 1;
	public const ModeVariables.ClassicGameModeIndex Party = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum CustomModeTemplateIndex // TypeDefIndex: 25160
{

	// Fields
	public int value__; // 0x0
	public const ModeVariables.CustomModeTemplateIndex Annihilate = 0;
	public const ModeVariables.CustomModeTemplateIndex Score = 1;
	public const ModeVariables.CustomModeTemplateIndex Racing = 2;
	public const ModeVariables.CustomModeTemplateIndex FullCustom = 3;
	public const ModeVariables.CustomModeTemplateIndex PVE_LEVEL = 4;
	public const ModeVariables.CustomModeTemplateIndex PVE_DEFENCE = 5;
	public const ModeVariables.CustomModeTemplateIndex Cat = 6;
	public const ModeVariables.CustomModeTemplateIndex Total = 999;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum SpecialCustomMode // TypeDefIndex: 25161
{

	// Fields
	public int value__; // 0x0
	public const ModeVariables.SpecialCustomMode Infection = 0;
}
