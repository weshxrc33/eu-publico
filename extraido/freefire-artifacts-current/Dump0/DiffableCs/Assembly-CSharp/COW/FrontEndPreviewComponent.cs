// Dll : Assembly-CSharp.dll
// Namespace: COW
public class FrontEndPreviewComponent : IUIModelDataChangeObserver // TypeDefIndex: 24163
{

	// Fields
	protected ECollectionLevel m_CurrentBagpackLevel; // 0x10
	protected UIBaseController m_ParentController; // 0x18
	protected GameObject m_ItemCameraGo; // 0x20
	protected Camera m_ItemCamera; // 0x28
	protected PreviewCameraMove m_ItemCameraMove; // 0x30
	protected GameObject m_MixCameraGo; // 0x38
	protected Camera m_MixCamera; // 0x40
	protected GameObject m_TouchArea; // 0x48
	protected UIPetAvatar m_PetAvatar; // 0x50
	[CompilerGenerated]
	private FrontendPreviewType <PreviewType>k__BackingField; // 0x58
	[CompilerGenerated]
	private string <CollectionTrialReturnSubGopos>k__BackingField; // 0x60
	public bool ForceOptionalDownloadNotAvatar; // 0x68
	[CompilerGenerated]
	private bool <IsPreviewOpen>k__BackingField; // 0x69
	[CompilerGenerated]
	private bool <IsPreviewBeforeHiding>k__BackingField; // 0x6A
	[CompilerGenerated]
	private bool <IsPreviewHiding>k__BackingField; // 0x6B
	[CompilerGenerated]
	private bool <IsPreviewHidingByPopWind>k__BackingField; // 0x6C
	[CompilerGenerated]
	private bool <IsPreviewUIHideing>k__BackingField; // 0x6D
	private UIModelStoreBox m_ModelStoreBox; // 0x70
	private UIModelHyperBook m_ModelHyperBook; // 0x78
	protected UIModelTailor m_ModelTailor; // 0x80
	protected UIModelAvatar m_ModelAvatar; // 0x88
	[CompilerGenerated]
	private bool <IgnoreManualChange>k__BackingField; // 0x90
	[CompilerGenerated]
	private bool <ChangedCameraByScript>k__BackingField; // 0x91
	private List<Action<object[]>> m_DelayInvokeActions; // 0x98
	private List<object[]> m_DelayInvokeParams; // 0xA0
	protected FrontEndPreviewContentCreator m_ContentCreator; // 0xA8
	protected UIFrontEndPreviewCommonController m_PreviewCommonController; // 0xB0
	protected UIFrontEndPreviewController m_PreviewUIController; // 0xB8
	public static FrontEndPreviewConfig Preconfig; // 0x0
	protected GameObject m_GroundShadow; // 0xC0
	protected UIFrontEndPreviewWeaponZoomInController m_ZoomInController; // 0xC8
	protected UIFrontEndPreviewZoomInWithCameraController m_ZoomInWithCameraController; // 0xD0
	protected uint m_MarkDoubleAnimCount; // 0xD8
	protected List<GameObject> m_WeaponPreviewShowList; // 0xE0
	protected FrontEndPreviewAvatarParams m_PreviewAvatarParams; // 0xE8
	protected bool m_isShowWeaponNotification; // 0xF0
	protected FrontEndPreviewConfigData m_FrontEndPreviewConfigData; // 0xF8
	protected FrontEndPreviewUIConfigData m_FrontEndPreviewUIConfigData; // 0x100
	protected FrontEndPreviewComponent.ShowPreviewType m_CurrentShowPreviewType; // 0x108
	protected PreviewShowAvatarParams m_CurrentShowAvatarParams; // 0x110
	protected PreviewShowItemParams m_CurrentShowIDParams; // 0x168
	protected PreviewShowDoubleAnimationAvatarParams m_CurrentDoubleAnimatoinAvatarParams; // 0x178
	protected PreviewShowDoubleAvatarParams m_CurrentDoubleAvatarParams; // 0x188
	private uint m_CustomAvatarIdF; // 0x198
	private uint m_CustomAvatarIdM; // 0x19C
	protected uint m_TriggerEffectAnimID; // 0x1A0
	private bool m_IsPrivilegeShowContainerTriggerEffectPreviewing; // 0x1A4
	private UIWidget m_PreviewBorder; // 0x1A8
	[CompilerGenerated]
	private float <ModelPosX>k__BackingField; // 0x1B0
	[CompilerGenerated]
	private float <RightExamplePreviewModelPosX>k__BackingField; // 0x1B4
	[CompilerGenerated]
	private float <ModelPosY>k__BackingField; // 0x1B8
	private UIFrontEndPreviewHotFixDownloadBaseController m_OptionalDownloadController; // 0x1C0
	private bool m_IsEnableOptionalDownloadRefresh; // 0x1C8
	private bool m_IsOptionalDownloadShow; // 0x1C9
	public List<uint> LastAvatarPreviewList; // 0x1D0
	public uint CurrentSelectedClothID; // 0x1D8
	public const uint DEFAULTBUNDLEMALE = 102000007;
	public const uint DEFAULTBUNDLEFEMALE = 101000006;
	protected const uint ISVISIBLE_COMMON = 1;
	protected const uint ISVISIBLE_ANIMATION = 2;
	public const string WEAPON360DEGREENAME = "weaponempty";
	public const uint GRENADEWEAPONID = 601;
	public const uint FISTWEAPONID = 1;
	public bool ChangeAvatarTransformForFinalShotPrivilege; // 0x1DC
	public static Dictionary<uint, uint> PreviewTypeToEFrontendUITypeDic; // 0x8
	public static Dictionary<uint, int> PreviewPetIDToPetTypeDic; // 0x10
	public static Dictionary<int, PreviewPetConfig> PreviewPetAvatarConfigDic; // 0x18
	public static Dictionary<uint, PreviewWeaponConfig> PreviewWeaponConfigDic; // 0x20
	public static List<uint> PreviewWeaponNotNeed360Degree; // 0x28
	private List<uint> m_CurrentShowTailorBasicClothList; // 0x1E0
	private List<uint> m_CurrentShowTailorRecommendClothList; // 0x1E8
	protected Vector3 m_MixCameraStartPos; // 0x1F0
	protected Vector3 m_MixCameraMiddelePos; // 0x1FC
	protected Vector3 m_MixCameraEndPos; // 0x208
	public FrontEndPreviewComponent.OnCheckDownloadResourceID onCheckDownloadResourceID; // 0x218
	public FrontEndPreviewComponent.OnAllResourcePrepared onAllResourcePrepared; // 0x220
	private uint m_BundleIDIamIn; // 0x228
	private bool m_IsShowDescription; // 0x22C
	private bool m_IsShowOwned; // 0x22D
	private FullScreenAnimParams m_Animdata; // 0x230
	private bool m_ShowBundleScrollView; // 0x238
	private bool m_PlayAnimation; // 0x239
	private bool m_SkipWeaponAnim; // 0x23A
	private HashSet<uint> m_SkipKillNotifyItemIds; // 0x240
	private bool m_ShowBundleTitle; // 0x248
	private bool m_NeedResetAvatarDiretion; // 0x249
	private bool m_IsSelectedBooyahPassPreviewItem; // 0x24A
	private bool m_NeedResetUI; // 0x24B
	private bool m_NeedDownload; // 0x24C
	private BaseItemInfo m_LastItemInfo; // 0x250
	private DownloadInfoSpecific m_DownloadInfo; // 0x258
	private bool m_IsHideIPTag; // 0x260
	private bool m_NeedSkipKillNotify; // 0x261
	private bool m_NotShowAvatar; // 0x262
	private uint m_ClothesSetID; // 0x264
	private bool m_IsShowTailorUpgradeLevel; // 0x268
	private PreviewVideoParams m_CurrentVideoParams; // 0x270
	private Action<GameObject> m_callbackOnPlayerCreated; // 0x278

	// Properties
	public ECollectionLevel CurrentCollectionLevel { get; }
	public Camera MixCamera { get; }
	public Camera ItemCamera { get; }
	public Camera CurCamera { get; }
	public GameObject Preview3DItem { get; }
	public FrontendPreviewType PreviewType { get; set; }
	public string CollectionTrialReturnSubGopos { get; set; }
	public FrontEndPreviewComponent.Cameratype MyCameratype { get; }
	public bool IsPreviewOpen { get; set; }
	public bool IsPreviewBeforeHiding { get; set; }
	public bool IsPreviewHiding { get; set; }
	public bool IsPreviewHidingByPopWind { get; set; }
	public bool IsPreviewUIHideing { get; set; }
	public Quaternion WeaponOriginQuatertion { get; }
	public bool IgnoreManualChange { get; set; }
	public bool ChangedCameraByScript { get; set; }
	public UIFrontEndPreviewController PreviewUIController { get; }
	public UIFrontEndPreview2DItemController Preiview2DItemCtrl { get; }
	public GameObject PreviewCG { get; }
	public GameObject GroundShadow { get; }
	public FrontEndPreviewConfigData FrontEndPreviewConfigData { get; }
	public FrontEndPreviewUIConfigData FrontEndPreviewUIConfigData { get; }
	public FrontEndPreviewComponent.ShowPreviewType CurrentShowPreviewType { get; }
	public PreviewShowItemParams CurrentShowIDParams { get; }
	public PreviewShowAvatarParams CurrentShowAvatarParams { get; }
	public uint TriggerEffectAnimID { get; }
	public uint CustomShowAvatarF { get; set; }
	public uint CustomShowAvatarM { get; set; }
	public UIWidget PreviewBorder { get; set; }
	public float ModelPosX { get; set; }
	public float RightExamplePreviewModelPosX { get; set; }
	public float ModelPosY { get; set; }
	public bool IsOptionalDownloadShow { get; }
	public bool IsEnableOptionalDownloadRefresh { get; }
	public bool SkipWeaponAnim { get; set; }
	public BaseItemInfo LastItemInfo { get; }
	public uint ClothesSetID { get; }
	public bool IsShowTailorUpgradeLevel { get; }

