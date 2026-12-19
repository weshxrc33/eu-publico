// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudGrenadeBtnController : UIHudButtonBaseController, INotifyHudConfigChanged // TypeDefIndex: 21437
{

	// Fields
	public const uint VISIBILITY_STATE_IIV1v1 = 268435456;
	public const uint VISIBILITY_STATE_IIVFloatingLand = 268435456;
	public const uint VISIBILITY_STATE_GB_GPGulag = 268435456;
	public const uint VISIBILITY_STATE_CARRY = 134217728;
	public const uint VISIBILITY_STATE_AIR_VORTEX = 67108864;
	protected bool m_AirVortexIceWallHidden; // 0xB8
	protected UIHudGrenadeBtnView m_View; // 0xC0
	protected UIHudGrenadeBtnController.ButtonType localPlayer_ButtonType; // 0xC8
	protected UIHudGrenadeBtnController.ButtonType m_curType; // 0xCC
	private bool m_IsVehiclePassenger; // 0xD0
	private bool m_ShouldRestoreSelectionAfterVehiclePassenger; // 0xD1
	private bool m_IsUpdatingVehiclePassengerSelection; // 0xD2
	private UIHudGrenadeBtnController.ButtonType m_SelectedTypeBeforeVehiclePassenger; // 0xD4
	protected UIHudGrenadeBtnController.ButtonType m_RouletteType; // 0xD8
	protected int[] itemCount; // 0xE0
	protected int[] itemType; // 0xE8
	protected Dictionary<int, float> m_LoadoutChargeProgressDic; // 0xF0
	protected float m_InfiniteStartTime; // 0xF8
	protected float m_InfiniteDuration; // 0xFC
	protected uint m_InfiniteVFXHolder; // 0x100
	protected uint m_PreInfiniteVFXHolder; // 0x104
	protected uint m_ArrowInfiniteVFXHolder; // 0x108
	protected uint m_ArrowVerInfiniteVFXHolder; // 0x10C
	protected bool HasShownTutorial; // 0x110
	protected List<UIHudGrenadeSubBtnController> m_SubBtns; // 0x118
	private VisualInstanceHolder m_AddIceWallEffectHolder; // 0x120
	private BitArrayBoolean m_CounterVisible; // 0x128
	private HashSet<int> m_ForbiddenGrenadeBtnType; // 0x130
	private const uint CounterVisNormal = 1;
	private const uint CounterVisButtonType = 2;
	protected List<UIHudGrenadeBtnController.GrenadeButtonData> m_SubData; // 0x138
	protected bool m_ShowSub; // 0x140
	protected Vector3 m_DefaultPos; // 0x144
	protected Vector3 m_SpPos; // 0x150
	protected UIHudGrenadeBtnController.EGrenadeType m_ButtonType; // 0x15C
	protected int m_HudGrenadeDirection; // 0x160
	protected int m_HudGrenadeDirection2D; // 0x164
	protected int m_CustomGrenadeSlot; // 0x168
	protected const int CyclonesmokeID = 618;
	private UILabel m_HorizonBtnKeyLabel; // 0x170
	private UILabel m_VerticalBtnKeyLabel; // 0x178
	protected uint m_VFXReadyDelayCall; // 0x180
	private Dictionary<uint, UIHudGrenadeBtnController.DisableUseState> m_DisableUseStates; // 0x188
	public static float GrenadeMaxDragDis; // 0x0
	protected static float GrenadeMaxDragDisSquare; // 0x4
	private static float GreandeQuickDragDis; // 0x8
	private static float GrenadeQuickDragDisSquare; // 0xC
	private bool m_IsPressed; // 0x190
	private float m_PressTime; // 0x194
	private Vector3 m_GrenadeBtnHomePos; // 0x198
	private Vector3 m_GrenadeBtnVerHomePos; // 0x1A4
	private Vector3 m_GrenadeBtnStartPos; // 0x1B0
	private Vector3 m_GrenadeBtnPressPos; // 0x1BC
	private Vector3 m_CurDirection; // 0x1C8
	private Camera _camera; // 0x1D8
	private bool m_GlobalTouchEnd; // 0x1E0
	private List<GameObject> m_CircleListSingle; // 0x1E8
	private List<GameObject> m_CircleListDouble; // 0x1F0
	private List<bool> m_CircleListBoolean; // 0x1F8
	private List<uint> m_CircleListItemIDsSingle; // 0x200
	private List<uint> m_CircleListFixedItemIDsSingle; // 0x208
	private List<uint> m_CircleListItemIDsDouble; // 0x210
	private List<uint> m_CircleListFixedItemIDsDouble; // 0x218
	private GameObject m_CurrentCircle; // 0x220
	public static UIHudGrenadeBtnController.GrenadeRouletteEvent GrenadeRouletteEvt; // 0x10

	// Properties
	protected UIHudGrenadeBtnController.ButtonType curType { get; set; }
	public UIHudGrenadeBtnController.EGrenadeType GrenadeType { get; }
	private Camera m_Camera { get; }

	// Methods

	// RVA: 0x3584678 Offset: 0x3584678 VA: 0x3584678
	protected UIHudGrenadeBtnController.ButtonType get_curType() { }

	// RVA: 0x35846D8 Offset: 0x35846D8 VA: 0x35846D8
	protected void set_curType(UIHudGrenadeBtnController.ButtonType value) { }

	// RVA: 0x35847E8 Offset: 0x35847E8 VA: 0x35847E8
	public UIHudGrenadeBtnController.EGrenadeType get_GrenadeType() { }

	// RVA: 0x3584840 Offset: 0x3584840 VA: 0x3584840
	public static ResourceID GetResourceID() { }

	// RVA: 0x35848EC Offset: 0x35848EC VA: 0x35848EC Slot: 59
	protected override string GetMappingName() { }

	// RVA: 0x3584974 Offset: 0x3584974 VA: 0x3584974 Slot: 12
	public override bool RecyleDontDestroy() { }

	// RVA: 0x35849D4 Offset: 0x35849D4 VA: 0x35849D4
	public static bool DontDestroy() { }

	// RVA: 0x3584A20 Offset: 0x3584A20 VA: 0x3584A20 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3584B9C Offset: 0x3584B9C VA: 0x3584B9C
	private void InitIsNewUI() { }

	// RVA: 0x3584DBC Offset: 0x3584DBC VA: 0x3584DBC Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x3587B90 Offset: 0x3587B90 VA: 0x3587B90
	private void OnCarryStateChanged() { }

	// RVA: 0x35879E8 Offset: 0x35879E8 VA: 0x35879E8
	private void RefreshCarryStateVisibility() { }

	// RVA: 0x3587CA4 Offset: 0x3587CA4 VA: 0x3587CA4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3586C44 Offset: 0x3586C44 VA: 0x3586C44
	private void UpdateHudGrenadeDirectionValues() { }

	// RVA: 0x3586CE8 Offset: 0x3586CE8 VA: 0x3586CE8
	private void UpdateCustomGrenadeSlot() { }

	// RVA: 0x358939C Offset: 0x358939C VA: 0x358939C Slot: 61
	protected virtual void OnUpdateCustomGrenadeSlot() { }

	// RVA: 0x35893F8 Offset: 0x35893F8 VA: 0x35893F8 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x358960C Offset: 0x358960C VA: 0x358960C
	private void OnPlayerInVehicleStateChanged(GEvent evt) { }

	// RVA: 0x358982C Offset: 0x358982C VA: 0x358982C
	private void UpdateVehiclePassengerSelection(bool isVehiclePassenger) { }

	// RVA: 0x3589BE4 Offset: 0x3589BE4 VA: 0x3589BE4
	public static PBJFPNMNEIK GetSlotType(UIHudGrenadeBtnController.ButtonType t) { }

	[IDTag(0)]
	// RVA: 0x3589C68 Offset: 0x3589C68 VA: 0x3589C68
	public static UIHudGrenadeBtnController.ButtonType GetButtonType(PBJFPNMNEIK type) { }

	// RVA: 0x35899D8 Offset: 0x35899D8 VA: 0x35899D8
	private bool IsButtonTypeAllowedForVehiclePassenger(UIHudGrenadeBtnController.ButtonType buttonType) { }

	// RVA: 0x3589CE4 Offset: 0x3589CE4 VA: 0x3589CE4
	private bool TryGetCurrentHandButtonTypeForVehiclePassenger(out UIHudGrenadeBtnController.ButtonType buttonType) { }

	// RVA: 0x358A714 Offset: 0x358A714 VA: 0x358A714
	private bool IsCurrentHandButtonTypeForVehiclePassenger(UIHudGrenadeBtnController.ButtonType buttonType) { }

	// RVA: 0x358A7A4 Offset: 0x358A7A4 VA: 0x358A7A4 Slot: 62
	protected virtual void OnSideWeaponChange(int value) { }

	// RVA: 0x358A994 Offset: 0x358A994 VA: 0x358A994
	private void ChangeToSlot(PBJFPNMNEIK slot, bool force = false) { }

	// RVA: 0x358ACB4 Offset: 0x358ACB4 VA: 0x358ACB4
	public void SetGrenadeType(UIHudGrenadeBtnController.EGrenadeType type) { }

	// RVA: 0x358AD1C Offset: 0x358AD1C VA: 0x358AD1C Slot: 63
	protected virtual bool IsDoubleSlotShow() { }

	// RVA: 0x358AD84 Offset: 0x358AD84 VA: 0x358AD84
	protected void GenerateSubDatas() { }

	// RVA: 0x358B05C Offset: 0x358B05C VA: 0x358B05C
	protected void ShowSubButtons() { }

	// RVA: 0x3587BF0 Offset: 0x3587BF0 VA: 0x3587BF0
	protected void HideSubButtons() { }

	// RVA: 0x358B4E4 Offset: 0x358B4E4 VA: 0x358B4E4
	private void InternalSetSubBtnsVisible(bool isShow) { }

	// RVA: 0x358B69C Offset: 0x358B69C VA: 0x358B69C
	protected void ToggleSubBtn() { }

	// RVA: 0x358B788 Offset: 0x358B788 VA: 0x358B788 Slot: 58
	protected override void OnBtnClick() { }

	// RVA: 0x358BCDC Offset: 0x358BCDC VA: 0x358BCDC
	private bool NeedForceInstant(UIHudGrenadeBtnController.ButtonType t, bool InSwapWeaponCD) { }

	// RVA: 0x358BD5C Offset: 0x358BD5C VA: 0x358BD5C Slot: 64
	protected virtual void tryClickPinMark() { }

	// RVA: 0x358BDB8 Offset: 0x358BDB8 VA: 0x358BDB8
	private string OnBotAgentGrenadeGetRuntimeData() { }

	// RVA: 0x358BEE4 Offset: 0x358BEE4 VA: 0x358BEE4
	protected void OnArrowClick() { }

	// RVA: 0x358BFA4 Offset: 0x358BFA4 VA: 0x358BFA4
	protected void RefreshArrow() { }

	// RVA: 0x358C370 Offset: 0x358C370 VA: 0x358C370
	protected void OnNewItemOnHand(UiNewitemOnHandContext ctx) { }

	[IDTag(1)]
	// RVA: 0x3589EDC Offset: 0x3589EDC VA: 0x3589EDC
	public static void GetButtonType(MLCCIBBAOAN itemType, LGDPEFPFOBK itemOnHand, out UIHudGrenadeBtnController.ButtonType type, out bool showBtns) { }

	// RVA: 0x358C548 Offset: 0x358C548 VA: 0x358C548
	protected void ProcessNewTypeOnHand(UIHudGrenadeBtnController.ButtonType type, bool showBtns) { }

	// RVA: 0x358D148 Offset: 0x358D148 VA: 0x358D148 Slot: 65
	protected virtual bool NeedHideView(UIHudGrenadeBtnController.ButtonType tmp, UIHudGrenadeBtnController.ButtonType hand_type = 0) { }

	// RVA: 0x3586DAC Offset: 0x3586DAC VA: 0x3586DAC
	protected void RefreshButton(bool needFindNext = true) { }

	// RVA: 0x358E498 Offset: 0x358E498 VA: 0x358E498
	private void CheckAttackBtnVisibleInSpectatorView() { }

	// RVA: 0x358E8D4 Offset: 0x358E8D4 VA: 0x358E8D4
	private void OnSpectatorShowTargerPlayerHud(bool show) { }

	// RVA: 0x358E938 Offset: 0x358E938 VA: 0x358E938
	private void OnSpectatorItemChanged(UiSpectatorSomeoneItemChangedContext ctx) { }

	// RVA: 0x358E99C Offset: 0x358E99C VA: 0x358E99C Slot: 66
	protected virtual void OnShowGrenadeTutorialInForceTutorialGame() { }

	// RVA: 0x358EAE0 Offset: 0x358EAE0 VA: 0x358EAE0
	private void ChangeBtnKeyDesc(string keyDesc) { }

	// RVA: 0x358DC5C Offset: 0x358DC5C VA: 0x358DC5C
	private void RefershLoadoutItemSprite(GHOFLEDLABE.PCFNABLAMAK subtype, float chargeProcess) { }

	// RVA: 0x358D614 Offset: 0x358D614 VA: 0x358D614
	private void UpdateIconAtlas() { }

	// RVA: 0x358EC34 Offset: 0x358EC34 VA: 0x358EC34 Slot: 67
	protected virtual UIHudGrenadeBtnController.ButtonType FindNextType(UIHudGrenadeBtnController.ButtonType typeidx) { }

	// RVA: 0x358EE4C Offset: 0x358EE4C VA: 0x358EE4C
	protected void OnTelescopeCountChange(UiInvItemCountChangeContext ctx) { }

	// RVA: 0x358EEB0 Offset: 0x358EEB0 VA: 0x358EEB0
	protected void OnLandmineCountChange(UiInvItemCountChangeContext ctx) { }

	// RVA: 0x358EF4C Offset: 0x358EF4C VA: 0x358EF4C
	protected void OnJumpPadCountChange(UiInvItemCountChangeContext ctx) { }

	// RVA: 0x358EFE8 Offset: 0x358EFE8 VA: 0x358EFE8
	protected void OnHandCatapultCountChange(UiInvItemCountChangeContext ctx) { }

	// RVA: 0x358F084 Offset: 0x358F084 VA: 0x358F084
	protected void OnFireworksCountChange(UiInvItemCountChangeContext ctx) { }

	// RVA: 0x358F120 Offset: 0x358F120 VA: 0x358F120
	protected void OnPersonalShopCountChange(UiInvItemCountChangeContext ctx) { }

	// RVA: 0x358F1BC Offset: 0x358F1BC VA: 0x358F1BC
	protected void OnMapThrowerCountChange(UiInvItemCountChangeContext ctx) { }

	// RVA: 0x358F258 Offset: 0x358F258 VA: 0x358F258
	protected void OnTeamBuffSupporterCountChange(UiInvItemCountChangeContext ctx) { }

	// RVA: 0x358F2F4 Offset: 0x358F2F4 VA: 0x358F2F4
	protected void OnReinforcedAnvilCountChange(UiInvItemCountChangeContext ctx) { }

	// RVA: 0x358F390 Offset: 0x358F390 VA: 0x358F390
	protected void OnPocketRevivePointPlacerChange(UiInvItemCountChangeContext ctx) { }

	// RVA: 0x358F42C Offset: 0x358F42C VA: 0x358F42C
	protected void OnIceWallEquipmentPlacerChange(UiInvItemCountChangeContext ctx) { }

	// RVA: 0x358F4C8 Offset: 0x358F4C8 VA: 0x358F4C8
	protected void OnSupplementShopPlacerChange(UiInvItemCountChangeContext ctx) { }

	// RVA: 0x358F564 Offset: 0x358F564 VA: 0x358F564
	protected void OnPickupProbePlacerChange(UiInvItemCountChangeContext ctx) { }

	// RVA: 0x358F600 Offset: 0x358F600 VA: 0x358F600
	protected void OnMeteoriteSummonItemChange(UiInvItemCountChangeContext ctx) { }

	// RVA: 0x358F69C Offset: 0x358F69C VA: 0x358F69C
	protected void OnKongmingLanternChange(UiInvItemCountChangeContext ctx) { }

	// RVA: 0x358F738 Offset: 0x358F738 VA: 0x358F738
	protected void OnAstrolGatePlacerChange(UiInvItemCountChangeContext ctx) { }

	// RVA: 0x358F7D4 Offset: 0x358F7D4 VA: 0x358F7D4
	private float GetBanDuration(PBJFPNMNEIK slot) { }

	// RVA: 0x358F8C8 Offset: 0x358F8C8 VA: 0x358F8C8
	private float GetBanStartTime(PBJFPNMNEIK slot) { }

	// RVA: 0x358F9BC Offset: 0x358F9BC VA: 0x358F9BC
	private float GetBanTimeLeft(PBJFPNMNEIK slot, bool considerAll = true) { }

	// RVA: 0x358BBC4 Offset: 0x358BBC4 VA: 0x358BBC4
	private bool IsBanned() { }

	// RVA: 0x358FB28 Offset: 0x358FB28 VA: 0x358FB28
	protected void OnChangeDisableUseStateEnd(int value) { }

	// RVA: 0x358FC0C Offset: 0x358FC0C VA: 0x358FC0C
	protected void OnChangeDisableUseState(int value, float newBanTime) { }

	// RVA: 0x358FDF0 Offset: 0x358FDF0 VA: 0x358FDF0 Slot: 68
	protected virtual void OnBuildingCountChange(int value, int count) { }

	// RVA: 0x358FEFC Offset: 0x358FEFC VA: 0x358FEFC Slot: 69
	protected virtual void RefreshAddVfx(UIHudGrenadeBtnController.ButtonType btype) { }

	// RVA: 0x358FF60 Offset: 0x358FF60 VA: 0x358FF60
	protected void OnMiniSentryCountChange(UiInvItemCountChangeContext ctx) { }

	// RVA: 0x358FFFC Offset: 0x358FFFC VA: 0x358FFFC
	protected void OnDummyCountChange(UiInvItemCountChangeContext ctx) { }

	// RVA: 0x3590098 Offset: 0x3590098 VA: 0x3590098
	protected void OnMagneticFieldCountChange(UiInvItemCountChangeContext ctx) { }

	// RVA: 0x3590134 Offset: 0x3590134 VA: 0x3590134
	protected void OnPersonalUAVCountChange(UiInvPersonaluavCountChangeContext ctx) { }

	// RVA: 0x35901F0 Offset: 0x35901F0 VA: 0x35901F0
	protected void OnLoadoutCountChange(int value, int type) { }

	// RVA: 0x35903EC Offset: 0x35903EC VA: 0x35903EC
	protected void OnGrenadeCountChange(UiInvGrenadeCountChangeContext ctx) { }

	// RVA: 0x35906EC Offset: 0x35906EC VA: 0x35906EC
	protected void OnLoadoutChargeChange(int loadoutSubType, int value1) { }

	// RVA: 0x358C278 Offset: 0x358C278 VA: 0x358C278
	protected void ShowTutorial() { }

	[IDTag(1)]
	// RVA: 0x3586BE0 Offset: 0x3586BE0 VA: 0x3586BE0
	protected void OnDirectionChanged() { }

	[IDTag(0)]
	// RVA: 0x3588E38 Offset: 0x3588E38 VA: 0x3588E38
	protected void OnDirectionChanged(bool updateDirection) { }

	// RVA: 0x3590AA4 Offset: 0x3590AA4 VA: 0x3590AA4
	protected void OnArrowClicked(int param) { }

	// RVA: 0x3590B30 Offset: 0x3590B30 VA: 0x3590B30
	protected void OnGrenadeSlotChanged(int value) { }

	// RVA: 0x358CFB4 Offset: 0x358CFB4 VA: 0x358CFB4
	protected bool IsInSlotType(UIHudGrenadeBtnController.ButtonType type) { }

	// RVA: 0x358DB5C Offset: 0x358DB5C VA: 0x358DB5C
	private void SetChargeProcessActive(bool visible) { }

	// RVA: 0x3590DAC Offset: 0x3590DAC VA: 0x3590DAC
	private Camera get_m_Camera() { }

	// RVA: 0x3590EBC Offset: 0x3590EBC VA: 0x3590EBC Slot: 70
	protected virtual void InitRouletteAwake() { }

	// RVA: 0x35921B4 Offset: 0x35921B4 VA: 0x35921B4 Slot: 71
	protected virtual void UpdateAxisTouchingThroughArea() { }

	// RVA: 0x3592454 Offset: 0x3592454 VA: 0x3592454 Slot: 72
	protected virtual void ShowRouletteGuide() { }

	// RVA: 0x35925A0 Offset: 0x35925A0 VA: 0x35925A0
	private void OnLocalPlayerAdd() { }

	// RVA: 0x3592720 Offset: 0x3592720 VA: 0x3592720
	public void ProcessUGCAttackStatus(Player.FDPFGOFGNMI status) { }

	// RVA: 0x35928B0 Offset: 0x35928B0 VA: 0x35928B0 Slot: 73
	protected virtual bool ShouldShowSmartIceWallStyle() { }

	// RVA: 0x3592950 Offset: 0x3592950 VA: 0x3592950
	private bool IsCircleConBlocked() { }

	// RVA: 0x3592B70 Offset: 0x3592B70 VA: 0x3592B70
	protected void RefreshCircleConVisible() { }

	// RVA: 0x3592D00 Offset: 0x3592D00 VA: 0x3592D00 Slot: 74
	protected virtual void RefreshGrenadeItemList() { }

	// RVA: 0x3593484 Offset: 0x3593484 VA: 0x3593484
	private void OnItemAccountChanged(uint itemID) { }

	// RVA: 0x3593500 Offset: 0x3593500 VA: 0x3593500
	private void AddIceWallEffect() { }

	// RVA: 0x3592F18 Offset: 0x3592F18 VA: 0x3592F18
	private void ResetBooleanCache() { }

	// RVA: 0x3593688 Offset: 0x3593688 VA: 0x3593688
	private void SetFixedCircleActive(uint itemID, int itemCount, GrenadeTypeSettingData settingData, List<GameObject> circleList, int circleIndex, List<uint> itemIds, List<uint> fixedItemIds) { }

	// RVA: 0x3592FEC Offset: 0x3592FEC VA: 0x3592FEC
	private void RefreshGrenadeItem(uint itemID) { }

	// RVA: 0x35939A8 Offset: 0x35939A8 VA: 0x35939A8
	private void OnRouletteGlobalTouchEnd(int value) { }

	// RVA: 0x3593A1C Offset: 0x3593A1C VA: 0x3593A1C
	protected void UpdateDisableUseState() { }

	// RVA: 0x3588D80 Offset: 0x3588D80 VA: 0x3588D80
	private void RestoreGrenadeBtnHomePos() { }

	// RVA: 0x3593C20 Offset: 0x3593C20 VA: 0x3593C20
	protected void UpdateGrenadeRoulette() { }

	// RVA: 0x3594560 Offset: 0x3594560 VA: 0x3594560 Slot: 75
	protected virtual bool BlockIceWallButtonWhenAirVortex() { }

	// RVA: 0x3594614 Offset: 0x3594614 VA: 0x3594614
	protected void RefreshAirVortexIceWallVisibility() { }

	// RVA: 0x3594768 Offset: 0x3594768 VA: 0x3594768 Slot: 76
	protected virtual void Update() { }

	// RVA: 0x35949BC Offset: 0x35949BC VA: 0x35949BC
	private void OnObserverSwitch(ObserverSwitchContext ctx) { }

	// RVA: 0x3594AD0 Offset: 0x3594AD0 VA: 0x3594AD0
	private void OnLocalPlayerRevive() { }

	// RVA: 0x3586AC8 Offset: 0x3586AC8 VA: 0x3586AC8
	private void ShowOrHideItemCount(bool show, uint flag) { }

	// RVA: 0x358E370 Offset: 0x358E370 VA: 0x358E370
	private void RefreshInfinityIcon() { }

	// RVA: 0x3594D58 Offset: 0x3594D58 VA: 0x3594D58 Slot: 77
	protected virtual bool IsInfiniteIceWall() { }

	// RVA: 0x3594BA8 Offset: 0x3594BA8 VA: 0x3594BA8
	private bool IsUnlimitedThrowables() { }

	// RVA: 0x3594FA4 Offset: 0x3594FA4 VA: 0x3594FA4 Slot: 78
	protected virtual void RefershPlayerGrenadeBtn(Player player) { }

	// RVA: 0x35951B4 Offset: 0x35951B4 VA: 0x35951B4 Slot: 79
	protected virtual void OnObserverStatusChangeCallback(GEvent data) { }

	// RVA: 0x358D3A4 Offset: 0x358D3A4 VA: 0x358D3A4
	protected bool ObserverIsInSky() { }

	// RVA: 0x3595220 Offset: 0x3595220 VA: 0x3595220 Slot: 80
	protected virtual bool ShouldShowInfiniteRoot(bool showInfinite) { }

	// RVA: 0x35947E0 Offset: 0x35947E0 VA: 0x35947E0
	protected void UpdateInfiniteProgress() { }

	// RVA: 0x3595288 Offset: 0x3595288 VA: 0x3595288 Slot: 81
	protected virtual void OnStartInfiniteIceWall(GEvent data) { }

	// RVA: 0x35956D0 Offset: 0x35956D0 VA: 0x35956D0 Slot: 82
	protected virtual void OnEndInfiniteIceWall() { }

	// RVA: 0x35958A0 Offset: 0x35958A0 VA: 0x35958A0 Slot: 83
	protected virtual void OnAddInfiniteGlooWall() { }

	// RVA: 0x3595AC4 Offset: 0x3595AC4 VA: 0x3595AC4 Slot: 84
	protected virtual void OnAfterFlyInfiniteGlooWall() { }

	// RVA: 0x35929CC Offset: 0x35929CC VA: 0x35929CC
	protected bool CheckInfiniteIceWall() { }

	// RVA: 0x3595C8C Offset: 0x3595C8C VA: 0x3595C8C Slot: 85
	protected virtual void OnRemoveInfiniteGlooWall() { }

	// RVA: 0x358E124 Offset: 0x358E124 VA: 0x358E124
	protected void RefreshCSSingleSlotVFX() { }

	// RVA: 0x3595DE8 Offset: 0x3595DE8 VA: 0x3595DE8 Slot: 60
	public void NotifyHudConfigChanged(HudConfigItem config) { }

	// RVA: 0x358D0AC Offset: 0x358D0AC VA: 0x358D0AC
	protected void RefreshCountLabel(UIHudGrenadeBtnController.ButtonType btnType, int count) { }

	// RVA: 0x3595E64 Offset: 0x3595E64 VA: 0x3595E64 Slot: 86
	protected virtual void OnPersonalShopUpgradeBuffChange() { }

	// RVA: 0x3595ED4 Offset: 0x3595ED4 VA: 0x3595ED4
	public void .ctor() { }

	// RVA: 0x3596298 Offset: 0x3596298 VA: 0x3596298
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x359632C Offset: 0x359632C VA: 0x359632C
	private void <OnLoadoutChargeChange>b__131_0() { }

	[CompilerGenerated]
	// RVA: 0x3596358 Offset: 0x3596358 VA: 0x3596358
	private void <OnAfterFlyInfiniteGlooWall>b__199_0() { }

	// RVA: 0x35963CC Offset: 0x35963CC VA: 0x35963CC
	public bool <>iFixBaseProxy_RecyleDontDestroy() { }

	// RVA: 0x35963D4 Offset: 0x35963D4 VA: 0x35963D4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x35963DC Offset: 0x35963DC VA: 0x35963DC
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x35963E4 Offset: 0x35963E4 VA: 0x35963E4
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x35963EC Offset: 0x35963EC VA: 0x35963EC
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x35963F4 Offset: 0x35963F4 VA: 0x35963F4
	public void <>iFixBaseProxy_OnBtnClick() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ButtonType // TypeDefIndex: 21431
{

	// Fields
	public int value__; // 0x0
	public const UIHudGrenadeBtnController.ButtonType None = 0;
	public const UIHudGrenadeBtnController.ButtonType Grenade = 1;
	public const UIHudGrenadeBtnController.ButtonType CampFire = 2;
	public const UIHudGrenadeBtnController.ButtonType BuildingIceWall = 3;
	public const UIHudGrenadeBtnController.ButtonType Landmine = 4;
	public const UIHudGrenadeBtnController.ButtonType FlashBomb = 5;
	public const UIHudGrenadeBtnController.ButtonType MiniSentry = 6;
	public const UIHudGrenadeBtnController.ButtonType BuildingBrickBlock = 7;
	public const UIHudGrenadeBtnController.ButtonType WaterBall = 8;
	public const UIHudGrenadeBtnController.ButtonType PaintSprayer = 9;
	public const UIHudGrenadeBtnController.ButtonType Dummy = 10;
	public const UIHudGrenadeBtnController.ButtonType SmokeGrenade = 11;
	public const UIHudGrenadeBtnController.ButtonType Fireworks = 12;
	public const UIHudGrenadeBtnController.ButtonType BigToyGrenade = 13;
	public const UIHudGrenadeBtnController.ButtonType MagneticField = 14;
	public const UIHudGrenadeBtnController.ButtonType PersonalUAV = 15;
	public const UIHudGrenadeBtnController.ButtonType BuildingCraft = 16;
	public const UIHudGrenadeBtnController.ButtonType FrozenGrenade = 17;
	public const UIHudGrenadeBtnController.ButtonType SnowBall = 18;
	public const UIHudGrenadeBtnController.ButtonType FlameFlask = 19;
	public const UIHudGrenadeBtnController.ButtonType SmokeFlask = 20;
	public const UIHudGrenadeBtnController.ButtonType DeIceWall = 21;
	public const UIHudGrenadeBtnController.ButtonType CycloneSmoke = 22;
	public const UIHudGrenadeBtnController.ButtonType JumpPad = 23;
	public const UIHudGrenadeBtnController.ButtonType HandCatapult = 24;
	public const UIHudGrenadeBtnController.ButtonType PersonalShop = 25;
	public const UIHudGrenadeBtnController.ButtonType HealUAV = 26;
	public const UIHudGrenadeBtnController.ButtonType Vehicledrop = 27;
	public const UIHudGrenadeBtnController.ButtonType CreateLootBox = 28;
	public const UIHudGrenadeBtnController.ButtonType LoadoutAirDrop = 29;
	public const UIHudGrenadeBtnController.ButtonType LoadoutGameMission = 30;
	public const UIHudGrenadeBtnController.ButtonType MultiExplosiveGrenade = 31;
	public const UIHudGrenadeBtnController.ButtonType EMPGrenade = 32;
	public const UIHudGrenadeBtnController.ButtonType FireKunai = 33;
	public const UIHudGrenadeBtnController.ButtonType ThunderKunai = 34;
	public const UIHudGrenadeBtnController.ButtonType WindKunai = 35;
	public const UIHudGrenadeBtnController.ButtonType NBGPHiraishin = 36;
	public const UIHudGrenadeBtnController.ButtonType IceWallUAV = 37;
	public const UIHudGrenadeBtnController.ButtonType MapThrower = 38;
	public const UIHudGrenadeBtnController.ButtonType TeamBuffSupporter = 39;
	public const UIHudGrenadeBtnController.ButtonType ReinforcedAnvil = 40;
	public const UIHudGrenadeBtnController.ButtonType PocketRevivePointPlacer = 41;
	public const UIHudGrenadeBtnController.ButtonType DreamlandBoyGrenade = 42;
	public const UIHudGrenadeBtnController.ButtonType Dart = 43;
	public const UIHudGrenadeBtnController.ButtonType ForceFieldGrenade = 44;
	public const UIHudGrenadeBtnController.ButtonType AstrolGatePlacer = 45;
	public const UIHudGrenadeBtnController.ButtonType TeamGather = 46;
	public const UIHudGrenadeBtnController.ButtonType FlameGrenade = 47;
	public const UIHudGrenadeBtnController.ButtonType ScanGrenade = 48;
	public const UIHudGrenadeBtnController.ButtonType IceWallEquipmentPlacer = 49;
	public const UIHudGrenadeBtnController.ButtonType SupplementShopPlacer = 50;
	public const UIHudGrenadeBtnController.ButtonType PickupProbePlacer = 51;
	public const UIHudGrenadeBtnController.ButtonType MeteoriteSummonItem = 52;
	public const UIHudGrenadeBtnController.ButtonType KongmingLantern = 53;
	public const UIHudGrenadeBtnController.ButtonType MAX = 54;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EGrenadeType // TypeDefIndex: 21432
{

	// Fields
	public int value__; // 0x0
	public const UIHudGrenadeBtnController.EGrenadeType None = 0;
	public const UIHudGrenadeBtnController.EGrenadeType Attack = 1;
	public const UIHudGrenadeBtnController.EGrenadeType Defence = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class GrenadeButtonData // TypeDefIndex: 21433
{

	// Fields
	public UIHudGrenadeBtnController.ButtonType type; // 0x10
	public int count; // 0x14
	public int itemtype; // 0x18

	// Methods

	// RVA: 0x35963FC Offset: 0x35963FC VA: 0x35963FC
	public void .ctor(UIHudGrenadeBtnController.ButtonType t, int c, int it) { }

	// RVA: 0x359643C Offset: 0x359643C VA: 0x359643C
	public static string GetSpriteNameByButtonType(UIHudGrenadeBtnController.ButtonType buttonType) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class DisableUseState // TypeDefIndex: 21434
{

	// Fields
	public PBJFPNMNEIK Slot; // 0x10
	public float BanTime; // 0x14
	public float StartTime; // 0x18

	// Methods

	// RVA: 0x3596B0C Offset: 0x3596B0C VA: 0x3596B0C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class GrenadeRouletteEvent : GEvent // TypeDefIndex: 21435
{

	// Fields
	public int paramLen; // 0x10
	public int showType; // 0x14
	public Vector3 curDirection; // 0x18

	// Methods

	// RVA: 0x3596B14 Offset: 0x3596B14 VA: 0x3596B14
	public void Reset(int paramLen, int showType, Vector3 curDirection) { }

	// RVA: 0x3596BC8 Offset: 0x3596BC8 VA: 0x3596BC8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass72_0 // TypeDefIndex: 21436
{

	// Fields
	public Player player; // 0x10
	public PBJFPNMNEIK slot; // 0x18
	public bool force; // 0x1C
	public LGDPEFPFOBK item; // 0x20

	// Methods

	// RVA: 0x3596BD0 Offset: 0x3596BD0 VA: 0x3596BD0
	public void .ctor() { }

	// RVA: 0x3596BD8 Offset: 0x3596BD8 VA: 0x3596BD8
	internal void <ChangeToSlot>b__0(LGDPEFPFOBK equipedItem) { }
}
