// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIWeaponSkinUpgraderFeatureController : UIPopupWindowController // TypeDefIndex: 23883
{

	// Fields
	private UIWeaponSkinUpgraderFeatureView m_View; // 0xF0
	private GameObject m_FeatureModel; // 0xF8
	private UIWeaponKillNotificationItemController m_AnnouncementCtrl; // 0x100
	private UIHudStackedKillNotificationController m_KillNotifyCtrl; // 0x108
	private Transform m_FeatureSubTrans; // 0x110
	private UIMaleAvatar m_FeatureAvatar; // 0x118
	private GameObject m_FeatureCamera; // 0x120
	private Camera m_Camera; // 0x128
	private CSSharedItemData m_Data; // 0x130
	private bool m_IsWeaponSkinFeature; // 0x138
	private WeaponSkinData m_WeaponSkinData; // 0x140
	private WeaponSetData m_WeaponSetData; // 0x148
	private WeaponSkinFeature m_WeaponSkinFeature; // 0x150
	private const float m_RotateRate = 0.5;
	private bool m_NeedRotate; // 0x154
	private FrontEndPreviewComponent m_FrontEndPreviewComponent; // 0x158
	private CameraChangeHelper m_ChangeCameraHelper; // 0x160
	private UIScopeSelectController m_UIScopeSelectCtrl; // 0x168
	private uint m_SelectedScopeId; // 0x170
	private UISightReskinCommonController m_SightReskinCommonCtrl; // 0x178
	private const bool kUseSpecialSightReskin = true;
	private static readonly Dictionary<int, UIWeaponSkinUpgraderFeatureController.ModelTransformerAttri> m_TransAttriDict; // 0x0
	public Action m_CloseAction; // 0x180

	// Methods

	// RVA: 0x417D594 Offset: 0x417D594 VA: 0x417D594
	public static ResourceID GetResourceID() { }

	// RVA: 0x417D640 Offset: 0x417D640 VA: 0x417D640 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x417DABC Offset: 0x417DABC VA: 0x417DABC Slot: 73
	public override void OnPopupWindowListChange() { }

	// RVA: 0x417E0C0 Offset: 0x417E0C0 VA: 0x417E0C0
	public void ShowFeatureView(WeaponSkinData data, WeaponSkinFeature feature) { }

	// RVA: 0x417E544 Offset: 0x417E544 VA: 0x417E544
	private void RefreshCustomCDNBg() { }

	// RVA: 0x417EF24 Offset: 0x417EF24 VA: 0x417EF24
	private void CreateFeature() { }

	// RVA: 0x417FA48 Offset: 0x417FA48 VA: 0x417FA48
	private void UpdateSkinMeshRender(bool flag) { }

	// RVA: 0x417FC50 Offset: 0x417FC50 VA: 0x417FC50
	private void OnShowFeature() { }

	// RVA: 0x417E3AC Offset: 0x417E3AC VA: 0x417E3AC
	private void EnableUI(bool v) { }

	// RVA: 0x4180838 Offset: 0x4180838 VA: 0x4180838
	public void Set3DModelVisiable(bool b) { }

	// RVA: 0x417EC64 Offset: 0x417EC64 VA: 0x417EC64
	private void CreateCamera() { }

	// RVA: 0x417F0C0 Offset: 0x417F0C0 VA: 0x417F0C0
	private void CreateFetureItem() { }

	// RVA: 0x4181704 Offset: 0x4181704 VA: 0x4181704
	public void DisplayWeaponPropertyScore() { }

	// RVA: 0x41804D8 Offset: 0x41804D8 VA: 0x41804D8
	public void RefreshWeaponPropertyScore(bool isShow) { }

	// RVA: 0x4180938 Offset: 0x4180938 VA: 0x4180938
	private bool CheckItemABReady(uint itemID) { }

	// RVA: 0x4180AC0 Offset: 0x4180AC0 VA: 0x4180AC0
	private void CreateRigidbody(ResourceID resID) { }

	// RVA: 0x4180CE8 Offset: 0x4180CE8 VA: 0x4180CE8
	private bool CreateAvatar(WeaponSkinData skinData, Vector3 avatarPos, Vector3 avatarRotate, Vector3 avatarScale, bool showDefaultAvatar = false) { }

	// RVA: 0x41812E4 Offset: 0x41812E4 VA: 0x41812E4
	private void PlayWithGun(WeaponSkinData skinData, bool isFemale) { }

	// RVA: 0x41814A8 Offset: 0x41814A8 VA: 0x41814A8
	private void PlayReload(WeaponSkinData skinData, bool isfemale) { }

	// RVA: 0x41815E8 Offset: 0x41815E8 VA: 0x41815E8
	private void PlayChangeWeaponAnim(WeaponSkinData skinData, bool isfemale) { }

	// RVA: 0x417DD74 Offset: 0x417DD74 VA: 0x417DD74
	private void ShowSightReskinPreview() { }

	// RVA: 0x417DC08 Offset: 0x417DC08 VA: 0x417DC08
	private void HideSightReskinPreview() { }

	// RVA: 0x4181B94 Offset: 0x4181B94 VA: 0x4181B94
	private void OnScopeTypeSelected(uint scopeAttachmentId) { }

	// RVA: 0x4181C1C Offset: 0x4181C1C VA: 0x4181C1C
	private void RefreshSightReskinOverlay(uint weaponSkinId, uint scopeAttachmentId) { }

	// RVA: 0x4181A08 Offset: 0x4181A08 VA: 0x4181A08
	private static List<uint> BuildScopeListForSightReskin(uint weaponSkinId) { }

	// RVA: 0x4180064 Offset: 0x4180064 VA: 0x4180064
	private void Adjust3DModel(Dictionary<int, UIWeaponSkinUpgraderFeatureController.ModelTransformerAttri> transAttriDict) { }

	// RVA: 0x4181ED8 Offset: 0x4181ED8 VA: 0x4181ED8
	private void SetFeatureModelTransform(Vector3 pos, Vector3 rot, Vector3 scale) { }

	// RVA: 0x417EBB4 Offset: 0x417EBB4 VA: 0x417EBB4
	private void SetDoNeedRotate() { }

	// RVA: 0x4182024 Offset: 0x4182024 VA: 0x4182024
	private Transform GetSubTransfrom() { }

	// RVA: 0x4182138 Offset: 0x4182138 VA: 0x4182138
	private void Rotate3DModel() { }

	// RVA: 0x41823D4 Offset: 0x41823D4 VA: 0x41823D4
	private void Update() { }

	// RVA: 0x4182450 Offset: 0x4182450 VA: 0x4182450
	private void OnOKBtnClick() { }

	// RVA: 0x41824B4 Offset: 0x41824B4 VA: 0x41824B4
	private void OnShareBtnClik() { }

	// RVA: 0x4182990 Offset: 0x4182990 VA: 0x4182990 Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x4182A00 Offset: 0x4182A00 VA: 0x4182A00 Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x4182A70 Offset: 0x4182A70 VA: 0x4182A70 Slot: 48
	public override void BeforeSharePreview() { }

	// RVA: 0x4182AE0 Offset: 0x4182AE0 VA: 0x4182AE0 Slot: 49
	public override void AfterSharePreview() { }

	// RVA: 0x417E434 Offset: 0x417E434 VA: 0x417E434
	private void SetShareUIVisiable(bool isScreenShot) { }

	// RVA: 0x4180A44 Offset: 0x4180A44 VA: 0x4180A44
	private void SetTouchEnable(bool b) { }

	// RVA: 0x417E720 Offset: 0x417E720 VA: 0x417E720
	private void UpdateViewInfo() { }

	// RVA: 0x4182B50 Offset: 0x4182B50 VA: 0x4182B50
	public void ShowIPTag() { }

	// RVA: 0x4182628 Offset: 0x4182628 VA: 0x4182628
	private void ChangeLayer(Transform trans, string targetLayer) { }

	// RVA: 0x417EEC8 Offset: 0x417EEC8 VA: 0x417EEC8
	private void PlayPopWndSound() { }

	// RVA: 0x4182DB0 Offset: 0x4182DB0 VA: 0x4182DB0
	private void Destroy3DModel() { }

	// RVA: 0x4182F58 Offset: 0x4182F58 VA: 0x4182F58 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x4183008 Offset: 0x4183008 VA: 0x4183008 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x4183278 Offset: 0x4183278 VA: 0x4183278 Slot: 70
	public override bool ClosedByEsc() { }

	// RVA: 0x41832D4 Offset: 0x41832D4 VA: 0x41832D4
	private void OnRefreshEventTrigger(bool flag, bool flag1) { }

	// RVA: 0x41834A8 Offset: 0x41834A8 VA: 0x41834A8
	public void .ctor() { }

	// RVA: 0x41834B8 Offset: 0x41834B8 VA: 0x41834B8
	private static void .cctor() { }

	// RVA: 0x4183BB4 Offset: 0x4183BB4 VA: 0x4183BB4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x4183BBC Offset: 0x4183BBC VA: 0x4183BBC
	public void <>iFixBaseProxy_OnPopupWindowListChange() { }

	// RVA: 0x4183BC4 Offset: 0x4183BC4 VA: 0x4183BC4
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x4183BCC Offset: 0x4183BCC VA: 0x4183BCC
	public void <>iFixBaseProxy_AfterScreenshot() { }

	// RVA: 0x4183BD4 Offset: 0x4183BD4 VA: 0x4183BD4
	public void <>iFixBaseProxy_BeforeSharePreview() { }

	// RVA: 0x4183BDC Offset: 0x4183BDC VA: 0x4183BDC
	public void <>iFixBaseProxy_AfterSharePreview() { }

	// RVA: 0x4183BE4 Offset: 0x4183BE4 VA: 0x4183BE4
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x4183BEC Offset: 0x4183BEC VA: 0x4183BEC
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x4183BF4 Offset: 0x4183BF4 VA: 0x4183BF4
	public bool <>iFixBaseProxy_ClosedByEsc() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class ModelTransformerAttri // TypeDefIndex: 23882
{

	// Fields
	public Vector3 m_Pos; // 0x10
	public Vector3 m_Rot; // 0x1C
	public Vector3 m_Scale; // 0x28

	// Methods

	// RVA: 0x4183B3C Offset: 0x4183B3C VA: 0x4183B3C
	public void .ctor(Vector3 pos, Vector3 rot, Vector3 scale) { }
}
