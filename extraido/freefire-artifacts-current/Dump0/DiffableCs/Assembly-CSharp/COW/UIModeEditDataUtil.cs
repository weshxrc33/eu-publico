// Dll : Assembly-CSharp.dll
// Namespace: COW
public static class UIModeEditDataUtil // TypeDefIndex: 25208
{

	// Fields
	public static readonly uint ModeTemplateTotalSwitchId; // 0x0
	public static ModeVariables CustomModeVariables; // 0x8
	public static ModeVariables ClassicModeVariables; // 0x10
	public static bool IsCustomModeActivated; // 0x18
	public static Dictionary<int, UGCCustomModeTemplateRuleData> CustomModeTemplateRules; // 0x20
	public static List<CustomModeTemplateMappingInfo> CustomModeTemplateMapping; // 0x28

	// Methods

	// RVA: 0x45DAD0C Offset: 0x45DAD0C VA: 0x45DAD0C
	public static ModeVariable RPNCal(List<string> elements, List<ModeVariable> modeVariables) { }

	// RVA: 0x45DC3A8 Offset: 0x45DC3A8 VA: 0x45DC3A8
	public static int GetTemplateIDFromSlotInfo(SceneEditSlotInfo slotInfo) { }

	// RVA: 0x45DC56C Offset: 0x45DC56C VA: 0x45DC56C
	public static void GetRoundAndBattleStyleAndModeName(SceneEditSlotInfo slotInfo, out string round, out string battleStyle, out string modeName) { }

	// RVA: 0x45DCF14 Offset: 0x45DCF14 VA: 0x45DCF14
	public static int GetMinNumOfMatchStart(SceneEditSlotInfo slotInfo) { }

	// RVA: 0x45DD13C Offset: 0x45DD13C VA: 0x45DD13C
	public static int GetRecommendStartGameNumber(SceneEditSlotInfo slotInfo) { }

	// RVA: 0x45DD360 Offset: 0x45DD360 VA: 0x45DD360
	public static bool IsFPPResourceNecessary(GOMNMIEHAGH modeSetting, uint gameMode) { }

	// RVA: 0x45DD590 Offset: 0x45DD590 VA: 0x45DD590
	public static JDHHJPKPEFN GetUGCCommonCustomModeSetting(SceneEditSlotInfo slotInfo) { }

	// RVA: 0x45DD678 Offset: 0x45DD678 VA: 0x45DD678
	public static uint GetModeFromModeWithTemplate(uint modeWithTemplate) { }

	// RVA: 0x45DD6E4 Offset: 0x45DD6E4 VA: 0x45DD6E4
	public static uint GetTemplateFromModeWithTemplate(uint modeWithTemplate) { }

	// RVA: 0x45DD750 Offset: 0x45DD750 VA: 0x45DD750
	public static uint MakeModeWithTemplate(uint mode, uint template) { }

	// RVA: 0x45DD7B4 Offset: 0x45DD7B4 VA: 0x45DD7B4
	public static bool IsFullCustom(uint code) { }

	// RVA: 0x45DCBFC Offset: 0x45DCBFC VA: 0x45DCBFC
	public static int TemplateToGameModeIndex(int code) { }

	// RVA: 0x45DD818 Offset: 0x45DD818 VA: 0x45DD818
	public static int GameModeIndexAndTeamNumToTemplate(int modeIndex, int teamNum) { }

	// RVA: 0x45DDC18 Offset: 0x45DDC18 VA: 0x45DDC18
	public static CustomModeTemplateMappingInfo GetModeIndexTemplateMappingInfo(int modeIndex) { }

	// RVA: 0x45DDDE0 Offset: 0x45DDDE0 VA: 0x45DDDE0
	public static int FallbackIfTemplateIndexIsForbidden(int modeIndex) { }

	// RVA: 0x45DE008 Offset: 0x45DE008 VA: 0x45DE008
	public static bool FallbackIfMultiTeamsIsForbidden(int modeIndex) { }

	// RVA: 0x45DE15C Offset: 0x45DE15C VA: 0x45DE15C
	public static Dictionary<int, UGCCustomModeTemplateRuleData> TryLoadCustomModeRuleDataIfNeed(bool force = false) { }

	// RVA: 0x45DE2B8 Offset: 0x45DE2B8 VA: 0x45DE2B8
	private static void BuildCustomModeForbiddenInfo(List<UGCCustomModeTemplateRuleData> data) { }

	// RVA: 0x45D3064 Offset: 0x45D3064 VA: 0x45D3064
	public static IModeEditComponentData BuildComponent(UIModeEditData.EditDataContext context, JsonData jsonData, string key, bool allowEmpty = true) { }

	[IDTag(1)]
	// RVA: 0x45D29B8 Offset: 0x45D29B8 VA: 0x45D29B8
	public static ModeVariableBinding BuildBool(ModeVariables contextVariables, JsonData jsonData, string key, bool allowEmpty = true) { }

	[IDTag(0)]
	// RVA: 0x45D26C8 Offset: 0x45D26C8 VA: 0x45D26C8
	public static bool BuildBool(JsonData jsonData, string key, bool allowEmpty = true) { }

	[IDTag(0)]
	// RVA: 0x45D3A50 Offset: 0x45D3A50 VA: 0x45D3A50
	public static ModeVariableBinding BuildInt(ModeVariables contextVariables, JsonData jsonData, string key, bool allowEmpty = true) { }

	[IDTag(1)]
	// RVA: 0x45D20E0 Offset: 0x45D20E0 VA: 0x45D20E0
	public static ModeVariableBinding BuildInt(JsonData jsonData, string key, bool allowEmpty = true) { }

	// RVA: 0x45D2864 Offset: 0x45D2864 VA: 0x45D2864
	public static int BuildIntInternal(JsonData jsonData, string key, bool allowEmpty = true) { }

