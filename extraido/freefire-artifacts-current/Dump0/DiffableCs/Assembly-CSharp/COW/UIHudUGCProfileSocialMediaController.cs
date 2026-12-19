// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudUGCProfileSocialMediaController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 19545
{

	// Fields
	private UIHudUGCProfileSocialMediaView m_View; // 0xF0
	private UIModelProfileCustom m_ModelProfileCustom; // 0xF8
	private UIModelSceneEdit m_ModelSceneEdit; // 0x100
	private List<UIProfileCustomCollectionSocialMediaItemController> m_SocialMediaItems; // 0x108
	private List<GalleryShow.SocialMediaType> m_AvailableTypes; // 0x110
	private int m_SelectedIndex; // 0x118
	private GalleryShow.SocialMediaType m_CurrentDisplayType; // 0x11C
	private GallerySocialMediaInfo m_MediaInfo; // 0x120
	private Action<GalleryShow.SocialMediaType> m_OnConfirmCallback; // 0x128

	// Methods

	// RVA: 0x2C23A20 Offset: 0x2C23A20 VA: 0x2C23A20
	public static ResourceID GetResourceID() { }

	// RVA: 0x2C23AD4 Offset: 0x2C23AD4 VA: 0x2C23AD4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2C23E2C Offset: 0x2C23E2C VA: 0x2C23E2C
	public void SetViewData(GalleryShow.SocialMediaType currentDisplayType, GallerySocialMediaInfo mediaInfo, Action<GalleryShow.SocialMediaType> onConfirmCallback) { }

	// RVA: 0x2C240F0 Offset: 0x2C240F0 VA: 0x2C240F0
	private void CreateSocialMediaItems() { }

	// RVA: 0x2C245CC Offset: 0x2C245CC VA: 0x2C245CC
	private ProfileCustomSocialMediaData CreateUnlinkedSocialMediaData(GalleryShow.SocialMediaType type, GallerySocialMediaInfo socialMediaInfo) { }

	// RVA: 0x2C2483C Offset: 0x2C2483C VA: 0x2C2483C
	private void OnItemClick(int index) { }

	// RVA: 0x2C24724 Offset: 0x2C24724 VA: 0x2C24724
	private void SelectItem(int index) { }

	// RVA: 0x2C248A8 Offset: 0x2C248A8 VA: 0x2C248A8
	private void RefreshConfirmBtn() { }

	// RVA: 0x2C24B70 Offset: 0x2C24B70 VA: 0x2C24B70
	private void OnConfirmBtnClick() { }

	// RVA: 0x2C24E44 Offset: 0x2C24E44 VA: 0x2C24E44
	private void OnCancelBtnClick() { }

	// RVA: 0x2C24EA8 Offset: 0x2C24EA8 VA: 0x2C24EA8 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2C2517C Offset: 0x2C2517C VA: 0x2C2517C Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2C25208 Offset: 0x2C25208 VA: 0x2C25208
	public void .ctor() { }

	// RVA: 0x2C252F0 Offset: 0x2C252F0 VA: 0x2C252F0
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass12_0 // TypeDefIndex: 19543
{

	// Fields
	public int index; // 0x10
	public UIHudUGCProfileSocialMediaController <>4__this; // 0x18

	// Methods

	// RVA: 0x2C245C4 Offset: 0x2C245C4 VA: 0x2C245C4
	public void .ctor() { }

	// RVA: 0x2C252F8 Offset: 0x2C252F8 VA: 0x2C252F8
	internal void <CreateSocialMediaItems>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass17_0 // TypeDefIndex: 19544
{

	// Fields
	public UIHudUGCProfileSocialMediaController <>4__this; // 0x10
	public GalleryShow.SocialMediaType targetType; // 0x18

	// Methods

	// RVA: 0x2C24E3C Offset: 0x2C24E3C VA: 0x2C24E3C
	public void .ctor() { }

	// RVA: 0x2C25368 Offset: 0x2C25368 VA: 0x2C25368
	internal void <OnConfirmBtnClick>b__0(bool success) { }
}
