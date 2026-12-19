// Dll : Assembly-CSharp.dll
// Namespace: COW
public class FrontEndPreviewItemCreator : FrontEndPreviewBaseCreator // TypeDefIndex: 24184
{

	// Fields
	[CompilerGenerated]
	private uint <CurrentItemID>k__BackingField; // 0xA8
	protected UIFrontEndPreview2DItemController m_Preview2DItem; // 0xB0
	protected uint m_WeaponID; // 0xB8
	protected uint m_CollectionID; // 0xBC
	protected FrontEndPreviewComponent.CollectionPreviewType m_CollectionType; // 0xC0
	protected PlayDoubleWeaponParams m_CachedDoubleWeaponParams; // 0xC8
	protected List<GameObject> m_WeaponPreviewShowList; // 0xD0
	protected HashSet<uint> m_AsyncLoadTickets; // 0xD8
	protected FrontEndPreviewShow3DItemCallback m_Show3DItemCallback; // 0xE0
	[CompilerGenerated]
	private Quaternion <WeaponOriginQuatertion>k__BackingField; // 0xE8
	protected ResourceRefCache m_3dModelRefCache; // 0xF8
	public const string WEAPON_SWITCH_SKIN_A = "WeaponA";
	public const string WEAPON_SWITCH_SKIN_B = "WeaponB";
	public const string WEAPON_SWITCH_SKIN_C = "WeaponC";
	protected UIFrontEndPreviewVideoPlayerController m_VideoPlayerController; // 0x100
	protected GameObject m_PreviewCG; // 0x108
	protected UIPetAvatar m_PetAvatar; // 0x110
	protected List<UIMaleAvatar> m_MaleAvatars; // 0x118
	private uint m_DelayCallHyperBookAnim; // 0x120
	protected GameObject m_TouchArea; // 0x128
	private float m_ItemCameraOriginalFov; // 0x130
	private CameraChangeHelper m_CameraChangeHelper; // 0x138
	private bool m_UseMallWeaponPreview; // 0x140
	private float m_ItemCameraOriginalNear; // 0x144
	private float m_ItemCameraOriginalFar; // 0x148
	private Transform m_MallWeaponReference; // 0x150
	private float m_MallWeaponReferenceY; // 0x158
	private const float DoubleWheelWeaponPreviewPosY = 0.65;
	private const float DoubleWheelEntranceCameraPanY = -0.16;
	private ResourceID m_PendingPrimeBoardRes; // 0x15C
	private GameObject m_PrimeBoardGo; // 0x160
	private VehicleSkinData m_VehicleSkinData; // 0x168
	private Action<GameObject> m_callbackOnPetCreated; // 0x170
	private uint m_defaultPetID; // 0x178
	private uint m_defaultPetSkin; // 0x17C

