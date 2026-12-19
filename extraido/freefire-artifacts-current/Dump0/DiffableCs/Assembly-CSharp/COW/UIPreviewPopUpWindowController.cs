// Dll : Assembly-CSharp.dll
// Namespace: COW
public abstract class UIPreviewPopUpWindowController : UIPopupWindowController, IPreviewController // TypeDefIndex: 24130
{

	// Fields
	protected UIWidget m_FrontEndPreviewBorder; // 0xF0
	protected FrontEndPreviewConfigData m_FrontEndPreviewData; // 0xF8
	protected FrontEndPreviewComponent m_FrontEndPreviewComponent; // 0x100
	protected bool m_PreviewWndCovered; // 0x108
	protected FrontendPreviewType m_PreviewUIType; // 0x10C
	private RenderTexture m_BGBlurBackup; // 0x110

	// Methods

	// RVA: 0x4285C34 Offset: 0x4285C34 VA: 0x4285C34 Slot: 90
	public bool IsDelayPreviewFinished() { }

	//  Slot: 93
	protected abstract FrontendPreviewType GetPreviewUIType();

	//  Slot: 94
	protected abstract UIWidget GetFrontEndPreviewBorder();

	// RVA: 0x4285C94 Offset: 0x4285C94 VA: 0x4285C94 Slot: 95
	public virtual bool IsAutoCalculatePreviewPanelSize() { }

	// RVA: 0x4285CF0 Offset: 0x4285CF0 VA: 0x4285CF0 Slot: 96
	protected virtual FrontEndPreviewComponent GetFrontEndPreviewComponent() { }

	// RVA: 0x4285D8C Offset: 0x4285D8C VA: 0x4285D8C Slot: 97
	protected virtual bool NeedForceBGBlur() { }

	// RVA: 0x4285DE8 Offset: 0x4285DE8 VA: 0x4285DE8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x4285E4C Offset: 0x4285E4C VA: 0x4285E4C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x4285ECC Offset: 0x4285ECC VA: 0x4285ECC Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x4285FF0 Offset: 0x4285FF0 VA: 0x4285FF0 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x42861EC Offset: 0x42861EC VA: 0x42861EC Slot: 98
	protected virtual FrontEndPreviewConfigData GetFrontEndPreviewData() { }

	// RVA: 0x42862F0 Offset: 0x42862F0 VA: 0x42862F0 Slot: 99
	protected virtual void OpenPreview() { }

	// RVA: 0x42865BC Offset: 0x42865BC VA: 0x42865BC Slot: 100
	protected virtual void ClosePreview() { }

	// RVA: 0x4286684 Offset: 0x4286684 VA: 0x4286684 Slot: 78
	public void TempHidePreview(bool keepUIContent = false, bool keep3DContent = false) { }

	// RVA: 0x4286734 Offset: 0x4286734 VA: 0x4286734 Slot: 101
	protected virtual void OnTempHidePreview() { }

	// RVA: 0x4286788 Offset: 0x4286788 VA: 0x4286788 Slot: 102
	public virtual void RecoverPreview(bool needShowCurrentPreview = true) { }

	// RVA: 0x4286850 Offset: 0x4286850 VA: 0x4286850 Slot: 103
	protected virtual void OnRecoverPreview() { }

	// RVA: 0x42868AC Offset: 0x42868AC VA: 0x42868AC Slot: 104
	public virtual void ShowPreviewByID(uint itemID, BaseItemInfo itemInfo, EInventory.AwardType awardType = 1, bool isShowDesc = true, bool isShowOwned = true, FullScreenAnimParams animdata, bool showBundleScrollView = true, bool playAnimation = true, bool showBundleTitle = true, bool needResetAvatarDiretion = false, bool needResetUI = true, bool needRecordeParam = true, uint bundleIDIamIn = 0, bool playLoopIdleSound = false, bool playPetLoopIdleSound = false, bool isHideIPTag = false, bool skipWeaponAnim = false, bool needRefreshUI = true, ECollectionLevel level = 3, Action show3DItemCallback, bool isHideBundleTips = false, bool needAddLobbyCloth = false, bool needWeaponAutoChange = false, bool isShowTailorUpgradeLevel = true, uint clothesSetID = 0) { }

	// RVA: 0x4286AE4 Offset: 0x4286AE4 VA: 0x4286AE4 Slot: 91
	public void RefreshPreviewUIOnly(uint id, BaseItemInfo itemInfo, EInventory.AwardType award_type = 1, bool isShowDescription = true, bool isShowOwned = true, bool showBundleScrollView = true, bool showBundleTitle = true, bool needResetUI = true, bool isHideIPTag = false, bool isShowDownloadUI = false, ECollectionLevel level = 3) { }

