// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIHudNewSceneEditItemTipsPopController : UIBaseController // TypeDefIndex: 18698
{

	// Fields
	private UIHudNewSceneEditItemTipsPopView m_View; // 0xB0
	private SceneEditPrefabConfigData m_PrefabData; // 0xB8
	private IGADFDKGMEI m_TemplateData; // 0xC0
	private ulong m_ResourceId; // 0xC8
	private EUGCAssetProviderType m_Type; // 0xD0
	private BNOIPMIBMLF m_Game; // 0xD8
	private UGCAssetExplorer m_Explorer; // 0xE0
	private SceneEditResourceShopManager m_Manager; // 0xE8
	private float m_MinY; // 0xF0
	private float m_MaxY; // 0xF4
	private float m_PosX; // 0xF8
	private Color GRAY_LABEL_COLOR; // 0xFC
	private Color YELLOW_UPLOAD_COLOR; // 0x10C
	private uint RED_COST_COLOR; // 0x11C
	private const int EDGE_HEIGHT = 10;
	private const int SPACE_HEIGHT = 6;
	private const int TEMPLATE_HEIGHT = 36;
	private const int RESOURCE_HEIGHT = 78;
	private UIClickMask m_ClickMask; // 0x120

	// Methods

	// RVA: 0x287C844 Offset: 0x287C844 VA: 0x287C844
	public static ResourceID GetResourceID() { }

	// RVA: 0x287C8F0 Offset: 0x287C8F0 VA: 0x287C8F0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x287CDB0 Offset: 0x287CDB0 VA: 0x287CDB0 Slot: 39
	public override void Show() { }

	// RVA: 0x287CE3C Offset: 0x287CE3C VA: 0x287CE3C Slot: 29
	protected override void OnUIOpenAsChild() { }

	// RVA: 0x287D084 Offset: 0x287D084 VA: 0x287D084
	private void ClearData() { }

	// RVA: 0x287D108 Offset: 0x287D108 VA: 0x287D108
	public void ResetClickMask() { }

	// RVA: 0x287415C Offset: 0x287415C VA: 0x287415C
	public void SetPrefabData(SceneEditPrefabConfigData data, Vector3 pos, EUGCAssetProviderType type) { }

	// RVA: 0x287D8E0 Offset: 0x287D8E0 VA: 0x287D8E0
	private void CalculatePos(int height, ref Vector3 localPos) { }

	// RVA: 0x287D9B0 Offset: 0x287D9B0 VA: 0x287D9B0
	private void OnResourceDataChange(ulong resourceId) { }

	// RVA: 0x2874C30 Offset: 0x2874C30 VA: 0x2874C30
	public void SetTemplateData(IGADFDKGMEI data, Vector3 pos, EUGCAssetProviderType type) { }

	// RVA: 0x287D1E4 Offset: 0x287D1E4 VA: 0x287D1E4
	private void RefreshResource(ref int height) { }

	// RVA: 0x287DB88 Offset: 0x287DB88 VA: 0x287DB88
	private void OnAttributeButtonClick() { }

	// RVA: 0x287DD28 Offset: 0x287DD28 VA: 0x287DD28
	private void OnBtnShareClick() { }

	// RVA: 0x287DF78 Offset: 0x287DF78 VA: 0x287DF78
	private bool TryGetResourceIndex(out UGCResourceIndexEntry entry) { }

	// RVA: 0x287E074 Offset: 0x287E074 VA: 0x287E074
	private bool TryBuildUUIDWithVersion(out string uuidWithVersion) { }

	// RVA: 0x287E278 Offset: 0x287E278 VA: 0x287E278
	private void OnBtnDeleteClick() { }

	// RVA: 0x287EBF0 Offset: 0x287EBF0 VA: 0x287EBF0
	private bool TryGetStorePrefabAssetIdFromPrefabData(out string prefabAssetId) { }

	// RVA: 0x287ED30 Offset: 0x287ED30 VA: 0x287ED30
	private void OnBtnUploadClick() { }

	// RVA: 0x287F3D4 Offset: 0x287F3D4 VA: 0x287F3D4
	private void OnBtnDetailClick() { }

	// RVA: 0x287F56C Offset: 0x287F56C VA: 0x287F56C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x287F610 Offset: 0x287F610 VA: 0x287F610
	private void <OnBtnDetailClick>b__37_0() { }

	// RVA: 0x287F6C4 Offset: 0x287F6C4 VA: 0x287F6C4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x287F6CC Offset: 0x287F6CC VA: 0x287F6CC
	public void <>iFixBaseProxy_Show() { }

	// RVA: 0x287F6D4 Offset: 0x287F6D4 VA: 0x287F6D4
	public void <>iFixBaseProxy_OnUIOpenAsChild() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass25_0 // TypeDefIndex: 18696
{

	// Fields
	public long typeId; // 0x10

	// Methods

	// RVA: 0x287F71C Offset: 0x287F71C VA: 0x287F71C
	public void .ctor() { }

	// RVA: 0x287F724 Offset: 0x287F724 VA: 0x287F724
	internal bool <SetPrefabData>b__0(InspectorCraftlandConfig_Default e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass34_0 // TypeDefIndex: 18697
{

	// Fields
	public UIHudNewSceneEditItemTipsPopController <>4__this; // 0x10
	public UGCAssetRef assetRef; // 0x18

	// Methods

	// RVA: 0x287F748 Offset: 0x287F748 VA: 0x287F748
	public void .ctor() { }

	// RVA: 0x287F750 Offset: 0x287F750 VA: 0x287F750
	internal void <OnBtnDeleteClick>b__0() { }

	// RVA: 0x287F7BC Offset: 0x287F7BC VA: 0x287F7BC
	internal void <OnBtnDeleteClick>b__1() { }
}