	// Properties
	public uint CurrentItemID { get; set; }
	public UIFrontEndPreview2DItemController Preview2DItemCtrl { get; }
	public Quaternion WeaponOriginQuatertion { get; set; }
	public GameObject PreviewCG { get; }
	public UIPetAvatar PetAvatar { get; set; }
	private float PreviewTargetPosY { get; }
	private bool ShouldAdaptWeaponPanY { get; }
	private float PreviewPanY { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x42C65C4 Offset: 0x42C65C4 VA: 0x42C65C4
	public uint get_CurrentItemID() { }

	[CompilerGenerated]
	// RVA: 0x42C65CC Offset: 0x42C65CC VA: 0x42C65CC
	private void set_CurrentItemID(uint value) { }

	// RVA: 0x42B9F34 Offset: 0x42B9F34 VA: 0x42B9F34
	public UIFrontEndPreview2DItemController get_Preview2DItemCtrl() { }

	[CompilerGenerated]
	// RVA: 0x42C65D4 Offset: 0x42C65D4 VA: 0x42C65D4
	public Quaternion get_WeaponOriginQuatertion() { }

	[CompilerGenerated]
	// RVA: 0x42C65E0 Offset: 0x42C65E0 VA: 0x42C65E0
	private void set_WeaponOriginQuatertion(Quaternion value) { }

	// RVA: 0x42BA094 Offset: 0x42BA094 VA: 0x42BA094
	public GameObject get_PreviewCG() { }

	// RVA: 0x42BA034 Offset: 0x42BA034 VA: 0x42BA034
	public UIPetAvatar get_PetAvatar() { }

	// RVA: 0x42C65EC Offset: 0x42C65EC VA: 0x42C65EC
	public void set_PetAvatar(UIPetAvatar value) { }

	// RVA: 0x42C665C Offset: 0x42C665C VA: 0x42C665C
	private float get_PreviewTargetPosY() { }

	// RVA: 0x42C66E0 Offset: 0x42C66E0 VA: 0x42C66E0
	private bool get_ShouldAdaptWeaponPanY() { }

	// RVA: 0x42C6794 Offset: 0x42C6794 VA: 0x42C6794
	private float get_PreviewPanY() { }

	// RVA: 0x42C6898 Offset: 0x42C6898 VA: 0x42C6898 Slot: 4
	public override void Init(FrontEndPreviewComponent comp, UIBaseController parentCtrl, FrontEndPreviewContentCreator creator, GameObject groundShadow) { }

	// RVA: 0x42C70B0 Offset: 0x42C70B0 VA: 0x42C70B0 Slot: 6
	public override void OnTempHidePreview() { }

	// RVA: 0x42C777C Offset: 0x42C777C VA: 0x42C777C Slot: 7
	public override void OnClosePreview() { }

	// RVA: 0x42C78EC Offset: 0x42C78EC VA: 0x42C78EC Slot: 8
	protected override FrontEndPreviewComponent.Cameratype GetPreviewCameratype() { }

	// RVA: 0x42BB44C Offset: 0x42BB44C VA: 0x42BB44C
	public void ClearCache(bool closeCg = false) { }

	// RVA: 0x42BB9C8 Offset: 0x42BB9C8 VA: 0x42BB9C8
	public void ClearResourceRefCache() { }

	// RVA: 0x42C3614 Offset: 0x42C3614 VA: 0x42C3614
	public void CloseCG() { }

	// RVA: 0x42C794C Offset: 0x42C794C VA: 0x42C794C
	private void ClearPetAvatar() { }

	// RVA: 0x42C7370 Offset: 0x42C7370 VA: 0x42C7370
	private void ClearAvatars() { }

	// RVA: 0x42C7A68 Offset: 0x42C7A68 VA: 0x42C7A68 Slot: 9
	public override void OnSwitchCamera(FrontEndPreviewComponent.Cameratype type) { }

	// RVA: 0x42C7C98 Offset: 0x42C7C98 VA: 0x42C7C98 Slot: 10
	public override void CloseCamera() { }

	// RVA: 0x42C6E4C Offset: 0x42C6E4C VA: 0x42C6E4C
	private void SetCommonItemCameratrans(Vector3 pos, Quaternion rotate) { }

	// RVA: 0x42BBD28 Offset: 0x42BBD28 VA: 0x42BBD28
	public void ReSetCamera() { }

	// RVA: 0x42BED54 Offset: 0x42BED54 VA: 0x42BED54
	public void SetPetCreateCallback(Action<GameObject> c) { }

	// RVA: 0x42C7F34 Offset: 0x42C7F34 VA: 0x42C7F34
	public void ShowEmoteWithAninationOrVFX(uint id, CSSharedItemData itemData, ECollectionLevel level) { }

	// RVA: 0x42BF1D4 Offset: 0x42BF1D4 VA: 0x42BF1D4
	public void ShowItemById(uint id, CSSharedItemData itemData, ECollectionLevel level = 3, bool playPetLoopIdleSound = false, bool needAddLobbyCloth = false, bool needWeaponAutoChange = false, bool needSkipKillNotify = false) { }

	// RVA: 0x42BF940 Offset: 0x42BF940 VA: 0x42BF940
	public void SetShow3DItemCallback(Action callBack) { }

	// RVA: 0x42BFABC Offset: 0x42BFABC VA: 0x42BFABC
	public void ClearShow3DItemCallback() { }

	// RVA: 0x42C9604 Offset: 0x42C9604 VA: 0x42C9604
	private void SetTicketForShow3DItemCallback(uint ticket) { }

	// RVA: 0x42C969C Offset: 0x42C969C VA: 0x42C969C
	private void TryInvokeShow3DItemCallback(uint ticket, bool succeed, object obj) { }

	// RVA: 0x42C0DC8 Offset: 0x42C0DC8 VA: 0x42C0DC8
	public void CreatePreview3dModel(ResourceID resID, FrontEndPreviewComponent.CollectionPreviewType type, uint weaponID = 0, bool forceSync = false, WeaponSkinData wData, bool skipAnim = false) { }

	// RVA: 0x42C97D4 Offset: 0x42C97D4 VA: 0x42C97D4
	private void LoadPreview3dModel(ResourceID resID, Action<uint, bool, Object> callback, bool forceSync = false) { }

	// RVA: 0x42C7598 Offset: 0x42C7598 VA: 0x42C7598
	private void CancelLoadPreview3dModel() { }

	// RVA: 0x42C9C00 Offset: 0x42C9C00 VA: 0x42C9C00
	private GameObject OnAsyncLoadPreview3dModelFinish(uint ticket, bool succeeded, Object obj) { }

	// RVA: 0x42C9DAC Offset: 0x42C9DAC VA: 0x42C9DAC
	private void ProcessWeaponPrivilegePreview3DModel(uint ticket, bool succeeded, Object obj) { }

	// RVA: 0x42CA130 Offset: 0x42CA130 VA: 0x42CA130
	private void GetCameraTransByPreviewConfigIndex(int index, ref Vector3 position, ref Quaternion rotation, ref Vector3 scale) { }

	// RVA: 0x42CA6D0 Offset: 0x42CA6D0 VA: 0x42CA6D0
	private void GetItemTransByPreviewConfigIndex(int index, ref Vector3 position, ref Quaternion rotation, ref Vector3 scale) { }

	// RVA: 0x42CA988 Offset: 0x42CA988 VA: 0x42CA988
	private void ProcessNormalPreview3DModel(uint ticket, bool succeeded, Object obj, WeaponSkinData skinData, bool skipAnim) { }

	// RVA: 0x42C7D8C Offset: 0x42C7D8C VA: 0x42C7D8C
	private void ApplyWeaponLobbyMeleePosition(Transform modelTransform) { }

	// RVA: 0x42CCB30 Offset: 0x42CCB30 VA: 0x42CCB30
	private void SetPrimeBoardFacingCamera(GameObject primeBoardGo) { }

	// RVA: 0x42CB9CC Offset: 0x42CB9CC VA: 0x42CB9CC
	private void ProcessSpecialModel(ref GameObject go) { }

	// RVA: 0x42C19F8 Offset: 0x42C19F8 VA: 0x42C19F8
	public void Show3DBackPackModel(uint id, ECollectionLevel level) { }

	// RVA: 0x42C80A8 Offset: 0x42C80A8 VA: 0x42C80A8
	private void Show3DLootBox(uint id) { }

	// RVA: 0x42C822C Offset: 0x42C822C VA: 0x42C822C
	private void Show3DParachute(uint id) { }

	// RVA: 0x42C915C Offset: 0x42C915C VA: 0x42C915C
	private void ShowHyperBook(uint id) { }

	// RVA: 0x42C8368 Offset: 0x42C8368 VA: 0x42C8368
	private void Show3DSkyBoard(uint id) { }

	// RVA: 0x42C84A4 Offset: 0x42C84A4 VA: 0x42C84A4
	private void Show3DFlight(uint id) { }

	// RVA: 0x42CC524 Offset: 0x42CC524 VA: 0x42CC524
	private void ShowMultiFlightPreviewAvatar() { }

	// RVA: 0x42C8C3C Offset: 0x42C8C3C VA: 0x42C8C3C
	private void Show3DRedEnvelope(uint id) { }

	// RVA: 0x42C86BC Offset: 0x42C86BC VA: 0x42C86BC
	private void Show3DWeapon(uint id, ECollectionLevel level = 3, bool needAutoChange = false, bool needSkipKillNotify = false) { }

	// RVA: 0x42C8910 Offset: 0x42C8910 VA: 0x42C8910
	private void Show3DFinalShot(uint id, CSSharedItemData itemData, ECollectionLevel level = 3) { }

	// RVA: 0x42CCCB0 Offset: 0x42CCCB0 VA: 0x42CCCB0
	private void ShowWeaponSkinOnly(uint id, WeaponSkinData lData, bool needAutoChange = false, bool needSkipKillNotify = false) { }

	// RVA: 0x42C11F8 Offset: 0x42C11F8 VA: 0x42C11F8
	public void SkipModelAnim(bool needSkipKillNotify = false, bool showNotify = true) { }

	// RVA: 0x42C148C Offset: 0x42C148C VA: 0x42C148C
	public void CreateDoubleWeapon(uint weapon1, uint weapon2, PlayDoubleWeaponParams param1, PlayDoubleWeaponParams param2) { }

	// RVA: 0x42CCEC8 Offset: 0x42CCEC8 VA: 0x42CCEC8
	private void CreatePreviewWeaponListItem(uint weaponid, PlayDoubleWeaponParams param) { }

	// RVA: 0x42CD06C Offset: 0x42CD06C VA: 0x42CD06C
	private void ProcessWeaponListItem(uint ticket, bool succeeded, Object obj) { }

	// RVA: 0x42C0C2C Offset: 0x42C0C2C VA: 0x42C0C2C
	public void Create360DegreePreview3dModel(ResourceID model_id, FrontEndPreviewComponent.CollectionPreviewType type, uint weaponID, WeaponSkinData wData, bool needSkipKillNotify = false, bool skipAnim = false, bool forceSync = false) { }

	// RVA: 0x42C057C Offset: 0x42C057C VA: 0x42C057C
	public void CreateDuplicate360DegreePreview3dModels(LLLCJOGLEBG wsData, FrontEndPreviewComponent.CollectionPreviewType type, uint weaponId, WeaponSkinData wData) { }

	// RVA: 0x42CD498 Offset: 0x42CD498 VA: 0x42CD498
	private void Instant360DegreePreview3dModel(ResourceID model_id, GameObject parentGo, bool needCheckOptionalDownload = true, PreviewChangeWeaponSkinStatComponent previewChangeWeaponSkinStatComponent, WeaponSkinData wData, bool activeCameraChangeHelper = true, int readyFlag = 0, bool needSkipKillNotify = false, bool skipAnim = false, bool forceSync = false) { }

	// RVA: 0x42CD7AC Offset: 0x42CD7AC VA: 0x42CD7AC
	private void TryAddClanNameToClanPrivilge(GameObject go, ResourceID model_id) { }

	// RVA: 0x42CD9A0 Offset: 0x42CD9A0 VA: 0x42CD9A0
	private void TryAddPrimeSpriteToPrimePrivilege(GameObject go) { }

	// RVA: 0x42BE8DC Offset: 0x42BE8DC VA: 0x42BE8DC
	public void Show3DVehicleSkin(uint id) { }

	// RVA: 0x42C8D78 Offset: 0x42C8D78 VA: 0x42C8D78
	private void ShowPet(CSSharedItemData itemData, bool playPetLoopIdleSound = false) { }

	// RVA: 0x42CDB0C Offset: 0x42CDB0C VA: 0x42CDB0C
	private void ShowPetAvatar(uint id, uint readPetItemID, bool playPetLoopIdleSound = false, uint petAnimItemID = 0) { }

	// RVA: 0x42B647C Offset: 0x42B647C VA: 0x42B647C Slot: 12
	protected virtual void OnPetAvatarCreated(uint ticket, UIPetAvatar petAvatar, uint readPetItemID, uint petAnimItemID) { }

	// RVA: 0x42BEABC Offset: 0x42BEABC VA: 0x42BEABC
	public void SetTouchAreaEnable(bool enable) { }

	// RVA: 0x42BAFC0 Offset: 0x42BAFC0 VA: 0x42BAFC0
	public void SetDefaultPetSkin(uint petID, uint skinID) { }

	// RVA: 0x42BFCDC Offset: 0x42BFCDC VA: 0x42BFCDC
	public void Show2dIcon(uint id, bool needBoost = false) { }

	// RVA: 0x42C94C0 Offset: 0x42C94C0 VA: 0x42C94C0
	public void ShowCSPeakBundle2DIcon(List<uint> itemList, CSSharedItemData bundle) { }

	[IDTag(0)]
	// RVA: 0x42BFF04 Offset: 0x42BFF04 VA: 0x42BFF04
	public void ShowSpecial2DIcon(BaseItemInfo itemInfo, bool needSetDepth = false) { }

	[IDTag(1)]
	// RVA: 0x42C0070 Offset: 0x42C0070 VA: 0x42C0070
	public void ShowSpecial2DIcon(AwardDesc awardItem) { }

	// RVA: 0x42C8B10 Offset: 0x42C8B10 VA: 0x42C8B10
	public void ShowPhotoGroupTemplatePreview(uint id) { }

	// RVA: 0x42CE4D0 Offset: 0x42CE4D0 VA: 0x42CE4D0
	private void CreatePreview2dItem() { }

	// RVA: 0x42C01D4 Offset: 0x42C01D4 VA: 0x42C01D4
	public void ClearPreview2dItem() { }

	// RVA: 0x42CECF4 Offset: 0x42CECF4 VA: 0x42CECF4
	private void SetSpecial2dItemUIdata(BaseItemInfo data) { }

	// RVA: 0x42CEBA8 Offset: 0x42CEBA8 VA: 0x42CEBA8
	private void SetSpecialCdnItemData(BaseItemInfo data, bool needSetDepth = true) { }

	// RVA: 0x42CE880 Offset: 0x42CE880 VA: 0x42CE880
	private void Set2dItemUIdata(CSSharedItemData data) { }

	// RVA: 0x42CEAB0 Offset: 0x42CEAB0 VA: 0x42CEAB0
	private void SetCSPeakBundleUIData(List<uint> itemList, CSSharedItemData bundle) { }

	// RVA: 0x42CE96C Offset: 0x42CE96C VA: 0x42CE96C
	private void Set2dItemScale(float num = 1) { }

	// RVA: 0x42CEDE0 Offset: 0x42CEDE0 VA: 0x42CEDE0
	public void SkipStoryCG() { }

	// RVA: 0x42C1E08 Offset: 0x42C1E08 VA: 0x42C1E08
	public void SkipSpecialAnim() { }

	// RVA: 0x42C2204 Offset: 0x42C2204 VA: 0x42C2204
	public void SetPreviewCGRatotable(bool enable) { }

	// RVA: 0x42C2400 Offset: 0x42C2400 VA: 0x42C2400
	public void CreatePreviewStoryCg(ResourceID cgid, uint uitype, bool isHas = false, bool showFuncBtn = true) { }

	// RVA: 0x42C2784 Offset: 0x42C2784 VA: 0x42C2784
	public void CreatePreviewSkinAnim(uint uitype, ResourceID resid) { }

	// RVA: 0x42C2BF8 Offset: 0x42C2BF8 VA: 0x42C2BF8
	public bool GetCurrentCgSkip() { }

	// RVA: 0x42C2DBC Offset: 0x42C2DBC VA: 0x42C2DBC
	public void SetCGVisible(bool flag) { }

	// RVA: 0x42C2F04 Offset: 0x42C2F04 VA: 0x42C2F04
	public bool HasCG() { }

	// RVA: 0x42C3028 Offset: 0x42C3028 VA: 0x42C3028
	public void SetCGLightVisible(bool visible) { }

	// RVA: 0x42C32D0 Offset: 0x42C32D0 VA: 0x42C32D0
	public void ReplayCg() { }

	// RVA: 0x42C37F8 Offset: 0x42C37F8 VA: 0x42C37F8
	public void RrefreshWeaponTimeLine() { }

	// RVA: 0x42C3A3C Offset: 0x42C3A3C VA: 0x42C3A3C
	public float GetCurCGTimeStamp() { }

	// RVA: 0x42C3DEC Offset: 0x42C3DEC VA: 0x42C3DEC
	public void ShowVideo(PreviewVideoParams videoParasms) { }

	// RVA: 0x42CF00C Offset: 0x42CF00C VA: 0x42CF00C
	private void CreateVideoPlayerController() { }

	// RVA: 0x42C40D8 Offset: 0x42C40D8 VA: 0x42C40D8
	public void StopVideo() { }

	// RVA: 0x42C3FAC Offset: 0x42C3FAC VA: 0x42C3FAC
	public bool IsVideoPlaying() { }

	// RVA: 0x42CBE04 Offset: 0x42CBE04 VA: 0x42CBE04
	private void UpdateMallWeaponPanY() { }

	// RVA: 0x42CC094 Offset: 0x42CC094 VA: 0x42CC094
	private void SyncCustomCameraPanZoom(GameObject go) { }

	// RVA: 0x42CF168 Offset: 0x42CF168 VA: 0x42CF168
	private float GetPreviewPanX() { }

	// RVA: 0x42CF3C0 Offset: 0x42CF3C0 VA: 0x42CF3C0 Slot: 11
	protected override void AutoShift3DPreview(ref GameObject go, float scalex, float scaley, bool useY, bool calcaulateCenterPriviewAnchorPoint = true, float offsetX = 0) { }

	// RVA: 0x42CE024 Offset: 0x42CE024 VA: 0x42CE024
	protected void AutoModifyPetModelAccordingToResolution(ref UIPetAvatar pet, bool calculateYPos = false, float scaley = 0.5) { }

	// RVA: 0x42C462C Offset: 0x42C462C VA: 0x42C462C
	public void AutoModifyModelOnPreviewBorderChange() { }

	// RVA: 0x42CB414 Offset: 0x42CB414 VA: 0x42CB414
	private void SetMiamapBiasNear(GameObject go) { }

	// RVA: 0x42CB604 Offset: 0x42CB604 VA: 0x42CB604
	private void ReadConfig(ref GameObject go, FrontEndPreviewComponent.CollectionPreviewType collectiontype) { }

	// RVA: 0x42CFBE4 Offset: 0x42CFBE4 VA: 0x42CFBE4
	private void SetPreviwConfig(ref GameObject go, FrontEndPreviewConfig.PreviewOneConifg configone, FrontEndPreviewComponent.CollectionPreviewType collectiontype) { }

	// RVA: 0x42CA900 Offset: 0x42CA900 VA: 0x42CA900
	private void SetItemCameraFullViewPort() { }

	// RVA: 0x42C7028 Offset: 0x42C7028 VA: 0x42C7028
	private void SetItemCameraConfigViewPort() { }

	// RVA: 0x42D0030 Offset: 0x42D0030 VA: 0x42D0030
	private void ResetCameraPanZoom() { }

	// RVA: 0x42BC280 Offset: 0x42BC280 VA: 0x42BC280
	public void FocusItemCameraBg() { }

	// RVA: 0x42B6D14 Offset: 0x42B6D14 VA: 0x42B6D14
	public void .ctor() { }

	// RVA: 0x42D0154 Offset: 0x42D0154 VA: 0x42D0154
	public void <>iFixBaseProxy_Init(FrontEndPreviewComponent P0, UIBaseController P1, FrontEndPreviewContentCreator P2, GameObject P3) { }

	// RVA: 0x42D0158 Offset: 0x42D0158 VA: 0x42D0158
	public void <>iFixBaseProxy_OnTempHidePreview() { }

	// RVA: 0x42D015C Offset: 0x42D015C VA: 0x42D015C
	public void <>iFixBaseProxy_OnClosePreview() { }

	// RVA: 0x42D0160 Offset: 0x42D0160 VA: 0x42D0160
	public FrontEndPreviewComponent.Cameratype <>iFixBaseProxy_GetPreviewCameratype() { }

	// RVA: 0x42D01B4 Offset: 0x42D01B4 VA: 0x42D01B4
	public void <>iFixBaseProxy_OnSwitchCamera(FrontEndPreviewComponent.Cameratype P0) { }

	// RVA: 0x42D023C Offset: 0x42D023C VA: 0x42D023C
	public void <>iFixBaseProxy_CloseCamera() { }

	// RVA: 0x42D0240 Offset: 0x42D0240 VA: 0x42D0240
	public void <>iFixBaseProxy_AutoShift3DPreview(ref GameObject P0, float P1, float P2, bool P3, bool P4, float P5) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass100_0 // TypeDefIndex: 24180
{

	// Fields
	public FrontEndPreviewItemCreator <>4__this; // 0x10
	public int readyFlag; // 0x18
	public ResourceID model_id; // 0x1C
	public GameObject parentGo; // 0x20
	public bool skipAnim; // 0x28
	public bool needSkipKillNotify; // 0x29
	public PreviewChangeWeaponSkinStatComponent previewChangeWeaponSkinStatComponent; // 0x30
	public WeaponSkinData wData; // 0x38
	public bool activeCameraChangeHelper; // 0x40

	// Methods

	// RVA: 0x42E54D4 Offset: 0x42E54D4 VA: 0x42E54D4
	public void .ctor() { }

	// RVA: 0x42E54DC Offset: 0x42E54DC VA: 0x42E54DC
	internal void <Instant360DegreePreview3dModel>b__0(uint ticket, bool succeeded, Object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass105_0 // TypeDefIndex: 24181
{

	// Fields
	public FrontEndPreviewItemCreator <>4__this; // 0x10
	public uint readPetItemID; // 0x18
	public uint petAnimItemID; // 0x1C

	// Methods

	// RVA: 0x42E6160 Offset: 0x42E6160 VA: 0x42E6160
	public void .ctor() { }

	// RVA: 0x42E6168 Offset: 0x42E6168 VA: 0x42E6168
	internal void <ShowPetAvatar>b__0(uint tk, UIPetAvatar petAvatar) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass72_0 // TypeDefIndex: 24182
{

	// Fields
	public FrontEndPreviewItemCreator <>4__this; // 0x10
	public WeaponSkinData wData; // 0x18
	public bool skipAnim; // 0x20

	// Methods

	// RVA: 0x42E61CC Offset: 0x42E61CC VA: 0x42E61CC
	public void .ctor() { }

	// RVA: 0x42E61D4 Offset: 0x42E61D4 VA: 0x42E61D4
	internal void <CreatePreview3dModel>b__0(uint ticket, bool succeeded, Object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass86_0 // TypeDefIndex: 24183
{

	// Fields
	public FrontEndPreviewItemCreator <>4__this; // 0x10
	public ResourceID previewRes; // 0x18
	public Transform tmpTrans; // 0x20

	// Methods

	// RVA: 0x42E61FC Offset: 0x42E61FC VA: 0x42E61FC
	public void .ctor() { }

	// RVA: 0x42E6204 Offset: 0x42E6204 VA: 0x42E6204
	internal void <ShowHyperBook>b__0() { }
}
