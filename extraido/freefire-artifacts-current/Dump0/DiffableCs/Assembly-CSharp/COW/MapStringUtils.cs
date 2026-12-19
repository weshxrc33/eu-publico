// Dll : Assembly-CSharp.dll
// Namespace: COW
public static class MapStringUtils // TypeDefIndex: 24543
{

	// Methods

	// RVA: 0x4433A6C Offset: 0x4433A6C VA: 0x4433A6C
	public static string AppendHonorChallengeModeNameSuffix(string modeName) { }

	// RVA: 0x4433B84 Offset: 0x4433B84 VA: 0x4433B84
	public static string GetDownloadUseMapName(uint mapId, uint gameMode) { }

	// RVA: 0x4433E60 Offset: 0x4433E60 VA: 0x4433E60
	public static string GetMapNameByMapId(uint mapId, uint matchMode = 0) { }

	// RVA: 0x44340A8 Offset: 0x44340A8 VA: 0x44340A8
	public static string GetModeNameByModeId(uint modeId) { }

	// RVA: 0x4434228 Offset: 0x4434228 VA: 0x4434228
	public static string GetGroupNameByGroupId(uint groupdMode) { }

	// RVA: 0x4434408 Offset: 0x4434408 VA: 0x4434408
	private static UGCTemplateNameConfigData GetUGCTemplateNameConfigDataData(string key) { }

	// RVA: 0x4434590 Offset: 0x4434590 VA: 0x4434590
	public static string GetUGCCustomTemplateTypeNameById(int id) { }

	// RVA: 0x4434684 Offset: 0x4434684 VA: 0x4434684
	public static string GetUGCCustomTemplateTypeNameKeyById(int id) { }

	// RVA: 0x4434758 Offset: 0x4434758 VA: 0x4434758
	public static void GetMapSpriteByMapId(uint mapId, UISprite spirte, Action callbackLoaded) { }

	// RVA: 0x4434914 Offset: 0x4434914 VA: 0x4434914
	public static string GetHGDifficultyString(uint eDiff) { }

	// RVA: 0x4434B8C Offset: 0x4434B8C VA: 0x4434B8C
	public static string GetClimateString(uint visiblityStyle) { }

	// RVA: 0x4434CB4 Offset: 0x4434CB4 VA: 0x4434CB4
	public static string GetClimateSpriteByClimateType(EGameClimateType climate) { }

	// RVA: 0x4434D98 Offset: 0x4434D98 VA: 0x4434D98
	public static string GetMapModeNameByMapConfigId(uint id) { }

	// RVA: 0x4434E0C Offset: 0x4434E0C VA: 0x4434E0C
	public static string GetInvitationRankModeName(uint matchMode, uint gameMode, List<int> difficultys) { }

	// RVA: 0x4435194 Offset: 0x4435194 VA: 0x4435194
	public static string GetGameModeName(uint matchMode, uint gameMode, List<int> difficult, bool inGameModeMain = false) { }

	[IDTag(1)]
	// RVA: 0x44358C4 Offset: 0x44358C4 VA: 0x44358C4
	public static string GetMapModeName(uint matchMode, uint gameMode, uint mapId, bool forceSpecifiedMapIds = false) { }

	// RVA: 0x443600C Offset: 0x443600C VA: 0x443600C
	public static string GetUGCCMapModeName(List<int> difficulty) { }

	[IDTag(0)]
	// RVA: 0x44359A0 Offset: 0x44359A0 VA: 0x44359A0
	public static string GetMapModeName(uint matchMode, uint gameMode, uint[] mapIds, bool forceSpecifiedMapIds = false) { }

	// RVA: 0x44364C8 Offset: 0x44364C8 VA: 0x44364C8
	public static string GetGameModeText(NDBAPALGBFN gameMode, JAOINJHFCPM matchMode, uint rank, bool isAlive, UGCMatchStats ugcMatchStats, string customMapName = "", uint totalPlayerCnt = 1, uint mapID = 0) { }

	// RVA: 0x4436B3C Offset: 0x4436B3C VA: 0x4436B3C
	public static bool IsValidWorkshopShareCode(string code) { }

	// RVA: 0x4436E60 Offset: 0x4436E60 VA: 0x4436E60
	public static bool IsSearchWorkshopShareCode(string code) { }

	// RVA: 0x4437124 Offset: 0x4437124 VA: 0x4437124
	public static string GenWorkshopShareCode(string code, bool add) { }

	// RVA: 0x44373C8 Offset: 0x44373C8 VA: 0x44373C8
	private static string GetRawShareCode(string code) { }

	// RVA: 0x4437520 Offset: 0x4437520 VA: 0x4437520
	public static bool IsLongShareCode(string code) { }

	// RVA: 0x44375FC Offset: 0x44375FC VA: 0x44375FC
	public static bool IsShortShareCode(string code) { }

	// RVA: 0x44372E8 Offset: 0x44372E8 VA: 0x44372E8
	public static string TrimAllSpace(string code) { }

	// RVA: 0x44376D8 Offset: 0x44376D8 VA: 0x44376D8
	public static string GenWorkshopNumTxt(ulong num) { }

	// RVA: 0x4437894 Offset: 0x4437894 VA: 0x4437894
	public static string GenWorkshopNumTxtNoDecimal(ulong num) { }

	// RVA: 0x4437A08 Offset: 0x4437A08 VA: 0x4437A08
	public static bool MapInString(string mapSeq, uint mapId) { }

	// RVA: 0x4437AF0 Offset: 0x4437AF0 VA: 0x4437AF0
	public static bool IsUGCMode(uint mode) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass14_0 // TypeDefIndex: 24541
{

	// Fields
	public List<int> difficult; // 0x10

	// Methods

	// RVA: 0x44358BC Offset: 0x44358BC VA: 0x44358BC
	public void .ctor() { }

	// RVA: 0x4437B58 Offset: 0x4437B58 VA: 0x4437B58
	internal bool <GetGameModeName>b__0(WorkshopUGCOpeningInfoDesc infoDesc) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass16_0 // TypeDefIndex: 24542
{

	// Fields
	public List<int> difficulty; // 0x10

	// Methods

	// RVA: 0x44364C0 Offset: 0x44364C0 VA: 0x44364C0
	public void .ctor() { }

	// RVA: 0x4437BD0 Offset: 0x4437BD0 VA: 0x4437BD0
	internal bool <GetUGCCMapModeName>b__0(WorkshopUGCOpeningInfoDesc infoDesc) { }
}
