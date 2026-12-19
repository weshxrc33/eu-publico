// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGachaTokenTowerCompletionRewardWndController : UIPopupWindowController // TypeDefIndex: 20806
{

	// Fields
	private const string OPEN_SOUND = "SOUND_UI_POP_COMMON_REWARD";
	private UIGachaTokenTowerCompletionRewardWndView m_View; // 0xF0
	private Action m_CloseAction; // 0xF8
	private List<CommonRewardItemInfo> m_ShowRewardInfoList; // 0x100
	private List<CommonRewardItemInfo> m_RewardInfoList; // 0x108
	public bool m_BlockAllBtnExceptOKBtn; // 0x110
	public bool m_EnableFastEquip; // 0x111
	public bool m_EnableSparkPetRewardEquip; // 0x112
	public int targetPlanIndex; // 0x114
	public uint targetSlot; // 0x118
	public bool m_ReplaceEquippedActiveSkill; // 0x11C
	public bool HippoCrisisForceFastEquip; // 0x11D
	public uint m_GachaId; // 0x120
	public uint m_SelectAvatarID; // 0x124
	public uint m_SelectPetId; // 0x128
	public Dictionary<uint, uint> m_SelectPetSkinDict; // 0x130
	public Dictionary<int, uint> m_EquipedIndexIDToItemIDDict; // 0x138
	public Dictionary<uint, CommonRewardItemInfo> m_SelectedItemIDToInfoDict; // 0x140
	private UIModelLoadout m_ModelLoadout; // 0x148
	private UIModelRandomCollection m_ModelRandomColletion; // 0x150
	private UIModelInventory m_ModelInventory; // 0x158
	private bool m_HasRejectedQuickEquip; // 0x160
	private bool m_HasAvatar; // 0x161
	private HashSet<int> m_DeltaOwnedPetIDSet; // 0x168
	private int ForceCancelCount; // 0x170
	private bool m_EquipFromFastBuild; // 0x174
	private int m_EquippedSuccessNum; // 0x178
	private bool m_HaveShowFailTip; // 0x17C
	private uint m_AutoCloseDC; // 0x180
	private bool m_EnableOKBtnClick; // 0x184
	private bool m_HasABNotReadyItem; // 0x185
	private uint m_EquipAvatar; // 0x188
	private bool m_EquipCloth; // 0x18C
	private List<uint> m_EquipClothList; // 0x190

	// Methods

	// RVA: 0x327EB4C Offset: 0x327EB4C VA: 0x327EB4C
	public static ResourceID GetResourceID() { }

	// RVA: 0x327EBF8 Offset: 0x327EBF8 VA: 0x327EBF8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x327F244 Offset: 0x327F244 VA: 0x327F244 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x327F2B8 Offset: 0x327F2B8 VA: 0x327F2B8
	private void SetCDNBG() { }

	// RVA: 0x327F60C Offset: 0x327F60C VA: 0x327F60C
	public void SetViewData(uint chestID, CompletionExtraRewardClaim claim, Action closeAction) { }

	// RVA: 0x327FCB8 Offset: 0x327FCB8 VA: 0x327FCB8
	private void RefreshRewardItems() { }

	// RVA: 0x327F468 Offset: 0x327F468 VA: 0x327F468
	private void PlayOpenSound() { }

	// RVA: 0x3280110 Offset: 0x3280110 VA: 0x3280110
	private void OnOKBtnClick() { }

	// RVA: 0x328018C Offset: 0x328018C VA: 0x328018C
	private void OnEquipBtnClick() { }

	// RVA: 0x32802C0 Offset: 0x32802C0 VA: 0x32802C0 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3280358 Offset: 0x3280358 VA: 0x3280358 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x327EE94 Offset: 0x327EE94 VA: 0x327EE94
	private void InitFastEquip() { }

	// RVA: 0x327FEA8 Offset: 0x327FEA8 VA: 0x327FEA8
	private void RefreshSelectedRewards(List<CommonRewardItemInfo> rewardInfoList) { }

	// RVA: 0x328134C Offset: 0x328134C VA: 0x328134C
	public bool HasAvatar() { }

	// RVA: 0x32803D4 Offset: 0x32803D4 VA: 0x32803D4
	private void CancelAutoClose() { }

	// RVA: 0x3280240 Offset: 0x3280240 VA: 0x3280240
	private void OnFastEquipClick() { }

	// RVA: 0x32813A4 Offset: 0x32813A4 VA: 0x32813A4
	private bool TryFastEquipSparkPetReward() { }

	// RVA: 0x3284E3C Offset: 0x3284E3C VA: 0x3284E3C
	private void RefreshSparkPetAppearanceRewardPresentation(UIModelSparkPet modelSparkPet, uint itemID) { }

	// RVA: 0x3281718 Offset: 0x3281718 VA: 0x3281718
	private void FastEquipWithNoLimit() { }

	// RVA: 0x3285080 Offset: 0x3285080 VA: 0x3285080
	private List<CommonRewardItemInfo> SortClothesInfoByLinkSetID(ICollection<CommonRewardItemInfo> infoList) { }

	// RVA: 0x3285EEC Offset: 0x3285EEC VA: 0x3285EEC
	private bool CheckItemABReady(CSSharedItemData itemData) { }

	// RVA: 0x3285BC4 Offset: 0x3285BC4 VA: 0x3285BC4
	private void UpdateAvatarClothData(uint itemID) { }

	// RVA: 0x3285AAC Offset: 0x3285AAC VA: 0x3285AAC
	private bool TryCollectRankCallsignEquipIds(uint itemId, ref uint headPicId, ref uint bannerId) { }

	// RVA: 0x3286074 Offset: 0x3286074 VA: 0x3286074
	private void OnBannerEquipResult(UiCollectionBannerUpdateContext ctx) { }

	// RVA: 0x3286104 Offset: 0x3286104 VA: 0x3286104
	private void BannerEquipWithNoLimit(uint itemID, bool data0, bool data2) { }

	// RVA: 0x3286630 Offset: 0x3286630 VA: 0x3286630
	private void OnHeadPicEquipResult(UiCollectionHeadpicUpdateContext ctx) { }

	// RVA: 0x328670C Offset: 0x328670C VA: 0x328670C
	private void OnCommonEquipResult(UiCollectionCommonUpdateContext ctx) { }

	// RVA: 0x3286838 Offset: 0x3286838 VA: 0x3286838
	private void CommonEquipWithNoLimit(List<uint> idList, bool data0, bool data2) { }

	// RVA: 0x3286C38 Offset: 0x3286C38 VA: 0x3286C38
	public void RemoveWeaponSkinsInNewItemCache(IEnumerable<uint> Ids) { }

	// RVA: 0x3287030 Offset: 0x3287030 VA: 0x3287030
	private void OnEmoteEquipResult(UiCollectionEmoteUpdateContext data) { }

	// RVA: 0x32870C0 Offset: 0x32870C0 VA: 0x32870C0
	private void EmoteEquipWithNoLimit(uint emoteId, bool data0, bool data2) { }

	// RVA: 0x3287308 Offset: 0x3287308 VA: 0x3287308
	private void OnClothEquipResult(UiAvatarClothUpdateContext ctx) { }

	// RVA: 0x328746C Offset: 0x328746C VA: 0x328746C
	private void OnAvatarEquipResult(UiAvatarUpdateContext ctx) { }

	// RVA: 0x32863F8 Offset: 0x32863F8 VA: 0x32863F8
	public void OnEquipSuccess(bool isTipShow = true, int selectCount = 0) { }

	// RVA: 0x3285FCC Offset: 0x3285FCC VA: 0x3285FCC
	private void TryCompleteFastEquip(int selectCount, bool isTipShow = false) { }

	// RVA: 0x3284F74 Offset: 0x3284F74 VA: 0x3284F74
	public void OnEquipFail() { }

	// RVA: 0x3287634 Offset: 0x3287634 VA: 0x3287634
	private void ShowResult(bool isTipShow = true) { }

	// RVA: 0x32864F8 Offset: 0x32864F8 VA: 0x32864F8
	private void AutoClose() { }

	[IDTag(1)]
	// RVA: 0x3287834 Offset: 0x3287834 VA: 0x3287834
	private void SetRewardToggleInfo(CommonRewardItemInfo info, Dictionary<uint, uint> toggledWeaponIDs, bool mustGrandPrize = false) { }

	[IDTag(2)]
	// RVA: 0x32878CC Offset: 0x32878CC VA: 0x32878CC
	private void SetRewardToggleInfo(CommonRewardItemInfo info, Dictionary<uint, uint> toggledWeaponIDs, Dictionary<uint, uint> toggledCollectionIDs, bool mustGrandPrize = false) { }

	[IDTag(0)]
	// RVA: 0x3280490 Offset: 0x3280490 VA: 0x3280490
	private void SetRewardToggleInfo(CommonRewardItemInfo info, Dictionary<uint, uint> toggledWeaponIDs, Dictionary<uint, uint> toggledCollectionIDs, Dictionary<byte, uint> toggledClothTypes, bool mustGrandPrize = false) { }

	// RVA: 0x3287978 Offset: 0x3287978 VA: 0x3287978
	private bool TrySetSparkPetRewardToggleInfo(CommonRewardItemInfo info) { }

	// RVA: 0x3284C84 Offset: 0x3284C84 VA: 0x3284C84
	private bool TryGetSparkPetRewardEquipInfo(CommonRewardItemInfo info, out UIGachaTokenTowerCompletionRewardWndController.SparkPetRewardEquipType equipType, out uint equipValue) { }

	[IDTag(1)]
	// RVA: 0x3287C70 Offset: 0x3287C70 VA: 0x3287C70
	private void SetClothToggleInfo(CommonRewardItemInfo info, bool mustGrandPrize = false) { }

	[IDTag(0)]
	// RVA: 0x3280BEC Offset: 0x3280BEC VA: 0x3280BEC
	private void SetClothToggleInfo(CommonRewardItemInfo info, Dictionary<byte, uint> toggledClothTypes, bool mustGrandPrize = false) { }

	// RVA: 0x3280FFC Offset: 0x3280FFC VA: 0x3280FFC
	private void SetPetSkinToggleInfo(CommonRewardItemInfo info, bool mustGrandPrize = false) { }

	// RVA: 0x3287A88 Offset: 0x3287A88 VA: 0x3287A88
	private bool IsItemCanEquip(CommonRewardItemInfo info) { }

	// RVA: 0x328634C Offset: 0x328634C VA: 0x328634C
	private List<uint> GetSelectedItemIDList() { }

	// RVA: 0x3287D00 Offset: 0x3287D00 VA: 0x3287D00
	public void .ctor() { }

	// RVA: 0x3287F58 Offset: 0x3287F58 VA: 0x3287F58
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3287F60 Offset: 0x3287F60 VA: 0x3287F60
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x3287F68 Offset: 0x3287F68 VA: 0x3287F68
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x3287F70 Offset: 0x3287F70 VA: 0x3287F70
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum SparkPetRewardEquipType // TypeDefIndex: 20802
{

	// Fields
	public int value__; // 0x0
	public const UIGachaTokenTowerCompletionRewardWndController.SparkPetRewardEquipType None = 0;
	public const UIGachaTokenTowerCompletionRewardWndController.SparkPetRewardEquipType Color = 1;
	public const UIGachaTokenTowerCompletionRewardWndController.SparkPetRewardEquipType Appearance = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass53_0 // TypeDefIndex: 20803
{

	// Fields
	public CSSharedItemData itemData; // 0x10

	// Methods

	// RVA: 0x3285AA4 Offset: 0x3285AA4 VA: 0x3285AA4
	public void .ctor() { }

	// RVA: 0x3287F78 Offset: 0x3287F78 VA: 0x3287F78
	internal bool <FastEquipWithNoLimit>b__0(PetInfo temp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass53_1 // TypeDefIndex: 20804
{

	// Fields
	public PetSkinData skinData; // 0x10

	// Methods

	// RVA: 0x3285EE4 Offset: 0x3285EE4 VA: 0x3285EE4
	public void .ctor() { }

	// RVA: 0x3287FA8 Offset: 0x3287FA8 VA: 0x3287FA8
	internal bool <FastEquipWithNoLimit>b__1(PetInfo temp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass80_0 // TypeDefIndex: 20805
{

	// Fields
	public PetSkinData skinData; // 0x10

	// Methods

	// RVA: 0x3287CF8 Offset: 0x3287CF8 VA: 0x3287CF8
	public void .ctor() { }

	// RVA: 0x3287FD8 Offset: 0x3287FD8 VA: 0x3287FD8
	internal bool <SetPetSkinToggleInfo>b__0(PetInfo temp) { }
}
