// Dll : Assembly-CSharp.dll
// Namespace: COW
public abstract class UIPreviewNavigationController : UINavigationController, IPreviewController // TypeDefIndex: 24125
{

	// Fields
	protected bool m_FirstEnterFlag; // 0x124
	protected bool m_IsHideByPreviewPop; // 0x125
	protected FrontendPreviewType m_PreviewUIType; // 0x128
	protected FrontEndPreviewConfigData m_FrontEndPreviewData; // 0x130
	protected UIWidget m_FrontEndPreviewBorder; // 0x138
	protected FrontEndPreviewComponent m_FrontEndPreviewComponent; // 0x140
	private uint m_DelayPreview; // 0x148

	// Methods

	// RVA: 0x42807AC Offset: 0x42807AC VA: 0x42807AC Slot: 89
	public bool IsDelayPreviewFinished() { }

	//  Slot: 92
	protected abstract UIWidget GetFrontEndPreviewBorder();

	//  Slot: 93
	protected abstract FrontendPreviewType GetPreviewUIType();

	// RVA: 0x428080C Offset: 0x428080C VA: 0x428080C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x42808D4 Offset: 0x42808D4 VA: 0x42808D4 Slot: 94
	public virtual bool IsAutoCalculatePreviewPanelSize() { }

	// RVA: 0x4280930 Offset: 0x4280930 VA: 0x4280930 Slot: 95
	public virtual bool TryAdjustPreviewCameraFov(Camera camera) { }

	// RVA: 0x428098C Offset: 0x428098C VA: 0x428098C Slot: 96
	protected virtual bool NeedRecoverPreviewOnNavigationShowed() { }

	// RVA: 0x42809E4 Offset: 0x42809E4 VA: 0x42809E4 Slot: 97
	protected virtual bool NeedUseFrontEndPreviewComponent() { }

	// RVA: 0x4280A3C Offset: 0x4280A3C VA: 0x4280A3C Slot: 98
	protected virtual FrontEndPreviewConfigData GetFrontEndPreviewData() { }

	// RVA: 0x4280B38 Offset: 0x4280B38 VA: 0x4280B38 Slot: 99
	protected virtual FrontEndPreviewComponent GetFrontEndPreviewComponent() { }

	// RVA: 0x4280BCC Offset: 0x4280BCC VA: 0x4280BCC Slot: 100
	public virtual UIFrontEndPreviewCommonController GetFrontEndPreviewCommonController() { }

	// RVA: 0x4280D34 Offset: 0x4280D34 VA: 0x4280D34 Slot: 101
	public virtual UIFrontEndPreviewController GetFrontEndPreviewUIController() { }

	// RVA: 0x4280E6C Offset: 0x4280E6C VA: 0x4280E6C Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x4281074 Offset: 0x4281074 VA: 0x4281074
	protected bool IsCorveredByPreviewPopWindow() { }

	// RVA: 0x4281438 Offset: 0x4281438 VA: 0x4281438
	protected bool IsCorveredByTokenTowerRewardPopWindow() { }

	// RVA: 0x4281678 Offset: 0x4281678 VA: 0x4281678
	protected bool IsCoveredByScreenShotPopWindow() { }

	// RVA: 0x4281864 Offset: 0x4281864 VA: 0x4281864 Slot: 58
	public override void OnNavigationClosed() { }

	// RVA: 0x4281A18 Offset: 0x4281A18 VA: 0x4281A18 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x4281A90 Offset: 0x4281A90 VA: 0x4281A90 Slot: 102
	protected virtual void OpenPreview() { }

	// RVA: 0x4281D44 Offset: 0x4281D44 VA: 0x4281D44 Slot: 103
	protected virtual void ChangePreviewUIType(FrontendPreviewType type) { }

	// RVA: 0x4282000 Offset: 0x4282000 VA: 0x4282000
	public void ForceRefreshPreview() { }

	// RVA: 0x4281EFC Offset: 0x4281EFC VA: 0x4281EFC
	private void SyncPreviewHidingByPopWindow() { }

	// RVA: 0x42821A4 Offset: 0x42821A4 VA: 0x42821A4 Slot: 104
	protected virtual void OnChangePreviewUIType() { }

	// RVA: 0x42821F8 Offset: 0x42821F8 VA: 0x42821F8 Slot: 105
	protected virtual void ClosePreview() { }

	// RVA: 0x42818D0 Offset: 0x42818D0 VA: 0x42818D0 Slot: 77
	public void TempHidePreview(bool keepUIContent = false, bool keep3DContent = false) { }

	// RVA: 0x42822F4 Offset: 0x42822F4 VA: 0x42822F4 Slot: 106
	protected virtual void OnTempHidePreview() { }

	// RVA: 0x4281328 Offset: 0x4281328 VA: 0x4281328 Slot: 78
	public void RecoverPreview(bool needShowCurrentPreview = true) { }

	// RVA: 0x4282348 Offset: 0x4282348 VA: 0x4282348 Slot: 107
	protected virtual void OnRecoverPreview() { }

