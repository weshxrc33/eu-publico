// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIProfileAlbumController : UIBaseController, IEasyList, IUIModelDataChangeObserver // TypeDefIndex: 23069
{

	// Fields
	private bool IsLoadBytesToTexture; // 0xAA
	private List<AlbumPhotoInfo> m_DeleteAlbumPhotoInfos; // 0xB0
	public bool IsDeleteState; // 0xB8
	private List<UIProfileAlbumItemController> m_AlbumItemControllers; // 0xC0
	private List<AlbumPhotoInfo> m_AlbumPhotoInfos; // 0xC8
	private List<AlbumPhotoInfo> m_FilteredAlbumPhotoInfos; // 0xD0
	private UIModelTakePhoto m_Model; // 0xD8
	private UIProfileAlbumView m_View; // 0xE0
	private bool m_ShowHighlightPhotos; // 0xE8

	// Methods

	// RVA: 0x3DEEBC4 Offset: 0x3DEEBC4 VA: 0x3DEEBC4
	public static ResourceID GetResourceID() { }

	// RVA: 0x3DEEC78 Offset: 0x3DEEC78 VA: 0x3DEEC78 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3DEF530 Offset: 0x3DEF530 VA: 0x3DEF530 Slot: 57
	private void GCommon.IEasyList.CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x3DEF61C Offset: 0x3DEF61C VA: 0x3DEF61C Slot: 56
	private UIEasyListItemController GCommon.IEasyList.OpenItemController(Transform parent) { }

	// RVA: 0x3DEF830 Offset: 0x3DEF830 VA: 0x3DEF830
	public void RefreshUI() { }

	// RVA: 0x3DEF1D0 Offset: 0x3DEF1D0 VA: 0x3DEF1D0
	private void RefreshUIInternal() { }

	// RVA: 0x3DF017C Offset: 0x3DF017C VA: 0x3DF017C
	private void OnTrashBtnClick() { }

	// RVA: 0x3DF03D0 Offset: 0x3DF03D0 VA: 0x3DF03D0
	private void OnCancelBtnClick() { }

	// RVA: 0x3DF0594 Offset: 0x3DF0594 VA: 0x3DF0594
	private void OnDeleteBtnClick() { }

	// RVA: 0x3DF08B0 Offset: 0x3DF08B0 VA: 0x3DF08B0
	private void OnClickTipsBtn() { }

	// RVA: 0x3DF09E8 Offset: 0x3DF09E8 VA: 0x3DF09E8
	private void OnNormalToggleBtnClick() { }

	// RVA: 0x3DF0B1C Offset: 0x3DF0B1C VA: 0x3DF0B1C
	private void OnHighlightToggleBtnClick() { }

	// RVA: 0x3DEF924 Offset: 0x3DEF924 VA: 0x3DEF924
	private void FilterAlbumPhotos() { }

	// RVA: 0x3DF0C50 Offset: 0x3DF0C50 VA: 0x3DF0C50
	public bool IsAlbumPhotoInfoInDeleteList(AlbumPhotoInfo info) { }

	// RVA: 0x3DEFDE0 Offset: 0x3DEFDE0 VA: 0x3DEFDE0
	private void RefreshDeleteView() { }

	// RVA: 0x3DF0D90 Offset: 0x3DF0D90 VA: 0x3DF0D90
	public void OnSelectBtnClick(AlbumPhotoInfo info) { }

	// RVA: 0x3DF116C Offset: 0x3DF116C VA: 0x3DF116C
	public void OnPhotoBtnClick(AlbumPhotoInfo info) { }

	// RVA: 0x3DF13C8 Offset: 0x3DF13C8 VA: 0x3DF13C8
	private void ShowUGCPreviewWindow(ShareImageData info, int curIdx, AlbumPhotoInfo albumPhotoInfo) { }

	// RVA: 0x3DF0100 Offset: 0x3DF0100 VA: 0x3DF0100
	private void RefreshMemory() { }

	// RVA: 0x3DF15E8 Offset: 0x3DF15E8 VA: 0x3DF15E8
	public void OnLeftArrowBtnClick(long timeTick) { }

	// RVA: 0x3DF1830 Offset: 0x3DF1830 VA: 0x3DF1830
	public void OnRightArrowBtnClick(long timeTick) { }

	// RVA: 0x3DF1A90 Offset: 0x3DF1A90 VA: 0x3DF1A90 Slot: 58
	private void GCommon.IUIModelDataChangeObserver.OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3DF1B7C Offset: 0x3DF1B7C VA: 0x3DF1B7C Slot: 59
	private uint GCommon.IUIModelDataChangeObserver.GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3DF1C04 Offset: 0x3DF1C04 VA: 0x3DF1C04 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3DF1C78 Offset: 0x3DF1C78 VA: 0x3DF1C78
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3DF1DCC Offset: 0x3DF1DCC VA: 0x3DF1DCC
	private void <RefreshUI>b__13_0(MediaMgr.MediaType media, MediaMgr.MediaAccessType access, MediaMgr.MediaAuthStatus auth, string error) { }

	[CompilerGenerated]
	// RVA: 0x3DF1EF0 Offset: 0x3DF1EF0 VA: 0x3DF1EF0
	private void <OnDeleteBtnClick>b__17_0() { }

	// RVA: 0x3DF20B0 Offset: 0x3DF20B0 VA: 0x3DF20B0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3DF20B8 Offset: 0x3DF20B8 VA: 0x3DF20B8
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass22_0 // TypeDefIndex: 23065
{

	// Fields
	public AlbumPhotoInfo info; // 0x10

	// Methods

	// RVA: 0x3DF0D88 Offset: 0x3DF0D88 VA: 0x3DF0D88
	public void .ctor() { }

	// RVA: 0x3DF20C0 Offset: 0x3DF20C0 VA: 0x3DF20C0
	internal bool <IsAlbumPhotoInfoInDeleteList>b__0(AlbumPhotoInfo p) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass25_0 // TypeDefIndex: 23066
{

	// Fields
	public UIProfileAlbumController <>4__this; // 0x10
	public AlbumPhotoInfo info; // 0x18
	public Predicate<AlbumPhotoInfo> <>9__1; // 0x20

	// Methods

	// RVA: 0x3DF13C0 Offset: 0x3DF13C0 VA: 0x3DF13C0
	public void .ctor() { }

	// RVA: 0x3DF20F4 Offset: 0x3DF20F4 VA: 0x3DF20F4
	internal void <OnPhotoBtnClick>b__0(bool success, MediaMgr.IAlbumImageTexture img, string failTipStr) { }

	// RVA: 0x3DF267C Offset: 0x3DF267C VA: 0x3DF267C
	internal bool <OnPhotoBtnClick>b__1(AlbumPhotoInfo p) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass28_0 // TypeDefIndex: 23067
{

	// Fields
	public long timeTick; // 0x10

	// Methods

	// RVA: 0x3DF1828 Offset: 0x3DF1828 VA: 0x3DF1828
	public void .ctor() { }

	// RVA: 0x3DF26B0 Offset: 0x3DF26B0 VA: 0x3DF26B0
	internal bool <OnLeftArrowBtnClick>b__0(AlbumPhotoInfo p) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass29_0 // TypeDefIndex: 23068
{

	// Fields
	public long timeTick; // 0x10

	// Methods

	// RVA: 0x3DF1A88 Offset: 0x3DF1A88 VA: 0x3DF1A88
	public void .ctor() { }

	// RVA: 0x3DF26D0 Offset: 0x3DF26D0 VA: 0x3DF26D0
	internal bool <OnRightArrowBtnClick>b__0(AlbumPhotoInfo p) { }
}
