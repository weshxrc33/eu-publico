// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UITenth_Special_Sys_ShowModelWndController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 15270
{

	// Fields
	private UITenth_Special_Sys_ShowModelWndView m_View; // 0xB0
	private UITenth_Special_Sys_PrivilegePreviewController m_PrivilegePreviewCtrl; // 0xB8
	private UIModelTenth_Special_Sys m_Model; // 0xC0
	private UIModelWeaponSkinUpgrader m_ModelWeaponSkinUpgrader; // 0xC8
	private UIModelGroup m_ModelGroup; // 0xD0
	private UIModelWishList m_ModelWishList; // 0xD8
	private bool m_ForceObtained; // 0xE0
	private bool m_ActivityItemObtained; // 0xE1
	private bool m_IsPreviewHidden; // 0xE2
	private bool m_IsPreviewScreenVisible; // 0xE3
	private UIWishListBtnController m_WishListBtnCtrl; // 0xE8
	private SkinOwnAndOpenInfo m_SkinOwnAndOpenInfo; // 0xF0
	private ETenthSpecialShowModelMode m_DefaultModelMode; // 0xF8
	private uint m_ModelPreviewSkinId; // 0xFC
	private uint m_PlayingPreviewSkinId; // 0x100
	private int m_PlayingPreviewFeature; // 0x104
	private Transform m_Model3DAnchor; // 0x108
	private Transform m_Avatar3DAnchor; // 0x110
	private Camera m_PreviewUICamera; // 0x118

	// Methods

	// RVA: 0x190E1F0 Offset: 0x190E1F0 VA: 0x190E1F0
	public static ResourceID GetResourceID() { }

	// RVA: 0x190E29C Offset: 0x190E29C VA: 0x190E29C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x190E7E4 Offset: 0x190E7E4 VA: 0x190E7E4
	public void BindPreviewAnchors(Transform model3D, Transform avatar3D, Camera uiCamera) { }

	// RVA: 0x190E888 Offset: 0x190E888 VA: 0x190E888
	public void SyncPreviewAnchorPositions() { }

	// RVA: 0x190EB64 Offset: 0x190EB64 VA: 0x190EB64
	public void AlignPreviewToAnchors() { }

	// RVA: 0x190EA40 Offset: 0x190EA40 VA: 0x190EA40
	private Camera GetPreviewUICamera(int layer) { }

	// RVA: 0x190EDFC Offset: 0x190EDFC VA: 0x190EDFC Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x190F15C Offset: 0x190F15C VA: 0x190F15C
	public void SetPanelDepth(int depth) { }

	// RVA: 0x190F278 Offset: 0x190F278 VA: 0x190F278
	public int GetPanelDepth() { }

	// RVA: 0x190F2F0 Offset: 0x190F2F0 VA: 0x190F2F0
	public void RefreshItemCameraDepth() { }

	// RVA: 0x190EFC4 Offset: 0x190EFC4 VA: 0x190EFC4
	private float GetItemCameraDepth() { }

	// RVA: 0x190F3C8 Offset: 0x190F3C8 VA: 0x190F3C8
	private string GetLogSourcePrefix() { }

	// RVA: 0x190EF44 Offset: 0x190EF44 VA: 0x190EF44
	private void LogClick(string eventName) { }

	// RVA: 0x190F5C8 Offset: 0x190F5C8 VA: 0x190F5C8
	public void SetObtainDisplay(bool forceObtained, bool activityItemObtained) { }

	// RVA: 0x190F640 Offset: 0x190F640 VA: 0x190F640
	public void SetDefaultModelMode(ETenthSpecialShowModelMode mode) { }

	// RVA: 0x190F6A0 Offset: 0x190F6A0 VA: 0x190F6A0
	public bool IsPlayingPrivilege(uint skinId, WeaponSkinFeature feature) { }

	// RVA: 0x190F7D0 Offset: 0x190F7D0 VA: 0x190F7D0
	public void RefreshDefaultModel(uint skinId, int level, WeaponSkinFeature feature = 1) { }

	// RVA: 0x190F880 Offset: 0x190F880 VA: 0x190F880
	public void Refresh(uint skinId, int level, WeaponSkinFeature feature = 1, uint modelPreviewSkinId = 0) { }

	// RVA: 0x191070C Offset: 0x191070C VA: 0x191070C
	public void PreviewPrivilege(SkinOwnAndOpenInfo info, WeaponSkinFeature feature, bool isSpecialToggle = true) { }

	// RVA: 0x19103C4 Offset: 0x19103C4 VA: 0x19103C4
	private void ShowPreviewContentIfVisible() { }

	// RVA: 0x191086C Offset: 0x191086C VA: 0x191086C
	private bool CanShowPreview() { }

	// RVA: 0x19108E4 Offset: 0x19108E4 VA: 0x19108E4
	public void SetPreviewScreenVisible(bool isVisible) { }

	// RVA: 0x1910948 Offset: 0x1910948 VA: 0x1910948
	private void RefreshPreviewVisibility() { }

	// RVA: 0x19102F4 Offset: 0x19102F4 VA: 0x19102F4
	public void HidePreview() { }

	// RVA: 0x1910AD8 Offset: 0x1910AD8 VA: 0x1910AD8
	private void StopPreviewFireSound() { }

	// RVA: 0x1910C38 Offset: 0x1910C38 VA: 0x1910C38
	public void ShowPreview() { }

	// RVA: 0x19104F4 Offset: 0x19104F4 VA: 0x19104F4
	public void RefreshPreview(int wpSkinFeature, bool isSpecialToggle = true) { }

	// RVA: 0x1910CC4 Offset: 0x1910CC4 VA: 0x1910CC4
	public void OnPreviewFeatureChanged(WeaponSkinFeature feature, bool isABDownloaded) { }

	// RVA: 0x1910E14 Offset: 0x1910E14 VA: 0x1910E14 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1910F44 Offset: 0x1910F44 VA: 0x1910F44
	private void RefreshAfterEvoGunUpgrade(object[] param) { }

	// RVA: 0x1911140 Offset: 0x1911140 VA: 0x1911140 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x190FC54 Offset: 0x190FC54 VA: 0x190FC54
	private void RefreshObtainState() { }

	// RVA: 0x1911324 Offset: 0x1911324 VA: 0x1911324
	private uint GetObtainLabelSkinLevel() { }

	// RVA: 0x19111EC Offset: 0x19111EC VA: 0x19111EC
	private bool ShowAsObtained() { }

	// RVA: 0x190F0FC Offset: 0x190F0FC VA: 0x190F0FC
	private void RefreshActionButtons() { }

	// RVA: 0x1911480 Offset: 0x1911480 VA: 0x1911480
	private void RefreshWishListButton() { }

	// RVA: 0x1911264 Offset: 0x1911264 VA: 0x1911264
	private bool IsWarmUpShowModel() { }

	// RVA: 0x1911788 Offset: 0x1911788 VA: 0x1911788
	private void RefreshTryOutButton() { }

	// RVA: 0x1911998 Offset: 0x1911998 VA: 0x1911998
	private void SetPreviewObjVisible() { }

	// RVA: 0x1911AC4 Offset: 0x1911AC4 VA: 0x1911AC4
	private void OnTryOutBtnClick() { }

	// RVA: 0x19122B8 Offset: 0x19122B8 VA: 0x19122B8
	private void OnGotoLinkBtnClick() { }

	// RVA: 0x1912468 Offset: 0x1912468 VA: 0x1912468
	public void .ctor() { }

	// RVA: 0x1912500 Offset: 0x1912500 VA: 0x1912500
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1912508 Offset: 0x1912508 VA: 0x1912508
	public void <>iFixBaseProxy_OnUIOpen() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 15268
{

	// Fields
	public static readonly UITenth_Special_Sys_ShowModelWndController.<>c <>9; // 0x0
	public static Action <>9__58_1; // 0x8

	// Methods

	// RVA: 0x1912510 Offset: 0x1912510 VA: 0x1912510
	private static void .cctor() { }

	// RVA: 0x1912574 Offset: 0x1912574 VA: 0x1912574
	public void .ctor() { }

	// RVA: 0x191257C Offset: 0x191257C VA: 0x191257C
	internal void <OnTryOutBtnClick>b__58_1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass58_0 // TypeDefIndex: 15269
{

	// Fields
	public UITenth_Special_Sys_ShowModelWndController <>4__this; // 0x10
	public uint maxLevelSkin; // 0x18
	public uint gopos; // 0x1C
	public string subgopos; // 0x20

	// Methods

	// RVA: 0x19122B0 Offset: 0x19122B0 VA: 0x19122B0
	public void .ctor() { }

	// RVA: 0x1912614 Offset: 0x1912614 VA: 0x1912614
	internal void <OnTryOutBtnClick>b__0() { }
}
