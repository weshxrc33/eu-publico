// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelTailor : UIBaseModel // TypeDefIndex: 27280
{

	// Fields
	private Dictionary<uint, TailorSettingDesc> m_TailorSettingDescDict; // 0x20
	private Dictionary<uint, List<TailorUnlockDesc>> m_TailorUnlockDescDict; // 0x28
	private Dictionary<uint, TailorUnlockInfo> m_TailorUnlockInfoDict; // 0x30
	private Dictionary<uint, uint> m_LegendIdToTailorId; // 0x38
	private List<uint> m_ChangedTailorList; // 0x40
	private List<uint> m_InRequestTailorList; // 0x48
	private Dictionary<uint, int> m_TailorTipsCntDict; // 0x50
	private Dictionary<uint, bool> m_NewTailorDict; // 0x58
	private Dictionary<uint, List<uint>> m_TailorNewItemDict; // 0x60
	private Dictionary<uint, List<uint>> m_TailorNewItemDictForEffect; // 0x68
	private Dictionary<uint, uint> m_TokenItemIDToTailorIDDict; // 0x70
	private HashSet<uint> m_PrivilegeEffectItems; // 0x78
	private Dictionary<uint, ClothTriggerEffectPreviewData> m_DictClothTriggerEffectPreviewCfg; // 0x80
	private List<uint> m_RemainExchangeTailorIdList; // 0x88
	private Dictionary<uint, BaseItemInfo> m_RemainExchangeTailorIdToItemInfoDict; // 0x90
	[CompilerGenerated]
	private Dictionary<byte, TailorItemInfo> <PreviewClothesDict>k__BackingField; // 0x98
	public const uint PropID_TailorUnlockDescUpdate = 2;
	public const uint PropID_TailorUnlockInfoUpdate = 4;
	public const uint PropID_TailorUnlockBuyResponse = 8;
	public const uint PropID_TailorChanged = 16;
	public const uint PropID_ExchangeTailorToken = 32;
	private const uint IPTailorID = 16;
	private const string TAILORENTRANCEREDPOINTFORMAT = "TailorEntranceRedPoint{0}{1}";
	private const string TAILORSHOWNEWTIPS = "TailorShowNewTips{0}";
	private List<string> m_ShowedTailorList; // 0xA0
	private bool m_InitedShowedTailorList; // 0xA8
	private bool m_HasShowedNewTailorTips; // 0xA9
	private bool m_InitedTailorDesc; // 0xAA
	private bool m_HasRequestDesc; // 0xAB

	// Properties
	public Dictionary<byte, TailorItemInfo> PreviewClothesDict { get; set; }
	public Dictionary<uint, BaseItemInfo> RemainExchangeTailorIdToItemInfoDict { get; }
	public List<uint> RemainExchangeTailorList { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x4D5C718 Offset: 0x4D5C718 VA: 0x4D5C718
	public void set_PreviewClothesDict(Dictionary<byte, TailorItemInfo> value) { }

	[CompilerGenerated]
	// RVA: 0x4D5C720 Offset: 0x4D5C720 VA: 0x4D5C720
	public Dictionary<byte, TailorItemInfo> get_PreviewClothesDict() { }

	// RVA: 0x4D5C728 Offset: 0x4D5C728 VA: 0x4D5C728
	public Dictionary<uint, BaseItemInfo> get_RemainExchangeTailorIdToItemInfoDict() { }

	// RVA: 0x4D5C788 Offset: 0x4D5C788 VA: 0x4D5C788
	public List<uint> get_RemainExchangeTailorList() { }

	// RVA: 0x4D5C7E8 Offset: 0x4D5C7E8 VA: 0x4D5C7E8 Slot: 4
	public override void Init() { }

	// RVA: 0x4D5C84C Offset: 0x4D5C84C VA: 0x4D5C84C Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4D5CAB8 Offset: 0x4D5CAB8 VA: 0x4D5CAB8 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4D5CB18 Offset: 0x4D5CB18 VA: 0x4D5CB18
	public bool IsHaloHasUnLock(uint clothID) { }

	// RVA: 0x4D5CD60 Offset: 0x4D5CD60 VA: 0x4D5CD60
	public bool IsPermanentEffectUnlock(uint clothID) { }

	// RVA: 0x4D5CE10 Offset: 0x4D5CE10 VA: 0x4D5CE10
	public HashSet<uint> GetCurrentUnlockEffectItemIDs(IEnumerable<uint> clothList) { }

	// RVA: 0x4D5D62C Offset: 0x4D5D62C VA: 0x4D5D62C
	public HashSet<uint> GetLegendClothSetList() { }

	// RVA: 0x4D5D8A4 Offset: 0x4D5D8A4 VA: 0x4D5D8A4
	public uint GetTailorIdByLegendId(uint legendId) { }

	// RVA: 0x4D5D564 Offset: 0x4D5D564 VA: 0x4D5D564
	private void AddToCurrentUnlockEffectItemIDList(HashSet<uint> hashSet, uint itemID) { }

	// RVA: 0x4D5CBC8 Offset: 0x4D5CBC8 VA: 0x4D5CBC8
	public bool IsEffectItemIDUnlock(uint itemID) { }

	// RVA: 0x4D5DE38 Offset: 0x4D5DE38 VA: 0x4D5DE38
	public bool IsEventTriggerHasUnlockInGame(uint itemID, HMGPJFPFGNN playerID) { }

	[IDTag(1)]
	// RVA: 0x4D5DFD4 Offset: 0x4D5DFD4 VA: 0x4D5DFD4
	public bool IsPermanentEffectHasUnlockInGame(uint clothID, HMGPJFPFGNN playerID) { }

	[IDTag(0)]
	// RVA: 0x4D5E134 Offset: 0x4D5E134 VA: 0x4D5E134
	public bool IsPermanentEffectHasUnlockInGame(uint clothID, BaseProfileInfo profile) { }

	// RVA: 0x4D5E220 Offset: 0x4D5E220 VA: 0x4D5E220
	public ETailorState GetTailorState(uint tailorID) { }

	// RVA: 0x4D5DC6C Offset: 0x4D5DC6C VA: 0x4D5DC6C
	public bool TailorHasUnlock(uint tailorID) { }

	// RVA: 0x4D5E328 Offset: 0x4D5E328 VA: 0x4D5E328
	public bool TailorIsLimited(uint tailorID) { }

	// RVA: 0x4D5E504 Offset: 0x4D5E504 VA: 0x4D5E504
	public bool TailorIsLimitedByTime(TailorUnlockDesc item) { }

	// RVA: 0x4D5E5E4 Offset: 0x4D5E5E4 VA: 0x4D5E5E4
	public bool TailorIsCountDownShow(TailorUnlockDesc item) { }

	// RVA: 0x4D5E6C4 Offset: 0x4D5E6C4 VA: 0x4D5E6C4
	public uint TailorUnlockItemCount(uint tailorID, UnLockType unLockType = 0) { }

	// RVA: 0x4D5EEC8 Offset: 0x4D5EEC8 VA: 0x4D5EEC8
	public uint TailorAllItemCount(uint tailorID, UnLockType unLockType = 0) { }

	// RVA: 0x4D5F1B4 Offset: 0x4D5F1B4 VA: 0x4D5F1B4
	public bool TailorUnlockAllItem(uint tailorID) { }

	// RVA: 0x4D5F250 Offset: 0x4D5F250 VA: 0x4D5F250
	public TailorUnlockInfo.UnlockItem GetTailorItemUnlockInfo(uint tailorID, uint unlockID) { }

	// RVA: 0x4D5EB90 Offset: 0x4D5EB90 VA: 0x4D5EB90
	public TailorUnlockDesc GetTailorItemUnlockDesc(uint tailorID, uint unlockID) { }

	// RVA: 0x4D5E9CC Offset: 0x4D5E9CC VA: 0x4D5E9CC
	public ETailorClothUnlockType GetTailorClothUnLockType(uint tailorID) { }

	// RVA: 0x4D5D988 Offset: 0x4D5D988 VA: 0x4D5D988
	public TailorUnlockDesc GetTailorUnlockDescByItemID(uint itemID) { }

	// RVA: 0x4D5F4D8 Offset: 0x4D5F4D8 VA: 0x4D5F4D8
	public void RequestTailorUnlockDesc(uint httpOption = 0, HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x4D5F748 Offset: 0x4D5F748 VA: 0x4D5F748
	public void RequestTailorUnlockInfo() { }

	// RVA: 0x4D5FE40 Offset: 0x4D5FE40 VA: 0x4D5FE40
	public void RequestTailorUnlockBuy(uint tailorID, uint unlockID, uint tokenCount, uint universalAmount = 0, bool isGems = false) { }

	// RVA: 0x4D6011C Offset: 0x4D6011C VA: 0x4D6011C
	public void RequsetExchangeTailorUnlockToken(List<uint> tailorTokenId, bool isAuto = false) { }

	// RVA: 0x4D60388 Offset: 0x4D60388 VA: 0x4D60388
	public TailorSettingDesc GetTailorSettingDesc(uint tailorID) { }

	// RVA: 0x4D60444 Offset: 0x4D60444 VA: 0x4D60444
	public List<TailorSettingDesc> GetTailorSetting(ETailorTabType filter) { }

	// RVA: 0x4D5F39C Offset: 0x4D5F39C VA: 0x4D5F39C
	public List<TailorUnlockDesc> GetTailorUnlockDesc(uint tailorID) { }

	// RVA: 0x4D5E448 Offset: 0x4D5E448 VA: 0x4D5E448
	public TailorUnlockInfo GetTailorUnlockInfo(uint tailorID) { }

	// RVA: 0x4D5DCF4 Offset: 0x4D5DCF4 VA: 0x4D5DCF4
	public TailorUnlockInfo.UnlockItem GetTailorUnlockItem(uint tailorID, uint unlockIndex) { }

	// RVA: 0x4D5ED14 Offset: 0x4D5ED14 VA: 0x4D5ED14
	public TailorUnlockDesc GetTailorBaseSetUnlockDesc(uint tailorID) { }

	// RVA: 0x4D6092C Offset: 0x4D6092C VA: 0x4D6092C
	public void ProcessPrivillegeEffectItems(List<PrivilegeConfigDesc> descList) { }

	// RVA: 0x4D60B48 Offset: 0x4D60B48 VA: 0x4D60B48
	public ClothTriggerEffectPreviewData GetClothTriggerEffectPreviewDataById(uint eventID) { }

	// RVA: 0x4D60CD8 Offset: 0x4D60CD8 VA: 0x4D60CD8
	public bool DoesClothOrBundleCanPreviewEventClothEffect(uint itemId) { }

	// RVA: 0x4D60D78 Offset: 0x4D60D78 VA: 0x4D60D78
	public void UpdateChangedTailorID(List<uint> tailorIDs, List<InventoryTailorChangeNtf.ChangeUnlockInfo> unlocks) { }

	// RVA: 0x4D60FC0 Offset: 0x4D60FC0 VA: 0x4D60FC0
	public void UpdateTailorItemTips(List<InventoryTailorChangeNtf.ChangeUnlockInfo> unlocks) { }

	// RVA: 0x4D618B8 Offset: 0x4D618B8 VA: 0x4D618B8
	public bool IsTailorChanged(uint tailorID) { }

	// RVA: 0x4D61960 Offset: 0x4D61960 VA: 0x4D61960
	public bool IsEquipedCloth(uint clothID) { }

	// RVA: 0x4D61B20 Offset: 0x4D61B20 VA: 0x4D61B20
	public List<uint> GetAllPreviewCloth() { }

	// RVA: 0x4D61DB4 Offset: 0x4D61DB4 VA: 0x4D61DB4
	public bool IsNewTailor(uint tailorID) { }

	// RVA: 0x4D61E78 Offset: 0x4D61E78 VA: 0x4D61E78
	public void SetTailorNewState(uint tailorID, bool isNew) { }

	// RVA: 0x4D61638 Offset: 0x4D61638 VA: 0x4D61638
	public void AddTailorTipsCnt(uint tailorID, int num) { }

	// RVA: 0x4D62070 Offset: 0x4D62070 VA: 0x4D62070
	public void ClearTailorTipsCnt(uint tailorID) { }

	// RVA: 0x4D62158 Offset: 0x4D62158 VA: 0x4D62158
	public int GetTailorTipsCnt(uint tailorID) { }

	// RVA: 0x4D6221C Offset: 0x4D6221C VA: 0x4D6221C
	public int GetAllTailorTipsCnt() { }

	// RVA: 0x4D61728 Offset: 0x4D61728 VA: 0x4D61728
	public void AddLobbyLabTipsCnt(int num) { }

	// RVA: 0x4D617D0 Offset: 0x4D617D0 VA: 0x4D617D0
	public void AddLabTailorEntranceTipsCnt(int num) { }

	// RVA: 0x4D62394 Offset: 0x4D62394 VA: 0x4D62394
	public void ClearAllLabTailorEntranceTips() { }

	// RVA: 0x4D62430 Offset: 0x4D62430 VA: 0x4D62430
	public void SetNewTailorTipsShowed() { }

	// RVA: 0x4D629F8 Offset: 0x4D629F8 VA: 0x4D629F8
	public void ClearAllNewItems(uint tailorID) { }

	// RVA: 0x4D62AD8 Offset: 0x4D62AD8 VA: 0x4D62AD8
	public bool IsNewItem(uint tailorID, uint unlockID) { }

	// RVA: 0x4D62BC8 Offset: 0x4D62BC8 VA: 0x4D62BC8
	public void ClearAllNewEffectDictItems(uint tailorID) { }

	// RVA: 0x4D62CA8 Offset: 0x4D62CA8 VA: 0x4D62CA8
	public bool IsNewEffectDictItem(uint tailorID, uint unlockID) { }

	// RVA: 0x4D62D98 Offset: 0x4D62D98 VA: 0x4D62D98
	public bool HasNewEffectItem(uint tailorID) { }

	// RVA: 0x4D62E90 Offset: 0x4D62E90 VA: 0x4D62E90
	public uint GetTailorIDByTokenItemID(uint tokenItemID) { }

	// RVA: 0x4D62F4C Offset: 0x4D62F4C VA: 0x4D62F4C
	public bool IsTailorToken(uint tokenItemID) { }

	// RVA: 0x4D62FEC Offset: 0x4D62FEC VA: 0x4D62FEC
	public void RefreshRemainTokenForAllTailor() { }

	// RVA: 0x4D634B4 Offset: 0x4D634B4 VA: 0x4D634B4
	public void AutoExchangeRemainToken(uint tailorID) { }

	// RVA: 0x4D636F0 Offset: 0x4D636F0 VA: 0x4D636F0
	public bool IsIPTagOpen() { }

	// RVA: 0x4D63930 Offset: 0x4D63930 VA: 0x4D63930
	public ETailorTabType GetTailorTabByTailorID(uint tailorID) { }

	// RVA: 0x4D60848 Offset: 0x4D60848 VA: 0x4D60848
	private ETailorTabType GetTailorTabBySetting(TailorSettingDesc desc) { }

	// RVA: 0x4D63A90 Offset: 0x4D63A90 VA: 0x4D63A90
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x4D63EBC Offset: 0x4D63EBC VA: 0x4D63EBC
	private void <RequestTailorUnlockDesc>b__63_0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x4D645CC Offset: 0x4D645CC VA: 0x4D645CC
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x4D645D4 Offset: 0x4D645D4 VA: 0x4D645D4
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class NotifyArgs // TypeDefIndex: 27271
{

	// Fields
	public bool success; // 0x10
	public uint tailorID; // 0x14
	public RewardWndCfg cfg; // 0x18

	// Methods

	// RVA: 0x4D645DC Offset: 0x4D645DC VA: 0x4D645DC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class UpdateInfoNotifyArgs // TypeDefIndex: 27272
{

	// Fields
	public bool success; // 0x10
	public List<uint> updateTailorList; // 0x18

	// Methods

	// RVA: 0x4D645E4 Offset: 0x4D645E4 VA: 0x4D645E4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 27273
{

	// Fields
	public static readonly UIModelTailor.<>c <>9; // 0x0
	public static Converter<BaseItemInfo, CommonRewardItemInfo> <>9__65_1; // 0x8

	// Methods

	// RVA: 0x4D645EC Offset: 0x4D645EC VA: 0x4D645EC
	private static void .cctor() { }

	// RVA: 0x4D64650 Offset: 0x4D64650 VA: 0x4D64650
	public void .ctor() { }

	// RVA: 0x4D64658 Offset: 0x4D64658 VA: 0x4D64658
	internal CommonRewardItemInfo <RequestTailorUnlockBuy>b__65_1(BaseItemInfo item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass58_0 // TypeDefIndex: 27274
{

	// Fields
	public uint unlockID; // 0x10

	// Methods

	// RVA: 0x4D64664 Offset: 0x4D64664 VA: 0x4D64664
	public void .ctor() { }

	// RVA: 0x4D6466C Offset: 0x4D6466C VA: 0x4D6466C
	internal bool <GetTailorItemUnlockInfo>b__0(TailorUnlockInfo.UnlockItem i) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass59_0 // TypeDefIndex: 27275
{

	// Fields
	public uint unlockID; // 0x10

	// Methods

	// RVA: 0x4D64690 Offset: 0x4D64690 VA: 0x4D64690
	public void .ctor() { }

	// RVA: 0x4D64698 Offset: 0x4D64698 VA: 0x4D64698
	internal bool <GetTailorItemUnlockDesc>b__0(TailorUnlockDesc i) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass64_0 // TypeDefIndex: 27276
{

	// Fields
	public UIModelTailor <>4__this; // 0x10
	public UIModelTailor.UpdateInfoNotifyArgs args; // 0x18

	// Methods

	// RVA: 0x4D646BC Offset: 0x4D646BC VA: 0x4D646BC
	public void .ctor() { }

	// RVA: 0x4D646C4 Offset: 0x4D646C4 VA: 0x4D646C4
	internal void <RequestTailorUnlockInfo>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass65_0 // TypeDefIndex: 27277
{

	// Fields
	public uint tailorID; // 0x10
	public UIModelTailor <>4__this; // 0x18

	// Methods

	// RVA: 0x4D64B5C Offset: 0x4D64B5C VA: 0x4D64B5C
	public void .ctor() { }

	// RVA: 0x4D64B64 Offset: 0x4D64B64 VA: 0x4D64B64
	internal void <RequestTailorUnlockBuy>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass66_0 // TypeDefIndex: 27278
{

	// Fields
	public UIModelTailor <>4__this; // 0x10
	public bool isAuto; // 0x18

	// Methods

	// RVA: 0x4D64EC0 Offset: 0x4D64EC0 VA: 0x4D64EC0
	public void .ctor() { }

	// RVA: 0x4D64EC8 Offset: 0x4D64EC8 VA: 0x4D64EC8
	internal void <RequsetExchangeTailorUnlockToken>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass71_0 // TypeDefIndex: 27279
{

	// Fields
	public uint unlockIndex; // 0x10

	// Methods

	// RVA: 0x4D652B0 Offset: 0x4D652B0 VA: 0x4D652B0
	public void .ctor() { }

	// RVA: 0x4D652B8 Offset: 0x4D652B8 VA: 0x4D652B8
	internal bool <GetTailorUnlockItem>b__0(TailorUnlockInfo.UnlockItem i) { }
}
