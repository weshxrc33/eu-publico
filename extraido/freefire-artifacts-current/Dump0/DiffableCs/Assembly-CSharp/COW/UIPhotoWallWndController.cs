// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIPhotoWallWndController : UIPopupWindowController, IEasyList, IUIModelDataChangeObserver // TypeDefIndex: 18224
{

	// Fields
	private const int ItemType_Image = 0;
	private const int ItemType_Sticker = 1;
	private const float CacheDataEpsilon = 0.001;
	private const AdType PhotoWallBGAdType = 247;
	private const AdType PhotoWallFrameBGAdType = 248;
	private UIPhotoWallWndView m_View; // 0xF0
	private UIModelTakePhoto m_Model; // 0xF8
	private PhotoWallLocalData m_LocalData; // 0x100
	private PhotoWallCacheData m_DirtyBaselineCacheData; // 0x108
	private UIPopMenuSmallControler m_FilterPopMenuCtrl; // 0x110
	private List<AlbumPhotoInfo> m_AllAlbumPhotoInfos; // 0x118
	private EPhotoWallFilter m_CurrentFilter; // 0x120
	private int m_NextGlobalDepth; // 0x124
	private List<UIEditableImageController> m_EditableImageDepthList; // 0x128
	private Dictionary<int, AlbumPhotoInfo> m_EditableImagePhotoInfoMap; // 0x130
	private List<UIEditableIconBaseController> m_StickerDepthList; // 0x138
	private Dictionary<uint, List<UIEditableIconBaseController>> m_StickerDict; // 0x140
	private Dictionary<uint, uint> m_StickerNumDict; // 0x148
	private UIImageShareEmojiSelectPopController m_EmojiSelectPopCtrl; // 0x150
	private Coroutine m_RestoreCoroutine; // 0x158
	private GameObject m_DragPreviewGo; // 0x160
	private Coroutine m_SaveCoroutine; // 0x168
	private Coroutine m_PhotoWallGCSUploadCoroutine; // 0x170
	private UnityWebRequest m_PhotoWallGCSUploadRequest; // 0x178
	private bool m_IsStoppingPhotoWallGCSUpload; // 0x180
	private bool m_IsSavingPhotoWall; // 0x181
	private bool m_HasMissingLocalCacheItem; // 0x182
	private bool m_IsAlbumPhotoInfosReady; // 0x183
	private bool m_HasRestoredEditPanelData; // 0x184
	private int m_RestoreVersion; // 0x188
	private const string FilterLocKeyAll = "T_54_TT_PHOTOWALL_ALBUM_ALL";
	private const string FilterLocKeyOriginal = "T_54_TT_PHOTOWALL_ALBUM_ORIGINAL";
	private const string FilterLocKeyEdited = "T_54_TT_PHOTOWALL_ALBUM_EDITED";

	// Methods

	// RVA: 0x26B17BC Offset: 0x26B17BC VA: 0x26B17BC
	public static ResourceID GetResourceID() { }

	// RVA: 0x26B1870 Offset: 0x26B1870 VA: 0x26B1870 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x26B2B24 Offset: 0x26B2B24 VA: 0x26B2B24 Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x26B206C Offset: 0x26B206C VA: 0x26B206C
	private void InitBackground() { }

	// RVA: 0x26B2E2C Offset: 0x26B2E2C VA: 0x26B2E2C
	private void OnCDNAdProcessed() { }

	// RVA: 0x26B2B84 Offset: 0x26B2B84 VA: 0x26B2B84
	private void TryLoadBackground() { }

	// RVA: 0x26B2D10 Offset: 0x26B2D10 VA: 0x26B2D10
	private void TryLoadFrameBackground() { }

	// RVA: 0x26B2E94 Offset: 0x26B2E94 VA: 0x26B2E94
	private void OnBackgroundLoaded() { }

	// RVA: 0x26B20F0 Offset: 0x26B20F0 VA: 0x26B20F0
	private void InitFilterDropdown() { }

	// RVA: 0x26B3038 Offset: 0x26B3038 VA: 0x26B3038
	private void GenerateFilterMenuData() { }

	// RVA: 0x26B34B8 Offset: 0x26B34B8 VA: 0x26B34B8
	private void OnFilterSelected(object data) { }

	// RVA: 0x26B2F08 Offset: 0x26B2F08 VA: 0x26B2F08
	private string GetFilterDisplayText(EPhotoWallFilter filter) { }

	// RVA: 0x26B3714 Offset: 0x26B3714 VA: 0x26B3714
	private List<AlbumPhotoInfo> FilterAlbumPhotos() { }

	// RVA: 0x26B3634 Offset: 0x26B3634 VA: 0x26B3634
	private void RefreshList() { }

	// RVA: 0x26B3C14 Offset: 0x26B3C14 VA: 0x26B3C14
	public void OnAlbumItemDragStart(Texture tex, AlbumPhotoInfo photoInfo, int width, int height) { }

	// RVA: 0x26B41E0 Offset: 0x26B41E0 VA: 0x26B41E0
	public void OnAlbumItemDrag() { }

	// RVA: 0x26B4240 Offset: 0x26B4240 VA: 0x26B4240
	public void OnAlbumItemDragEnd(AlbumPhotoInfo photoInfo) { }

	// RVA: 0x26B494C Offset: 0x26B494C VA: 0x26B494C
	public void OnAlbumItemClick(AlbumPhotoInfo photoInfo) { }

	// RVA: 0x26B4014 Offset: 0x26B4014 VA: 0x26B4014
	private void UpdateDragPreviewPosition() { }

	// RVA: 0x26B42E4 Offset: 0x26B42E4 VA: 0x26B42E4
	private bool IsPointerInsideEditPanel() { }

	// RVA: 0x26B4710 Offset: 0x26B4710 VA: 0x26B4710
	private void CreateEditableImageInPanel(AlbumPhotoInfo photoInfo) { }

	// RVA: 0x26B4A94 Offset: 0x26B4A94 VA: 0x26B4A94
	private Bounds ComputeEditPanelBounds() { }

	// RVA: 0x26B4BE8 Offset: 0x26B4BE8 VA: 0x26B4BE8
	private static Texture2D DuplicateTexture(Texture2D source) { }

	// RVA: 0x26B3EE8 Offset: 0x26B3EE8 VA: 0x26B3EE8
	private void DestroyDragPreview() { }

	// RVA: 0x26B29D0 Offset: 0x26B29D0 VA: 0x26B29D0
	private void RefreshImageNumLabel() { }

	// RVA: 0x26B4DAC Offset: 0x26B4DAC VA: 0x26B4DAC
	private void RefreshEmptyEditPanelLabel() { }

	// RVA: 0x26B4E08 Offset: 0x26B4E08 VA: 0x26B4E08
	private bool IsEditPanelEmpty() { }

	// RVA: 0x26B49D0 Offset: 0x26B49D0 VA: 0x26B49D0
	private bool IsEditableImageAtLimit() { }

	// RVA: 0x26B4EC4 Offset: 0x26B4EC4 VA: 0x26B4EC4
	private void RegisterEditableImage(UIEditableImageController ctrl) { }

	// RVA: 0x26B50F4 Offset: 0x26B50F4 VA: 0x26B50F4
	public void UnselectAllEditableImages() { }

	// RVA: 0x26B5304 Offset: 0x26B5304 VA: 0x26B5304
	public void SetEditableImageToMaxDepth(int hashCode) { }

	// RVA: 0x26B562C Offset: 0x26B562C VA: 0x26B562C
	public void RemoveEditableImage(int hashCode) { }

	// RVA: 0x26B57F8 Offset: 0x26B57F8 VA: 0x26B57F8
	public void CopyEditableImage(Texture texture, bool isVertical, Nullable<Bounds> dragBounds, Quaternion rotation, Vector3 localScale, int sourceHashCode = 0) { }

	// RVA: 0x26B5E20 Offset: 0x26B5E20 VA: 0x26B5E20
	private void OnClickPanelClick() { }

	// RVA: 0x26B6068 Offset: 0x26B6068 VA: 0x26B6068
	private void OnStickerBtnClick() { }

	// RVA: 0x26B6328 Offset: 0x26B6328 VA: 0x26B6328
	private void OnCreateStickerEvent(UiImageshareCreateStickerContext data) { }

	// RVA: 0x26B6E50 Offset: 0x26B6E50 VA: 0x26B6E50
	private void OnDeleteStickerEvent(uint groupID, int hashCode) { }

	// RVA: 0x26B6B74 Offset: 0x26B6B74 VA: 0x26B6B74
	private void SetStickerDragBounds(UIEditableIconBaseController stickCtrl) { }

	// RVA: 0x26B714C Offset: 0x26B714C VA: 0x26B714C
	public void SetStickerToMaxDepth(int hashCode) { }

	// RVA: 0x26B5E88 Offset: 0x26B5E88 VA: 0x26B5E88
	public void UnselectAllStickers() { }

	// RVA: 0x26B68EC Offset: 0x26B68EC VA: 0x26B68EC
	private bool CheckStickerGroupLimit(StickerConfigDesc stickerConfig) { }

	// RVA: 0x26B6CB8 Offset: 0x26B6CB8 VA: 0x26B6CB8
	private void ChangeStickerNum(uint groupID, bool isAdd) { }

	// RVA: 0x26B5080 Offset: 0x26B5080 VA: 0x26B5080
	private int AllocGlobalDepth() { }

	// RVA: 0x26B74C0 Offset: 0x26B74C0 VA: 0x26B74C0
	private void ResetAllGlobalDepths() { }

	// RVA: 0x26B6C1C Offset: 0x26B6C1C VA: 0x26B6C1C
	private Vector3 GetRandomCreatePosition() { }

	// RVA: 0x26B5D0C Offset: 0x26B5D0C VA: 0x26B5D0C
	private Vector3 GetRandomizedCreatePosition(Vector3 basePosition) { }

	// RVA: 0x26B76C4 Offset: 0x26B76C4 VA: 0x26B76C4
	private Vector3 GetRandomCreateOffset(Bounds panelBounds) { }

	// RVA: 0x26B783C Offset: 0x26B783C VA: 0x26B783C
	private PhotoWallCacheData CollectCurrentEditPanelData() { }

	[IDTag(1)]
	// RVA: 0x26B80C4 Offset: 0x26B80C4 VA: 0x26B80C4
	private bool HasEditPanelDataDirty() { }

	[IDTag(0)]
	// RVA: 0x26B8194 Offset: 0x26B8194 VA: 0x26B8194
	private bool HasEditPanelDataDirty(PhotoWallCacheData currentData) { }

	// RVA: 0x26B25E0 Offset: 0x26B25E0 VA: 0x26B25E0
	private static PhotoWallCacheData CloneCacheData(PhotoWallCacheData source) { }

	// RVA: 0x26B8220 Offset: 0x26B8220 VA: 0x26B8220
	private static bool AreCacheDataEqual(PhotoWallCacheData left, PhotoWallCacheData right) { }

	// RVA: 0x26B83C0 Offset: 0x26B83C0 VA: 0x26B83C0
	private static List<PhotoWallEditableItemData> GetSortedCacheItems(PhotoWallCacheData data) { }

	// RVA: 0x26B8808 Offset: 0x26B8808 VA: 0x26B8808
	private static int CompareCacheItemOrder(PhotoWallEditableItemData left, PhotoWallEditableItemData right) { }

	// RVA: 0x26B86A4 Offset: 0x26B86A4 VA: 0x26B86A4
	private static bool AreCacheItemsEqual(PhotoWallEditableItemData left, PhotoWallEditableItemData right) { }

	// RVA: 0x26B8918 Offset: 0x26B8918 VA: 0x26B8918
	private static bool AreNearlyEqual(double left, double right) { }

	// RVA: 0x26B89D4 Offset: 0x26B89D4 VA: 0x26B89D4
	private long SavePublishedData(PhotoWallCacheData publishedData) { }

	// RVA: 0x26B8E7C Offset: 0x26B8E7C VA: 0x26B8E7C
	private bool HasUnuploadedPublishedData() { }

	// RVA: 0x26B8F6C Offset: 0x26B8F6C VA: 0x26B8F6C
	private void MarkPublishedDataUploadSuccess(long uploadVersion) { }

	// RVA: 0x26B9230 Offset: 0x26B9230 VA: 0x26B9230
	private void RestoreEditPanelData() { }

	// RVA: 0x26B2928 Offset: 0x26B2928 VA: 0x26B2928
	private void TryRestoreEditPanelDataWhenReady() { }

	// RVA: 0x26B948C Offset: 0x26B948C VA: 0x26B948C
	private bool ShouldWaitAlbumPhotoInfosForRestore() { }

	// RVA: 0x26B9314 Offset: 0x26B9314 VA: 0x26B9314
	private void StopRestoreCoroutine() { }

	[IteratorStateMachine]
	// RVA: 0x26B93A8 Offset: 0x26B93A8 VA: 0x26B93A8
	private IEnumerator RestoreEditPanelDataCoroutine(PhotoWallCacheData dataToRestore, int restoreVersion) { }

	// RVA: 0x26B1EF4 Offset: 0x26B1EF4 VA: 0x26B1EF4
	private void SetSaveBtnLoadingState(bool loading) { }

	// RVA: 0x26B9634 Offset: 0x26B9634 VA: 0x26B9634
	private void RestoreEditableImage(PhotoWallEditableItemData item, int restoreVersion, Action restoreDoneCallback) { }

	// RVA: 0x26B9AAC Offset: 0x26B9AAC VA: 0x26B9AAC
	private void RestoreSticker(PhotoWallEditableItemData item) { }

	// RVA: 0x26B98F8 Offset: 0x26B98F8 VA: 0x26B98F8
	private AlbumPhotoInfo FindAlbumPhotoByTimeTicks(long timeTicks) { }

	// RVA: 0x26BA160 Offset: 0x26BA160 VA: 0x26BA160
	private static string GetPhotoWallDir() { }

	// RVA: 0x26BA380 Offset: 0x26BA380 VA: 0x26BA380
	private static string GetLocalDataPath() { }

	// RVA: 0x26B234C Offset: 0x26B234C VA: 0x26B234C
	private static PhotoWallLocalData LoadLocalData() { }

	// RVA: 0x26B8CB4 Offset: 0x26B8CB4 VA: 0x26B8CB4
	private static void SaveLocalData(PhotoWallLocalData data) { }

	// RVA: 0x26BA4C4 Offset: 0x26BA4C4 VA: 0x26BA4C4 Slot: 78
	private UIEasyListItemController GCommon.IEasyList.OpenItemController(Transform parent) { }

	// RVA: 0x26BA5C0 Offset: 0x26BA5C0 VA: 0x26BA5C0 Slot: 79
	private void GCommon.IEasyList.CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x26BA6AC Offset: 0x26BA6AC VA: 0x26BA6AC Slot: 80
	private void GCommon.IUIModelDataChangeObserver.OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x26BA7A8 Offset: 0x26BA7A8 VA: 0x26BA7A8 Slot: 81
	private uint GCommon.IUIModelDataChangeObserver.GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x26BA830 Offset: 0x26BA830 VA: 0x26BA830
	public void OnCloseBtnClick() { }

	// RVA: 0x26BA93C Offset: 0x26BA93C VA: 0x26BA93C
	private void ShowPhotoWallSecondConfirm(string titleKey, string contentKey, Action confirmAction) { }

	// RVA: 0x26BAC98 Offset: 0x26BAC98 VA: 0x26BAC98
	public void OnSaveBtnClick() { }

	// RVA: 0x26BADB4 Offset: 0x26BADB4 VA: 0x26BADB4
	private void StartSavePhotoWall() { }

	[IteratorStateMachine]
	// RVA: 0x26BAE48 Offset: 0x26BAE48 VA: 0x26BAE48
	private IEnumerator CaptureEditPanelAndSaveCoroutine() { }

	// RVA: 0x26BAEFC Offset: 0x26BAEFC VA: 0x26BAEFC
	private void OnPhotoWallUploadToGCSEvent(PhotoWallGCSUploadRequest ctx) { }

	[IteratorStateMachine]
	// RVA: 0x26BB0EC Offset: 0x26BB0EC VA: 0x26BB0EC
	private IEnumerator UploadPhotoWallToGCS(PhotoWallGCSUploadRequest request) { }

	// RVA: 0x26BB1C4 Offset: 0x26BB1C4 VA: 0x26BB1C4
	private void AbortPhotoWallGCSUploadRequest() { }

	// RVA: 0x26BB040 Offset: 0x26BB040 VA: 0x26BB040
	private void StopPhotoWallGCSUploadCoroutine() { }

	// RVA: 0x26BB318 Offset: 0x26BB318 VA: 0x26BB318
	private void ShowPhotoWallUploadWaiting() { }

	// RVA: 0x26BB258 Offset: 0x26BB258 VA: 0x26BB258
	private void HidePhotoWallUploadWaiting() { }

	// RVA: 0x26BB458 Offset: 0x26BB458 VA: 0x26BB458
	private static Rect GetScreenRect(UIPanel panel, Camera captureCamera) { }

	// RVA: 0x26BB5D8 Offset: 0x26BB5D8 VA: 0x26BB5D8
	private static Rect ToPixelRect(Rect rect) { }

	// RVA: 0x26BB67C Offset: 0x26BB67C VA: 0x26BB67C
	private static Rect ClampRectToScreen(Rect rect, Camera captureCamera) { }

	// RVA: 0x26BB8D0 Offset: 0x26BB8D0 VA: 0x26BB8D0
	private Texture2D CaptureEditPanelToTransparentTexture(Camera captureCamera, Rect captureRect) { }

	// RVA: 0x26BBFD0 Offset: 0x26BBFD0 VA: 0x26BBFD0
	private void RestoreEditPanelAfterCapture() { }

	// RVA: 0x26BC570 Offset: 0x26BC570 VA: 0x26BC570
	private static int GetCaptureLayer(Camera captureCamera) { }

	// RVA: 0x26BC0D0 Offset: 0x26BC0D0 VA: 0x26BC0D0
	private static void SetLayer(Transform root, int layer) { }

	// RVA: 0x26BC8C4 Offset: 0x26BC8C4 VA: 0x26BC8C4
	private static void SetGameObjectLayer(GameObject go, int layer) { }

	// RVA: 0x26BC9B4 Offset: 0x26BC9B4 VA: 0x26BC9B4
	private static void ForceRefreshUIPanels(Transform root) { }

	// RVA: 0x26BCB34 Offset: 0x26BCB34 VA: 0x26BCB34
	public void OnResetBtnClick() { }

	// RVA: 0x26BCC38 Offset: 0x26BCC38 VA: 0x26BCC38
	private void ClearAllEditPanelElements() { }

	// RVA: 0x26BD0D0 Offset: 0x26BD0D0 VA: 0x26BD0D0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x26BD2D0 Offset: 0x26BD2D0 VA: 0x26BD2D0
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x26BD4F0 Offset: 0x26BD4F0 VA: 0x26BD4F0
	private void <OnCloseBtnClick>b__109_0() { }

	[CompilerGenerated]
	// RVA: 0x26BD4F8 Offset: 0x26BD4F8 VA: 0x26BD4F8
	private void <OnSaveBtnClick>b__111_0() { }

	// RVA: 0x26BD4FC Offset: 0x26BD4FC VA: 0x26BD4FC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x26BD504 Offset: 0x26BD504 VA: 0x26BD504
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }

	// RVA: 0x26BD50C Offset: 0x26BD50C VA: 0x26BD50C
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 18214
{

	// Fields
	public static readonly UIPhotoWallWndController.<>c <>9; // 0x0
	public static Comparison<AlbumPhotoInfo> <>9__45_0; // 0x8
	public static Comparison<PhotoWallEditableItemData> <>9__96_0; // 0x10

	// Methods

	// RVA: 0x26BD514 Offset: 0x26BD514 VA: 0x26BD514
	private static void .cctor() { }

	// RVA: 0x26BD578 Offset: 0x26BD578 VA: 0x26BD578
	public void .ctor() { }

	// RVA: 0x26BD580 Offset: 0x26BD580 VA: 0x26BD580
	internal int <FilterAlbumPhotos>b__45_0(AlbumPhotoInfo a, AlbumPhotoInfo b) { }

	// RVA: 0x26BD5A8 Offset: 0x26BD5A8 VA: 0x26BD5A8
	internal int <RestoreEditPanelDataCoroutine>b__96_0(PhotoWallEditableItemData a, PhotoWallEditableItemData b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass113_0 // TypeDefIndex: 18215
{

	// Fields
	public UIPhotoWallWndController <>4__this; // 0x10
	public long uploadVersion; // 0x18
	public Texture2D savedTexture; // 0x20

	// Methods

	// RVA: 0x26BD5DC Offset: 0x26BD5DC VA: 0x26BD5DC
	public void .ctor() { }

	// RVA: 0x26BD5E4 Offset: 0x26BD5E4 VA: 0x26BD5E4
	internal void <CaptureEditPanelAndSaveCoroutine>b__0(bool success, string error) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass53_0 // TypeDefIndex: 18216
{

	// Fields
	public UIPhotoWallWndController <>4__this; // 0x10
	public AlbumPhotoInfo photoInfo; // 0x18

	// Methods

	// RVA: 0x26B49C8 Offset: 0x26B49C8 VA: 0x26B49C8
	public void .ctor() { }

	// RVA: 0x26BD7A0 Offset: 0x26BD7A0 VA: 0x26BD7A0
	internal void <CreateEditableImageInPanel>b__0(bool success, MediaMgr.IAlbumImageTexture img, string failTipStr) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass64_0 // TypeDefIndex: 18217
{

	// Fields
	public int hashCode; // 0x10

	// Methods

	// RVA: 0x26B57F0 Offset: 0x26B57F0 VA: 0x26B57F0
	public void .ctor() { }

	// RVA: 0x26BDC14 Offset: 0x26BDC14 VA: 0x26BDC14
	internal bool <RemoveEditableImage>b__0(UIEditableImageController e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass69_0 // TypeDefIndex: 18218
{

	// Fields
	public int hashCode; // 0x10

	// Methods

	// RVA: 0x26B7144 Offset: 0x26B7144 VA: 0x26B7144
	public void .ctor() { }

	// RVA: 0x26BDC38 Offset: 0x26BDC38 VA: 0x26BDC38
	internal bool <OnDeleteStickerEvent>b__1(UIEditableIconBaseController e) { }

	// RVA: 0x26BDC5C Offset: 0x26BDC5C VA: 0x26BDC5C
	internal bool <OnDeleteStickerEvent>b__0(UIEditableIconBaseController e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass96_0 // TypeDefIndex: 18219
{

	// Fields
	public bool isImageRestoreDone; // 0x10

	// Methods

	// RVA: 0x26BDC80 Offset: 0x26BDC80 VA: 0x26BDC80
	public void .ctor() { }

	// RVA: 0x26BDC88 Offset: 0x26BDC88 VA: 0x26BDC88
	internal void <RestoreEditPanelDataCoroutine>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass98_0 // TypeDefIndex: 18220
{

	// Fields
	public int restoreVersion; // 0x10
	public UIPhotoWallWndController <>4__this; // 0x18
	public PhotoWallEditableItemData item; // 0x20
	public Action restoreDoneCallback; // 0x28
	public AlbumPhotoInfo photoInfo; // 0x30

	// Methods

	// RVA: 0x26B98F0 Offset: 0x26B98F0 VA: 0x26B98F0
	public void .ctor() { }

	// RVA: 0x26BDC94 Offset: 0x26BDC94 VA: 0x26BDC94
	internal void <RestoreEditableImage>b__0(bool success, MediaMgr.IAlbumImageTexture img, string failTipStr) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CaptureEditPanelAndSaveCoroutine>d__113 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 18221
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIPhotoWallWndController <>4__this; // 0x20
	private UIPhotoWallWndController.<>c__DisplayClass113_0 <>8__1; // 0x28
	private PhotoWallCacheData <dataToPublish>5__2; // 0x30
	private Camera <captureCamera>5__3; // 0x38
	private Rect <captureRect>5__4; // 0x40

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x26BE3C8 Offset: 0x26BE3C8 VA: 0x26BE3C8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x26BE3F4 Offset: 0x26BE3F4 VA: 0x26BE3F4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x26BE3F8 Offset: 0x26BE3F8 VA: 0x26BE3F8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x26BE9B8 Offset: 0x26BE9B8 VA: 0x26BE9B8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x26BE9C0 Offset: 0x26BE9C0 VA: 0x26BE9C0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x26BEA00 Offset: 0x26BEA00 VA: 0x26BEA00 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RestoreEditPanelDataCoroutine>d__96 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 18222
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public PhotoWallCacheData dataToRestore; // 0x20
	public UIPhotoWallWndController <>4__this; // 0x28
	public int restoreVersion; // 0x30
	private UIPhotoWallWndController.<>c__DisplayClass96_0 <>8__1; // 0x38
	private List<PhotoWallEditableItemData> <restoreItems>5__2; // 0x40
	private int <count>5__3; // 0x48
	private int <i>5__4; // 0x4C

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x26BEA08 Offset: 0x26BEA08 VA: 0x26BEA08
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x26BEA34 Offset: 0x26BEA34 VA: 0x26BEA34 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x26BEA38 Offset: 0x26BEA38 VA: 0x26BEA38 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x26BEED8 Offset: 0x26BEED8 VA: 0x26BEED8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x26BEEE0 Offset: 0x26BEEE0 VA: 0x26BEEE0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x26BEF20 Offset: 0x26BEF20 VA: 0x26BEF20 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <UploadPhotoWallToGCS>d__115 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 18223
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public PhotoWallGCSUploadRequest request; // 0x20
	public UIPhotoWallWndController <>4__this; // 0x28
	private bool <success>5__2; // 0x30
	private string <uploadError>5__3; // 0x38
	private bool <showWaiting>5__4; // 0x40
	private UnityWebRequest <www>5__5; // 0x48
	private int <uploadTimeout>5__6; // 0x50
	private UnityWebRequestAsyncOperation <operation>5__7; // 0x58
	private float <timeoutTime>5__8; // 0x60

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x26BEF28 Offset: 0x26BEF28 VA: 0x26BEF28
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x26BEF54 Offset: 0x26BEF54 VA: 0x26BEF54 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x26BF1DC Offset: 0x26BF1DC VA: 0x26BF1DC Slot: 6
	private bool MoveNext() { }

	// RVA: 0x26BFB2C Offset: 0x26BFB2C VA: 0x26BFB2C
	private void <>m__Finally1() { }

	// RVA: 0x26BFA4C Offset: 0x26BFA4C VA: 0x26BFA4C
	private void <>m__Finally2() { }

	[DebuggerHidden]
	// RVA: 0x26BFBCC Offset: 0x26BFBCC VA: 0x26BFBCC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x26BFBD4 Offset: 0x26BFBD4 VA: 0x26BFBD4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x26BFC14 Offset: 0x26BFC14 VA: 0x26BFC14 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
