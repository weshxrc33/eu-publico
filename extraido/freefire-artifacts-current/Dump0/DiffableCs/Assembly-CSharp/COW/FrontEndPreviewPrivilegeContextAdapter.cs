// Dll : Assembly-CSharp.dll
// Namespace: COW
public class FrontEndPreviewPrivilegeContextAdapter : IWeaponSkinFeaturePreviewContext // TypeDefIndex: 24185
{

	// Fields
	private FrontEndPreviewComponent m_PreviewComponent; // 0x10
	private bool m_ABDownloaded; // 0x18
	private bool m_IsForceSkipModelAnim; // 0x19
	private bool m_IsInPopUpWnd; // 0x1A
	private bool m_ShouldPreviewFeatureInCurrentWindow; // 0x1B
	private bool m_ClearTemporaryFeaturePreviewOnRefresh; // 0x1C
	private bool m_UseSpecialSightReskin; // 0x1D
	private uint m_SelectedScopeAttachmentId; // 0x20
	public Action<uint, uint, bool> RefreshSightReskinAction; // 0x28
	public Action HideSightReskinAction; // 0x30
	private GameObject m_PreviewWeaponObj; // 0x38
	private WeaponSkinData m_PreviewWeaponSkinData; // 0x40
	private Transform m_KillNotifyContainer; // 0x48
	private object m_KillNotifyCtrl; // 0x50
	private object m_AnnouncementCtrl; // 0x58
	private Transform m_AnnouncementContainer; // 0x60
	private WeaponSkinFeaturePreviewHandler m_CachedHandler; // 0x68
	private UIBaseController m_ParentController; // 0x70

	// Properties
	public bool ABDownloaded { get; set; }
	public bool IsForceSkipModelAnim { get; set; }
	public bool IsInPopUpWnd { get; set; }
	public bool ShouldPreviewFeatureInCurrentWindow { get; set; }
	public bool ClearTemporaryFeaturePreviewOnRefresh { get; set; }
	public bool UseSpecialSightReskin { get; set; }
	public FrontEndPreviewComponent FrontEndPreviewComponent { get; }

	// Methods

	// RVA: 0x42E6454 Offset: 0x42E6454 VA: 0x42E6454
	public void .ctor(FrontEndPreviewComponent previewComponent, UIBaseController parentController) { }

	// RVA: 0x42E64B0 Offset: 0x42E64B0 VA: 0x42E64B0
	public WeaponSkinFeaturePreviewHandler GetOrCreateHandler() { }

	// RVA: 0x42E6580 Offset: 0x42E6580 VA: 0x42E6580
	public void ClearHandler(bool clearReference = true) { }

	// RVA: 0x42E6608 Offset: 0x42E6608 VA: 0x42E6608 Slot: 4
	public bool get_ABDownloaded() { }

	// RVA: 0x42E6668 Offset: 0x42E6668 VA: 0x42E6668
	public void set_ABDownloaded(bool value) { }

	// RVA: 0x42E66C8 Offset: 0x42E66C8 VA: 0x42E66C8 Slot: 5
	public bool get_IsForceSkipModelAnim() { }

	// RVA: 0x42E6728 Offset: 0x42E6728 VA: 0x42E6728
	public void set_IsForceSkipModelAnim(bool value) { }

	// RVA: 0x42E6790 Offset: 0x42E6790 VA: 0x42E6790 Slot: 6
	public bool get_IsInPopUpWnd() { }

	// RVA: 0x42E67F0 Offset: 0x42E67F0 VA: 0x42E67F0
	public void set_IsInPopUpWnd(bool value) { }

	// RVA: 0x42E6858 Offset: 0x42E6858 VA: 0x42E6858 Slot: 7
	public bool get_ShouldPreviewFeatureInCurrentWindow() { }

	// RVA: 0x42E68B8 Offset: 0x42E68B8 VA: 0x42E68B8
	public void set_ShouldPreviewFeatureInCurrentWindow(bool value) { }

	// RVA: 0x42E6920 Offset: 0x42E6920 VA: 0x42E6920
	public bool get_ClearTemporaryFeaturePreviewOnRefresh() { }

	// RVA: 0x42E6978 Offset: 0x42E6978 VA: 0x42E6978
	public void set_ClearTemporaryFeaturePreviewOnRefresh(bool value) { }

	// RVA: 0x42E69E0 Offset: 0x42E69E0 VA: 0x42E69E0 Slot: 8
	public bool get_UseSpecialSightReskin() { }

	// RVA: 0x42E6A40 Offset: 0x42E6A40 VA: 0x42E6A40
	public void set_UseSpecialSightReskin(bool value) { }

	// RVA: 0x42E6AA8 Offset: 0x42E6AA8 VA: 0x42E6AA8 Slot: 9
	public FrontEndPreviewComponent get_FrontEndPreviewComponent() { }

	// RVA: 0x42E6B08 Offset: 0x42E6B08 VA: 0x42E6B08 Slot: 10
	public UIMaleAvatar GetCreateAvatar() { }

	// RVA: 0x42E6B7C Offset: 0x42E6B7C VA: 0x42E6B7C Slot: 11
	public void SetCurrentAvatar(UIMaleAvatar avatar) { }

	// RVA: 0x42E6BE0 Offset: 0x42E6BE0 VA: 0x42E6BE0 Slot: 12
	public void SetAvatarPos() { }