	// Methods

	// RVA: 0x4293EAC Offset: 0x4293EAC VA: 0x4293EAC
	public ECollectionLevel get_CurrentCollectionLevel() { }

	// RVA: 0x4293F0C Offset: 0x4293F0C VA: 0x4293F0C
	public Camera get_MixCamera() { }

	// RVA: 0x4293F64 Offset: 0x4293F64 VA: 0x4293F64
	public Camera get_ItemCamera() { }

	// RVA: 0x4293FBC Offset: 0x4293FBC VA: 0x4293FBC
	public Camera get_CurCamera() { }

	// RVA: 0x4294054 Offset: 0x4294054 VA: 0x4294054
	public GameObject get_Preview3DItem() { }

	[CompilerGenerated]
	// RVA: 0x42940C0 Offset: 0x42940C0 VA: 0x42940C0
	public FrontendPreviewType get_PreviewType() { }

	[CompilerGenerated]
	// RVA: 0x42940C8 Offset: 0x42940C8 VA: 0x42940C8
	private void set_PreviewType(FrontendPreviewType value) { }

	[CompilerGenerated]
	// RVA: 0x42940D0 Offset: 0x42940D0 VA: 0x42940D0
	public string get_CollectionTrialReturnSubGopos() { }

	[CompilerGenerated]
	// RVA: 0x42940D8 Offset: 0x42940D8 VA: 0x42940D8
	public void set_CollectionTrialReturnSubGopos(string value) { }

	// RVA: 0x42940E0 Offset: 0x42940E0 VA: 0x42940E0
	public FrontEndPreviewComponent.Cameratype get_MyCameratype() { }

	[CompilerGenerated]
	// RVA: 0x429414C Offset: 0x429414C VA: 0x429414C
	public bool get_IsPreviewOpen() { }

	[CompilerGenerated]
	// RVA: 0x4294154 Offset: 0x4294154 VA: 0x4294154
	private void set_IsPreviewOpen(bool value) { }

	[CompilerGenerated]
	// RVA: 0x429415C Offset: 0x429415C VA: 0x429415C
	public bool get_IsPreviewBeforeHiding() { }

	[CompilerGenerated]
	// RVA: 0x4294164 Offset: 0x4294164 VA: 0x4294164
	private void set_IsPreviewBeforeHiding(bool value) { }

	[CompilerGenerated]
	// RVA: 0x429416C Offset: 0x429416C VA: 0x429416C
	public bool get_IsPreviewHiding() { }

	[CompilerGenerated]
	// RVA: 0x4294174 Offset: 0x4294174 VA: 0x4294174
	private void set_IsPreviewHiding(bool value) { }

	[CompilerGenerated]
	// RVA: 0x429417C Offset: 0x429417C VA: 0x429417C
	public bool get_IsPreviewHidingByPopWind() { }

	[CompilerGenerated]
	// RVA: 0x4294184 Offset: 0x4294184 VA: 0x4294184
	public void set_IsPreviewHidingByPopWind(bool value) { }

	[CompilerGenerated]
	// RVA: 0x429418C Offset: 0x429418C VA: 0x429418C
	public bool get_IsPreviewUIHideing() { }

	[CompilerGenerated]
	// RVA: 0x4294194 Offset: 0x4294194 VA: 0x4294194
	public void set_IsPreviewUIHideing(bool value) { }

	// RVA: 0x429419C Offset: 0x429419C VA: 0x429419C
	public Quaternion get_WeaponOriginQuatertion() { }

	[CompilerGenerated]
	// RVA: 0x4294338 Offset: 0x4294338 VA: 0x4294338
	public bool get_IgnoreManualChange() { }

	[CompilerGenerated]
	// RVA: 0x4294340 Offset: 0x4294340 VA: 0x4294340
	public void set_IgnoreManualChange(bool value) { }

	[CompilerGenerated]
	// RVA: 0x4294348 Offset: 0x4294348 VA: 0x4294348
	public bool get_ChangedCameraByScript() { }

	[CompilerGenerated]
	// RVA: 0x4294350 Offset: 0x4294350 VA: 0x4294350
	public void set_ChangedCameraByScript(bool value) { }

	// RVA: 0x4294358 Offset: 0x4294358 VA: 0x4294358
	public void DelayInvoke(Action<object[]> action, object[] param) { }

	// RVA: 0x42945D0 Offset: 0x42945D0 VA: 0x42945D0
	public void OnDelayPreviewFinished() { }

	// RVA: 0x4294764 Offset: 0x4294764 VA: 0x4294764
	public UIFrontEndPreviewController get_PreviewUIController() { }

	// RVA: 0x4294AC0 Offset: 0x4294AC0 VA: 0x4294AC0
	public FrontEndPreviewContentCreator ContentCreator() { }

	// RVA: 0x4294B18 Offset: 0x4294B18 VA: 0x4294B18
	public UIFrontEndPreview2DItemController get_Preiview2DItemCtrl() { }

	// RVA: 0x4294B8C Offset: 0x4294B8C VA: 0x4294B8C
	public GameObject get_PreviewCG() { }

	// RVA: 0x4294BF4 Offset: 0x4294BF4 VA: 0x4294BF4
	public GameObject get_GroundShadow() { }

	// RVA: 0x4294C4C Offset: 0x4294C4C VA: 0x4294C4C
	public FrontEndPreviewConfigData get_FrontEndPreviewConfigData() { }

	// RVA: 0x4294CA4 Offset: 0x4294CA4 VA: 0x4294CA4
	public FrontEndPreviewUIConfigData get_FrontEndPreviewUIConfigData() { }

	// RVA: 0x4294CFC Offset: 0x4294CFC VA: 0x4294CFC
	public FrontEndPreviewComponent.ShowPreviewType get_CurrentShowPreviewType() { }

	// RVA: 0x4294D54 Offset: 0x4294D54 VA: 0x4294D54
	public PreviewShowItemParams get_CurrentShowIDParams() { }

	// RVA: 0x4294DBC Offset: 0x4294DBC VA: 0x4294DBC
	public PreviewShowAvatarParams get_CurrentShowAvatarParams() { }

	// RVA: 0x4294E40 Offset: 0x4294E40 VA: 0x4294E40
	public uint get_TriggerEffectAnimID() { }

	// RVA: 0x4294E98 Offset: 0x4294E98 VA: 0x4294E98
	public void SetPrivilegeShowContainerTriggerEffectPreviewing(bool isPreviewing) { }

	// RVA: 0x4294F00 Offset: 0x4294F00 VA: 0x4294F00
	public bool IsClothPrivilegeTriggerEffectPreviewing() { }

	// RVA: 0x4294F7C Offset: 0x4294F7C VA: 0x4294F7C
	public uint get_CustomShowAvatarF() { }

	// RVA: 0x4294FDC Offset: 0x4294FDC VA: 0x4294FDC
	public void set_CustomShowAvatarF(uint value) { }

	// RVA: 0x4295044 Offset: 0x4295044 VA: 0x4295044
	public uint get_CustomShowAvatarM() { }

	// RVA: 0x42950A4 Offset: 0x42950A4 VA: 0x42950A4
	public void set_CustomShowAvatarM(uint value) { }

	// RVA: 0x4294A68 Offset: 0x4294A68 VA: 0x4294A68
	public UIWidget get_PreviewBorder() { }

	// RVA: 0x429510C Offset: 0x429510C VA: 0x429510C
	public void set_PreviewBorder(UIWidget value) { }

	[CompilerGenerated]
	// RVA: 0x42953D4 Offset: 0x42953D4 VA: 0x42953D4
	public float get_ModelPosX() { }

	[CompilerGenerated]
	// RVA: 0x42953DC Offset: 0x42953DC VA: 0x42953DC
	private void set_ModelPosX(float value) { }

	[CompilerGenerated]
	// RVA: 0x42953E4 Offset: 0x42953E4 VA: 0x42953E4
	public float get_RightExamplePreviewModelPosX() { }

	[CompilerGenerated]
	// RVA: 0x42953EC Offset: 0x42953EC VA: 0x42953EC
	private void set_RightExamplePreviewModelPosX(float value) { }

