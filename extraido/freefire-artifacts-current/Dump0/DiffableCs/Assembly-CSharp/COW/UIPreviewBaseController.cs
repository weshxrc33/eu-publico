// Dll : Assembly-CSharp.dll
// Namespace: COW
public abstract class UIPreviewBaseController : UIBaseController, IPreviewController // TypeDefIndex: 24128
{

	// Fields
	protected FrontendPreviewType m_PreviewUIType; // 0xAC
	protected FrontEndPreviewConfigData m_FrontEndPreviewData; // 0xB0
	protected UIWidget m_FrontEndPreviewBorder; // 0xB8
	protected FrontEndPreviewComponent m_FrontEndPreviewComponent; // 0xC0

	// Methods

	// RVA: 0x4284070 Offset: 0x4284070 VA: 0x4284070 Slot: 68
	public bool IsDelayPreviewFinished() { }

	//  Slot: 71
	protected abstract UIWidget GetFrontEndPreviewBorder();

	//  Slot: 72
	protected abstract FrontendPreviewType GetPreviewUIType();

	// RVA: 0x42840D0 Offset: 0x42840D0 VA: 0x42840D0 Slot: 73
	public virtual bool IsAutoCalculatePreviewPanelSize() { }

	// RVA: 0x428412C Offset: 0x428412C VA: 0x428412C Slot: 74
	protected virtual FrontEndPreviewComponent GetFrontEndPreviewComponent() { }

	// RVA: 0x42841C0 Offset: 0x42841C0 VA: 0x42841C0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x428421C Offset: 0x428421C VA: 0x428421C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x4284294 Offset: 0x4284294 VA: 0x4284294 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x4284418 Offset: 0x4284418 VA: 0x4284418 Slot: 75
	protected virtual FrontEndPreviewConfigData GetFrontEndPreviewData() { }

	// RVA: 0x4284514 Offset: 0x4284514 VA: 0x4284514 Slot: 76
	protected virtual void OpenPreview() { }

	// RVA: 0x42847C8 Offset: 0x42847C8 VA: 0x42847C8 Slot: 77
	protected virtual void ChangePreviewUIType(FrontendPreviewType type) { }

	// RVA: 0x4284928 Offset: 0x4284928 VA: 0x4284928 Slot: 78
	protected virtual void OnChangePreviewUIType() { }

	// RVA: 0x4284984 Offset: 0x4284984 VA: 0x4284984 Slot: 79
	protected virtual void ClosePreview() { }

	// RVA: 0x4284A3C Offset: 0x4284A3C VA: 0x4284A3C Slot: 56
	public void TempHidePreview(bool keepUIContent = false, bool keep3DContent = false) { }

	// RVA: 0x4284AEC Offset: 0x4284AEC VA: 0x4284AEC Slot: 80
	protected virtual void OnTempHidePreview() { }

	// RVA: 0x4284B40 Offset: 0x4284B40 VA: 0x4284B40 Slot: 57
	public void RecoverPreview(bool needShowCurrentPreview = true) { }

	// RVA: 0x4284C00 Offset: 0x4284C00 VA: 0x4284C00 Slot: 81
	protected virtual void OnRecoverPreview() { }

	// RVA: 0x4284C54 Offset: 0x4284C54 VA: 0x4284C54 Slot: 82
	public virtual void ShowPreviewByID(uint itemID, BaseItemInfo itemInfo, EInventory.AwardType awardType = 1, bool isShowDesc = true, bool isShowOwned = true, FullScreenAnimParams animdata, bool showBundleScrollView = true, bool playAnimation = true, bool showBundleTitle = true, bool needResetAvatarDiretion = false, bool needResetUI = true, bool needRecordeParam = true, uint bundleIDIamIn = 0, bool playLoopIdleSound = false, bool playPetLoopIdleSound = false, bool isHideIPTag = false, bool skipWeaponAnim = false, bool needRefreshUI = true, ECollectionLevel level = 3, Action show3DItemCallback, bool isHideBundleTips = false, bool needAddLobbyCloth = false, bool needWeaponAutoChange = false, bool isShowTailorUpgradeLevel = true, uint clothesSetID = 0) { }

