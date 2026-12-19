// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UINB2RESYSCollectionController : UINavigationController, IUIModelDataChangeObserver // TypeDefIndex: 15059
{

	// Fields
	private UINB2RESYSCollectionView m_View; // 0x128
	private UIModelNB2RESYSCollection m_ModelNB2RESYSCollection; // 0x130
	private UIModelActivity m_ModelActivity; // 0x138
	private UIModelWishList m_ModelWishList; // 0x140
	private UIModelOptionalDownload m_ModelOptionalDownload; // 0x148
	private bool m_InitInfo; // 0x150
	private bool m_InitSetting; // 0x151
	private List<UINB2RESYSCollectionController.CollectionPartnerGo> m_ListPartnerGo; // 0x158
	private List<UINB2RESYSCollectionController.CollectionProgressNodeGo> m_ListProgressNodeGo; // 0x160
	private List<UIWidget> m_ProgressSegments; // 0x168
	private BaseItemInfo m_BigAwardItemInfo; // 0x170
	private UIStandardItemMAXBController m_ItemMAXBCtrl; // 0x178
	private BaseItemInfo m_SmallAwardItemInfo; // 0x180
	private UIStandardItemMiniController m_SmallAwardCtrl; // 0x188
	private uint m_CurrentPreviewItemID; // 0x190
	private int m_CurrentOwnerCount; // 0x194
	private bool m_EffectAsync; // 0x198
	private uint m_EffectDelayKey; // 0x19C
	private uint m_AnimationDelayKey; // 0x1A0
	private bool m_AnimationComplete; // 0x1A4
	private const float TRAILING_DURATION = 0.4;
	private const float SHARE_OFFSET = 30;
	private const string GOPOS_SPRITE_NAME_NORMAL = "UI_Store_Lottery";
	private const string GOPOS_SPRITE_NAME_SPECIAL = "UI_Icon_Store";
	private List<UIModelNB2RESYSCollection.EffectBaseGo> m_listEffectGos; // 0x1A8
	private UIFrontEndPreviewItemDescController m_ItemDescCtrl; // 0x1B0
	private uint m_ShareStatus; // 0x1B8
	private bool m_HasClickedPlayBtn; // 0x1BC
	private bool m_NeverPrepared; // 0x1BD
	private bool isPrepared; // 0x1BE
	private string m_CurrentItemName; // 0x1C0
	private ItemStateInWishList m_WishListNodeState; // 0x1C8
	private UINewDownloadInfoController m_Downloader; // 0x1D0
	private uint m_DelayAutoSwitchShowTip; // 0x1D8
	private bool m_IsAutoSwitchShowTip; // 0x1DC

	// Methods

	// RVA: 0x1828024 Offset: 0x1828024 VA: 0x1828024
	public static ResourceID GetResourceID() { }

	// RVA: 0x18280D0 Offset: 0x18280D0 VA: 0x18280D0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x18289D0 Offset: 0x18289D0 VA: 0x18289D0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1828D98 Offset: 0x1828D98 VA: 0x1828D98
	private void Update() { }

	// RVA: 0x18287FC Offset: 0x18287FC VA: 0x18287FC
	private void InitView() { }

	// RVA: 0x1828EF0 Offset: 0x1828EF0 VA: 0x1828EF0
	private void InitPartnerView() { }

	// RVA: 0x1829B80 Offset: 0x1829B80 VA: 0x1829B80
	private int GetCurrentShowOwnerCount() { }

	// RVA: 0x1829CC8 Offset: 0x1829CC8 VA: 0x1829CC8
	private void InitProgressView() { }

	// RVA: 0x182A928 Offset: 0x182A928 VA: 0x182A928
	private void InitSmallAward() { }

	// RVA: 0x182B188 Offset: 0x182B188 VA: 0x182B188
	private void RefreshSmallAwardState() { }

	// RVA: 0x182B324 Offset: 0x182B324 VA: 0x182B324
	private void OnClickSmallAwardBtn() { }

	// RVA: 0x182A484 Offset: 0x182A484 VA: 0x182A484
	private void InitProgressSegments(int progressPointCount) { }

	// RVA: 0x182B480 Offset: 0x182B480 VA: 0x182B480
	private void RefreshProgressSegments() { }

	// RVA: 0x182A38C Offset: 0x182A38C VA: 0x182A38C
	private void RefreshBigAwardClaimedDate() { }

	// RVA: 0x182AD84 Offset: 0x182AD84 VA: 0x182AD84
	private void PlayPartnerUnlockAnimation() { }

	// RVA: 0x182C0DC Offset: 0x182C0DC VA: 0x182C0DC
	private void OnPartnerUnlockCallback(UINB2RESYSCollectionController.CollectionPartnerGo go) { }

	// RVA: 0x182B568 Offset: 0x182B568 VA: 0x182B568
	private void RefershProgress() { }

	// RVA: 0x182C5FC Offset: 0x182C5FC VA: 0x182C5FC
	private void RefershEmoteItemCtrl() { }

	// RVA: 0x182C8F4 Offset: 0x182C8F4 VA: 0x182C8F4
	private void OnClickClose() { }

	// RVA: 0x182C9AC Offset: 0x182C9AC VA: 0x182C9AC
	private void OnClickShareBtn() { }

	// RVA: 0x182CB64 Offset: 0x182CB64 VA: 0x182CB64
	private void OnClickItemMaxBtn() { }

	// RVA: 0x182CDF8 Offset: 0x182CDF8 VA: 0x182CDF8
	private void ZoomWithCameraBtn() { }

	// RVA: 0x182CF64 Offset: 0x182CF64 VA: 0x182CF64 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x182DBF8 Offset: 0x182DBF8 VA: 0x182DBF8 Slot: 58
	public override void OnNavigationClosed() { }

	// RVA: 0x182D480 Offset: 0x182D480 VA: 0x182D480
	private void OnAnimationComplete() { }

	// RVA: 0x182E054 Offset: 0x182E054 VA: 0x182E054
	private void PauseVideo() { }

	// RVA: 0x182E19C Offset: 0x182E19C VA: 0x182E19C Slot: 78
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x182E2B0 Offset: 0x182E2B0 VA: 0x182E2B0 Slot: 77
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x182E62C Offset: 0x182E62C VA: 0x182E62C
	private void OnSettingCallback() { }

	// RVA: 0x182D27C Offset: 0x182D27C VA: 0x182D27C
	private void OnInfoCallback() { }

	// RVA: 0x182EF44 Offset: 0x182EF44 VA: 0x182EF44
	private void ShowItemDesc() { }

	// RVA: 0x182F250 Offset: 0x182F250 VA: 0x182F250 Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x182F724 Offset: 0x182F724 VA: 0x182F724 Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x182FCA4 Offset: 0x182FCA4 VA: 0x182FCA4 Slot: 50
	public override void OnShare(bool success, int platform) { }

	// RVA: 0x182FE18 Offset: 0x182FE18 VA: 0x182FE18 Slot: 52
	public override void OnCopyShareLink(bool success) { }

	// RVA: 0x182FE90 Offset: 0x182FE90 VA: 0x182FE90 Slot: 51
	public override void OnSaveSharePhoto(bool success) { }

	// RVA: 0x182FD34 Offset: 0x182FD34 VA: 0x182FD34
	private void SendShareLog(uint platform, bool success) { }

	// RVA: 0x1828CDC Offset: 0x1828CDC VA: 0x1828CDC
	private void DestroyVideo() { }

	// RVA: 0x182FB68 Offset: 0x182FB68 VA: 0x182FB68
	private bool ShowStartPlayBtn() { }

	// RVA: 0x182FF08 Offset: 0x182FF08 VA: 0x182FF08
	private void PrepareOnVideoDownloaded() { }

	// RVA: 0x1830380 Offset: 0x1830380 VA: 0x1830380
	private void OnStartPlayBtnClick() { }

	// RVA: 0x182FFE4 Offset: 0x182FFE4 VA: 0x182FFE4
	private void _PrepareVideo_Internal() { }

	// RVA: 0x183071C Offset: 0x183071C VA: 0x183071C
	private void OnVideoPrepareCallback() { }

	// RVA: 0x1830460 Offset: 0x1830460 VA: 0x1830460
	private void SetTextureSize() { }

	// RVA: 0x18308BC Offset: 0x18308BC VA: 0x18308BC Slot: 60
	protected override void OnPopupWindowListChange() { }

	// RVA: 0x182E808 Offset: 0x182E808 VA: 0x182E808
	private void InitWishList() { }

	// RVA: 0x1830A74 Offset: 0x1830A74 VA: 0x1830A74
	public void OnWishListBtnClick() { }

	// RVA: 0x182EBA4 Offset: 0x182EBA4 VA: 0x182EBA4
	private void OnWishListNum(IEnumerable<uint> ids) { }

	// RVA: 0x182FC28 Offset: 0x182FC28 VA: 0x182FC28
	private bool IsVideoDownloaded() { }

	// RVA: 0x182D4E0 Offset: 0x182D4E0 VA: 0x182D4E0
	private void RefreshVideoDownloader() { }

	// RVA: 0x183110C Offset: 0x183110C VA: 0x183110C
	private void ClickDownloader(List<ResourceID> needDownloadResList) { }

	// RVA: 0x182DB98 Offset: 0x182DB98 VA: 0x182DB98
	private void StartAutoSwitchShowTip() { }

	// RVA: 0x18312E4 Offset: 0x18312E4 VA: 0x18312E4
	private void AutoSwitchShowTip() { }

	// RVA: 0x182E0E8 Offset: 0x182E0E8 VA: 0x182E0E8
	private void CancelAutoSwitchShowTip() { }

	// RVA: 0x183142C Offset: 0x183142C VA: 0x183142C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x18314EC Offset: 0x18314EC VA: 0x18314EC
	private void <PlayPartnerUnlockAnimation>b__40_0() { }

	[CompilerGenerated]
	// RVA: 0x18314F4 Offset: 0x18314F4 VA: 0x18314F4
	private void <OnNavigationShowed>b__48_0() { }

	// RVA: 0x1831558 Offset: 0x1831558 VA: 0x1831558
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1831560 Offset: 0x1831560 VA: 0x1831560
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x1831568 Offset: 0x1831568 VA: 0x1831568
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x1831570 Offset: 0x1831570 VA: 0x1831570
	public void <>iFixBaseProxy_OnNavigationClosed() { }

	// RVA: 0x1831578 Offset: 0x1831578 VA: 0x1831578
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x1831580 Offset: 0x1831580 VA: 0x1831580
	public void <>iFixBaseProxy_AfterScreenshot() { }

	// RVA: 0x1831588 Offset: 0x1831588 VA: 0x1831588
	public void <>iFixBaseProxy_OnShare(bool P0, int P1) { }

	// RVA: 0x1831590 Offset: 0x1831590 VA: 0x1831590
	public void <>iFixBaseProxy_OnCopyShareLink(bool P0) { }

	// RVA: 0x1831598 Offset: 0x1831598 VA: 0x1831598
	public void <>iFixBaseProxy_OnSaveSharePhoto(bool P0) { }

	// RVA: 0x18315A0 Offset: 0x18315A0 VA: 0x18315A0
	public void <>iFixBaseProxy_OnPopupWindowListChange() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum ShareStatus // TypeDefIndex: 15054
{

	// Fields
	public int value__; // 0x0
	public const UINB2RESYSCollectionController.ShareStatus Sharing = 1;
	public const UINB2RESYSCollectionController.ShareStatus Submit = 2;
	public const UINB2RESYSCollectionController.ShareStatus Receive = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class CollectionPartnerGo // TypeDefIndex: 15056
{

	// Fields
	private Transform transform; // 0x10
	private GameObject m_LockGo; // 0x18
	private GameObject m_UnlockGo; // 0x20
	private UIButton m_CollectionBtn; // 0x28
	private GameObject m_GoposGo; // 0x30
	private UILabel m_GoposDescLabel; // 0x38
	private UISprite m_GoPosSprite; // 0x40
	private GameObject m_ExpireGo; // 0x48
	private GameObject m_LocalNtfGo; // 0x50
	private UILabel m_NtfTimeLabel; // 0x58
	private UIButton m_GoposBtn; // 0x60
	private UIButton m_ReserveBtn; // 0x68
	private UIButton m_ReservedBtn; // 0x70
	private GameObject m_OwnerGo; // 0x78
	private Transform m_TrailStart; // 0x80
	private GameObject m_SpecialGoposGo; // 0x88
	private UILabel m_SpecialGoposDescLabel; // 0x90
	private UIButton m_SpecialGoposBtn; // 0x98
	private UIModelNB2RESYSCollection.CollectionPartnerData m_Data; // 0xA0
	private UIModelNB2RESYSCollection m_ModelNB2RESYSCollection; // 0xA8
	private Animation m_Animation; // 0xB0
	private uint m_AnimationDelayKey; // 0xB8

	// Properties
	public Transform TrailStart { get; }
	public UIModelNB2RESYSCollection.CollectionPartnerData PartnerData { get; }
	public Vector3 position { get; }

	// Methods

	// RVA: 0x182C564 Offset: 0x182C564 VA: 0x182C564
	public Transform get_TrailStart() { }

	// RVA: 0x182BDC8 Offset: 0x182BDC8 VA: 0x182BDC8
	public UIModelNB2RESYSCollection.CollectionPartnerData get_PartnerData() { }

	// RVA: 0x18315A8 Offset: 0x18315A8 VA: 0x18315A8
	public Vector3 get_position() { }

	// RVA: 0x18296D0 Offset: 0x18296D0 VA: 0x18296D0
	public void .ctor(UINB2RESYSCollectionPartnerView view) { }

	// RVA: 0x1829B0C Offset: 0x1829B0C VA: 0x1829B0C
	public void Init(UIModelNB2RESYSCollection.CollectionPartnerData data) { }

	// RVA: 0x1828BE8 Offset: 0x1828BE8 VA: 0x1828BE8
	public void Clear() { }

	// RVA: 0x18316BC Offset: 0x18316BC VA: 0x18316BC
	private static bool UseSpecialGopos(uint challengerID) { }

	// RVA: 0x183171C Offset: 0x183171C VA: 0x183171C
	private void SetLockState(bool isLock) { }

	// RVA: 0x182B91C Offset: 0x182B91C VA: 0x182B91C
	public void Refersh(bool result) { }

	// RVA: 0x182BE20 Offset: 0x182BE20 VA: 0x182BE20
	public float PlayUnlockAnimation(Action<UINB2RESYSCollectionController.CollectionPartnerGo> callback) { }

	// RVA: 0x1831608 Offset: 0x1831608 VA: 0x1831608
	private void HideAllBtn() { }

	// RVA: 0x182F5C0 Offset: 0x182F5C0 VA: 0x182F5C0
	public void OnBeforeScreenshot() { }

	// RVA: 0x182FB0C Offset: 0x182FB0C VA: 0x182FB0C
	public void OnAfterScreenshot() { }

	// RVA: 0x18318CC Offset: 0x18318CC VA: 0x18318CC
	private void ShowPreview() { }

	// RVA: 0x1831B08 Offset: 0x1831B08 VA: 0x1831B08
	private void OnClickGoposBtn() { }

	// RVA: 0x1831CFC Offset: 0x1831CFC VA: 0x1831CFC
	private void OnClickReserveBtn() { }

	// RVA: 0x1831F78 Offset: 0x1831F78 VA: 0x1831F78
	private void OnClickReservedBtn() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass34_0 // TypeDefIndex: 15055
{

	// Fields
	public Action<UINB2RESYSCollectionController.CollectionPartnerGo> callback; // 0x10
	public UINB2RESYSCollectionController.CollectionPartnerGo <>4__this; // 0x18

	// Methods

	// RVA: 0x18320D0 Offset: 0x18320D0 VA: 0x18320D0
	public void .ctor() { }

	// RVA: 0x18320D8 Offset: 0x18320D8 VA: 0x18320D8
	internal void <PlayUnlockAnimation>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class CollectionProgressNodeGo // TypeDefIndex: 15057
{

	// Fields
	private GameObject m_LockGo; // 0x10
	private GameObject m_UnlockGo; // 0x18
	private UILabel m_LockProgressLabel; // 0x20
	private UILabel m_UnlockProgressLabel; // 0x28
	private GameObject gameObject; // 0x30
	[CompilerGenerated]
	private Transform <transform>k__BackingField; // 0x38
	public int index; // 0x40

	// Properties
	public Transform transform { get; set; }
	public Vector3 position { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x18320F8 Offset: 0x18320F8 VA: 0x18320F8
	public Transform get_transform() { }

	[CompilerGenerated]
	// RVA: 0x1832100 Offset: 0x1832100 VA: 0x1832100
	private void set_transform(Transform value) { }

	// RVA: 0x1832108 Offset: 0x1832108 VA: 0x1832108
	public Vector3 get_position() { }

	// RVA: 0x1832168 Offset: 0x1832168 VA: 0x1832168
	public void .ctor(int index, GameObject go) { }

	// RVA: 0x1832338 Offset: 0x1832338 VA: 0x1832338
	public void SetLocalPosition(Vector3 localPosition) { }

	// RVA: 0x18323D4 Offset: 0x18323D4 VA: 0x18323D4
	public void Refersh(int owner_count) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass85_0 // TypeDefIndex: 15058
{

	// Fields
	public UINB2RESYSCollectionController <>4__this; // 0x10
	public List<ResourceID> needDownloadResList; // 0x18

	// Methods

	// RVA: 0x1832490 Offset: 0x1832490 VA: 0x1832490
	public void .ctor() { }

	// RVA: 0x1832498 Offset: 0x1832498 VA: 0x1832498
	internal void <RefreshVideoDownloader>b__0() { }
}
