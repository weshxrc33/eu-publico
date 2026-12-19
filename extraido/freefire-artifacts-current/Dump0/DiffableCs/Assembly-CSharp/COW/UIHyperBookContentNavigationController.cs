// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHyperBookContentNavigationController : UIPreviewNavigationController, IUIModelDataChangeObserver // TypeDefIndex: 17073
{

	// Fields
	private const string NORMAL_PAGE_DESC_KEY = "T_34_XY_HYPERBOOK_PAGEDEC";
	private const string HIDDEN_PAGE_DESC_KEY = "T_34_XY_HYPERBOOK_HIDDENPAGEDEC";
	private const string HIDDEN_PAGE_HELP_TIPS_KEY = "T_34_XY_HYPERBOOK_HIDDENHELP";
	private const string HIDDEN_PAGE_SPIN_CHANCE_KEY = "T_34_XY_HYPERBOOK_BRTIPS";
	private const string TOKEN_NOT_SELL_TIPS_KEY = "T_34_XY_HYPERBOOK_TOKENNOTSELL";
	private const string NO_GOPOS_CONFIG_KEY = "T_34_XY_HYPERBOOK_NOGOPOS";
	private const string PAGE_INDEX_KEY = "T_34_XY_HYPERBOOK_PAGENUM";
	private const string GOTO_LOCKED_PAGE_KEY = "T_34_XY_HYPERBOOK_PAGEREQUIRE";
	private const string HIDDEN_PAGE_SPIN_NUM_KEY = "T_34_XY_HYPERBOOK_SPINNUM";
	private const string UNLOCK_HIDDEN_PAGE_FAIL_KEY = "T_34_XY_HYPERBOOK_UNLOCKFAIL";
	private const string UNLOCK_HIDDEN_PAGE_SUCCESS_KEY = "T_34_XY_HYPERBOOK_UNLOCKSUCCESS";
	private const string NORMAL_PAGE_BG_NAME = "FF_UI_HyperBook_Brd";
	private const string HIDDEN_PAGE_BG_NAME = "FF_UI_HyperBook_Brd_Hidden";
	private const string UNLOCK_TOKEN_ENOUGH_FORMAT_STR = "{0}/{1}";
	private const string UNLOCK_TOKEN_NOT_ENOUGH_FORMAT_STR = "[FF0032]{0}[-]/{1}";
	private const string CLAIM_GUIDE_KEY = "T_34_XY_HYPERBOOK_GUIDE2";
	private const string Second_PAGE_GUIDE_KEY = "T_34_XY_HYPERBOOK_GUIDE3";
	private const string HIDDEN_PAGE_GUIDE_KEY = "T_34_XY_HYPERBOOK_GUIDE4";
	private const string ANIMATOR_TRIGGER_TURN_PREVIOUS = "PreviousPage";
	private const string ANIMATOR_TRIGGER_TURN_NEXT = "NextPage";
	private const string NAVI_ON_SHOW_ANIM_NAME = "VFX_UIHyperBookContentNavigation_into01";
	private const string TURN_PREVIOUS_PAGE_ANIM_EVT_NAME = "TURN_PREVIOUS_PAGE_FINISHED";
	private const string TURN_NEXT_PAGE_ANIM_EVT_NAME = "TURN_NEXT_PAGE_FINISHED";
	private const string HIDDEN_PAGE_NO_SPIN_TIME_DESC_KEY = "T_37_FH_HYPERBOOK_HIDDENHELP1";
	private const string HIDDEN_PAGE_HAS_SPIN_TIME_DESC_KEY = "T_37_FH_HYPERBOOK_HIDDENHELP2";
	private const string HYPERBOOK_PROBABILITY_KEY = "T_37_FH_HYPERBOOK_PROBABILITY";
	private const string HIDDEN_PAGE_GOTO_LOCKED_PAGE_KEY = "T_22_D_CHARTRIAL_OBTAIN_BTN";
	private const string BIGREWARD_INDEX_KEY = "T_39_FH_HYPERBOOK_PAGE8_TITLE";
	public const string HIDDEN_PAGE_MASK_DRAW_VFX_NAME = "Draw";
	private const float ENTRANCE_BOOK_OPEN_ANIM_TRANSITION = 0.8;
	private const float PARTICLE_GATHERING_ENTITY_OTHERS_VFX_DURATION = 2.1;
	private const float PARTICLE_GATHERING_VFX_SUCCESS_DURATION = 2.15;
	private const float PARTICLE_GATHERING_VFX_FAILED_DURATION = 2.5;
	private const float PAGE_ITEM_RECEIVED_VFX_PLAY_CAMERA_DEPTH = 4;
	private const float PAGE_ITEM_RECEIVED_VFX_STOP_CAMERA_DEPTH = 2;
	private const float PREVIEW_ITEM_DESC_HIDE_LOCAL_POS_X = -721.5;
	private static readonly Vector3 PREVIEW_ITEM_CAMERA_VFX_OFFSET; // 0x0
	private static readonly Vector3 PREVIEW_MIX_CAMERA_VFX_OFFSET; // 0xC
	private readonly Vector3 PREVIEW_ITEM_DES_POSITION; // 0x14C
	private readonly Vector3 PREVIEW_ITEM_DES_ABOVE_PROPERTY_CONTAINER; // 0x158
	private readonly Vector3 PREVIEW_PROPERTY_CONTAINER; // 0x164
	private const uint FFWS_HyperBook_Id = 272872317;
	private const uint SILVERBLADE_HYPERBOOK_ID = 273396605;
	private const float HYPERBOOK_FOV_REFERENCE_ASPECT = 1.7777778;
	private readonly Vector3 FFWSBOOK_ITEMCAMERA_CIRCLE_ROTAION; // 0x170
	private readonly Vector3 FFWSBOOK_AVATARCAMERA_CIRCLE_ROTAION; // 0x17C
	private readonly Vector3 FFWSBOOK_HIDDEN_UNLOCK_CIRCLE_POS; // 0x188
	private readonly Vector3 FFWSBOOK_HIDDEN_UNLOCK_CIRCLE_ROTAION; // 0x194
	private readonly Vector3 FFWSBOOK_HIDDEN_UNLOCK_CIRCLE_SCALE; // 0x1A0
	private bool m_IsBookPurchasedDuringDisabled; // 0x1AC
	private bool m_IsAllBookModelMatReady; // 0x1AD
	private uint m_PreviewBookID; // 0x1B0
	private int m_PreviewPageIdx; // 0x1B4
	private int m_DefaultPreviewConfigIndex; // 0x1B8
	private uint m_CurrentSelectItemID; // 0x1BC
	private uint m_LastPreviewBookID; // 0x1C0
	private ResourceID m_HiddenPageMaskVFXResID; // 0x1C4
	private GameObject m_HiddenPageMaskVFX; // 0x1C8
	private GameObject m_HiddenPageMaskDrawVFX; // 0x1D0
	private GameObject m_ParticleGatheringEntityOthersVFX; // 0x1D8
	private Transform m_3DContentRoot; // 0x1E0
	private GameObject m_BookModelContent; // 0x1E8
	private Camera m_BookModelCamera; // 0x1F0
	private float m_BookModelCameraOriginalFov; // 0x1F8
	private GameObject m_NormalPageBackgroundVFX; // 0x200
	private GameObject m_HiddenPageBackgroundVFX; // 0x208
	private GameObject m_NormalPageDecorationVFX; // 0x210
	private GameObject m_HiddenPageDecorationVFX; // 0x218
	private GameObject m_NormalBookModelVFXLeft; // 0x220
	private GameObject m_HiddenBookModelVFXLeft; // 0x228
	private GameObject m_NormalBookModelVFXRight; // 0x230
	private GameObject m_HiddenBookModelVFXRight; // 0x238
	private Animator m_BookModelAnimator; // 0x240
	private SkinnedMeshRenderer m_BookModelMeshRenderer; // 0x248
	private Coroutine m_OnShowContentDisplayCoroutine; // 0x250
	private Coroutine m_PlayVFXAndDelayPopupCoroutine; // 0x258
	private Coroutine m_UnlockSuccessProcedureCoroutine; // 0x260
	private Coroutine m_UnlockFailProcedureCoroutine; // 0x268
	private UIEvoGunTokenChangeSecondConfirm m_TokenChangeSecondConfirmCtrl; // 0x270
	private bool m_Is3DContentRootHiddenByGachaFeature; // 0x278
	private bool m_3DContentRootActiveBeforeGachaFeature; // 0x279
	private UIHyperBookContentNavigationView m_View; // 0x280
	private UIModelHyperBook m_ModelHyperBook; // 0x288
	private UIModelInventory m_ModelInventory; // 0x290
	private Material[] m_NormalPageMatArray; // 0x298
	private Material[] m_HiddenPageMatArray; // 0x2A0
	private readonly List<UIHyperBookContentPageItemController> m_PageItemCtrlList; // 0x2A8
	private BitArrayBoolean m_StoreBtnState; // 0x2B0
	private uint StoreBtnStateFlag_ItemInStore; // 0x2B8
	private uint StoreBtnStateFlag_BookNotOwned; // 0x2BC
	private bool m_IsStoreDataReady; // 0x2C0
	private ItemChannelInfo m_BookChannelInfo; // 0x2C8

	// Methods

	// RVA: 0x2076268 Offset: 0x2076268 VA: 0x2076268
	public static ResourceID GetResourceID() { }

	// RVA: 0x2076314 Offset: 0x2076314 VA: 0x2076314 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2076FA8 Offset: 0x2076FA8 VA: 0x2076FA8 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x20772A4 Offset: 0x20772A4 VA: 0x20772A4 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	[IteratorStateMachine]
	// RVA: 0x2077D7C Offset: 0x2077D7C VA: 0x2077D7C
	private IEnumerator DelayEnumerator(UINavigationData navigationData) { }

	// RVA: 0x207AD34 Offset: 0x207AD34 VA: 0x207AD34 Slot: 58
	public override void OnNavigationClosed() { }

	// RVA: 0x207B054 Offset: 0x207B054 VA: 0x207B054 Slot: 76
	protected override void OnHelpButtonClick() { }

	// RVA: 0x20780F4 Offset: 0x20780F4 VA: 0x20780F4
	private void SetStoreBtnItemInStoreFlag() { }

	// RVA: 0x207B7B4 Offset: 0x207B7B4 VA: 0x207B7B4 Slot: 92
	protected override UIWidget GetFrontEndPreviewBorder() { }

	// RVA: 0x207B81C Offset: 0x207B81C VA: 0x207B81C Slot: 93
	protected override FrontendPreviewType GetPreviewUIType() { }

	// RVA: 0x207B894 Offset: 0x207B894 VA: 0x207B894 Slot: 95
	public override bool TryAdjustPreviewCameraFov(Camera camera) { }

	// RVA: 0x207B9E4 Offset: 0x207B9E4 VA: 0x207B9E4
	private static void ApplyNarrowScreenCameraFov(Camera camera, float originalFov) { }

	// RVA: 0x207BB1C Offset: 0x207BB1C VA: 0x207BB1C Slot: 98
	protected override FrontEndPreviewConfigData GetFrontEndPreviewData() { }

	// RVA: 0x207BCD4 Offset: 0x207BCD4 VA: 0x207BCD4
	private void ShowSucessEquipTips() { }

	// RVA: 0x207BDBC Offset: 0x207BDBC VA: 0x207BDBC Slot: 119
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x207E33C Offset: 0x207E33C VA: 0x207E33C Slot: 120
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x207C62C Offset: 0x207C62C VA: 0x207C62C
	private void OnHyperBookPageStateChanged(uint bookID, int pageIdx) { }

	// RVA: 0x207C7B4 Offset: 0x207C7B4 VA: 0x207C7B4
	private void OnHyperBookNormalPageUnlocked(uint bookID, int pageIdx) { }

	// RVA: 0x207D034 Offset: 0x207D034 VA: 0x207D034
	private void OnCurrentBookPurchaseSuccess(uint bookID) { }

	// RVA: 0x207ECBC Offset: 0x207ECBC VA: 0x207ECBC
	private void OnAnimEvtOccured(string data) { }

	// RVA: 0x207EE20 Offset: 0x207EE20 VA: 0x207EE20
	private void OnTurnPageAnimEvtOccured(bool nextPage) { }

	// RVA: 0x207F230 Offset: 0x207F230 VA: 0x207F230
	private void SetHidderPageMaskVFXState(bool show) { }

	// RVA: 0x207F34C Offset: 0x207F34C VA: 0x207F34C
	private void OnCommonRewardWndFinish(RewardWndCfg cfg) { }

	// RVA: 0x2076E28 Offset: 0x2076E28 VA: 0x2076E28
	private void SetupDefaultState() { }

	// RVA: 0x207F3BC Offset: 0x207F3BC VA: 0x207F3BC
	private void ClearBookPageItemList() { }

	// RVA: 0x207E488 Offset: 0x207E488 VA: 0x207E488
	private void RefreshBookPageItemList() { }

	// RVA: 0x207D334 Offset: 0x207D334 VA: 0x207D334
	private void RefreshPageDetailsPanel(int pageIdx, CollectionBookItemDesc pageItemDesc) { }

	// RVA: 0x207F874 Offset: 0x207F874 VA: 0x207F874
	private void RefreshPreviewComponent(int pageIdx, bool isInteraction, CollectionBookItemDesc pageDesc) { }

	// RVA: 0x207FAB0 Offset: 0x207FAB0 VA: 0x207FAB0
	private void RefreshPreviewItemDescPosition() { }

	// RVA: 0x207FDF4 Offset: 0x207FDF4 VA: 0x207FDF4
	private void RefreshUnlockFailedlProbabilityUPVFXShining() { }

	// RVA: 0x207A670 Offset: 0x207A670 VA: 0x207A670
	private void ResetToEnterAnimFirstFrame() { }

	// RVA: 0x2079ED8 Offset: 0x2079ED8 VA: 0x2079ED8
	private void ResetToEnterAnimLastFrame() { }

	// RVA: 0x207A998 Offset: 0x207A998 VA: 0x207A998
	private void PlayEnterAnim(bool reverse = false) { }

	// RVA: 0x207FEC0 Offset: 0x207FEC0 VA: 0x207FEC0
	private void PlayTurnPageAnimation(int previousPageIdx, int curPageIdx) { }

	// RVA: 0x207FFF4 Offset: 0x207FFF4 VA: 0x207FFF4
	private void PlayPreviewChangedVFX() { }

	// RVA: 0x20800C0 Offset: 0x20800C0 VA: 0x20800C0
	private void RefreshBookModelMeshRenderMaterials(bool isHiddenPage) { }

	// RVA: 0x20801D0 Offset: 0x20801D0 VA: 0x20801D0
	private void RefreshDecorationVFX(bool isHiddenPage, int pageIdx) { }

	// RVA: 0x20807CC Offset: 0x20807CC VA: 0x20807CC
	private void RefreshBackgroundVFX(bool isHiddenPage) { }

	// RVA: 0x208089C Offset: 0x208089C VA: 0x208089C
	private void RefreshBookModelVFX(bool isHiddenPage) { }

	// RVA: 0x207A200 Offset: 0x207A200 VA: 0x207A200
	private void Refresh3DContent(bool active) { }

	// RVA: 0x2080B2C Offset: 0x2080B2C VA: 0x2080B2C
	private void OnGachaFeatureShowChanged(bool show) { }

	// RVA: 0x2080C70 Offset: 0x2080C70 VA: 0x2080C70
	private static void OnPageHelpBtnClick() { }

	// RVA: 0x2080ECC Offset: 0x2080ECC VA: 0x2080ECC
	private void OnGotoLockedPageBtnClick() { }

	// RVA: 0x2080F98 Offset: 0x2080F98 VA: 0x2080F98
	private void OnGotoStoreBtnClick() { }

	// RVA: 0x20811B4 Offset: 0x20811B4 VA: 0x20811B4
	private void OnFunctionBtnClick() { }

	// RVA: 0x2081CA8 Offset: 0x2081CA8 VA: 0x2081CA8
	private void OnEquipBtnClick() { }

	// RVA: 0x2081DEC Offset: 0x2081DEC VA: 0x2081DEC
	private void NavigateToEquipLocation(CSSharedItemDataManager.ItemType itemType, CSSharedItemDataManager.CollectionSubType collectionSubType, uint itemId) { }

	// RVA: 0x2081F9C Offset: 0x2081F9C VA: 0x2081F9C
	private void NavigateToNewVaultWithItem(uint itemId) { }

	// RVA: 0x2076BD4 Offset: 0x2076BD4 VA: 0x2076BD4
	private void AddEventDelegate() { }

	// RVA: 0x2077B58 Offset: 0x2077B58 VA: 0x2077B58
	private static UIHyperBookContentNavigationController.HyperBookContentNavigationData GetNavigationData(List<object> windowParam) { }

	// RVA: 0x2077E50 Offset: 0x2077E50 VA: 0x2077E50
	private int GetSelectPageIdxOnShowed(UIHyperBookContentNavigationController.HyperBookContentNavigationData navData, bool isPopBack) { }

	// RVA: 0x207D17C Offset: 0x207D17C VA: 0x207D17C
	private CollectionBookItemDesc GetPageItemDesc(int pageIdx) { }

	// RVA: 0x2079CE4 Offset: 0x2079CE4 VA: 0x2079CE4
	private void RefreshTitleAndPages(uint bookID) { }

	// RVA: 0x207A330 Offset: 0x207A330 VA: 0x207A330
	private void SetPreviewPage(int pageIdx, bool isInteraction, bool force = false) { }

	// RVA: 0x20828E0 Offset: 0x20828E0 VA: 0x20828E0
	private void RefreshPageItemSelectState(int pageIdx) { }

	// RVA: 0x207F734 Offset: 0x207F734 VA: 0x207F734
	private void HideAllFunctionPanelContent() { }

	// RVA: 0x20814C0 Offset: 0x20814C0 VA: 0x20814C0
	private void OnUnlockTokenNotEnough() { }

	// RVA: 0x20778BC Offset: 0x20778BC VA: 0x20778BC
	private bool PopSelfIfCurrentBookPurchased(UINavigationData navigationData) { }

	// RVA: 0x20822C0 Offset: 0x20822C0 VA: 0x20822C0
	private void LoadHiddenPageMaskVFX(uint bookID) { }

	// RVA: 0x20781EC Offset: 0x20781EC VA: 0x20781EC
	private void LoadBookModelContent(uint bookID) { }

	// RVA: 0x2078DC0 Offset: 0x2078DC0 VA: 0x2078DC0
	private void LoadBookBackgroundVFX(uint bookID) { }

	// RVA: 0x20793AC Offset: 0x20793AC VA: 0x20793AC
	private void LoadBookDecorationVFX(uint bookID) { }

	// RVA: 0x20788D4 Offset: 0x20788D4 VA: 0x20788D4
	private void LoadBookModelMaterials(uint bookID) { }

	// RVA: 0x20767EC Offset: 0x20767EC VA: 0x20767EC
	private void Load3DContentRoot() { }

	// RVA: 0x20769BC Offset: 0x20769BC VA: 0x20769BC
	private void LoadPageItemReceivedVFX() { }

	// RVA: 0x2077058 Offset: 0x2077058 VA: 0x2077058
	private void Destroy3DContentRoot() { }

	// RVA: 0x207719C Offset: 0x207719C VA: 0x207719C
	private void DestroyPageItemReceivedVFX() { }

	// RVA: 0x20798E4 Offset: 0x20798E4 VA: 0x20798E4
	private void SetupPreviewItemCameraClearFlags() { }

	// RVA: 0x2082B58 Offset: 0x2082B58 VA: 0x2082B58
	private Camera TryGetContent3DCamera() { }

	// RVA: 0x2079A10 Offset: 0x2079A10 VA: 0x2079A10
	private void RegisterPostEffectExtraCameras() { }

	// RVA: 0x207ADB0 Offset: 0x207ADB0 VA: 0x207ADB0
	private void UnRegisterPostEffectExtraCameras() { }

	// RVA: 0x2082BB8 Offset: 0x2082BB8 VA: 0x2082BB8
	private void SetPreviewCameraDepth(float depth) { }

	// RVA: 0x207F040 Offset: 0x207F040 VA: 0x207F040
	private void SetPreviewCameraActive(bool active) { }

	[IteratorStateMachine]
	// RVA: 0x2082DA8 Offset: 0x2082DA8 VA: 0x2082DA8
	private IEnumerator DelayOnShowContentCoroutine(int selectPageIdx) { }

	// RVA: 0x207AC58 Offset: 0x207AC58 VA: 0x207AC58
	private void DelayOnShowContent(int selectPageIdx) { }

	// RVA: 0x207B570 Offset: 0x207B570 VA: 0x207B570
	private void SetStoreBtnState(uint flag, bool v) { }

	// RVA: 0x207E858 Offset: 0x207E858 VA: 0x207E858
	private void ShowCommandRewardWndOnReceived(uint bookID, int pageIdx) { }

	// RVA: 0x2082E9C Offset: 0x2082E9C VA: 0x2082E9C
	private bool AdjustItemReceivedVFXPos() { }

	[IteratorStateMachine]
	// RVA: 0x208325C Offset: 0x208325C VA: 0x208325C
	private IEnumerator PlayVFXAndDelayPopupCoroutine(uint bookID, int pageIdx) { }

	[IteratorStateMachine]
	// RVA: 0x2083358 Offset: 0x2083358 VA: 0x2083358
	private IEnumerator UnlockSuccessProcedureCoroutine(uint bookID, int pageIdx) { }

	[IteratorStateMachine]
	// RVA: 0x2083454 Offset: 0x2083454 VA: 0x2083454
	private IEnumerator UnlockFailProcedureCoroutine() { }

	// RVA: 0x2083530 Offset: 0x2083530 VA: 0x2083530
	private void ShowUnlockFailCommonRewardWnd() { }

	// RVA: 0x207EBF4 Offset: 0x207EBF4 VA: 0x207EBF4
	private void PlayItemReceivedVFXAndDelayPopup(uint bookID, int pageIdx) { }

	// RVA: 0x207CA60 Offset: 0x207CA60 VA: 0x207CA60
	private void StartUnlockSuccessProcedure(uint bookID, int pageIdx) { }

	// RVA: 0x207CB28 Offset: 0x207CB28 VA: 0x207CB28
	private void StartUnlockFailProcedure() { }

	// RVA: 0x20838AC Offset: 0x20838AC VA: 0x20838AC
	private void OnBtnExchangeRemainToken() { }

	// RVA: 0x207CBCC Offset: 0x207CBCC VA: 0x207CBCC
	private void RefreshTopToken() { }

	// RVA: 0x2083EE8 Offset: 0x2083EE8 VA: 0x2083EE8
	public void NotifyPageItemSelected(int pageIdx) { }

	// RVA: 0x2083F5C Offset: 0x2083F5C VA: 0x2083F5C
	public static UIHyperBookContentNavigationController.HyperBookContentNavigationData GetNavigationDataExposed(List<object> windowParam) { }

	// RVA: 0x20820B8 Offset: 0x20820B8 VA: 0x20820B8
	private bool CheckNeedShowFirstPageGuide(uint bookID) { }

	// RVA: 0x2084014 Offset: 0x2084014 VA: 0x2084014
	public void ShowFirstPageClaimGuide() { }

	// RVA: 0x208439C Offset: 0x208439C VA: 0x208439C
	public void ShowSecondPageGuide() { }

	// RVA: 0x2084724 Offset: 0x2084724 VA: 0x2084724
	public void ShowHiddenPageGuide() { }

	// RVA: 0x2084A7C Offset: 0x2084A7C VA: 0x2084A7C
	public void ShowGuideMask() { }

	// RVA: 0x2084B2C Offset: 0x2084B2C VA: 0x2084B2C
	public void .ctor() { }

	// RVA: 0x2084C50 Offset: 0x2084C50 VA: 0x2084C50
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x2084CB0 Offset: 0x2084CB0 VA: 0x2084CB0
	private bool <DelayEnumerator>b__96_0() { }

	[CompilerGenerated]
	// RVA: 0x2084D74 Offset: 0x2084D74 VA: 0x2084D74
	private void <ShowFirstPageClaimGuide>b__183_0() { }

	[CompilerGenerated]
	// RVA: 0x2084DE8 Offset: 0x2084DE8 VA: 0x2084DE8
	private void <ShowSecondPageGuide>b__184_0() { }

	[CompilerGenerated]
	// RVA: 0x2084E5C Offset: 0x2084E5C VA: 0x2084E5C
	private void <ShowHiddenPageGuide>b__185_0() { }

	// RVA: 0x2084ED0 Offset: 0x2084ED0 VA: 0x2084ED0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2084ED8 Offset: 0x2084ED8 VA: 0x2084ED8
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x2084EE0 Offset: 0x2084EE0 VA: 0x2084EE0
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x2084EE8 Offset: 0x2084EE8 VA: 0x2084EE8
	public void <>iFixBaseProxy_OnNavigationClosed() { }

	// RVA: 0x2084EF0 Offset: 0x2084EF0 VA: 0x2084EF0
	public void <>iFixBaseProxy_OnHelpButtonClick() { }

	// RVA: 0x2084EF8 Offset: 0x2084EF8 VA: 0x2084EF8
	public bool <>iFixBaseProxy_TryAdjustPreviewCameraFov(Camera P0) { }

	// RVA: 0x2084F00 Offset: 0x2084F00 VA: 0x2084F00
	public FrontEndPreviewConfigData <>iFixBaseProxy_GetFrontEndPreviewData() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public struct HyperBookContentNavigationData // TypeDefIndex: 17066
{

	// Fields
	public uint BookID; // 0x0
	public int SortID; // 0x4
	public bool WaitForOpenAnim; // 0x8
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass179_0 // TypeDefIndex: 17067
{

	// Fields
	public uint tokenItemID; // 0x10
	public uint generaltokenID; // 0x14

	// Methods

	// RVA: 0x2083EE0 Offset: 0x2083EE0 VA: 0x2083EE0
	public void .ctor() { }

	// RVA: 0x2084F3C Offset: 0x2084F3C VA: 0x2084F3C
	internal void <RefreshTopToken>b__0() { }

	// RVA: 0x2085030 Offset: 0x2085030 VA: 0x2085030
	internal void <RefreshTopToken>b__1() { }

	// RVA: 0x2085124 Offset: 0x2085124 VA: 0x2085124
	internal void <RefreshTopToken>b__2() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayEnumerator>d__96 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17068
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHyperBookContentNavigationController <>4__this; // 0x20
	public UINavigationData navigationData; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x207AD08 Offset: 0x207AD08 VA: 0x207AD08
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2085218 Offset: 0x2085218 VA: 0x2085218 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x208521C Offset: 0x208521C VA: 0x208521C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2085560 Offset: 0x2085560 VA: 0x2085560 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2085568 Offset: 0x2085568 VA: 0x2085568 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x20855A8 Offset: 0x20855A8 VA: 0x20855A8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayOnShowContentCoroutine>d__166 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17069
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHyperBookContentNavigationController <>4__this; // 0x20
	public int selectPageIdx; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2082E70 Offset: 0x2082E70 VA: 0x2082E70
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x20855B0 Offset: 0x20855B0 VA: 0x20855B0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x20855B4 Offset: 0x20855B4 VA: 0x20855B4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2085864 Offset: 0x2085864 VA: 0x2085864 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x208586C Offset: 0x208586C VA: 0x208586C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x20858AC Offset: 0x20858AC VA: 0x20858AC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayVFXAndDelayPopupCoroutine>d__171 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17070
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHyperBookContentNavigationController <>4__this; // 0x20
	public uint bookID; // 0x28
	public int pageIdx; // 0x2C

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x208332C Offset: 0x208332C VA: 0x208332C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x20858B4 Offset: 0x20858B4 VA: 0x20858B4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x20858B8 Offset: 0x20858B8 VA: 0x20858B8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2085B6C Offset: 0x2085B6C VA: 0x2085B6C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2085B74 Offset: 0x2085B74 VA: 0x2085B74 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2085BB4 Offset: 0x2085BB4 VA: 0x2085BB4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <UnlockFailProcedureCoroutine>d__173 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17071
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHyperBookContentNavigationController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2083504 Offset: 0x2083504 VA: 0x2083504
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2085BBC Offset: 0x2085BBC VA: 0x2085BBC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2085BC0 Offset: 0x2085BC0 VA: 0x2085BC0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2085D7C Offset: 0x2085D7C VA: 0x2085D7C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2085D84 Offset: 0x2085D84 VA: 0x2085D84 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2085DC4 Offset: 0x2085DC4 VA: 0x2085DC4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <UnlockSuccessProcedureCoroutine>d__172 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17072
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHyperBookContentNavigationController <>4__this; // 0x20
	public uint bookID; // 0x28
	public int pageIdx; // 0x2C

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2083428 Offset: 0x2083428 VA: 0x2083428
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2085DCC Offset: 0x2085DCC VA: 0x2085DCC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2085DD0 Offset: 0x2085DD0 VA: 0x2085DD0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2086038 Offset: 0x2086038 VA: 0x2086038 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2086040 Offset: 0x2086040 VA: 0x2086040 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2086080 Offset: 0x2086080 VA: 0x2086080 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