	// RVA: 0x4284E8C Offset: 0x4284E8C VA: 0x4284E8C Slot: 69
	public void RefreshPreviewUIOnly(uint id, BaseItemInfo itemInfo, EInventory.AwardType award_type = 1, bool isShowDescription = true, bool isShowOwned = true, bool showBundleScrollView = true, bool showBundleTitle = true, bool needResetUI = true, bool isHideIPTag = false, bool RefreshPreviewUIOnly = false, ECollectionLevel level = 3) { }

	// RVA: 0x4284FC8 Offset: 0x4284FC8 VA: 0x4284FC8 Slot: 83
	public virtual void ShowAvatar(uint avatarID, List<uint> clothList, uint weaponID = 0, bool needShowAnim = true, bool needOptionalDownload = false, bool clearUI = true, List<uint> checkOptionalIds, bool needCheckClothEffectUnlock = true, uint clothEffectItemID = 0, HashSet<uint> unlockClothEffectItemIds, bool isForceShowDefaultSkin = false, bool needRefreshUI = true, bool needAddLobbyCloth = false, bool needKeepHairWhenSameAvatarId = false, uint selectedClothID = 0, PreviewBackpackParams backpackParams, Nullable<uint> skinColor, ulong accountID = 0) { }

	// RVA: 0x4285144 Offset: 0x4285144 VA: 0x4285144 Slot: 84
	public virtual void RefreshPreviewDesc(uint itemID) { }

	// RVA: 0x4285280 Offset: 0x4285280 VA: 0x4285280 Slot: 85
	protected virtual void SetPreviewBorder(UIWidget previewBorder) { }

	// RVA: 0x42852FC Offset: 0x42852FC VA: 0x42852FC Slot: 86
	protected virtual void SetAvatarParams(Vector3 scale, Vector3 pos, FrontEndPreviewComponent.AvatarType type, Vector4 boostparams, Vector4 boostparamsbelow, bool playPose = true, bool needStopEffect = true, Vector3 roation, bool createCacheAvatarNeedPlaySpecialAnim = true) { }

	// RVA: 0x4285548 Offset: 0x4285548 VA: 0x4285548 Slot: 62
	public UIMaleAvatar GetCreateAvatar() { }

	// RVA: 0x42855B4 Offset: 0x42855B4 VA: 0x42855B4 Slot: 87
	public virtual UIFrontEndPreviewCommonController GetFrontEndPreviewCommonController() { }

	// RVA: 0x4285714 Offset: 0x4285714 VA: 0x4285714 Slot: 88
	public virtual UIFrontEndPreviewController GetFrontEndPreviewUIController() { }

	// RVA: 0x4284768 Offset: 0x4284768 VA: 0x4284768 Slot: 61
	public bool IsPreviewOpen() { }

	// RVA: 0x4285844 Offset: 0x4285844 VA: 0x4285844 Slot: 63
	public void ClearCache(bool clearall = false, bool clearPreviewAvatar = true, bool clearPreviewCacheAvatar = false, bool clearDesc = false) { }

	// RVA: 0x42858F4 Offset: 0x42858F4 VA: 0x42858F4 Slot: 64
	public void CreateDoublePreviewAvatar(PlayDoubleAvatarAnimParams param, Vector3 avatar1Pos, Vector3 avatar2Pos, bool needCheckClothEffectUnlock) { }

	// RVA: 0x4285B00 Offset: 0x4285B00 VA: 0x4285B00 Slot: 89
	public virtual bool StopRefreshCurPreview() { }

	// RVA: 0x4285B5C Offset: 0x4285B5C VA: 0x4285B5C
	protected void .ctor() { }

	// RVA: 0x4285BE4 Offset: 0x4285BE4 VA: 0x4285BE4
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x4285BEC Offset: 0x4285BEC VA: 0x4285BEC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x4285BF4 Offset: 0x4285BF4 VA: 0x4285BF4
	public void <>iFixBaseProxy_OnUIOpen() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass32_0 // TypeDefIndex: 24127
{

	// Fields
	public UIPreviewBaseController <>4__this; // 0x10
	public Vector3 avatar1Pos; // 0x18
	public Vector3 avatar2Pos; // 0x24

	// Methods

	// RVA: 0x4285AF8 Offset: 0x4285AF8 VA: 0x4285AF8
	public void .ctor() { }

	// RVA: 0x4285BFC Offset: 0x4285BFC VA: 0x4285BFC
	internal void <CreateDoublePreviewAvatar>b__0() { }
}