	[CompilerGenerated]
	// RVA: 0x42953F4 Offset: 0x42953F4 VA: 0x42953F4
	public float get_ModelPosY() { }

	[CompilerGenerated]
	// RVA: 0x42953FC Offset: 0x42953FC VA: 0x42953FC
	private void set_ModelPosY(float value) { }

	// RVA: 0x4295404 Offset: 0x4295404 VA: 0x4295404
	public bool get_IsOptionalDownloadShow() { }

	// RVA: 0x4295464 Offset: 0x4295464 VA: 0x4295464
	public bool get_IsEnableOptionalDownloadRefresh() { }

	// RVA: 0x42954C4 Offset: 0x42954C4 VA: 0x42954C4 Slot: 6
	public virtual void Init() { }

	// RVA: 0x4295790 Offset: 0x4295790 VA: 0x4295790
	public void OpenPreview(UIBaseController parentController, FrontEndPreviewConfigData frontEndPreviewData, UITexture texBg) { }

	// RVA: 0x4295D20 Offset: 0x4295D20 VA: 0x4295D20
	public void MoveMixCameraPos(Vector3 offset) { }

	// RVA: 0x4295F04 Offset: 0x4295F04 VA: 0x4295F04
	public void SetPreviewCommonController(UIFrontEndPreviewCommonController ctrl) { }

	// RVA: 0x4295F98 Offset: 0x4295F98 VA: 0x4295F98
	public void SetPreviewUIController(UIFrontEndPreviewController ctrl) { }

	// RVA: 0x4296008 Offset: 0x4296008 VA: 0x4296008 Slot: 7
	protected virtual FrontEndPreviewContentCreator CreateContentCreator() { }

	// RVA: 0x429609C Offset: 0x429609C VA: 0x429609C
	public void SetAvatarParams(Vector3 scale, Vector3 pos, FrontEndPreviewComponent.AvatarType type, Vector4 boostparams, Vector4 boostparamsbelow, bool Playpose = true, bool needStopEffect = true, ShowBoostAvatarParams showBoostAvatarParams, Vector3 roation, bool CreateCacheAvatarNeedPlaySpecialAnim = true) { }

	// RVA: 0x4296248 Offset: 0x4296248 VA: 0x4296248
	public FrontEndPreviewAvatarParams GetPreviewAvatarParams() { }

	// RVA: 0x42962A0 Offset: 0x42962A0 VA: 0x42962A0
	public bool CheckCanShowWeaponAnim() { }

	// RVA: 0x4296398 Offset: 0x4296398 VA: 0x4296398
	public GameObject GetItemCarmea() { }

	// RVA: 0x42963F0 Offset: 0x42963F0 VA: 0x42963F0
	public void ClearCurrentShowType() { }

	// RVA: 0x42964B0 Offset: 0x42964B0 VA: 0x42964B0
	public void ClosePreview() { }

	// RVA: 0x42968B8 Offset: 0x42968B8 VA: 0x42968B8
	public void TempHidePreview(bool keepUIContent = false, bool keep3DContent = false) { }

	// RVA: 0x4296D64 Offset: 0x4296D64 VA: 0x4296D64
	public void HidePreviewUI() { }

	// RVA: 0x4296E48 Offset: 0x4296E48 VA: 0x4296E48
	public void ShowPreviewUI() { }

	// RVA: 0x4296F2C Offset: 0x4296F2C VA: 0x4296F2C
	public void RecoverPreview(bool needShowCurrentPreview = true, bool needSkipAnim = false, bool needSkipKillNotify = false) { }

	// RVA: 0x429711C Offset: 0x429711C VA: 0x429711C
	public void ShowCurrentPreview(bool isRecover, bool needSkipAnim = false, bool needSkipKillNotify = false, bool isOptionalDownloadRefresh = false) { }

	// RVA: 0x4298258 Offset: 0x4298258 VA: 0x4298258
	public bool IsCurrentPreviewAbReady() { }

	// RVA: 0x4298900 Offset: 0x4298900 VA: 0x4298900
	public bool UpdateBackPackLevel(ECollectionLevel level) { }

	// RVA: 0x4298980 Offset: 0x4298980 VA: 0x4298980
	public bool UpdateAvatarTransformLevel(uint TransformDataID, int index, bool needShowAnimAvatar = true, bool isAutoPlayAfterSingleAnim = false) { }

	// RVA: 0x4298A30 Offset: 0x4298A30 VA: 0x4298A30
	private void ProcessTailorBundleOrSet(uint id, List<uint> preview3DList, bool isShowTailorUpgradeLevel = true) { }

	// RVA: 0x4298F24 Offset: 0x4298F24 VA: 0x4298F24
	private void ProcessShowClothesBySetID(uint setID, List<BaseItemInfo> previewUIList, List<uint> preview3DList) { }

	// RVA: 0x4299864 Offset: 0x4299864 VA: 0x4299864 Slot: 8
	public virtual BoostState CheckBoostStateDelegate(uint itemID) { }

	// RVA: 0x4299D0C Offset: 0x4299D0C VA: 0x4299D0C
	private uint SelectCustomAvatarID(bool isFemale) { }

	// RVA: 0x4299D80 Offset: 0x4299D80 VA: 0x4299D80
	public UIPetAvatar GetPetAvatar() { }

	// RVA: 0x4299DE8 Offset: 0x4299DE8 VA: 0x4299DE8
	public void SetGroundShadowPos(Vector3 pos) { }

	// RVA: 0x4299E8C Offset: 0x4299E8C VA: 0x4299E8C
	public void SetGroundShadowShow(bool show) { }

	// RVA: 0x4299F00 Offset: 0x4299F00 VA: 0x4299F00
	public void SetGroundShadowRoation(Vector3 rotation) { }

	// RVA: 0x4299FA4 Offset: 0x4299FA4 VA: 0x4299FA4
	public bool get_SkipWeaponAnim() { }

	// RVA: 0x429A004 Offset: 0x429A004 VA: 0x429A004
	public void set_SkipWeaponAnim(bool value) { }

	// RVA: 0x429A064 Offset: 0x429A064 VA: 0x429A064
	public BaseItemInfo get_LastItemInfo() { }

	// RVA: 0x429A0C4 Offset: 0x429A0C4 VA: 0x429A0C4
	public uint get_ClothesSetID() { }

	// RVA: 0x429A124 Offset: 0x429A124 VA: 0x429A124
	public bool get_IsShowTailorUpgradeLevel() { }

	// RVA: 0x42979B0 Offset: 0x42979B0 VA: 0x42979B0
	public void ShowPreviewByIdAccodingToLastParams(uint id, EInventory.AwardType award_type = 1, ECollectionLevel level = 3, bool isRecover = false, bool needSkipAnim = false, bool needSkipKillNotify = false, bool needAddLobbyCloth = false) { }

	// RVA: 0x429A17C Offset: 0x429A17C VA: 0x429A17C
	public void SetPetCreateCallback(Action<GameObject> c) { }

	// RVA: 0x429A1F0 Offset: 0x429A1F0 VA: 0x429A1F0
	public void SetPlayerCreateCallback(Action<GameObject> c) { }

	// RVA: 0x429A260 Offset: 0x429A260 VA: 0x429A260
	public void OnPlayerAvatarUpdated() { }

	// RVA: 0x429A2F4 Offset: 0x429A2F4 VA: 0x429A2F4 Slot: 9
	public virtual void ShowPreviewById(uint id, BaseItemInfo itemInfo, EInventory.AwardType award_type = 1, bool isShowDescription = true, bool isShowOwned = true, FullScreenAnimParams animdata, bool showBundleScrollView = true, bool playAnimation = true, bool showBundleTitle = true, bool needResetAvatarDiretion = false, bool needResetUI = true, bool needRecordeParam = true, uint bundleIDIamIn = 0, bool playLoopIdleSound = false, bool playPetLoopIdleSound = false, bool isHideIPTag = false, bool skipWeaponAnim = false, bool needRefreshUI = true, ECollectionLevel level = 3, Action show3DItemCallback, bool isHideBundleTips = false, bool needAddLobbyCloth = false, bool needWeaponAutoChange = false, bool needSkipKillNotify = false, bool isShowTailorUpgradeLevel = true, uint clothesSetID = 0, bool notShowAvatar = false) { }

	// RVA: 0x429C864 Offset: 0x429C864 VA: 0x429C864
	private bool TryShowOptionalDownloadBeforeCreatePreview(uint itemID, bool isAvatar, out bool isCurrentPreviewAbReady) { }

	// RVA: 0x429D16C Offset: 0x429D16C VA: 0x429D16C
	private bool IsAvatarFacialResReady(uint itemID) { }

	// RVA: 0x429CE18 Offset: 0x429CE18 VA: 0x429CE18
	private DownloadInfoSpecific CreateShowPreviewDownloadInfo(uint itemID) { }

	// RVA: 0x429D278 Offset: 0x429D278 VA: 0x429D278
	private void AddExtraNeedDownloadResourceID(ref List<ResourceID> extraNeedDownloadResourceIDs, List<ResourceID> itemNeedDownloadResourceIDs, ResourceID resourceID) { }