	// RVA: 0x4286C20 Offset: 0x4286C20 VA: 0x4286C20 Slot: 105
	public virtual void ShowAvatar(uint avatarID, List<uint> clothList, uint weaponID = 0, bool needShowAnim = true, bool needOptionalDownload = false, bool clearUI = true, List<uint> checkOptionalIds, bool needCheckClothEffectUnlock = true, uint clothEffectItemID = 0, HashSet<uint> unlockClothEffectItemIds, bool isForceShowDefaultSkin = false, bool needRefreshUI = true, bool needAddLobbyCloth = false, bool needKeepHairWhenSameAvatarId = false, uint selectedClothID = 0, PreviewBackpackParams backpackParams, Nullable<uint> skinColor, ulong accountID = 0) { }

	// RVA: 0x4286DA4 Offset: 0x4286DA4 VA: 0x4286DA4 Slot: 106
	public virtual void RefreshPreviewDesc(uint itemID) { }

	// RVA: 0x4286EE0 Offset: 0x4286EE0 VA: 0x4286EE0 Slot: 107
	protected virtual void SetPreviewBorder(UIWidget previewBorder) { }

	// RVA: 0x4286F64 Offset: 0x4286F64 VA: 0x4286F64 Slot: 108
	protected virtual void SetAvatarParams(Vector3 scale, Vector3 pos, FrontEndPreviewComponent.AvatarType type, Vector4 boostparams, Vector4 boostparamsbelow, bool playPose = true, bool needStopEffect = true, Vector3 roation, bool createCacheAvatarNeedPlaySpecialAnim = true) { }

	// RVA: 0x42871B8 Offset: 0x42871B8 VA: 0x42871B8 Slot: 85
	public void ClearCache(bool clearall = false, bool clearPreviewAvatar = true, bool clearPreviewCacheAvatar = false, bool clearDesc = false) { }

	// RVA: 0x4287270 Offset: 0x4287270 VA: 0x4287270 Slot: 86
	public void CreateDoublePreviewAvatar(PlayDoubleAvatarAnimParams param, Vector3 avatar1Pos, Vector3 avatar2Pos, bool needCheckClothEffectUnlock) { }

	// RVA: 0x428747C Offset: 0x428747C VA: 0x428747C Slot: 84
	public UIMaleAvatar GetCreateAvatar() { }

	// RVA: 0x42874F0 Offset: 0x42874F0 VA: 0x42874F0 Slot: 109
	public virtual UIFrontEndPreviewCommonController GetFrontEndPreviewCommonController() { }

	// RVA: 0x4287658 Offset: 0x4287658 VA: 0x4287658 Slot: 110
	public virtual UIFrontEndPreviewController GetFrontEndPreviewUIController() { }

	// RVA: 0x4286554 Offset: 0x4286554 VA: 0x4286554 Slot: 83
	public bool IsPreviewOpen() { }

	// RVA: 0x4287790 Offset: 0x4287790 VA: 0x4287790 Slot: 73
	public override void OnPopupWindowListChange() { }

	// RVA: 0x4287A14 Offset: 0x4287A14 VA: 0x4287A14 Slot: 111
	protected virtual void OnPopupWindowListChanged(bool isShow) { }

	// RVA: 0x4287A78 Offset: 0x4287A78 VA: 0x4287A78 Slot: 75
	public override void OnNavigationBack() { }

	// RVA: 0x4287B18 Offset: 0x4287B18 VA: 0x4287B18 Slot: 76
	public override void OnNavigationClosed() { }

	// RVA: 0x4287B8C Offset: 0x4287B8C VA: 0x4287B8C Slot: 112
	public virtual bool StopRefreshCurPreview() { }

	// RVA: 0x4287BE8 Offset: 0x4287BE8 VA: 0x4287BE8
	protected void .ctor() { }

	// RVA: 0x4287BF0 Offset: 0x4287BF0 VA: 0x4287BF0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x4287BF8 Offset: 0x4287BF8 VA: 0x4287BF8
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x4287C00 Offset: 0x4287C00 VA: 0x4287C00
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x4287C08 Offset: 0x4287C08 VA: 0x4287C08
	public void <>iFixBaseProxy_OnNavigationClosed() { }

	// RVA: 0x4287C10 Offset: 0x4287C10 VA: 0x4287C10
	public void <>iFixBaseProxy_OnNavigationBack() { }

	// RVA: 0x4287C18 Offset: 0x4287C18 VA: 0x4287C18
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x4287C20 Offset: 0x4287C20 VA: 0x4287C20
	public void <>iFixBaseProxy_OnPopupWindowListChange() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass30_0 // TypeDefIndex: 24129
{

	// Fields
	public UIPreviewPopUpWindowController <>4__this; // 0x10
	public Vector3 avatar1Pos; // 0x18
	public Vector3 avatar2Pos; // 0x24

	// Methods

	// RVA: 0x4287474 Offset: 0x4287474 VA: 0x4287474
	public void .ctor() { }

	// RVA: 0x4287C28 Offset: 0x4287C28 VA: 0x4287C28
	internal void <CreateDoublePreviewAvatar>b__0() { }
}
