// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIProfileCustomCollectionSocialMediaItemController : UIProfileCustomCollectionItemBaseController, UITable2.IUITable2Item, IUIModelDataChangeObserver // TypeDefIndex: 18355
{

	// Fields
	private UIProfileCustomCollectionSocialMediaItemView m_View; // 0xD8
	private UIModelProfileCustom m_ModelProfileCustom; // 0xE0
	private ProfileCustomSocialMediaData m_SocialMediaData; // 0xE8
	private bool m_EnableUGCSetting; // 0xF0

	// Properties
	private bool IsInUGCProfile { get; }

	// Methods

	// RVA: 0x2733D40 Offset: 0x2733D40 VA: 0x2733D40
	private bool get_IsInUGCProfile() { }

	// RVA: 0x2733DC0 Offset: 0x2733DC0 VA: 0x2733DC0
	public static ResourceID GetResourceID() { }

	// RVA: 0x2733E74 Offset: 0x2733E74 VA: 0x2733E74 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x27343A4 Offset: 0x27343A4 VA: 0x27343A4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2734408 Offset: 0x2734408 VA: 0x2734408 Slot: 62
	public override void SetViewData(ProfileCustomModuleData data) { }

	// RVA: 0x273466C Offset: 0x273466C VA: 0x273466C
	private void UpdateSelfSocialMediaInfo() { }

	// RVA: 0x2734828 Offset: 0x2734828 VA: 0x2734828
	private void UpdateUI() { }

	// RVA: 0x273524C Offset: 0x273524C VA: 0x273524C
	private void UpdateUIForSelf() { }

	// RVA: 0x27356BC Offset: 0x27356BC VA: 0x27356BC
	private void UpdateUIForOthers() { }

	// RVA: 0x2735868 Offset: 0x2735868 VA: 0x2735868
	private void ShowAvatarIcon() { }

	// RVA: 0x27351E0 Offset: 0x27351E0 VA: 0x27351E0
	private bool CheckIsKOL() { }

	// RVA: 0x2735A30 Offset: 0x2735A30 VA: 0x2735A30
	private void OnGotoButtonClick() { }

	// RVA: 0x2735DF8 Offset: 0x2735DF8 VA: 0x2735DF8
	private void OnUnlinkedButtonClick() { }

	// RVA: 0x2736334 Offset: 0x2736334 VA: 0x2736334
	private void OnGoLinkButtonClick() { }

	// RVA: 0x2734A60 Offset: 0x2734A60 VA: 0x2734A60
	private void TryToBindSocialMedia() { }

	// RVA: 0x273507C Offset: 0x273507C VA: 0x273507C
	private string GetSocialMediaIconSpriteName(GalleryShow.SocialMediaType type) { }

	// RVA: 0x273639C Offset: 0x273639C VA: 0x273639C Slot: 59
	protected override ProfileCustomDragDropItem GetDragDropItem() { }

	// RVA: 0x2736404 Offset: 0x2736404 VA: 0x2736404 Slot: 60
	public override GameObject GetIcon() { }

	// RVA: 0x273646C Offset: 0x273646C VA: 0x273646C Slot: 61
	protected override void CaclulateItemOffset() { }

	// RVA: 0x2736558 Offset: 0x2736558 VA: 0x2736558
	private void OnUIUpdate(int dataSource, int moduleId) { }

	// RVA: 0x2736798 Offset: 0x2736798 VA: 0x2736798
	private void OnItemClick(ProfileCustomModuleData clickedData) { }

	// RVA: 0x27361D0 Offset: 0x27361D0 VA: 0x27361D0
	private string GetPlatformKey(GalleryShow.SocialMediaType mediaType) { }

	// RVA: 0x273697C Offset: 0x273697C VA: 0x273697C Slot: 64
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2736B20 Offset: 0x2736B20 VA: 0x2736B20 Slot: 65
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2736BAC Offset: 0x2736BAC VA: 0x2736BAC
	public void SetEnableUGCSetting(bool enable) { }

	// RVA: 0x2736C14 Offset: 0x2736C14 VA: 0x2736C14
	public void SetUGCShowVisible(bool visible) { }

	// RVA: 0x2736CD8 Offset: 0x2736CD8 VA: 0x2736CD8
	public void SetSelected(bool selected) { }

	// RVA: 0x2736D9C Offset: 0x2736D9C VA: 0x2736D9C
	public ProfileCustomSocialMediaData GetSocialMediaData() { }

	// RVA: 0x2736DFC Offset: 0x2736DFC VA: 0x2736DFC
	public UIButton GetButton() { }

	// RVA: 0x2736E74 Offset: 0x2736E74 VA: 0x2736E74
	public void SetDragEnabled(bool enabled) { }

	// RVA: 0x2736F78 Offset: 0x2736F78 VA: 0x2736F78
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2737000 Offset: 0x2737000 VA: 0x2737000
	private void <OnUnlinkedButtonClick>b__17_0() { }

	// RVA: 0x273702C Offset: 0x273702C VA: 0x273702C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2737030 Offset: 0x2737030 VA: 0x2737030
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x2737038 Offset: 0x2737038 VA: 0x2737038
	public void <>iFixBaseProxy_SetViewData(ProfileCustomModuleData P0) { }

	// RVA: 0x273703C Offset: 0x273703C VA: 0x273703C
	public void <>iFixBaseProxy_CaclulateItemOffset() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass19_0 // TypeDefIndex: 18354
{

	// Fields
	public UICommonTinyMsgBoxController ctrl; // 0x10
	public UIProfileCustomCollectionSocialMediaItemController <>4__this; // 0x18

	// Methods

	// RVA: 0x2736394 Offset: 0x2736394 VA: 0x2736394
	public void .ctor() { }

	// RVA: 0x27370C8 Offset: 0x27370C8 VA: 0x27370C8
	internal void <TryToBindSocialMedia>b__0() { }

	// RVA: 0x273711C Offset: 0x273711C VA: 0x273711C
	internal void <TryToBindSocialMedia>b__1() { }

	// RVA: 0x2737134 Offset: 0x2737134 VA: 0x2737134
	internal void <TryToBindSocialMedia>b__2() { }
}