	// RVA: 0x45D5D68 Offset: 0x45D5D68 VA: 0x45D5D68
	public static ModeVariableBinding BuildFloat(ModeVariables contextVariables, JsonData jsonData, string key, bool allowEmpty = true) { }

	// RVA: 0x45D7774 Offset: 0x45D7774 VA: 0x45D7774
	public static ModeVariableBinding BuildVector3(ModeVariables contextVariables, JsonData jsonData, string key, bool allowEmpty = true) { }

	// RVA: 0x45D1FA8 Offset: 0x45D1FA8 VA: 0x45D1FA8
	public static string BuildString(JsonData jsonData, string key, bool allowEmpty = true) { }

	// RVA: 0x45D6754 Offset: 0x45D6754 VA: 0x45D6754
	public static JsonData BuildObject(JsonData jsonData, string key, bool allowEmpty = true) { }

	[IDTag(0)]
	// RVA: 0x45D4034 Offset: 0x45D4034 VA: 0x45D4034
	public static JsonData BuildArray(JsonData jsonData, string key, bool allowEmpty = true) { }

	// RVA: 0x45D9E44 Offset: 0x45D9E44 VA: 0x45D9E44
	public static bool BuildIntArray(JsonData jsonData, string key, List<int> arrayToBuild, bool allowEmpty = true) { }

	[IDTag(1)]
	// RVA: 0x45D9614 Offset: 0x45D9614 VA: 0x45D9614
	public static bool BuildArray(ModeVariables contextVariables, JsonData jsonData, string key, List<ModeVariableBinding> arrayToBuild, ModeVariable.VariableType type, bool allowEmpty = true) { }

	// RVA: 0x45DED8C Offset: 0x45DED8C VA: 0x45DED8C
	public static ModeVariableBinding BuildBinding(ModeVariables contextVariables, JsonData jsonData) { }

	// RVA: 0x45DF608 Offset: 0x45DF608 VA: 0x45DF608
	public static IDefalutVariableInternalRule BuildVariableInternalRule(JsonData jsonData) { }

	// RVA: 0x45DF1F0 Offset: 0x45DF1F0 VA: 0x45DF1F0
	public static IModeVariableBindingModifier BuildBindingModifier(ModeVariables contextVariables, JsonData jsonData, bool allowEmpty = true) { }

	// RVA: 0x45DF918 Offset: 0x45DF918 VA: 0x45DF918
	public static ModeVariable BuildVariable(JsonData jsonData) { }

	// RVA: 0x45D38FC Offset: 0x45D38FC VA: 0x45D38FC
	public static JsonData CheckData(JsonData jsonData, string key, bool allowEmpty = true) { }

	// RVA: 0x45DECBC Offset: 0x45DECBC VA: 0x45DECBC
	public static void LogErrorMissingField(string fieldName) { }

	// RVA: 0x45DEB48 Offset: 0x45DEB48 VA: 0x45DEB48
	public static void LogErrorWrongType(string fieldName, JsonType type) { }

	// RVA: 0x45D25E4 Offset: 0x45D25E4 VA: 0x45D25E4
	public static void LogErrorDataIsNull() { }

	// RVA: 0x45DFDCC Offset: 0x45DFDCC VA: 0x45DFDCC
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum CustomModeTemplateType // TypeDefIndex: 25204
{

	// Fields
	public int value__; // 0x0
	public const UIModeEditDataUtil.CustomModeTemplateType FullCustom = 0;
	public const UIModeEditDataUtil.CustomModeTemplateType Score = 1;
	public const UIModeEditDataUtil.CustomModeTemplateType Racing = 2;
	public const UIModeEditDataUtil.CustomModeTemplateType Annihilate = 3;
	public const UIModeEditDataUtil.CustomModeTemplateType ScoreMulTeam = 4;
	public const UIModeEditDataUtil.CustomModeTemplateType RacingMulTeam = 5;
	public const UIModeEditDataUtil.CustomModeTemplateType AnnihilateMulTeam = 6;
	public const UIModeEditDataUtil.CustomModeTemplateType PVE_LEVEL = 7;
	public const UIModeEditDataUtil.CustomModeTemplateType PVE_DEFENCE = 8;
	public const UIModeEditDataUtil.CustomModeTemplateType Cat = 10;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass18_0 // TypeDefIndex: 25205
{

	// Fields
	public int code; // 0x10

	// Methods

	// RVA: 0x45DD810 Offset: 0x45DD810 VA: 0x45DD810
	public void .ctor() { }

	// RVA: 0x45DFED0 Offset: 0x45DFED0 VA: 0x45DFED0
	internal bool <TemplateToGameModeIndex>b__0(CustomModeTemplateMappingInfo info) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass19_0 // TypeDefIndex: 25206
{

	// Fields
	public int modeIndex; // 0x10

	// Methods

	// RVA: 0x45DDC10 Offset: 0x45DDC10 VA: 0x45DDC10
	public void .ctor() { }

	// RVA: 0x45DFF08 Offset: 0x45DFF08 VA: 0x45DFF08
	internal bool <GameModeIndexAndTeamNumToTemplate>b__0(CustomModeTemplateMappingInfo info) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass20_0 // TypeDefIndex: 25207
{

	// Fields
	public int modeIndex; // 0x10

	// Methods

	// RVA: 0x45DDDD8 Offset: 0x45DDDD8 VA: 0x45DDDD8
	public void .ctor() { }

	// RVA: 0x45DFF2C Offset: 0x45DFF2C VA: 0x45DFF2C
	internal bool <GetModeIndexTemplateMappingInfo>b__0(CustomModeTemplateMappingInfo info) { }
}
