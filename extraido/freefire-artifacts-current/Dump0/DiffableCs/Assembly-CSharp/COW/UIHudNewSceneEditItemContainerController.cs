// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudNewSceneEditItemContainerController : UIEasyListItemController, IUIModelDataChangeObserver // TypeDefIndex: 18687
{

	// Fields
	private UIHudNewSceneEditItemContainerView m_View; // 0xC8
	private int m_DataIndex; // 0xD0
	[CompilerGenerated]
	private SceneEditPrefabConfigData <PrefabData>k__BackingField; // 0xD8
	[CompilerGenerated]
	private IGADFDKGMEI <TemplateData>k__BackingField; // 0xE0
	[CompilerGenerated]
	private KDFKENAAPJP <TemplateResourceRef>k__BackingField; // 0xE8
	private UIHudSceneEditItem SceneEditItem; // 0xF0
	private bool m_IsCurModeForbidden; // 0xF8
	private bool m_IsCurItemNew; // 0xF9
	private UINewDownloadInfoController m_OptionalResDownloader; // 0x100
	private bool m_NeedCheckAutoDownload; // 0x108
	private bool m_NeedCheckAutoDownloadForDownloadTask; // 0x109
	private UIModelOptionalDownload m_ModelDownload; // 0x110
	private UGCSimpleDownloadTask m_DownloadTask; // 0x118
	private List<ResourceID> m_ResList; // 0x120
	private UGCCustomLevelObjectEditorPackageInfo m_CustomLevelObjectPackageInfo; // 0x128
	private Texture2D m_Texture2D; // 0x130
	private int m_OriTextureWidth; // 0x138
	private int m_OriTextureHeight; // 0x13C
	private BNOIPMIBMLF m_Game; // 0x140
	private SceneEditAgent m_Agent; // 0x148

	// Properties
	public SceneEditPrefabConfigData PrefabData { get; set; }
	public IGADFDKGMEI TemplateData { get; set; }
	public KDFKENAAPJP TemplateResourceRef { get; set; }
	public bool IsFromAIAssist { get; }
	public bool IsFromSearch { get; }
	public EUGCAssetProviderType Type { get; }
	public WorkShopPrefabResourceContentConfigData ConfigData { get; }
	public bool IsSelected { get; }
	public SceneEditAgent Agent { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x2869524 Offset: 0x2869524 VA: 0x2869524
	public SceneEditPrefabConfigData get_PrefabData() { }

	[CompilerGenerated]
	// RVA: 0x286952C Offset: 0x286952C VA: 0x286952C
	private void set_PrefabData(SceneEditPrefabConfigData value) { }

	[CompilerGenerated]
	// RVA: 0x2869534 Offset: 0x2869534 VA: 0x2869534
	public IGADFDKGMEI get_TemplateData() { }

	[CompilerGenerated]
	// RVA: 0x286953C Offset: 0x286953C VA: 0x286953C
	private void set_TemplateData(IGADFDKGMEI value) { }

	[CompilerGenerated]
	// RVA: 0x2869544 Offset: 0x2869544 VA: 0x2869544
	public KDFKENAAPJP get_TemplateResourceRef() { }

	[CompilerGenerated]
	// RVA: 0x286954C Offset: 0x286954C VA: 0x286954C
	private void set_TemplateResourceRef(KDFKENAAPJP value) { }

	// RVA: 0x2869554 Offset: 0x2869554 VA: 0x2869554
	public bool get_IsFromAIAssist() { }

	// RVA: 0x28695C0 Offset: 0x28695C0 VA: 0x28695C0
	public bool get_IsFromSearch() { }

	// RVA: 0x286962C Offset: 0x286962C VA: 0x286962C
	public EUGCAssetProviderType get_Type() { }

	// RVA: 0x2869738 Offset: 0x2869738 VA: 0x2869738
	public WorkShopPrefabResourceContentConfigData get_ConfigData() { }

	// RVA: 0x28697B0 Offset: 0x28697B0 VA: 0x28697B0
	public bool get_IsSelected() { }

	// RVA: 0x286981C Offset: 0x286981C VA: 0x286981C
	public SceneEditAgent get_Agent() { }

	// RVA: 0x286992C Offset: 0x286992C VA: 0x286992C
	public static ResourceID GetResourceID() { }

	// RVA: 0x28699D8 Offset: 0x28699D8 VA: 0x28699D8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2869EF4 Offset: 0x2869EF4 VA: 0x2869EF4 Slot: 29
	protected override void OnUIOpenAsChild() { }

	// RVA: 0x286A0C8 Offset: 0x286A0C8 VA: 0x286A0C8 Slot: 38
	protected override void OnDestroy() { }

	// RVA: 0x286A134 Offset: 0x286A134 VA: 0x286A134
	private void ClearTexture() { }

	// RVA: 0x286A26C Offset: 0x286A26C VA: 0x286A26C
	private void ClearData() { }

	// RVA: 0x286A368 Offset: 0x286A368 VA: 0x286A368 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x286BC28 Offset: 0x286BC28 VA: 0x286BC28
	public void SetSelected(bool selected) { }

	// RVA: 0x286C27C Offset: 0x286C27C VA: 0x286C27C Slot: 57
	public override void OnItemBtnClick() { }

	// RVA: 0x286BE6C Offset: 0x286BE6C VA: 0x286BE6C
	public void ShowTipsPop() { }

	// RVA: 0x286C75C Offset: 0x286C75C VA: 0x286C75C
	private void OnEditButtonClick() { }

	// RVA: 0x286C7BC Offset: 0x286C7BC VA: 0x286C7BC
	private void OnShopStatusButtonClick() { }

	// RVA: 0x286CA9C Offset: 0x286CA9C VA: 0x286CA9C
	public void TutorialSelectDesignatedItem() { }

	// RVA: 0x286B4D0 Offset: 0x286B4D0 VA: 0x286B4D0
	public bool RefreshOptionalMapResDownloader() { }

	// RVA: 0x286CBE8 Offset: 0x286CBE8 VA: 0x286CBE8
	private void CollectNecessaryOptionalRes() { }

	// RVA: 0x286D7A0 Offset: 0x286D7A0 VA: 0x286D7A0
	private void OnUGCResDownloaderClick(List<ResourceID> resList) { }

	// RVA: 0x286D9F8 Offset: 0x286D9F8 VA: 0x286D9F8
	private void OnUGCResDownloaderClickForCustomLevelObject() { }

	// RVA: 0x286DC04 Offset: 0x286DC04 VA: 0x286DC04 Slot: 64
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x286DCE4 Offset: 0x286DCE4 VA: 0x286DCE4 Slot: 65
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x286DD70 Offset: 0x286DD70 VA: 0x286DD70
	public void OnAddPrefabInPointDragMode() { }

	// RVA: 0x286DF8C Offset: 0x286DF8C VA: 0x286DF8C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x286E004 Offset: 0x286E004 VA: 0x286E004
	private void OnResourceDataChange(ulong resourceId) { }

	// RVA: 0x286AF90 Offset: 0x286AF90 VA: 0x286AF90
	private void RefreshTemplateShopStatus() { }

	// RVA: 0x286B1E0 Offset: 0x286B1E0 VA: 0x286B1E0
	public void OnPaintModeChange(bool value) { }

	// RVA: 0x286E08C Offset: 0x286E08C VA: 0x286E08C
	public void .ctor() { }

	// RVA: 0x286E094 Offset: 0x286E094 VA: 0x286E094
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x286E09C Offset: 0x286E09C VA: 0x286E09C
	public void <>iFixBaseProxy_OnUIOpenAsChild() { }

	// RVA: 0x286E0A4 Offset: 0x286E0A4 VA: 0x286E0A4
	public void <>iFixBaseProxy_OnDestroy() { }

	// RVA: 0x286E0AC Offset: 0x286E0AC VA: 0x286E0AC
	public void <>iFixBaseProxy_OnItemBtnClick() { }

	// RVA: 0x286E0B4 Offset: 0x286E0B4 VA: 0x286E0B4
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 18685
{

	// Fields
	public static readonly UIHudNewSceneEditItemContainerController.<>c <>9; // 0x0
	public static Action<int> <>9__54_0; // 0x8

	// Methods

	// RVA: 0x286E0BC Offset: 0x286E0BC VA: 0x286E0BC
	private static void .cctor() { }

	// RVA: 0x286E120 Offset: 0x286E120 VA: 0x286E120
	public void .ctor() { }

	// RVA: 0x286E128 Offset: 0x286E128 VA: 0x286E128
	internal void <RefreshOptionalMapResDownloader>b__54_0(int codeOfLoadingCustomRes) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass54_0 // TypeDefIndex: 18686
{

	// Fields
	public UIHudNewSceneEditItemContainerController <>4__this; // 0x10
	public List<ResourceID> remainIds; // 0x18

	// Methods

	// RVA: 0x286CBE0 Offset: 0x286CBE0 VA: 0x286CBE0
	public void .ctor() { }

	// RVA: 0x286E12C Offset: 0x286E12C VA: 0x286E12C
	internal void <RefreshOptionalMapResDownloader>b__1() { }
}