	// RVA: 0x429BFC4 Offset: 0x429BFC4 VA: 0x429BFC4
	private void DecideWhatToPreview(CSSharedItemData itemTemp, out List<BaseItemInfo> previewUIList, out List<uint> preview3DList, out bool isSpecial, out bool isAvatar, out bool forceShowBoost, out uint clothEffectItemID, bool forceshowLobbyAvatar = false, bool isShowTailorUpgradeLevel = true, uint clothesSetID = 0) { }

	// RVA: 0x429CB78 Offset: 0x429CB78 VA: 0x429CB78
	private void SetShow3DItemCallback(Action callback) { }

	// RVA: 0x429F484 Offset: 0x429F484 VA: 0x429F484
	public void RefreshPreviewUIOnly(uint id, BaseItemInfo itemInfo, EInventory.AwardType award_type = 1, bool isShowDescription = true, bool isShowOwned = true, bool showBundleScrollView = true, bool showBundleTitle = true, bool needResetUI = true, bool isHideIPTag = false, bool isShowDownloadUI = false, ECollectionLevel level = 3) { }

	// RVA: 0x429F740 Offset: 0x429F740 VA: 0x429F740
	public void ShowItemByIdList(List<uint> idlist, bool special = false, ECollectionLevel level = 3, bool isShow = true, bool showInstallmentInfo = false, bool playAnimation = true, bool needResetAvatarDiretion = false, uint clothEffectItemID = 0, HashSet<uint> unLockClothEffectItemIds, bool needWeaponAutoChange = false) { }

	// RVA: 0x429B634 Offset: 0x429B634 VA: 0x429B634
	private bool TryProcessBundleInsideItems(uint id) { }

	// RVA: 0x429F8F8 Offset: 0x429F8F8 VA: 0x429F8F8
	private bool NeedShowHyperBookHiddenVFX(uint itemID) { }

	// RVA: 0x429C990 Offset: 0x429C990 VA: 0x429C990
	private void ShowBoostAvatar(uint itemID, ShowBoostAvatarParams showBoostAvatarParams) { }

	// RVA: 0x429FD1C Offset: 0x429FD1C VA: 0x429FD1C
	public void ExternalShowBoostAvatar(uint itemID) { }

	// RVA: 0x429FDA4 Offset: 0x429FDA4 VA: 0x429FDA4
	public void StopAvatarAnim(bool resetOverrideIdleAnim = true, bool stopForZoomIn = false) { }

	// RVA: 0x429FE28 Offset: 0x429FE28 VA: 0x429FE28
	public void ShowFullScreenPreview(uint id) { }

	// RVA: 0x429FFAC Offset: 0x429FFAC VA: 0x429FFAC
	public void ShowFullScreenVideoPreview(uint id) { }

	// RVA: 0x42A00D0 Offset: 0x42A00D0 VA: 0x42A00D0
	public void ShowZoomItemWithCameraById(uint id) { }

	// RVA: 0x42A08C4 Offset: 0x42A08C4 VA: 0x42A08C4
	public void EnablePetRotate(bool enabled) { }

	[IDTag(2)]
	// RVA: 0x42A0944 Offset: 0x42A0944 VA: 0x42A0944
	public uint GetPreviewAvatarId(uint clothesID, bool forceshowLobbyAvatar = false) { }

	[IDTag(0)]
	// RVA: 0x42A0A1C Offset: 0x42A0A1C VA: 0x42A0A1C
	private uint GetPreviewAvatarId(AvatarWardrobeData wData, uint bundleShowFemale, uint bundleShowMale, bool forceshowLobbyAvatar = false) { }

	[IDTag(1)]
	// RVA: 0x42A0D4C Offset: 0x42A0D4C VA: 0x42A0D4C
	private uint GetPreviewAvatarId(uint bundleShowFemale, uint bundleShowMale) { }

	// RVA: 0x42A0E50 Offset: 0x42A0E50 VA: 0x42A0E50 Slot: 10
	public virtual void Show3dHairStyleModel(uint hairid, int level = 3) { }

	// RVA: 0x42A1024 Offset: 0x42A1024 VA: 0x42A1024
	protected void ShowAvatarInternal(List<uint> idlist, FrontEndPreviewComponent.AvatarType type = 0, bool playanim = true, uint weaponID = 0, bool needCheckClothEffectUnlock = true, uint clothEffectID = 0, HashSet<uint> unLockClothEffectItemIds) { }

	// RVA: 0x42A1508 Offset: 0x42A1508 VA: 0x42A1508 Slot: 11
	public virtual void ShowAvatarByClothList(uint avatarID, List<uint> clothList, FrontEndPreviewComponent.AvatarType type = 0, bool playanim = true, uint weaponID = 0, bool needOptionalDownload = false, bool needClearUIData = true, List<uint> checkOptionalIds, bool needCheckClothEffectUnlock = true, uint clothEffectItemID = 0, HashSet<uint> unLockClothEffectItemIds, bool isForceShowDefaultSkin = false, bool needRefreshUI = true, bool needAddLobbyCloth = false, bool needKeepHairWhenSameAvatarId = false, uint selectedClothID = 0, PreviewBackpackParams backpackParams, Nullable<uint> skinColor, ulong accountID = 0) { }

	// RVA: 0x42A1818 Offset: 0x42A1818 VA: 0x42A1818
	public bool RefreshCheckOptionalResNeedDownload(List<uint> clothList, List<uint> checkOptionalIds, uint clothEffectItemID = 0, bool isAvatar = false) { }

	// RVA: 0x42A11C8 Offset: 0x42A11C8 VA: 0x42A11C8
	protected void ShowAvatar(uint avatarID, List<uint> clothList, FrontEndPreviewComponent.AvatarType type = 2, bool playanim = true, uint weaponID = 0, bool needOptionalDownload = false, bool isInternal = false, bool needClearUI = true, List<uint> checkOptionalIds, bool needCheckClothEffectUnlock = true, uint clothEffectItemID = 0, HashSet<uint> unLockClothEffectItemIds, bool isForceShowDefaultSkin = false, bool needAddLobbyCloth = false, bool needKeepHairWhenSameAvatarId = false, uint selectedClothID = 0, PreviewBackpackParams backpackParams, Nullable<uint> skinColor, ulong accountID = 0) { }

	// RVA: 0x42A21B4 Offset: 0x42A21B4 VA: 0x42A21B4
	public void SetPrivilegeEffectBtnVisible(bool isVisible) { }

	// RVA: 0x42A22B4 Offset: 0x42A22B4 VA: 0x42A22B4
	public void SetDefaultPetSkin(uint petID, uint skinID) { }

	// RVA: 0x42A2340 Offset: 0x42A2340 VA: 0x42A2340
	public void AutoModifyModelOnPreviewBorderChange(bool needUpdateAvatarBoost = true) { }

	// RVA: 0x42A29EC Offset: 0x42A29EC VA: 0x42A29EC
	public void ShowEpicClothModel(uint clothID, int level) { }

	// RVA: 0x42A2A78 Offset: 0x42A2A78 VA: 0x42A2A78
	public void Set3dItemTouchEnable(bool flag) { }

	// RVA: 0x42A2AF8 Offset: 0x42A2AF8 VA: 0x42A2AF8
	public void SkipModelAnim(bool needSkipKillNotify = false) { }

	// RVA: 0x42A2B64 Offset: 0x42A2B64 VA: 0x42A2B64
	public void ShowCachedAvatar(uint avatarid, bool playanim = false) { }

	// RVA: 0x42A3058 Offset: 0x42A3058 VA: 0x42A3058
	public void ShowCurrentBackpackModel(uint id) { }

	// RVA: 0x42A317C Offset: 0x42A317C VA: 0x42A317C
	public void Show3DJetpackModel(uint id, ECollectionLevel level) { }

	// RVA: 0x42A33A4 Offset: 0x42A33A4 VA: 0x42A33A4
	private void Show3DWeaponSkinWithAvatar(uint id, WeaponSkinData lData) { }

	// RVA: 0x42A3F64 Offset: 0x42A3F64 VA: 0x42A3F64
	public void ShowEmoteWithCurrentAvatar(uint _eid, bool _special = false, bool isCheckLowestDisplay = true, bool needShowAnimAvatar = true, bool playIdleAlternate = true, bool showEmoteCameraAnim = false) { }

	// RVA: 0x42A40D8 Offset: 0x42A40D8 VA: 0x42A40D8
	public void ShowSuperEmoteWithCurrentAvatar(uint _eid, bool _special = false, bool isCheckLowestDisplay = true, bool needShowAnimAvatar = true, bool playIdleAlternate = true) { }

	// RVA: 0x42A4240 Offset: 0x42A4240 VA: 0x42A4240
	public void ShowMotionWithCurrentAvatar(uint id, bool isCheckLowestDisplay = true, bool needShowAnimAvatar = true, bool playIdleAlternate = true) { }

	// RVA: 0x42A436C Offset: 0x42A436C VA: 0x42A436C
	public void ShowEmotionAnimationWithCurrentAvatar(uint id, bool isCheckLowestDisplay = true, bool needShowAnimAvatar = true) { }

