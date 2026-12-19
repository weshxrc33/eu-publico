// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelNewPlayerUnlockFeature : UIBaseModel // TypeDefIndex: 26669
{

	// Fields
	public bool CanShowNewPlayerUnlockBanner; // 0x1C
	public const string NewPlayerUnlockFeatureKey = "NewPlayerUnlockFeatureKey_";
	private Dictionary<uint, NewPlayerUnlockFeatureDesc> m_NewPlayerUnlockFeatureDic; // 0x20
	private Dictionary<uint, uint> m_AffixUnlockParamDic; // 0x28
	private Dictionary<uint, uint[]> m_AffixCombIDDisplayAffixDic; // 0x30
	private Dictionary<uint, uint> m_NewPlayerUnlockFeatureShowParamDic; // 0x38

	// Methods

	// RVA: 0x4B03588 Offset: 0x4B03588 VA: 0x4B03588 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4B035E8 Offset: 0x4B035E8 VA: 0x4B035E8 Slot: 4
	public override void Init() { }

	// RVA: 0x4B0364C Offset: 0x4B0364C VA: 0x4B0364C Slot: 11
	protected override void OnCleanup() { }

	// RVA: 0x4B036B0 Offset: 0x4B036B0 VA: 0x4B036B0 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4B037C4 Offset: 0x4B037C4 VA: 0x4B037C4
	public uint GetEventIDByGameModeAndMatchMode(uint gameMode, uint matchMode) { }

	// RVA: 0x4B0396C Offset: 0x4B0396C VA: 0x4B0396C
	public uint GetAffixCombIDByGameModeAndMatchMode(uint gameMode, uint matchMode) { }

	// RVA: 0x4B03A94 Offset: 0x4B03A94 VA: 0x4B03A94
	public NewPlayerUnlockFeatureDesc GetNewPlayerUnlockFeatureDescByGameModeAndMatchMode(uint gameMode, uint matchMode) { }

	// RVA: 0x4B03B98 Offset: 0x4B03B98 VA: 0x4B03B98
	public uint[] GetDisplayAffixsByGameModeAndMatchMode(uint gameMode, uint matchMode) { }

	// RVA: 0x4B03C6C Offset: 0x4B03C6C VA: 0x4B03C6C
	public uint GetAffixUnlockParam(uint gameMode, uint matchMode, uint affixID) { }

	// RVA: 0x4B03E1C Offset: 0x4B03E1C VA: 0x4B03E1C
	public uint GetNewPlayerUnlockFeatureShowParam(uint gameMode, uint matchMode) { }

	// RVA: 0x4B03EF8 Offset: 0x4B03EF8 VA: 0x4B03EF8
	public List<string> GetUnlockFeatureCDN(uint gameMode, uint matchMode) { }

	// RVA: 0x4B04350 Offset: 0x4B04350 VA: 0x4B04350
	public bool CheckHasNewPlayerUnlockFeature(uint gameMode, uint matchMode) { }

	// RVA: 0x4B042A0 Offset: 0x4B042A0 VA: 0x4B042A0
	public bool CheckFeatureIsUnlock(uint affixID, uint gameMode, uint matchMode) { }

	// RVA: 0x4B04594 Offset: 0x4B04594 VA: 0x4B04594
	public List<string> GetIngameUnlockFeatureCDN(uint gameMode, uint matchMode, uint groupMode) { }

	// RVA: 0x4B04BAC Offset: 0x4B04BAC VA: 0x4B04BAC
	public bool CheckNeedShowNewPlayerFeatureTempUnlockTip(uint gameMode, uint matchMode) { }

	// RVA: 0x4B04F2C Offset: 0x4B04F2C VA: 0x4B04F2C
	public bool CheckHasUnlockFeatureBetweenTwoParam(uint gameMode, uint matchMode, uint lowwerParam, uint upperParam) { }

	// RVA: 0x4B048D8 Offset: 0x4B048D8 VA: 0x4B048D8
	public List<uint> GetAffixsNeedToDisplay(uint gameMode, uint matchMode, bool isInGameCDN = false) { }

	// RVA: 0x4B052E8 Offset: 0x4B052E8 VA: 0x4B052E8
	public void SetDisPlayAffixsPlayerPrefsValue(uint gameMode, uint matchMode, bool isInGameCDN = false) { }

	// RVA: 0x4B050B8 Offset: 0x4B050B8 VA: 0x4B050B8
	public string GetNewPlayerUnlockFeatureKey(uint gameMode, uint matchMode, bool isInGameCDN = false) { }

	// RVA: 0x4B0539C Offset: 0x4B0539C VA: 0x4B0539C
	public string GetGameModeMainKeyParam(uint gameMode, uint matchMode) { }

	// RVA: 0x4B0558C Offset: 0x4B0558C VA: 0x4B0558C
	public ResourceID GetNewPlayerUnlockFeatureContentTipsBtn() { }

	// RVA: 0x4B05640 Offset: 0x4B05640 VA: 0x4B05640
	public void ProcessNewPlayerUnlockFeatureDesc(List<NewPlayerUnlockFeatureDesc> res) { }

	// RVA: 0x4B066A0 Offset: 0x4B066A0 VA: 0x4B066A0
	public UIGameModeGameplayAffixPreviewItemViewData[] BuildGameplayAffixPreviewViewDataItems(uint[] lobbyAffixes) { }

	// RVA: 0x4B043F0 Offset: 0x4B043F0 VA: 0x4B043F0
	private uint GetCurPlayerUnlockParam(uint gameMode, uint matchMode) { }

	// RVA: 0x4B038F4 Offset: 0x4B038F4 VA: 0x4B038F4
	private uint GetNewPlayerUnlockFeatureDicKey(uint gameMode, uint matchMode) { }

	// RVA: 0x4B05B44 Offset: 0x4B05B44 VA: 0x4B05B44
	private void ProcessAffixUnlockParam(NewPlayerUnlockFeatureDesc desc) { }

	// RVA: 0x4B03D58 Offset: 0x4B03D58 VA: 0x4B03D58
	private uint GetAffixUnlockParamKey(uint gameMode, uint matchMode, uint affixID) { }

	// RVA: 0x4B06A08 Offset: 0x4B06A08 VA: 0x4B06A08
	public void .ctor() { }

	// RVA: 0x4B06B60 Offset: 0x4B06B60 VA: 0x4B06B60
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x4B06B68 Offset: 0x4B06B68 VA: 0x4B06B68
	public void <>iFixBaseProxy_OnCleanup() { }

	// RVA: 0x4B06B70 Offset: 0x4B06B70 VA: 0x4B06B70
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 26668
{

	// Fields
	public static readonly UIModelNewPlayerUnlockFeature.<>c <>9; // 0x0
	public static Comparison<GamePatternConfigDesc> <>9__31_0; // 0x8
	public static Comparison<GamePatternConfigDesc> <>9__31_1; // 0x10

	// Methods

	// RVA: 0x4B06B78 Offset: 0x4B06B78 VA: 0x4B06B78
	private static void .cctor() { }

	// RVA: 0x4B06BDC Offset: 0x4B06BDC VA: 0x4B06BDC
	public void .ctor() { }

	// RVA: 0x4B06BE4 Offset: 0x4B06BE4 VA: 0x4B06BE4
	internal int <ProcessAffixUnlockParam>b__31_0(GamePatternConfigDesc a, GamePatternConfigDesc b) { }

	// RVA: 0x4B06C10 Offset: 0x4B06C10 VA: 0x4B06C10
	internal int <ProcessAffixUnlockParam>b__31_1(GamePatternConfigDesc a, GamePatternConfigDesc b) { }
}
