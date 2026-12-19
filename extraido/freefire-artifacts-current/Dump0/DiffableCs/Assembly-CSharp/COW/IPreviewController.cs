// Dll : Assembly-CSharp.dll
// Namespace: COW
public interface IPreviewController // TypeDefIndex: 24120
{

	// Methods

	//  Slot: 0
	public abstract void TempHidePreview(bool keepUIContent = false, bool keep3DContent = false);

	//  Slot: 1
	public abstract void RecoverPreview(bool needShowCurrentPreview = true);

	//  Slot: 2
	public abstract void ShowPreviewByID(uint itemID, BaseItemInfo itemInfo, EInventory.AwardType awardType = 1, bool isShowDesc = true, bool isShowOwned = true, FullScreenAnimParams animdata, bool showBundleScrollView = true, bool playAnimation = true, bool showBundleTitle = true, bool needResetAvatarDiretion = false, bool needResetUI = true, bool needRecordeParam = true, uint bundleIDIamIn = 0, bool playLoopIdleSound = false, bool playPetLoopIdleSound = false, bool isHideIPTag = false, bool skipWeaponAnim = false, bool needRefreshUI = true, ECollectionLevel level = 3, Action show3DItemCallback, bool isHideBundleTips = false, bool needAddLobbyCloth = false, bool needWeaponAutoChange = true, bool isShowTailorUpgradeLevel = true, uint clothesSetID = 0);

	//  Slot: 3
	public abstract void ShowAvatar(uint avatarID, List<uint> clothList, uint weaponID = 0, bool needShowAnim = true, bool needOptionalDownload = false, bool clearUI = true, List<uint> checkOptionalIds, bool needCheckClothEffectUnlock = true, uint clothEffectItemID = 0, HashSet<uint> unlockClothEffectItemIds, bool isForceShowDefaultSkin = false, bool needRefreshUI = true, bool needAddLobbyCloth = false, bool needKeepHairWhenSameAvatarId = false, uint selectedClothID = 0, PreviewBackpackParams backpackParams, Nullable<uint> skinColor, ulong accountID = 0);

	//  Slot: 4
	public abstract void RefreshPreviewDesc(uint itemID);

	//  Slot: 5
	public abstract bool IsPreviewOpen();

	//  Slot: 6
	public abstract UIMaleAvatar GetCreateAvatar();

	//  Slot: 7
	public abstract void ClearCache(bool clearall = false, bool clearPreviewAvatar = true, bool clearPreviewCacheAvatar = false, bool clearDesc = false);

	//  Slot: 8
	public abstract void CreateDoublePreviewAvatar(PlayDoubleAvatarAnimParams param, Vector3 avatar1Pos, Vector3 avatar2Pos, bool needCheckClothEffectUnlock);

	//  Slot: 9
	public abstract bool IsAutoCalculatePreviewPanelSize();

	//  Slot: 10
	public abstract UIFrontEndPreviewCommonController GetFrontEndPreviewCommonController();

	//  Slot: 11
	public abstract UIFrontEndPreviewController GetFrontEndPreviewUIController();

	//  Slot: 12
	public abstract bool IsDelayPreviewFinished();

	//  Slot: 13
	public abstract void RefreshPreviewUIOnly(uint id, BaseItemInfo itemInfo, EInventory.AwardType award_type = 1, bool isShowDescription = true, bool isShowOwned = true, bool showBundleScrollView = true, bool showBundleTitle = true, bool needResetUI = true, bool isHideIPTag = false, bool isShowDownloadUI = false, ECollectionLevel level = 3);

	//  Slot: 14
	public abstract bool StopRefreshCurPreview();
}