	// RVA: 0x42A448C Offset: 0x42A448C VA: 0x42A448C
	public void ShowParachuteAnimWithCurrentAvatar(ResourceID[] resid, bool isCheckLowestDisplay = true, bool needShowAnimAvatar = true, bool playIdleAlternate = true) { }

	// RVA: 0x42A45FC Offset: 0x42A45FC VA: 0x42A45FC
	public void ShowFootHaloAnimWithCurrentAvatar(ResourceID[] resid, bool isCheckLowestDisplay = true, bool needShowAnimAvatar = true, bool playIdleAlternate = true) { }

	// RVA: 0x42A476C Offset: 0x42A476C VA: 0x42A476C
	public void ShowSkillEffectWithCurrentAvatar(uint id, bool needShowAnimAvatar = true, bool isCheckLowestDisplay = true) { }

	// RVA: 0x42A488C Offset: 0x42A488C VA: 0x42A488C
	public void ShowFlyMoveWithCurrentAvatar(uint id, bool needShowAnimAvatar = true, bool isCheckLowestDisplay = true) { }

	// RVA: 0x42A49AC Offset: 0x42A49AC VA: 0x42A49AC
	public void ShowGroupAnimWithCurrentAvatar(uint iId, bool isCheckLowestDisplay = true, bool needShowAnimAvatar = true, bool needRefreshUI = true, bool playIdleAlternate = true, bool forceNotPlayIdleAlternate = false, bool showMvpAnim = false) { }

	// RVA: 0x42A4BCC Offset: 0x42A4BCC VA: 0x42A4BCC
	public void CloseMvpCamera() { }

	// RVA: 0x42A4CFC Offset: 0x42A4CFC VA: 0x42A4CFC
	public void ShowTransformerWithCurrentAvatar(uint iId, bool isCheckLowestDisplay = true, bool needShowAnimAvatar = true, bool needRefreshUI = true, bool loop = true) { }

	// RVA: 0x42A4EF4 Offset: 0x42A4EF4 VA: 0x42A4EF4
	public void ShowFinishMoveWithCurrentAvatar(uint _eid, bool _special = false, bool isCheckLowestDisplay = true, bool needShowAnimAvatar = true, bool playIdleAlternate = true) { }

	// RVA: 0x42A505C Offset: 0x42A505C VA: 0x42A505C
	public void AutoModifyPreviewModelAccordingToResolution(ref GameObject go, bool calculateYPos = false, float scaley = 0.5, bool isAvatar = false, bool calcaulateCenterPriviewAnchorPoint = true, float offsetX = 0) { }

	// RVA: 0x42A0858 Offset: 0x42A0858 VA: 0x42A0858
	public UIMaleAvatar GetCreateAvatar() { }

	// RVA: 0x42A51A4 Offset: 0x42A51A4 VA: 0x42A51A4
	public bool IsPlayingPerformanceForItem(uint itemId, BaseItemInfo itemInfo, EInventory.AwardType awardType, bool needSkipAnim, bool needSkipKillNotify, bool notShowAvatar) { }

	// RVA: 0x42A5438 Offset: 0x42A5438 VA: 0x42A5438
	public bool IsShowingPerformanceForGachaModel(uint itemId, EInventory.AwardType awardType, bool notShowAvatar) { }

	// RVA: 0x42A533C Offset: 0x42A533C VA: 0x42A533C
	private bool IsShowingManagedPerformance(uint itemId) { }

	[IDTag(0)]
	// RVA: 0x42A55BC Offset: 0x42A55BC VA: 0x42A55BC
	public void ForceAutoModifyDoubleAvatarPos() { }

	// RVA: 0x42A561C Offset: 0x42A561C VA: 0x42A561C
	public void ShowWeaponSkinFeature(uint weaponSkinID, WeaponSkinFeature weaponSkinFeature, IWeaponSkinFeaturePreviewContext context) { }

	// RVA: 0x42A57A8 Offset: 0x42A57A8 VA: 0x42A57A8
	public void Clear3dModel() { }

	// RVA: 0x42A588C Offset: 0x42A588C VA: 0x42A588C
	public bool Need360DegreeWeaponPreview(uint weaponID) { }

	// RVA: 0x42A59B4 Offset: 0x42A59B4 VA: 0x42A59B4
	public void RestoreWeaponDragAfterSkipAnimation(uint weaponID) { }

	// RVA: 0x42A5B2C Offset: 0x42A5B2C VA: 0x42A5B2C
	public void CreatePreview3dModelByResId(ResourceID resID, FrontEndPreviewComponent.CollectionPreviewType type = 10000, bool skipAnim = false, WeaponSkinData skinData, uint weaponID = 0) { }

	// RVA: 0x42A5D08 Offset: 0x42A5D08 VA: 0x42A5D08
	public void CreatePreviewWeaponForPrivilege(WeaponSkinData skinData, bool skipAnim = false) { }

	// RVA: 0x42A5EC4 Offset: 0x42A5EC4 VA: 0x42A5EC4
	public void SetPreviewAvatarLightVisble(bool flag) { }

	// RVA: 0x429BCBC Offset: 0x429BCBC VA: 0x429BCBC
	public void ClearCache(bool closeCG = false, bool clearPreviewAvatar = true, bool clearPreviewCacheAvatar = false, bool clearDesc = false, bool clearUI = true, bool clearSpecialUI = true) { }

	// RVA: 0x42A5F44 Offset: 0x42A5F44 VA: 0x42A5F44
	public void ClearItemOnly(bool closeCG = false) { }

	// RVA: 0x429BE34 Offset: 0x429BE34 VA: 0x429BE34
	public void ClearCacheInternal() { }

	// RVA: 0x42A5FB0 Offset: 0x42A5FB0 VA: 0x42A5FB0
	public void ClearCurrentPreviewType() { }

	// RVA: 0x4297D44 Offset: 0x4297D44 VA: 0x4297D44
	public void CreateDoublePreviewAvatar(PlayDoubleAvatarAnimParams param, bool needCheckClothEffectUnlock) { }

	// RVA: 0x42A6008 Offset: 0x42A6008 VA: 0x42A6008
	public void PlayDoubleAvatarAnim() { }

	// RVA: 0x42A6068 Offset: 0x42A6068 VA: 0x42A6068
	public void MarkDoubleSpecialAnim() { }

	[IDTag(1)]
	// RVA: 0x42A61A0 Offset: 0x42A61A0 VA: 0x42A61A0
	public void ForceAutoModifyDoubleAvatarPos(Vector3 left, Vector3 right) { }

	// RVA: 0x42A6274 Offset: 0x42A6274 VA: 0x42A6274
	public void SetDoubleCharcterRootScaleAndSkinVisble(uint avatarIndex) { }

	// RVA: 0x42A62F8 Offset: 0x42A62F8 VA: 0x42A62F8
	public void CreatePreviewAvatarWithCar(List<uint> idlist, uint carId) { }

	// RVA: 0x42A6384 Offset: 0x42A6384 VA: 0x42A6384
	public void CreateDoubleWeapon(uint weapon1, uint weapon2, PlayDoubleWeaponParams param1, PlayDoubleWeaponParams param2) { }

	// RVA: 0x42A6458 Offset: 0x42A6458 VA: 0x42A6458
	public void CreatePreviewWeapon(WeaponSkinData lData, bool isShowWeaponNotification = true, bool needAutoChange = false) { }

	// RVA: 0x42A657C Offset: 0x42A657C VA: 0x42A657C
	public void SetDragEventListener(CSSharedItemData itemData) { }

	// RVA: 0x42A665C Offset: 0x42A665C VA: 0x42A665C
	public void SetDragEventListenerEnable(bool enable) { }

	// RVA: 0x42A5A40 Offset: 0x42A5A40 VA: 0x42A5A40
	public void SetDragEventListenerVisible(bool visible) { }

	// RVA: 0x42A6748 Offset: 0x42A6748 VA: 0x42A6748 Slot: 12
	public virtual void CreateAvatarWithBackpack(List<uint> idlist, uint collionid) { }

	// RVA: 0x42A3D7C Offset: 0x42A3D7C VA: 0x42A3D7C
	public void CreatePreviewAvatarWithWeapon(List<uint> idlist, uint weaponid, bool needRefershShowItemID = true) { }

	// RVA: 0x4297B74 Offset: 0x4297B74 VA: 0x4297B74
	public void CreatePreviewDoubleAvatarAnim(FullScreenAnimParams animParams, bool clearpool = true) { }

	// RVA: 0x42A67F4 Offset: 0x42A67F4 VA: 0x42A67F4
	public bool IsAdvanceTailorCloth(uint itemID, List<uint> preview3DList) { }

	// RVA: 0x4298C30 Offset: 0x4298C30 VA: 0x4298C30
	private bool IsBasicTailorCloth(uint bundleID) { }

	// RVA: 0x4298CD4 Offset: 0x4298CD4 VA: 0x4298CD4
	private List<uint> TransferToRecommendTailorPreviewList(uint itemID) { }

	// RVA: 0x42A6A78 Offset: 0x42A6A78 VA: 0x42A6A78
	public bool IsPreviewingTailorClothEffect() { }