	// RVA: 0x42E6C3C Offset: 0x42E6C3C VA: 0x42E6C3C Slot: 13
	public void ShowAvatar(uint avatarID, List<uint> clothList, uint weaponID = 0, bool needShowAnim = true, List<uint> checkOptionalIds) { }

	// RVA: 0x42E6D40 Offset: 0x42E6D40 VA: 0x42E6D40 Slot: 14
	public void RefreshPreviewByPreviewComponents(uint curWeaponSkinID, bool needShowWeapon = true) { }

	// RVA: 0x42E7020 Offset: 0x42E7020 VA: 0x42E7020 Slot: 15
	public void Refresh3dPreviewObj(ResourceID model_id, FrontEndPreviewComponent.CollectionPreviewType previewType = 10000, bool skipAnim = false, Nullable<Vector3> objPosition) { }

	[IDTag(0)]
	// RVA: 0x42E733C Offset: 0x42E733C VA: 0x42E733C Slot: 16
	public void RefreshChangeWeaponPreviewObj(ResourceID modelIDA, ResourceID modelIDB) { }

	[IDTag(1)]
	// RVA: 0x42E7964 Offset: 0x42E7964 VA: 0x42E7964 Slot: 17
	public void RefreshChangeWeaponPreviewObj(ResourceID modelIDA, ResourceID modelIDB, ResourceID modelIDC) { }

	// RVA: 0x42E80EC Offset: 0x42E80EC VA: 0x42E80EC Slot: 18
	public FrontEndPreviewComponent.CollectionPreviewType GetFeaturePreviewType(WeaponSkinFeature weaponSkinFeature, uint weaponSkinID) { }

	// RVA: 0x42E831C Offset: 0x42E831C VA: 0x42E831C Slot: 19
	public void SetEventTriggerState(bool isEnable) { }

	// RVA: 0x42E8380 Offset: 0x42E8380 VA: 0x42E8380 Slot: 20
	public void StopAllCoroutines() { }

	// RVA: 0x42E83DC Offset: 0x42E83DC VA: 0x42E83DC Slot: 21
	public void PlayEmoteAnimation(uint weaponSkinID, bool CheckLowestDisplay) { }

	// RVA: 0x42E865C Offset: 0x42E865C VA: 0x42E865C Slot: 22
	public void PlayTitle(uint weaponSkinID) { }

	// RVA: 0x42E87BC Offset: 0x42E87BC VA: 0x42E87BC Slot: 23
	public void SetKillNotifyContainer() { }

	// RVA: 0x42E8998 Offset: 0x42E8998 VA: 0x42E8998 Slot: 24
	public object GetKillNotifyCtrl() { }

	// RVA: 0x42E8BBC Offset: 0x42E8BBC VA: 0x42E8BBC Slot: 25
	public void SetKillNotifyCtrl(object ctrl) { }

	// RVA: 0x42E8C2C Offset: 0x42E8C2C VA: 0x42E8C2C Slot: 26
	public void SetAnnouncementContainer() { }

	// RVA: 0x42E8E4C Offset: 0x42E8E4C VA: 0x42E8E4C Slot: 27
	public object GetAnnouncementCtrl() { }

	// RVA: 0x42E9158 Offset: 0x42E9158 VA: 0x42E9158 Slot: 28
	public void SetAnnouncementCtrl(object ctrl) { }

	// RVA: 0x42E91C8 Offset: 0x42E91C8 VA: 0x42E91C8 Slot: 29
	public void OnMagnifierStateChanged(WeaponSkinFeature feature) { }

	// RVA: 0x42E922C Offset: 0x42E922C VA: 0x42E922C Slot: 30
	public void OnMagnifierStateDefault() { }

	// RVA: 0x42E9288 Offset: 0x42E9288 VA: 0x42E9288 Slot: 31
	public GameObject GetPreviewWeaponObj() { }

	// RVA: 0x42E92E8 Offset: 0x42E92E8 VA: 0x42E92E8 Slot: 32
	public void SetPreviewWeaponObj(GameObject obj) { }

	// RVA: 0x42E9358 Offset: 0x42E9358 VA: 0x42E9358
	public void ClearTemporaryFeaturePreview() { }

	// RVA: 0x42E94CC Offset: 0x42E94CC VA: 0x42E94CC Slot: 33
	public bool ShouldClearCache() { }

	// RVA: 0x42E9528 Offset: 0x42E9528 VA: 0x42E9528 Slot: 34
	public int GetMaxPanelDepth() { }

	// RVA: 0x42E9648 Offset: 0x42E9648 VA: 0x42E9648 Slot: 35
	public uint GetSelectedScopeAttachmentId() { }

	// RVA: 0x42E96A8 Offset: 0x42E96A8 VA: 0x42E96A8
	public void SetSelectedScopeAttachmentId(uint scopeAttachmentId) { }

	// RVA: 0x42E9710 Offset: 0x42E9710 VA: 0x42E9710 Slot: 36
	public void RefreshSightReskinView(uint weaponSkinId, uint scopeAttachmentId, bool useSpecialSightReskin) { }

	// RVA: 0x42E97C0 Offset: 0x42E97C0 VA: 0x42E97C0 Slot: 37
	public void HideSightReskinView() { }
}
