// Dll : Assembly-CSharp.dll
// Namespace: COW
public interface IWeaponSkinFeaturePreviewContext // TypeDefIndex: 24319
{

	// Properties
	public abstract bool ABDownloaded { get; }
	public abstract bool IsForceSkipModelAnim { get; }
	public abstract bool IsInPopUpWnd { get; }
	public abstract bool ShouldPreviewFeatureInCurrentWindow { get; }
	public abstract bool UseSpecialSightReskin { get; }
	public abstract FrontEndPreviewComponent FrontEndPreviewComponent { get; }

	// Methods

	//  Slot: 0
	public abstract bool get_ABDownloaded();

	//  Slot: 1
	public abstract bool get_IsForceSkipModelAnim();

	//  Slot: 2
	public abstract bool get_IsInPopUpWnd();

	//  Slot: 3
	public abstract bool get_ShouldPreviewFeatureInCurrentWindow();

	//  Slot: 4
	public abstract bool get_UseSpecialSightReskin();

	//  Slot: 5
	public abstract FrontEndPreviewComponent get_FrontEndPreviewComponent();

	//  Slot: 6
	public abstract UIMaleAvatar GetCreateAvatar();

	//  Slot: 7
	public abstract void SetCurrentAvatar(UIMaleAvatar avatar);

	//  Slot: 8
	public abstract void SetAvatarPos();

	//  Slot: 9
	public abstract void ShowAvatar(uint avatarID, List<uint> clothList, uint weaponID = 0, bool needShowAnim = true, List<uint> checkOptionalIds);

	//  Slot: 10
	public abstract void RefreshPreviewByPreviewComponents(uint curWeaponSkinID, bool needShowWeapon = true);

	//  Slot: 11
	public abstract void Refresh3dPreviewObj(ResourceID model_id, FrontEndPreviewComponent.CollectionPreviewType previewType = 10000, bool skipAnim = false, Nullable<Vector3> objPosition);

	//  Slot: 12
	public abstract void RefreshChangeWeaponPreviewObj(ResourceID modelIDA, ResourceID modelIDB);

	//  Slot: 13
	public abstract void RefreshChangeWeaponPreviewObj(ResourceID modelIDA, ResourceID modelIDB, ResourceID modelIDC);

	//  Slot: 14
	public abstract FrontEndPreviewComponent.CollectionPreviewType GetFeaturePreviewType(WeaponSkinFeature weaponSkinFeature, uint weaponSkinID);

	//  Slot: 15
	public abstract void SetEventTriggerState(bool isEnable);

	//  Slot: 16
	public abstract void StopAllCoroutines();

	//  Slot: 17
	public abstract void PlayEmoteAnimation(uint weaponSkinID, bool CheckLowestDisplay);

	//  Slot: 18
	public abstract void PlayTitle(uint weaponSkinID);

	//  Slot: 19
	public abstract void SetKillNotifyContainer();

	//  Slot: 20
	public abstract object GetKillNotifyCtrl();

	//  Slot: 21
	public abstract void SetKillNotifyCtrl(object ctrl);

	//  Slot: 22
	public abstract void SetAnnouncementContainer();

	//  Slot: 23
	public abstract object GetAnnouncementCtrl();

	//  Slot: 24
	public abstract void SetAnnouncementCtrl(object ctrl);

	//  Slot: 25
	public abstract void OnMagnifierStateChanged(WeaponSkinFeature feature);

	//  Slot: 26
	public abstract void OnMagnifierStateDefault();

	//  Slot: 27
	public abstract GameObject GetPreviewWeaponObj();

	//  Slot: 28
	public abstract void SetPreviewWeaponObj(GameObject obj);

	//  Slot: 29
	public abstract bool ShouldClearCache();

	//  Slot: 30
	public abstract int GetMaxPanelDepth();

	//  Slot: 31
	public abstract uint GetSelectedScopeAttachmentId();

	//  Slot: 32
	public abstract void RefreshSightReskinView(uint weaponSkinId, uint scopeAttachmentId, bool useSpecialSightReskin);

	//  Slot: 33
	public abstract void HideSightReskinView();
}