	// RVA: 0x42A6B5C Offset: 0x42A6B5C VA: 0x42A6B5C
	public uint GetPreviewingTailorClothEffectId() { }

	// RVA: 0x42A2F08 Offset: 0x42A2F08 VA: 0x42A2F08
	public bool IsPreviewTypeTailorNeedCheckUnlock() { }

	// RVA: 0x42A6C38 Offset: 0x42A6C38 VA: 0x42A6C38
	public bool NeedForceLoadAllClothEffect() { }

	// RVA: 0x42A6D54 Offset: 0x42A6D54 VA: 0x42A6D54
	public void ShowBasicTailor() { }

	// RVA: 0x42A6F64 Offset: 0x42A6F64 VA: 0x42A6F64
	public void ShowRecommendTailor() { }

	// RVA: 0x42A7174 Offset: 0x42A7174 VA: 0x42A7174
	public void HackShowNB2Transformer() { }

	// RVA: 0x42A7518 Offset: 0x42A7518 VA: 0x42A7518
	public void ShowTriggerEffectAnim(ClothTriggerEffectPreviewData data) { }

	// RVA: 0x42A794C Offset: 0x42A794C VA: 0x42A794C
	public void ShowMultipleTriggerEffectAnim(ClothTriggerEffectPreviewData data, ResourceID animId) { }

	// RVA: 0x42A7B74 Offset: 0x42A7B74 VA: 0x42A7B74
	public void AddClothToCurrentShowAvatarClothList(uint clothId) { }

	// RVA: 0x42A7E08 Offset: 0x42A7E08 VA: 0x42A7E08
	public void SetGroundShadowState(bool show) { }

	// RVA: 0x42A7F08 Offset: 0x42A7F08 VA: 0x42A7F08
	public void HideAvatarRoateArea() { }

	// RVA: 0x42A7FE0 Offset: 0x42A7FE0 VA: 0x42A7FE0
	public void CloseAllPreviewUI(bool isclear = false) { }

	// RVA: 0x42A80F0 Offset: 0x42A80F0 VA: 0x42A80F0
	public void HideQuickMessage() { }

	// RVA: 0x42A81D0 Offset: 0x42A81D0 VA: 0x42A81D0
	public void HideIPCollab() { }

	// RVA: 0x42A82B8 Offset: 0x42A82B8 VA: 0x42A82B8
	public bool GetMagnifierState() { }

	// RVA: 0x42A83A0 Offset: 0x42A83A0 VA: 0x42A83A0
	public UIFrontEndPreviewController.BackpackSwithType GetBackpackSwitchType() { }

	// RVA: 0x42A8480 Offset: 0x42A8480 VA: 0x42A8480
	public void SetPreviewTweenEnabled(bool enabled) { }

	// RVA: 0x42A871C Offset: 0x42A871C VA: 0x42A871C
	public void CloseUIExceptMagn() { }

	// RVA: 0x42A8800 Offset: 0x42A8800 VA: 0x42A8800
	public void ClickDefaultBackPack() { }

	// RVA: 0x42A88E4 Offset: 0x42A88E4 VA: 0x42A88E4
	public void ClickDefaultHairStyle() { }

	// RVA: 0x42A89CC Offset: 0x42A89CC VA: 0x42A89CC
	public void ClickDefaultEpicClothStyle() { }

	// RVA: 0x4296C04 Offset: 0x4296C04 VA: 0x4296C04
	public void ClearZoomInfo() { }

	// RVA: 0x429FC08 Offset: 0x429FC08 VA: 0x429FC08
	public void ShowHyperBookHiddenPageVfx(uint itemID) { }

	// RVA: 0x42A8AB0 Offset: 0x42A8AB0 VA: 0x42A8AB0
	public void ShowSpecial2dIcon(AwardDesc awardItem, bool isShow = true, bool isBundle = false, bool refreshdesc = true) { }

	// RVA: 0x42A8C98 Offset: 0x42A8C98 VA: 0x42A8C98
	public void SetBackPackVisble(bool isVisble) { }

	// RVA: 0x42A8D98 Offset: 0x42A8D98 VA: 0x42A8D98
	public void SetHairStyleVisble(bool isVisble) { }

	// RVA: 0x42A8E98 Offset: 0x42A8E98 VA: 0x42A8E98
	protected void SetEpicClothStyleVisble(bool isVisble) { }

	// RVA: 0x42A8F98 Offset: 0x42A8F98 VA: 0x42A8F98
	public void SetMagnifierVisble(bool isVisble) { }

	// RVA: 0x42A9090 Offset: 0x42A9090 VA: 0x42A9090
	public UIFrontEndPreview2DItemController CreatePreview2DItemController() { }

	// RVA: 0x42A9104 Offset: 0x42A9104 VA: 0x42A9104
	public UIFrontEndPreviewVideoPlayerController CreateVideoPlayerController() { }

	// RVA: 0x42A9178 Offset: 0x42A9178 VA: 0x42A9178
	public void Clear2dItem() { }

	// RVA: 0x42A91D8 Offset: 0x42A91D8 VA: 0x42A91D8
	public void RefreshWeaponNotificationState() { }

	// RVA: 0x42A92CC Offset: 0x42A92CC VA: 0x42A92CC
	public void SetTreasureBoxProbabilityState(bool show, uint itemID) { }

	// RVA: 0x42A93F0 Offset: 0x42A93F0 VA: 0x42A93F0
	public void ForceRefreshBundleEffectInfo(uint id) { }

	// RVA: 0x42A9644 Offset: 0x42A9644 VA: 0x42A9644 Slot: 13
	protected virtual void SetSpecial2DIcon(BaseItemInfo itemInfo, string descText, bool needSetOriginal = true, bool needSetDepth = false) { }

	// RVA: 0x42A9898 Offset: 0x42A9898 VA: 0x42A9898
	public void SetCommonDescription(uint id) { }

	// RVA: 0x42A99B0 Offset: 0x42A99B0 VA: 0x42A99B0
	public void RefreshSingleDesc(uint id) { }

	// RVA: 0x42A9B24 Offset: 0x42A9B24 VA: 0x42A9B24
	public bool CheckIsNeedSkipKillNotify(uint itemID) { }

	// RVA: 0x42A9BD4 Offset: 0x42A9BD4 VA: 0x42A9BD4
	public void ClearSkipKillNotifyItemIds() { }

	// RVA: 0x42A9C68 Offset: 0x42A9C68 VA: 0x42A9C68
	public void AddSkipKillNotifyItemId(uint itemID) { }

	// RVA: 0x42A9D18 Offset: 0x42A9D18 VA: 0x42A9D18
	public void ResetRightPreviewAdaptResidualState() { }

	// RVA: 0x42A9D90 Offset: 0x42A9D90 VA: 0x42A9D90
	public void SetPreivewPanel(UIWidget previewBorder) { }

	// RVA: 0x42A2474 Offset: 0x42A2474 VA: 0x42A2474
	public void CalculateModelPos(UIWidget previewBorder) { }

	// RVA: 0x42952E8 Offset: 0x42952E8 VA: 0x42952E8
	public void SetAutoCalculatePanel(UIWidget previewBorder) { }

	// RVA: 0x429F9C8 Offset: 0x429F9C8 VA: 0x429F9C8
	public void SetHotFixDownload(bool show, DownloadInfoSpecific downloadInfo, bool isAvatar = false) { }

	// RVA: 0x42A9FA4 Offset: 0x42A9FA4 VA: 0x42A9FA4
	public bool CheckAbReadyWhenClick() { }

	// RVA: 0x429CC08 Offset: 0x429CC08 VA: 0x429CC08
	public void SetOptionalDownloadItemID(uint itemID) { }

	// RVA: 0x42AA098 Offset: 0x42AA098 VA: 0x42AA098
	public Vector2 GetDownLoadBtnWorldPos() { }

	// RVA: 0x42AA1A4 Offset: 0x42AA1A4 VA: 0x42AA1A4
	public bool GetHotFixShow() { }

	// RVA: 0x42AA27C Offset: 0x42AA27C VA: 0x42AA27C
	public void EnableOptionalDownloadRefresh(bool enable) { }

	// RVA: 0x42AA2DC Offset: 0x42AA2DC VA: 0x42AA2DC
	private void ShowSpecAward(EInventory.AwardType awardtype, bool refreshDesc = true) { }

	// RVA: 0x4297E34 Offset: 0x4297E34 VA: 0x4297E34
	public void ShowVideo(PreviewVideoParams videoParasms) { }

	// RVA: 0x42AA3F8 Offset: 0x42AA3F8 VA: 0x42AA3F8
	public void StopVideo() { }

	// RVA: 0x42969F4 Offset: 0x42969F4 VA: 0x42969F4
	private void SetNeedDownloadState(bool needDownload, bool isAvatar = false) { }

	// RVA: 0x42A6148 Offset: 0x42A6148 VA: 0x42A6148
	public void ClearMarkDoubleSpecialAnim() { }

	// RVA: 0x42AA464 Offset: 0x42AA464 VA: 0x42AA464
	public void ClearResourceRefCache() { }