	// RVA: 0x428239C Offset: 0x428239C VA: 0x428239C Slot: 108
	protected virtual bool DelayPreview() { }

	// RVA: 0x42823F0 Offset: 0x42823F0 VA: 0x42823F0 Slot: 109
	protected virtual float DelayPreviewTime() { }

	// RVA: 0x4282448 Offset: 0x4282448 VA: 0x4282448 Slot: 110
	public virtual void ShowPreviewByID(uint itemID, BaseItemInfo itemInfo, EInventory.AwardType awardType = 1, bool isShowDesc = true, bool isShowOwned = true, FullScreenAnimParams animdata, bool showBundleScrollView = true, bool playAnimation = true, bool showBundleTitle = true, bool needResetAvatarDiretion = false, bool needResetUI = true, bool needRecordeParam = true, uint bundleIDIamIn = 0, bool playLoopIdleSound = false, bool playPetLoopIdleSound = false, bool isHideIPTag = false, bool skipWeaponAnim = false, bool needRefreshUI = true, ECollectionLevel level = 3, Action show3DItemCallback, bool isHideBundleTips = false, bool needAddLobbyCloth = false, bool needWeaponAutoChange = false, bool isShowTailorUpgradeLevel = true, uint clothesSetID = 0) { }

	// RVA: 0x4282904 Offset: 0x4282904 VA: 0x4282904 Slot: 90
	public void RefreshPreviewUIOnly(uint id, BaseItemInfo itemInfo, EInventory.AwardType award_type = 1, bool isShowDescription = true, bool isShowOwned = true, bool showBundleScrollView = true, bool showBundleTitle = true, bool needResetUI = true, bool isHideIPTag = false, bool isShowDownloadUI = false, ECollectionLevel level = 3) { }

	// RVA: 0x4282C1C Offset: 0x4282C1C VA: 0x4282C1C Slot: 111
	public virtual void ShowAvatar(uint avatarID, List<uint> clothList, uint weaponID = 0, bool needShowAnim = true, bool needOptionalDownload = false, bool clearUI = true, List<uint> checkOptionalIds, bool needCheckClothEffectUnlock = true, uint clothEffectItemID = 0, HashSet<uint> unlockClothEffectItemIds, bool isForceShowDefaultSkin = false, bool needRefreshUI = true, bool needAddLobbyCloth = false, bool needKeepHairWhenSameAvatarId = false, uint selectedClothID = 0, PreviewBackpackParams backpackParams, Nullable<uint> skinColor, ulong accountID = 0) { }

	// RVA: 0x4282FF4 Offset: 0x4282FF4 VA: 0x4282FF4 Slot: 112
	public virtual void RefreshPreviewDesc(uint itemID) { }

	// RVA: 0x4283130 Offset: 0x4283130 VA: 0x4283130 Slot: 113
	protected virtual void SetPreviewBorder(UIWidget previewBorder) { }

	// RVA: 0x42831AC Offset: 0x42831AC VA: 0x42831AC Slot: 114
	protected virtual void SetAvatarParams(Vector3 scale, Vector3 pos, FrontEndPreviewComponent.AvatarType type, Vector4 boostparams, Vector4 boostparamsbelow, bool playPose = true, bool needStopEffect = true, Vector3 roation, bool createCacheAvatarNeedPlaySpecialAnim = true) { }

	// RVA: 0x4281CE4 Offset: 0x4281CE4 VA: 0x4281CE4 Slot: 82
	public bool IsPreviewOpen() { }

	// RVA: 0x42833F8 Offset: 0x42833F8 VA: 0x42833F8 Slot: 83
	public UIMaleAvatar GetCreateAvatar() { }

	// RVA: 0x428346C Offset: 0x428346C VA: 0x428346C Slot: 84
	public void ClearCache(bool clearall = false, bool clearPreviewAvatar = true, bool clearPreviewCacheAvatar = false, bool clearDesc = false) { }

	// RVA: 0x4283524 Offset: 0x4283524 VA: 0x4283524 Slot: 85
	public void CreateDoublePreviewAvatar(PlayDoubleAvatarAnimParams param, Vector3 avatar1Pos, Vector3 avatar2Pos, bool needCheckClothEffectUnlock) { }

	// RVA: 0x4283730 Offset: 0x4283730 VA: 0x4283730 Slot: 115
	protected virtual void SetBgByCameraType(int value, int value1) { }

	// RVA: 0x42837A0 Offset: 0x42837A0 VA: 0x42837A0 Slot: 60
	protected override void OnPopupWindowListChange() { }

	// RVA: 0x428388C Offset: 0x428388C VA: 0x428388C Slot: 116
	protected virtual bool RecoverPreviewNeedSkipAnim() { }

	// RVA: 0x42838E0 Offset: 0x42838E0 VA: 0x42838E0 Slot: 117
	protected virtual bool RecoverPreviewNeedSkipKillNotify() { }

	// RVA: 0x4283934 Offset: 0x4283934 VA: 0x4283934 Slot: 118
	public virtual bool StopRefreshCurPreview() { }

