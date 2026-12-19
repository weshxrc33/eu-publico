// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIPrivilegePreviewController : UIPreviewBaseController, IUIModelDataChangeObserver, IWeaponSkinFeaturePreviewContext, IClothTriggerEffectPreviewContext // TypeDefIndex: 23063
{

	// Fields
	protected UINewDownloadInfoController m_ObjModelDownloader; // 0xC8
	protected UIModelWeaponSkinUpgrader m_ModelWeaponSkinUpgrader; // 0xD0
	protected GameObject m_PreviewWeaponObj; // 0xD8
	protected UIPrivilegePreviewView m_View; // 0xE0
	protected Camera m_ItemCamera; // 0xE8
	protected Camera m_PopUpWndCamera; // 0xF0
	private GameObject m_ItemCameraGo; // 0xF8
	private GameObject m_PopUpWndCameraGo; // 0x100
	protected UIMaleAvatar m_Avatar; // 0x108
	private uint m_WeaponSkinID; // 0x110
	private UIWeaponKillNotificationItemController m_AnnouncementObj; // 0x118
	private UIPrivilegePreviewContext m_UIChangePreviewContext; // 0x120
	protected Vector3 m_WeaponRotation; // 0x128
	protected Vector3 m_WeaponLocalScale; // 0x134
	protected Vector3 m_WeaponPosition; // 0x140
	protected Vector3 m_AvatarPosition; // 0x14C
	protected Vector3 m_AvatarRotation; // 0x158
	protected Vector3 m_AvatarScale; // 0x164
	private Vector3 ITEM_CAMERA_POSITION; // 0x170
	private Vector3 PREVIEW_ITEM_LOCALPOSITION; // 0x17C
	private Vector3 CLOTHEFFECT_NOAVATAR_LOCALPOSITION; // 0x188
	private const float PREVIEW_ITEM_POSX = -5;
	private const float PREVIROTATE_RATE = 0.5;
	private float m_RotateTime; // 0x194
	private float m_ItemCameraDepth; // 0x198
	private float m_OriMixCameraDepth; // 0x19C
	private Coroutine m_RotateWeaponCoroutine; // 0x1A0
	private Coroutine m_RotateAvatarCoroutine; // 0x1A8
	private uint m_ClothOrBundleId; // 0x1B0
	private bool m_IsFemaleAvatar; // 0x1B4
	private bool m_IsInPopUpWnd; // 0x1B5
	private bool m_IsForceSkipModelAnim; // 0x1B6
	private bool m_AvatarMixCameraGoActiveState; // 0x1B7
	private UIHUDFeedbackItemBaseController m_KillNotifyCtrl; // 0x1B8
	private int m_Weapon2DSoundLoop; // 0x1C0
	public bool m_EnableRotate; // 0x1C4
	private List<GameObject> m_BackEffects; // 0x1C8
	private WeaponSkinData m_SkinDataForBackEffect; // 0x1D0
	public GameObject m_FireSoundAudioSource; // 0x1D8
	private WeaponSkinFeaturePreviewHandler m_CachedHandler; // 0x1E0
	protected uint m_SightReskinSelectedScopeId; // 0x1E8
	protected bool m_UseSpecialSightReskin; // 0x1EC
	private UISightReskinCommonController m_SightReskinCommonCtrl; // 0x1F0
	private const float MixCameraOriginalFOV = 26;
	private const float MixCameraNB2HackFOV = 30;
	protected Transform m_KillNotifyContainer; // 0x1F8
	protected bool m_ShowPreviewWithAvatar; // 0x200
	protected CameraChangeHelper m_CameraChangeHelper; // 0x208
	protected bool m_InitFinalShotBooyahUI; // 0x210
	protected uint m_BooyahAudioTicket; // 0x214

	// Properties
	protected virtual bool UseEvoGunSightReskinPreviewScale { get; }
	private bool COW.IWeaponSkinFeaturePreviewContext.ABDownloaded { get; }
	private bool COW.IWeaponSkinFeaturePreviewContext.IsForceSkipModelAnim { get; }
	private bool COW.IWeaponSkinFeaturePreviewContext.IsInPopUpWnd { get; }
	private bool COW.IWeaponSkinFeaturePreviewContext.ShouldPreviewFeatureInCurrentWindow { get; }
	private bool COW.IWeaponSkinFeaturePreviewContext.UseSpecialSightReskin { get; }
	private FrontEndPreviewComponent COW.IWeaponSkinFeaturePreviewContext.FrontEndPreviewComponent { get; }
	private FrontEndPreviewComponent COW.IClothTriggerEffectPreviewContext.FrontEndPreviewComponent { get; }
	private uint COW.IClothTriggerEffectPreviewContext.ClothOrBundleId { get; set; }
	private uint COW.IClothTriggerEffectPreviewContext.ClothesSetID { get; }
	private bool COW.IClothTriggerEffectPreviewContext.IsFemaleAvatar { get; set; }

	// Methods

	// RVA: 0x3D9C038 Offset: 0x3D9C038 VA: 0x3D9C038 Slot: 134
	protected virtual bool get_UseEvoGunSightReskinPreviewScale() { }

	// RVA: 0x3D9C094 Offset: 0x3D9C094 VA: 0x3D9C094
	public static ResourceID GetResourceID() { }

	// RVA: 0x3D9C140 Offset: 0x3D9C140 VA: 0x3D9C140 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3D9C448 Offset: 0x3D9C448 VA: 0x3D9C448 Slot: 135
	protected virtual void RegisterModels() { }

	// RVA: 0x3D9C504 Offset: 0x3D9C504 VA: 0x3D9C504 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3D9CBF0 Offset: 0x3D9CBF0 VA: 0x3D9CBF0 Slot: 136
	protected virtual void PlayFireSound() { }

	// RVA: 0x3D9CE40 Offset: 0x3D9CE40 VA: 0x3D9CE40
	private void ClearBackEffects() { }

	// RVA: 0x3D9D064 Offset: 0x3D9D064 VA: 0x3D9D064
	private void OnRefreshEventTrigger(bool flag, bool flag1) { }

	// RVA: 0x3D9D160 Offset: 0x3D9D160 VA: 0x3D9D160
	public void SetControllerInPopUpWnd(bool inPopUpWnd = true) { }

	// RVA: 0x3D9D1C0 Offset: 0x3D9D1C0 VA: 0x3D9D1C0
	public void SetForceSkipModelAnim(bool force) { }

	// RVA: 0x3D9D220 Offset: 0x3D9D220 VA: 0x3D9D220
	public UIPrivilegePreviewController.SwitchType SwitchGunPersonPreview(UIPrivilegePreviewController.SwitchType switchType) { }

	// RVA: 0x3D9DE78 Offset: 0x3D9DE78 VA: 0x3D9DE78
	public void SwtichEffectAvatarPreview(bool isAvatarPreview) { }

	// RVA: 0x3D9E128 Offset: 0x3D9E128 VA: 0x3D9E128
	public void RefreshPreview(uint skinID, int weaponSkinFeature, bool refreshNow = true, EPrivilegePreviewType privilegePreviewType = 1) { }

	// RVA: 0x3D9E1CC Offset: 0x3D9E1CC VA: 0x3D9E1CC
	public void SetSightReskinScopeId(uint scopeId) { }

	// RVA: 0x3D9E22C Offset: 0x3D9E22C VA: 0x3D9E22C
	public void SetUseSpecialSightReskin(bool useSpecialSightReskin) { }

	// RVA: 0x3D9E28C Offset: 0x3D9E28C VA: 0x3D9E28C
	public void RefreshPreviewByCurrentState() { }

	// RVA: 0x3D9E2F4 Offset: 0x3D9E2F4 VA: 0x3D9E2F4
	public void PauseFinishMoveVideo() { }

	// RVA: 0x3D9E37C Offset: 0x3D9E37C VA: 0x3D9E37C
	public void ReplayFinishMoveVideo() { }

	// RVA: 0x3D9E558 Offset: 0x3D9E558 VA: 0x3D9E558
	public void SetItemCameraActiveState(bool active) { }

	// RVA: 0x3D9E60C Offset: 0x3D9E60C VA: 0x3D9E60C
	public void SetItemCameraDepth(float depth) { }

	// RVA: 0x3D9E6FC Offset: 0x3D9E6FC VA: 0x3D9E6FC
	public void SetPreviewObjActiveState(bool active) { }

	// RVA: 0x3D9E7B0 Offset: 0x3D9E7B0 VA: 0x3D9E7B0
	protected void ResetWeapon() { }

	// RVA: 0x3D9E984 Offset: 0x3D9E984 VA: 0x3D9E984
	private void LateUpdate() { }

	// RVA: 0x3D9FD3C Offset: 0x3D9FD3C VA: 0x3D9FD3C
	private void SetCamera() { }

	// RVA: 0x3D9FF24 Offset: 0x3D9FF24 VA: 0x3D9FF24
	private void SetPopUpWndCamera() { }

	// RVA: 0x3DA0184 Offset: 0x3DA0184 VA: 0x3DA0184 Slot: 137
	protected virtual void SetAvatarPos() { }

	// RVA: 0x3D9DD2C Offset: 0x3D9DD2C VA: 0x3D9DD2C
	protected void ResetWeaponTransform() { }

	// RVA: 0x3D9D8E0 Offset: 0x3D9D8E0 VA: 0x3D9D8E0
	private void RefreshPreviewByPreviewComponents(uint curWeaponSkinID, bool needShowWeapon = true) { }

	// RVA: 0x3D9EF5C Offset: 0x3D9EF5C VA: 0x3D9EF5C
	private void ShowWeaponFeatureView(uint weaponSkinID, int weaponSkinFeature) { }

	// RVA: 0x3D9FA5C Offset: 0x3D9FA5C VA: 0x3D9FA5C
	private void ShowFlightFeatureView(uint flightID) { }

	// RVA: 0x3D9F420 Offset: 0x3D9F420 VA: 0x3D9F420
	private void ShowClothFeatureView(uint clothID, int clothEffectTriggerID) { }

	// RVA: 0x3D9F7A4 Offset: 0x3D9F7A4 VA: 0x3D9F7A4
	private void ShowFinalShotFeatureView(uint finalShotID, int finalShotFeatureID) { }

	// RVA: 0x3DA033C Offset: 0x3DA033C VA: 0x3DA033C
	private ResourceID GetWithoutAvatarClothEffectRes(uint clothID, int clothEffectTriggerID) { }

	// RVA: 0x3DA0598 Offset: 0x3DA0598 VA: 0x3DA0598
	private bool HasWithoutAvatarClothEffectRes(uint clothID, int clothEffectTriggerID) { }

	// RVA: 0x3DA0818 Offset: 0x3DA0818 VA: 0x3DA0818
	protected void PlayEmoteAnimation(uint weaponSkinID, bool CheckLowestDisplay) { }

	// RVA: 0x3DA0A4C Offset: 0x3DA0A4C VA: 0x3DA0A4C
	protected void PlayTitle(uint weaponSkinID) { }

	// RVA: 0x3D9D664 Offset: 0x3D9D664 VA: 0x3D9D664
	public void SetEventTriggerState(bool isEnable) { }

	// RVA: 0x3DA0B4C Offset: 0x3DA0B4C VA: 0x3DA0B4C
	protected void Ondraging(GameObject go, Vector2 delta) { }

	// RVA: 0x3DA0CE8 Offset: 0x3DA0CE8 VA: 0x3DA0CE8 Slot: 138
	protected virtual void OndragStart(GameObject gameObject) { }

	// RVA: 0x3DA0D4C Offset: 0x3DA0D4C VA: 0x3DA0D4C Slot: 139
	protected virtual void OndragEnd(GameObject gameObject) { }

	// RVA: 0x3D9E844 Offset: 0x3D9E844 VA: 0x3D9E844
	private IEnumerator ResetWeaponInternal() { }

	// RVA: 0x3DA0DE0 Offset: 0x3DA0DE0 VA: 0x3DA0DE0 Slot: 140
	protected virtual void OnRefreshFeatureView(uint weaponSkinID, WeaponSkinFeature weaponSkinFeature) { }

	// RVA: 0x3DA0EBC Offset: 0x3DA0EBC VA: 0x3DA0EBC Slot: 141
	protected virtual void OnRefreshFlightFeatureView(uint flightID) { }

	// RVA: 0x3DA1104 Offset: 0x3DA1104 VA: 0x3DA1104 Slot: 142
	protected virtual void OnRefreshFinalShotFeatureView(uint finalShotID, EFinalShotFeature finalShotFeature) { }

	[Obsolete("Use WeaponSkinFeaturePreviewHandler instead")]
	// RVA: 0x3DA1D98 Offset: 0x3DA1D98 VA: 0x3DA1D98 Slot: 143
	protected virtual void OnRefreshFeatureViewOld(uint weaponSkinID, WeaponSkinFeature weaponSkinFeature) { }

	// RVA: 0x3DA4AA8 Offset: 0x3DA4AA8 VA: 0x3DA4AA8 Slot: 144
	protected virtual void SetKillNotifyContainer() { }

	// RVA: 0x3DA4B18 Offset: 0x3DA4B18 VA: 0x3DA4B18 Slot: 145
	protected virtual void OnRefreshFeatureViewByRes(ResourceID model_id) { }

	// RVA: 0x3DA4D80 Offset: 0x3DA4D80 VA: 0x3DA4D80
	private void SetBackEffect(UIStatedAvatar s) { }

	// RVA: 0x3DA52F8 Offset: 0x3DA52F8 VA: 0x3DA52F8
	public void SetAllCameraState(bool state) { }

	// RVA: 0x3DA54E8 Offset: 0x3DA54E8 VA: 0x3DA54E8
	public void SetMagnifierState(bool isBoost) { }

	// RVA: 0x3DA5568 Offset: 0x3DA5568 VA: 0x3DA5568
	public void InitCameraMove(bool isBelow = false) { }

	// RVA: 0x3DA3D1C Offset: 0x3DA3D1C VA: 0x3DA3D1C
	private bool IsDualWeild(WeaponSkinData data) { }

	// RVA: 0x3D9C888 Offset: 0x3D9C888 VA: 0x3D9C888
	private void ChangeLayer(Transform trans, string targetLayer) { }

	// RVA: 0x3DA5800 Offset: 0x3DA5800 VA: 0x3DA5800 Slot: 146
	protected virtual FrontEndPreviewComponent.CollectionPreviewType GetFeaturePreviewType(WeaponSkinFeature weaponSkinFeature, uint weaponSkinID) { }

	// RVA: 0x3DA184C Offset: 0x3DA184C VA: 0x3DA184C
	protected void Refresh3dPreviewObj(ResourceID model_id, FrontEndPreviewComponent.CollectionPreviewType privilegePreviewType = 10000, bool skipAnim = false, Nullable<Vector3> objPosition) { }

	// RVA: 0x3DA5A38 Offset: 0x3DA5A38 VA: 0x3DA5A38
	protected void ReSetItemCamera() { }

	// RVA: 0x3DA5C8C Offset: 0x3DA5C8C VA: 0x3DA5C8C
	protected void ProcessWeaponObject(Quaternion rotation, Vector3 position, Vector3 localScale, uint weaponSkinID, bool skipAnim = false) { }

	[IDTag(0)]
	// RVA: 0x3DA3DF4 Offset: 0x3DA3DF4 VA: 0x3DA3DF4
	protected void RefreshChangeWeaponPreviewObj(ResourceID modelIDA, ResourceID modelIDB) { }

	// RVA: 0x3DA6258 Offset: 0x3DA6258 VA: 0x3DA6258
	private void SkipWeaponAnimation(GameObject resobj) { }

	[IDTag(1)]
	// RVA: 0x3DA43A8 Offset: 0x3DA43A8 VA: 0x3DA43A8
	protected void RefreshChangeWeaponPreviewObj(ResourceID modelIDA, ResourceID modelIDB, ResourceID modelIDC) { }

	// RVA: 0x3DA6084 Offset: 0x3DA6084 VA: 0x3DA6084
	private void AutoModifyPreviewModelAccordingToResolution(ref GameObject go, bool useY = false, float scaley = 0.5, bool isAvatar = false) { }

	// RVA: 0x3DA63DC Offset: 0x3DA63DC VA: 0x3DA63DC
	private void AutoGen3DPreviewCollider(GameObject go, bool isAvatar = false) { }

	// RVA: 0x3DA6DFC Offset: 0x3DA6DFC VA: 0x3DA6DFC
	protected bool CheckInvaildCollider(Renderer render) { }

	// RVA: 0x3DA69D8 Offset: 0x3DA69D8 VA: 0x3DA69D8
	private void AutoShift3DPreview(ref GameObject go, float scalex, float scaley, bool useY) { }

	// RVA: 0x3D9DC64 Offset: 0x3D9DC64 VA: 0x3D9DC64
	private bool HasWeaponWithFullAnim(uint weaponSkinID) { }

	// RVA: 0x3DA6FF0 Offset: 0x3DA6FF0 VA: 0x3DA6FF0
	public void SetClothPrivilegePreviewData(uint id, bool isFemale) { }

	// RVA: 0x3DA7068 Offset: 0x3DA7068 VA: 0x3DA7068
	public void PrepareAvatarToPreviewEventTriggerEffect(uint clothesSetID = 0) { }

	// RVA: 0x3DA731C Offset: 0x3DA731C VA: 0x3DA731C
	public void PreviewNB2HackTransformer() { }

	// RVA: 0x3DA74C8 Offset: 0x3DA74C8 VA: 0x3DA74C8
	public void PreviewEventTriggerEffect(ClothTriggerEffectPreviewData data) { }

	[Obsolete("Use ClothTriggerEffectPreviewHandler instead")]
	// RVA: 0x3DA7588 Offset: 0x3DA7588 VA: 0x3DA7588
	private void PreviewEventTriggerEffectOld(ClothTriggerEffectPreviewData data) { }

	// RVA: 0x3DA7A98 Offset: 0x3DA7A98 VA: 0x3DA7A98
	private void RefreshMultipleEventTriggerEffect(ClothTriggerEffectPreviewData data, List<uint> clothList) { }

	// RVA: 0x3D9EAC4 Offset: 0x3D9EAC4 VA: 0x3D9EAC4
	public void RefreshObjModelDownloader(EPrivilegePreviewType priviewType) { }

	// RVA: 0x3DA7EE8 Offset: 0x3DA7EE8 VA: 0x3DA7EE8 Slot: 89
	public override bool StopRefreshCurPreview() { }

	// RVA: 0x3DA7F50 Offset: 0x3DA7F50 VA: 0x3DA7F50 Slot: 147
	public virtual bool IsLoopKillNotify() { }

	// RVA: 0x3DA7FB0 Offset: 0x3DA7FB0 VA: 0x3DA7FB0 Slot: 148
	public virtual void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3DA8090 Offset: 0x3DA8090 VA: 0x3DA8090 Slot: 149
	public virtual uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3DA811C Offset: 0x3DA811C VA: 0x3DA811C Slot: 150
	protected virtual void RefreshABDownloadInfo() { }

	// RVA: 0x3DA8190 Offset: 0x3DA8190 VA: 0x3DA8190 Slot: 71
	protected override UIWidget GetFrontEndPreviewBorder() { }

	// RVA: 0x3DA81F8 Offset: 0x3DA81F8 VA: 0x3DA81F8 Slot: 72
	protected override FrontendPreviewType GetPreviewUIType() { }

	// RVA: 0x3DA8258 Offset: 0x3DA8258 VA: 0x3DA8258 Slot: 92
	private bool COW.IWeaponSkinFeaturePreviewContext.get_ABDownloaded() { }

	// RVA: 0x3DA82C0 Offset: 0x3DA82C0 VA: 0x3DA82C0 Slot: 93
	private bool COW.IWeaponSkinFeaturePreviewContext.get_IsForceSkipModelAnim() { }

	// RVA: 0x3DA8320 Offset: 0x3DA8320 VA: 0x3DA8320 Slot: 94
	private bool COW.IWeaponSkinFeaturePreviewContext.get_IsInPopUpWnd() { }

	// RVA: 0x3DA8380 Offset: 0x3DA8380 VA: 0x3DA8380 Slot: 95
	private bool COW.IWeaponSkinFeaturePreviewContext.get_ShouldPreviewFeatureInCurrentWindow() { }

	// RVA: 0x3DA83E0 Offset: 0x3DA83E0 VA: 0x3DA83E0 Slot: 96
	private bool COW.IWeaponSkinFeaturePreviewContext.get_UseSpecialSightReskin() { }

	// RVA: 0x3DA8440 Offset: 0x3DA8440 VA: 0x3DA8440 Slot: 97
	private FrontEndPreviewComponent COW.IWeaponSkinFeaturePreviewContext.get_FrontEndPreviewComponent() { }

	// RVA: 0x3DA84A0 Offset: 0x3DA84A0 VA: 0x3DA84A0 Slot: 98
	private UIMaleAvatar COW.IWeaponSkinFeaturePreviewContext.GetCreateAvatar() { }

	// RVA: 0x3DA8504 Offset: 0x3DA8504 VA: 0x3DA8504 Slot: 99
	private void COW.IWeaponSkinFeaturePreviewContext.SetCurrentAvatar(UIMaleAvatar avatar) { }

	// RVA: 0x3DA8574 Offset: 0x3DA8574 VA: 0x3DA8574 Slot: 100
	private void COW.IWeaponSkinFeaturePreviewContext.SetAvatarPos() { }

	// RVA: 0x3DA85E8 Offset: 0x3DA85E8 VA: 0x3DA85E8 Slot: 101
	private void COW.IWeaponSkinFeaturePreviewContext.ShowAvatar(uint avatarID, List<uint> clothList, uint weaponID, bool needShowAnim, List<uint> checkOptionalIds) { }

	// RVA: 0x3DA86F0 Offset: 0x3DA86F0 VA: 0x3DA86F0 Slot: 102
	private void COW.IWeaponSkinFeaturePreviewContext.RefreshPreviewByPreviewComponents(uint curWeaponSkinID, bool needShowWeapon) { }

	// RVA: 0x3DA8774 Offset: 0x3DA8774 VA: 0x3DA8774 Slot: 103
	private void COW.IWeaponSkinFeaturePreviewContext.Refresh3dPreviewObj(ResourceID model_id, FrontEndPreviewComponent.CollectionPreviewType privilegePreviewType, bool skipAnim, Nullable<Vector3> objPosition) { }

	[IDTag(0)]
	// RVA: 0x3DA8828 Offset: 0x3DA8828 VA: 0x3DA8828 Slot: 104
	private void COW.IWeaponSkinFeaturePreviewContext.RefreshChangeWeaponPreviewObj(ResourceID modelIDA, ResourceID modelIDB) { }

	[IDTag(1)]
	// RVA: 0x3DA88AC Offset: 0x3DA88AC VA: 0x3DA88AC Slot: 105
	private void COW.IWeaponSkinFeaturePreviewContext.RefreshChangeWeaponPreviewObj(ResourceID modelIDA, ResourceID modelIDB, ResourceID modelIDC) { }

	// RVA: 0x3DA893C Offset: 0x3DA893C VA: 0x3DA893C Slot: 106
	private FrontEndPreviewComponent.CollectionPreviewType COW.IWeaponSkinFeaturePreviewContext.GetFeaturePreviewType(WeaponSkinFeature weaponSkinFeature, uint weaponSkinID) { }

	// RVA: 0x3DA89D4 Offset: 0x3DA89D4 VA: 0x3DA89D4 Slot: 107
	private void COW.IWeaponSkinFeaturePreviewContext.SetEventTriggerState(bool isEnable) { }

	// RVA: 0x3DA8A40 Offset: 0x3DA8A40 VA: 0x3DA8A40 Slot: 108
	private void COW.IWeaponSkinFeaturePreviewContext.StopAllCoroutines() { }

	// RVA: 0x3DA8AA4 Offset: 0x3DA8AA4 VA: 0x3DA8AA4 Slot: 109
	private void COW.IWeaponSkinFeaturePreviewContext.PlayEmoteAnimation(uint weaponSkinID, bool CheckLowestDisplay) { }

	// RVA: 0x3DA8B28 Offset: 0x3DA8B28 VA: 0x3DA8B28 Slot: 110
	private void COW.IWeaponSkinFeaturePreviewContext.PlayTitle(uint weaponSkinID) { }

	// RVA: 0x3DA8B94 Offset: 0x3DA8B94 VA: 0x3DA8B94 Slot: 111
	private void COW.IWeaponSkinFeaturePreviewContext.SetKillNotifyContainer() { }

	// RVA: 0x3DA8C08 Offset: 0x3DA8C08 VA: 0x3DA8C08 Slot: 112
	private object COW.IWeaponSkinFeaturePreviewContext.GetKillNotifyCtrl() { }

	// RVA: 0x3DA8E3C Offset: 0x3DA8E3C VA: 0x3DA8E3C Slot: 113
	private void COW.IWeaponSkinFeaturePreviewContext.SetKillNotifyCtrl(object ctrl) { }

	// RVA: 0x3DA8F7C Offset: 0x3DA8F7C VA: 0x3DA8F7C Slot: 114
	private void COW.IWeaponSkinFeaturePreviewContext.SetAnnouncementContainer() { }

	// RVA: 0x3DA8FD8 Offset: 0x3DA8FD8 VA: 0x3DA8FD8 Slot: 115
	private object COW.IWeaponSkinFeaturePreviewContext.GetAnnouncementCtrl() { }

	// RVA: 0x3DA91C0 Offset: 0x3DA91C0 VA: 0x3DA91C0 Slot: 116
	private void COW.IWeaponSkinFeaturePreviewContext.SetAnnouncementCtrl(object ctrl) { }

	// RVA: 0x3DA9300 Offset: 0x3DA9300 VA: 0x3DA9300 Slot: 117
	private void COW.IWeaponSkinFeaturePreviewContext.OnMagnifierStateChanged(WeaponSkinFeature feature) { }

	// RVA: 0x3DA9448 Offset: 0x3DA9448 VA: 0x3DA9448 Slot: 118
	private void COW.IWeaponSkinFeaturePreviewContext.OnMagnifierStateDefault() { }

	// RVA: 0x3DA9574 Offset: 0x3DA9574 VA: 0x3DA9574 Slot: 119
	private GameObject COW.IWeaponSkinFeaturePreviewContext.GetPreviewWeaponObj() { }

	// RVA: 0x3DA95D4 Offset: 0x3DA95D4 VA: 0x3DA95D4 Slot: 120
	private void COW.IWeaponSkinFeaturePreviewContext.SetPreviewWeaponObj(GameObject obj) { }

	// RVA: 0x3DA9644 Offset: 0x3DA9644 VA: 0x3DA9644 Slot: 121
	private bool COW.IWeaponSkinFeaturePreviewContext.ShouldClearCache() { }

	// RVA: 0x3DA96A4 Offset: 0x3DA96A4 VA: 0x3DA96A4 Slot: 122
	private int COW.IWeaponSkinFeaturePreviewContext.GetMaxPanelDepth() { }

	// RVA: 0x3DA97D4 Offset: 0x3DA97D4 VA: 0x3DA97D4 Slot: 123
	private uint COW.IWeaponSkinFeaturePreviewContext.GetSelectedScopeAttachmentId() { }

	// RVA: 0x3DA9834 Offset: 0x3DA9834 VA: 0x3DA9834 Slot: 124
	private void COW.IWeaponSkinFeaturePreviewContext.RefreshSightReskinView(uint weaponSkinId, uint scopeAttachmentId, bool useSpecialSightReskin) { }

	// RVA: 0x3DA9ABC Offset: 0x3DA9ABC VA: 0x3DA9ABC Slot: 125
	private void COW.IWeaponSkinFeaturePreviewContext.HideSightReskinView() { }

	// RVA: 0x3DA9BA8 Offset: 0x3DA9BA8 VA: 0x3DA9BA8 Slot: 126
	private FrontEndPreviewComponent COW.IClothTriggerEffectPreviewContext.get_FrontEndPreviewComponent() { }

	// RVA: 0x3DA9C08 Offset: 0x3DA9C08 VA: 0x3DA9C08 Slot: 127
	private uint COW.IClothTriggerEffectPreviewContext.get_ClothOrBundleId() { }

	// RVA: 0x3DA9C68 Offset: 0x3DA9C68 VA: 0x3DA9C68 Slot: 128
	private void COW.IClothTriggerEffectPreviewContext.set_ClothOrBundleId(uint value) { }

	// RVA: 0x3DA9CD0 Offset: 0x3DA9CD0 VA: 0x3DA9CD0 Slot: 129
	private uint COW.IClothTriggerEffectPreviewContext.get_ClothesSetID() { }

	// RVA: 0x3DA9D2C Offset: 0x3DA9D2C VA: 0x3DA9D2C Slot: 130
	private bool COW.IClothTriggerEffectPreviewContext.get_IsFemaleAvatar() { }

	// RVA: 0x3DA9D8C Offset: 0x3DA9D8C VA: 0x3DA9D8C Slot: 131
	private void COW.IClothTriggerEffectPreviewContext.set_IsFemaleAvatar(bool value) { }

	// RVA: 0x3DA9DF4 Offset: 0x3DA9DF4 VA: 0x3DA9DF4 Slot: 132
	private void COW.IClothTriggerEffectPreviewContext.SwtichEffectAvatarPreview(bool isAvatarPreview) { }

	// RVA: 0x3DA9E60 Offset: 0x3DA9E60 VA: 0x3DA9E60 Slot: 133
	private void COW.IClothTriggerEffectPreviewContext.RefreshPreview(uint clothID, int clothEffectTriggerID, bool refreshNow, EPrivilegePreviewType privilegePreviewType) { }

	// RVA: 0x3DA9F30 Offset: 0x3DA9F30 VA: 0x3DA9F30
	public void .ctor() { }

	// RVA: 0x3DAA0C0 Offset: 0x3DAA0C0 VA: 0x3DAA0C0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3DAA0C8 Offset: 0x3DAA0C8 VA: 0x3DAA0C8
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x3DAA0D0 Offset: 0x3DAA0D0 VA: 0x3DAA0D0
	public bool <>iFixBaseProxy_StopRefreshCurPreview() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum SwitchType // TypeDefIndex: 23061
{

	// Fields
	public int value__; // 0x0
	public const UIPrivilegePreviewController.SwitchType Gun = 0;
	public const UIPrivilegePreviewController.SwitchType Person = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass123_0 // TypeDefIndex: 23062
{

	// Fields
	public UIPrivilegePreviewController <>4__this; // 0x10
	public List<ResourceID> needDownloadResID; // 0x18

	// Methods

	// RVA: 0x3DA7EE0 Offset: 0x3DA7EE0 VA: 0x3DA7EE0
	public void .ctor() { }

	// RVA: 0x3DAA0D8 Offset: 0x3DAA0D8 VA: 0x3DAA0D8
	internal void <RefreshObjModelDownloader>b__0() { }
}