	// RVA: 0x42AA4C4 Offset: 0x42AA4C4 VA: 0x42AA4C4
	public FrontEndPreviewComponent.CollectionPreviewType GetWeaponType(WeaponSkinData data) { }

	// RVA: 0x42AA6EC Offset: 0x42AA6EC VA: 0x42AA6EC
	public bool CheckIsFlyingKnife(uint weaponid) { }

	// RVA: 0x42AA7F4 Offset: 0x42AA7F4 VA: 0x42AA7F4
	public bool CheckIsGrenadeWeapon(uint weaponid) { }

	// RVA: 0x42AA5E0 Offset: 0x42AA5E0 VA: 0x42AA5E0
	public bool CheckIsSmokeGrenadeWeapon(uint weaponid) { }

	// RVA: 0x42AA8F4 Offset: 0x42AA8F4 VA: 0x42AA8F4
	public bool CheckIsIceWallWeapon(uint weaponid) { }

	// RVA: 0x42A37F8 Offset: 0x42A37F8 VA: 0x42A37F8
	public List<uint> GetCurrentClothesList() { }

	// RVA: 0x42AA9F4 Offset: 0x42AA9F4 VA: 0x42AA9F4
	public void ClearItemData() { }

	// RVA: 0x42AAADC Offset: 0x42AAADC VA: 0x42AAADC
	public void ResetWishListNode() { }

	// RVA: 0x429E49C Offset: 0x429E49C VA: 0x429E49C
	public void OnBoxItemBtnSelect(uint boxID, List<TreasureBoxShowData> boxList, out List<BaseItemInfo> previewUIList, out List<uint> preview3DList, out bool isSpecial) { }

	// RVA: 0x429F094 Offset: 0x429F094 VA: 0x429F094
	private void OnClothesItemSelect(uint clothesID, out List<uint> preview3DList, out bool isSpecial, bool forceshowLobbyAvatar = false) { }

	// RVA: 0x429F28C Offset: 0x429F28C VA: 0x429F28C
	private void On3DAvatarItemSelect(uint avatarID, out List<uint> preview3DList, out bool isSpecial) { }

	// RVA: 0x429F404 Offset: 0x429F404 VA: 0x429F404
	private void On2DAvatarItemSelect(AvatarInvisbleData data) { }

	// RVA: 0x429D480 Offset: 0x429D480 VA: 0x429D480
	private void OnBundleItemSelect(uint bundleID, List<BundleShowData> bundleList, out List<BaseItemInfo> previewUIList, out List<uint> preview3DList, out bool isSpecial) { }

	// RVA: 0x42AB58C Offset: 0x42AB58C VA: 0x42AB58C
	public List<uint> GetBundleClothsItemsIdByBundleId(uint bundleId) { }

	// RVA: 0x429DD38 Offset: 0x429DD38 VA: 0x429DD38
	public void OnOptionalBundleItemSelect(uint optionalBundleID, List<OptionalBundleShowData> optionalBundleList, out List<BaseItemInfo> previewUIList, out List<uint> preview3DList, out bool isSpecial) { }

	// RVA: 0x429ED04 Offset: 0x429ED04 VA: 0x429ED04
	public void OnHyperBookItemSelect(uint bookID, List<AwardDesc> bookAwardList, out List<BaseItemInfo> previewUIList, out List<uint> preview3DList) { }

	[IDTag(1)]
	// RVA: 0x42999D4 Offset: 0x42999D4 VA: 0x42999D4
	public bool IsSpecialPreviewBundle(uint itemID, bool checkOwned = false) { }

	[IDTag(0)]
	// RVA: 0x42AB0E4 Offset: 0x42AB0E4 VA: 0x42AB0E4
	public bool IsSpecialPreviewBundle(List<BundleShowData> bundleList, bool checkOwned = false) { }

	[IDTag(1)]
	// RVA: 0x4299AE4 Offset: 0x4299AE4 VA: 0x4299AE4
	public bool IsSpecialPreviewOptionalBundle(uint itemID) { }

	[IDTag(0)]
	// RVA: 0x42AB6E8 Offset: 0x42AB6E8 VA: 0x42AB6E8
	public bool IsSpecialPreviewOptionalBundle(List<OptionalBundleShowData> optionalBundleList) { }

	[IDTag(1)]
	// RVA: 0x4299C08 Offset: 0x4299C08 VA: 0x4299C08
	public bool IsSpecialTreasureBox(uint itemID) { }

	[IDTag(0)]
	// RVA: 0x42AABD8 Offset: 0x42AABD8 VA: 0x42AABD8
	public bool IsSpecialTreasureBox(List<TreasureBoxShowData> boxList) { }

	// RVA: 0x42ABAFC Offset: 0x42ABAFC VA: 0x42ABAFC
	public void OnBooyahPassPreviewSmallItemClick() { }

	// RVA: 0x42ABBE0 Offset: 0x42ABBE0 VA: 0x42ABBE0
	public bool CheckCameraClick() { }

	// RVA: 0x42ABF64 Offset: 0x42ABF64 VA: 0x42ABF64
	public void ChangeCameraMove(bool isBoost) { }

	// RVA: 0x42AC174 Offset: 0x42AC174 VA: 0x42AC174
	public PreviewCameraMove GetMixCameraMoveComp() { }

	// RVA: 0x42ABDF8 Offset: 0x42ABDF8 VA: 0x42ABDF8
	public PreviewCameraMove GetAvatarCameraComp() { }

	// RVA: 0x42AC264 Offset: 0x42AC264 VA: 0x42AC264
	public void ForceSetCameraType(FrontEndPreviewComponent.Cameratype type) { }

	// RVA: 0x42AC2D8 Offset: 0x42AC2D8 VA: 0x42AC2D8
	public void ForceSetItemTouchArea() { }

	// RVA: 0x42AC344 Offset: 0x42AC344 VA: 0x42AC344
	public void RestorePreviewCamera() { }

	// RVA: 0x42A0FB8 Offset: 0x42A0FB8 VA: 0x42A0FB8
	public void SwitchCamera(FrontEndPreviewComponent.Cameratype type) { }

	// RVA: 0x42A06DC Offset: 0x42A06DC VA: 0x42A06DC
	public void CloseALLCamera() { }

	// RVA: 0x42AC454 Offset: 0x42AC454 VA: 0x42AC454
	public void CloseMixCameraExposed() { }

	// RVA: 0x42AC4BC Offset: 0x42AC4BC VA: 0x42AC4BC
	public void ReStoreMixcamera(bool isForce = false) { }

	// RVA: 0x429BED4 Offset: 0x429BED4 VA: 0x429BED4
	public void ResetCamera() { }

	// RVA: 0x42AC584 Offset: 0x42AC584 VA: 0x42AC584
	public void ResetCameraAfterChangeByScript() { }

	// RVA: 0x42AC600 Offset: 0x42AC600 VA: 0x42AC600
	public void SkipSpecialAnim() { }

	// RVA: 0x42AC660 Offset: 0x42AC660 VA: 0x42AC660
	public void SetPreviewCgRotate(bool flag) { }

	// RVA: 0x42AC6D4 Offset: 0x42AC6D4 VA: 0x42AC6D4
	public void CreatePreviewStoryCg(ResourceID cgid, uint uitype, bool isHas = false, bool showFuncBtn = true) { }

	// RVA: 0x42AC77C Offset: 0x42AC77C VA: 0x42AC77C
	public void CreatePreviewSkinAnim(uint uitype, ResourceID resid) { }

	// RVA: 0x42AC800 Offset: 0x42AC800 VA: 0x42AC800
	public bool GetCurrentCgSkip() { }

	// RVA: 0x42AC868 Offset: 0x42AC868 VA: 0x42AC868
	public void ClosePreviewStoryCg() { }

	// RVA: 0x42AC9FC Offset: 0x42AC9FC VA: 0x42AC9FC
	public void CloseCG() { }

	// RVA: 0x42ACA5C Offset: 0x42ACA5C VA: 0x42ACA5C
	public void CGCameraChange() { }

	// RVA: 0x42AC8F4 Offset: 0x42AC8F4 VA: 0x42AC8F4
	public void CGCameraResume() { }

	// RVA: 0x42ACB28 Offset: 0x42ACB28 VA: 0x42ACB28
	public void SetCGVisible(bool flag) { }

	// RVA: 0x42ACB94 Offset: 0x42ACB94 VA: 0x42ACB94
	public bool HasCG() { }

	// RVA: 0x42ACBF4 Offset: 0x42ACBF4 VA: 0x42ACBF4
	public void SetCGLightVisible(bool visible) { }

	// RVA: 0x42ACC68 Offset: 0x42ACC68 VA: 0x42ACC68
	public void ReplayCg() { }

	// RVA: 0x42ACCC8 Offset: 0x42ACCC8 VA: 0x42ACCC8
	public void RrefreshWeaponTimeLine() { }

	// RVA: 0x42ACD30 Offset: 0x42ACD30 VA: 0x42ACD30
	public float GetCurCGTimeStamp() { }