	// RVA: 0x4283990 Offset: 0x4283990 VA: 0x4283990
	protected void .ctor() { }

	// RVA: 0x4283A28 Offset: 0x4283A28 VA: 0x4283A28
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x4283A30 Offset: 0x4283A30 VA: 0x4283A30
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x4283A38 Offset: 0x4283A38 VA: 0x4283A38
	public void <>iFixBaseProxy_OnNavigationClosed() { }

	// RVA: 0x4283A40 Offset: 0x4283A40 VA: 0x4283A40
	public void <>iFixBaseProxy_OnPopupWindowListChange() { }

	// RVA: 0x4283A48 Offset: 0x4283A48 VA: 0x4283A48
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass37_0 // TypeDefIndex: 24121
{

	// Fields
	public UIPreviewNavigationController <>4__this; // 0x10
	public uint itemID; // 0x18
	public BaseItemInfo itemInfo; // 0x20
	public EInventory.AwardType awardType; // 0x28
	public bool isShowDesc; // 0x2C
	public bool isShowOwned; // 0x2D
	public FullScreenAnimParams animdata; // 0x30
	public bool showBundleScrollView; // 0x38
	public bool playAnimation; // 0x39
	public bool showBundleTitle; // 0x3A
	public bool needResetAvatarDiretion; // 0x3B
	public bool needResetUI; // 0x3C
	public bool needRecordeParam; // 0x3D
	public uint bundleIDIamIn; // 0x40
	public bool playLoopIdleSound; // 0x44
	public bool playPetLoopIdleSound; // 0x45
	public bool isHideIPTag; // 0x46
	public bool skipWeaponAnim; // 0x47
	public bool needRefreshUI; // 0x48
	public ECollectionLevel level; // 0x4C
	public Action show3DItemCallback; // 0x50
	public bool isHideBundleTips; // 0x58
	public bool needAddLobbyCloth; // 0x59
	public bool needWeaponAutoChange; // 0x5A
	public bool isShowTailorUpgradeLevel; // 0x5B
	public uint clothesSetID; // 0x5C

	// Methods

	// RVA: 0x42828FC Offset: 0x42828FC VA: 0x42828FC
	public void .ctor() { }

	// RVA: 0x4283A50 Offset: 0x4283A50 VA: 0x4283A50
	internal void <ShowPreviewByID>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass38_0 // TypeDefIndex: 24122
{

	// Fields
	public UIPreviewNavigationController <>4__this; // 0x10
	public uint id; // 0x18
	public BaseItemInfo itemInfo; // 0x20
	public EInventory.AwardType award_type; // 0x28
	public bool isShowDescription; // 0x2C
	public bool isShowOwned; // 0x2D
	public bool showBundleScrollView; // 0x2E
	public bool showBundleTitle; // 0x2F
	public bool needResetUI; // 0x30
	public bool isHideIPTag; // 0x31
	public bool isShowDownloadUI; // 0x32
	public ECollectionLevel level; // 0x34

	// Methods

	// RVA: 0x4282C14 Offset: 0x4282C14 VA: 0x4282C14
	public void .ctor() { }

	// RVA: 0x4283B8C Offset: 0x4283B8C VA: 0x4283B8C
	internal void <RefreshPreviewUIOnly>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass39_0 // TypeDefIndex: 24123
{

	// Fields
	public UIPreviewNavigationController <>4__this; // 0x10
	public uint avatarID; // 0x18
	public List<uint> clothList; // 0x20
	public bool needShowAnim; // 0x28
	public uint weaponID; // 0x2C
	public bool needOptionalDownload; // 0x30
	public bool clearUI; // 0x31
	public List<uint> checkOptionalIds; // 0x38
	public bool needCheckClothEffectUnlock; // 0x40
	public uint clothEffectItemID; // 0x44
	public HashSet<uint> unlockClothEffectItemIds; // 0x48
	public bool isForceShowDefaultSkin; // 0x50
	public bool needRefreshUI; // 0x51
	public bool needAddLobbyCloth; // 0x52
	public bool needKeepHairWhenSameAvatarId; // 0x53
	public uint selectedClothID; // 0x54
	public PreviewBackpackParams backpackParams; // 0x58
	public Nullable<uint> skinColor; // 0x60
	public ulong accountID; // 0x68

	// Methods

	// RVA: 0x4282FEC Offset: 0x4282FEC VA: 0x4282FEC
	public void .ctor() { }

	// RVA: 0x4283C18 Offset: 0x4283C18 VA: 0x4283C18
	internal void <ShowAvatar>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass46_0 // TypeDefIndex: 24124
{

	// Fields
	public UIPreviewNavigationController <>4__this; // 0x10
	public Vector3 avatar1Pos; // 0x18
	public Vector3 avatar2Pos; // 0x24

	// Methods

	// RVA: 0x4283728 Offset: 0x4283728 VA: 0x4283728
	public void .ctor() { }

	// RVA: 0x4283D30 Offset: 0x4283D30 VA: 0x4283D30
	internal void <CreateDoublePreviewAvatar>b__0() { }
}