	// RVA: 0x42ACD98 Offset: 0x42ACD98 VA: 0x42ACD98 Slot: 5
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x42ACEE4 Offset: 0x42ACEE4 VA: 0x42ACEE4 Slot: 4
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x42AD5B8 Offset: 0x42AD5B8 VA: 0x42AD5B8 Slot: 14
	protected virtual void CheckRefreshPreview() { }

	// RVA: 0x42A786C Offset: 0x42A786C VA: 0x42A786C
	private bool ShouldResetMultiStatePrivilegeSkeletonToDefault(uint nextTriggerID) { }

	// RVA: 0x42AD7E8 Offset: 0x42AD7E8 VA: 0x42AD7E8
	public void .ctor() { }

	// RVA: 0x42ADB28 Offset: 0x42ADB28 VA: 0x42ADB28
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ShowPreviewType // TypeDefIndex: 24152
{

	// Fields
	public int value__; // 0x0
	public const FrontEndPreviewComponent.ShowPreviewType None = 0;
	public const FrontEndPreviewComponent.ShowPreviewType ID = 1;
	public const FrontEndPreviewComponent.ShowPreviewType ClothList = 2;
	public const FrontEndPreviewComponent.ShowPreviewType DoubleAnimationAvatar = 3;
	public const FrontEndPreviewComponent.ShowPreviewType DoubleAvatar = 4;
	public const FrontEndPreviewComponent.ShowPreviewType Video = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum PetType // TypeDefIndex: 24153
{

	// Fields
	public int value__; // 0x0
	public const FrontEndPreviewComponent.PetType Default = 0;
	public const FrontEndPreviewComponent.PetType Cat = 1;
	public const FrontEndPreviewComponent.PetType Dog = 2;
	public const FrontEndPreviewComponent.PetType Panther = 3;
	public const FrontEndPreviewComponent.PetType Panda = 4;
	public const FrontEndPreviewComponent.PetType ShiBa = 5;
	public const FrontEndPreviewComponent.PetType Fox = 6;
	public const FrontEndPreviewComponent.PetType Robot = 7;
	public const FrontEndPreviewComponent.PetType Poring = 8;
	public const FrontEndPreviewComponent.PetType Otter = 9;
	public const FrontEndPreviewComponent.PetType Hawk = 10;
	public const FrontEndPreviewComponent.PetType PenGuin = 11;
	public const FrontEndPreviewComponent.PetType Raccoon = 12;
	public const FrontEndPreviewComponent.PetType Baboon = 13;
	public const FrontEndPreviewComponent.PetType Dragon = 14;
	public const FrontEndPreviewComponent.PetType Alien = 15;
	public const FrontEndPreviewComponent.PetType Duck = 16;
	public const FrontEndPreviewComponent.PetType Tiger = 17;
	public const FrontEndPreviewComponent.PetType Rabbit = 18;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum PreviewConfigType // TypeDefIndex: 24154
{

	// Fields
	public int value__; // 0x0
	public const FrontEndPreviewComponent.PreviewConfigType Normal = 0;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum Cameratype // TypeDefIndex: 24155
{

	// Fields
	public int value__; // 0x0
	public const FrontEndPreviewComponent.Cameratype None = 0;
	public const FrontEndPreviewComponent.Cameratype AvatarCamera = 1;
	public const FrontEndPreviewComponent.Cameratype ItemCamera = 2;
	public const FrontEndPreviewComponent.Cameratype MixCamera = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum AnimType // TypeDefIndex: 24156
{

	// Fields
	public int value__; // 0x0
	public const FrontEndPreviewComponent.AnimType SpecialAnim = 1;
	public const FrontEndPreviewComponent.AnimType FullCG = 2;
	public const FrontEndPreviewComponent.AnimType SkinShowAnim = 3;
	public const FrontEndPreviewComponent.AnimType CGVideo = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum AvatarType // TypeDefIndex: 24157
{

	// Fields
	public int value__; // 0x0
	public const FrontEndPreviewComponent.AvatarType localAvatar = 0;
	public const FrontEndPreviewComponent.AvatarType AvatarWithNoCache = 1;
	public const FrontEndPreviewComponent.AvatarType AvatarWithCache = 2;
	public const FrontEndPreviewComponent.AvatarType SpecialAvatar = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum CollectionPreviewType // TypeDefIndex: 24158
{

	// Fields
	public int value__; // 0x0
	public const FrontEndPreviewComponent.CollectionPreviewType BackPack = 0;
	public const FrontEndPreviewComponent.CollectionPreviewType BootyBox = 1;
	public const FrontEndPreviewComponent.CollectionPreviewType ParaChute = 2;
	public const FrontEndPreviewComponent.CollectionPreviewType SkyBoard = 3;
	public const FrontEndPreviewComponent.CollectionPreviewType WeaponSkin = 4;
	public const FrontEndPreviewComponent.CollectionPreviewType VehicleSkin = 5;
	public const FrontEndPreviewComponent.CollectionPreviewType WeaponMeleeSkin = 6;
	public const FrontEndPreviewComponent.CollectionPreviewType WeaponGrenadeSkin = 7;
	public const FrontEndPreviewComponent.CollectionPreviewType Emote = 8;
	public const FrontEndPreviewComponent.CollectionPreviewType RedEnvelope = 9;
	public const FrontEndPreviewComponent.CollectionPreviewType PetCat = 10;
	public const FrontEndPreviewComponent.CollectionPreviewType Flight = 11;
	public const FrontEndPreviewComponent.CollectionPreviewType GroupAnim = 12;
	public const FrontEndPreviewComponent.CollectionPreviewType Camera = 13;
	public const FrontEndPreviewComponent.CollectionPreviewType HyperBook = 14;
	public const FrontEndPreviewComponent.CollectionPreviewType WeaponIceWall = 15;
	public const FrontEndPreviewComponent.CollectionPreviewType WeaponSmokeGranede = 16;
	public const FrontEndPreviewComponent.CollectionPreviewType FinalShot = 17;
	public const FrontEndPreviewComponent.CollectionPreviewType FlyingKnife = 18;
	public const FrontEndPreviewComponent.CollectionPreviewType WeaponPrivilegeHitEffect = 19;
	public const FrontEndPreviewComponent.CollectionPreviewType WeaponPrivilegeFireEffect = 20;
	public const FrontEndPreviewComponent.CollectionPreviewType WeaponPrivilegeSpecialSound = 21;
	public const FrontEndPreviewComponent.CollectionPreviewType WeaponPrivilegeKillEffect = 22;
	public const FrontEndPreviewComponent.CollectionPreviewType WeaponPrivilegeGrenadeEffect = 23;
	public const FrontEndPreviewComponent.CollectionPreviewType HorseVehicle = 24;
	public const FrontEndPreviewComponent.CollectionPreviewType WeaponPrivilegeGunTraceEffect = 25;
	public const FrontEndPreviewComponent.CollectionPreviewType WeaponPanSkin = 27;
	public const FrontEndPreviewComponent.CollectionPreviewType Invalid = 10000;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum PetPreviewType // TypeDefIndex: 24159
{

	// Fields
	public int value__; // 0x0
	public const FrontEndPreviewComponent.PetPreviewType PetModel = 0;
	public const FrontEndPreviewComponent.PetPreviewType PetSkin = 10;
	public const FrontEndPreviewComponent.PetPreviewType PetRation = 7;
	public const FrontEndPreviewComponent.PetPreviewType PetAnima = 9;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class OnCheckDownloadResourceID : MulticastDelegate // TypeDefIndex: 24160
{

	// Methods

	// RVA: 0x42B42B4 Offset: 0x42B42B4 VA: 0x42B42B4
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x42B43D8 Offset: 0x42B43D8 VA: 0x42B43D8 Slot: 13
	public virtual bool Invoke(List<ResourceID> OutNeedResourceIDs);

	// RVA: 0x42B43EC Offset: 0x42B43EC VA: 0x42B43EC Slot: 14
	public virtual IAsyncResult BeginInvoke(List<ResourceID> OutNeedResourceIDs, AsyncCallback callback, object object);

	// RVA: 0x42B443C Offset: 0x42B443C VA: 0x42B443C Slot: 15
	public virtual bool EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class OnAllResourcePrepared : MulticastDelegate // TypeDefIndex: 24161
{

	// Methods

	// RVA: 0x42B44C0 Offset: 0x42B44C0 VA: 0x42B44C0
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x42B4560 Offset: 0x42B4560 VA: 0x42B4560 Slot: 13
	public virtual void Invoke();

	// RVA: 0x42B4574 Offset: 0x42B4574 VA: 0x42B4574 Slot: 14
	public virtual IAsyncResult BeginInvoke(AsyncCallback callback, object object);

	// RVA: 0x42B45CC Offset: 0x42B45CC VA: 0x42B45CC Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass328_0 // TypeDefIndex: 24162
{

	// Fields
	public uint clothId; // 0x10

	// Methods

	// RVA: 0x42B45D8 Offset: 0x42B45D8 VA: 0x42B45D8
	public void .ctor() { }

	// RVA: 0x42B45E0 Offset: 0x42B45E0 VA: 0x42B45E0
	internal bool <AddClothToCurrentShowAvatarClothList>b__0(uint o) { }
}
