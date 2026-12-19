// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudGrenadeDefenceBtnController : UIHudGrenadeBtnController // TypeDefIndex: 21440
{

	// Fields
	private bool m_EnableSmartIceWall; // 0x228
	private bool m_OnSlide; // 0x229
	private bool m_IsButtonDrag; // 0x22A
	private float m_PressTime; // 0x22C
	private Camera m_Camera; // 0x230
	private Vector3 m_SmartIceWallIconOriginalPos; // 0x238
	private Vector3 m_SmartIceWallStartPos; // 0x244
	private Vector3 m_SmartIceWallPressPos; // 0x250
	private float m_BGRangeRadius; // 0x25C
	private float m_Multiscale; // 0x260
	private string m_StrButtonAction; // 0x268
	private bool m_GlobalTouchEnd; // 0x270
	private float m_iceWallFillNeedTime; // 0x274
	private bool m_IsPressed; // 0x278
	private string m_EventLogMessage; // 0x280
	private bool m_AlwaysShow; // 0x288
	private uint m_DiwaliIcewallEffectHolder; // 0x28C
	private uint m_HideBeaconReadyDelayCallID; // 0x290
	private Dictionary<ResourceID, uint> m_IceWallBtnEffectMap; // 0x298

	// Properties
	private bool IsButtonDrag { set; }

	// Methods

	// RVA: 0x3597C98 Offset: 0x3597C98 VA: 0x3597C98
	public static ResourceID GetResourceID() { }

	// RVA: 0x3597D44 Offset: 0x3597D44 VA: 0x3597D44 Slot: 12
	public override bool RecyleDontDestroy() { }

	// RVA: 0x3597DA4 Offset: 0x3597DA4 VA: 0x3597DA4
	public static bool DontDestroy() { }

	// RVA: 0x3597DF0 Offset: 0x3597DF0 VA: 0x3597DF0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3597E54 Offset: 0x3597E54 VA: 0x3597E54 Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x359877C Offset: 0x359877C VA: 0x359877C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3598F48 Offset: 0x3598F48 VA: 0x3598F48 Slot: 70
	protected override void InitRouletteAwake() { }

	// RVA: 0x3598694 Offset: 0x3598694 VA: 0x3598694
	private void OnIceWallMakerActivate() { }

	// RVA: 0x359906C Offset: 0x359906C VA: 0x359906C Slot: 74
	protected override void RefreshGrenadeItemList() { }

	// RVA: 0x35990C8 Offset: 0x35990C8 VA: 0x35990C8 Slot: 72
	protected override void ShowRouletteGuide() { }

	// RVA: 0x3599124 Offset: 0x3599124 VA: 0x3599124 Slot: 62
	protected override void OnSideWeaponChange(int value) { }

	// RVA: 0x3599188 Offset: 0x3599188 VA: 0x3599188 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x3599528 Offset: 0x3599528 VA: 0x3599528
	private void OnCancelUseBuindingGun() { }

	// RVA: 0x359958C Offset: 0x359958C VA: 0x359958C
	private void OnInGameSettingOpen() { }

	// RVA: 0x35995F0 Offset: 0x35995F0 VA: 0x35995F0
	private void OnSmartIceWallSettingShowChange() { }

	// RVA: 0x3599660 Offset: 0x3599660 VA: 0x3599660
	private void OnLocalPlayerSlideStatusChange(bool onSlide) { }

	// RVA: 0x359978C Offset: 0x359978C VA: 0x359978C
	private void OnSmartIceWallSettingChange() { }

	// RVA: 0x35985DC Offset: 0x35985DC VA: 0x35985DC
	private void UpdateSmartIceWallEnable() { }

	// RVA: 0x3598524 Offset: 0x3598524 VA: 0x3598524
	private void UpdateSmartIceWallShow() { }

	// RVA: 0x35997F8 Offset: 0x35997F8 VA: 0x35997F8 Slot: 61
	protected override void OnUpdateCustomGrenadeSlot() { }

	// RVA: 0x3599868 Offset: 0x3599868 VA: 0x3599868 Slot: 73
	protected override bool ShouldShowSmartIceWallStyle() { }

	// RVA: 0x3598BF8 Offset: 0x3598BF8 VA: 0x3598BF8
	private void SwitchStyle(bool enableSmartIceWall) { }

	// RVA: 0x35998E8 Offset: 0x35998E8 VA: 0x35998E8 Slot: 67
	protected override UIHudGrenadeBtnController.ButtonType FindNextType(UIHudGrenadeBtnController.ButtonType typeidx) { }

	// RVA: 0x35999A0 Offset: 0x35999A0 VA: 0x35999A0 Slot: 65
	protected override bool NeedHideView(UIHudGrenadeBtnController.ButtonType tmp, UIHudGrenadeBtnController.ButtonType hand_type = 0) { }

	// RVA: 0x3599C04 Offset: 0x3599C04 VA: 0x3599C04 Slot: 69
	protected override void RefreshAddVfx(UIHudGrenadeBtnController.ButtonType btype) { }

	// RVA: 0x3599DD4 Offset: 0x3599DD4 VA: 0x3599DD4
	protected void OnGotGlooAirdropAward(uint num) { }

	// RVA: 0x3599F70 Offset: 0x3599F70 VA: 0x3599F70
	private void OnIceWallMakerProcessChange(int value) { }

	// RVA: 0x359A004 Offset: 0x359A004 VA: 0x359A004 Slot: 68
	protected override void OnBuildingCountChange(int value, int count) { }

	// RVA: 0x359A164 Offset: 0x359A164 VA: 0x359A164
	private void OnShowIceWallTutorialInForceTutorialGame(uint id) { }

	// RVA: 0x359A264 Offset: 0x359A264 VA: 0x359A264 Slot: 78
	protected override void RefershPlayerGrenadeBtn(Player player) { }

	// RVA: 0x359A398 Offset: 0x359A398 VA: 0x359A398 Slot: 63
	protected override bool IsDoubleSlotShow() { }

	// RVA: 0x3599344 Offset: 0x3599344 VA: 0x3599344
	public void ProcessChange(int process) { }

	// RVA: 0x359A45C Offset: 0x359A45C VA: 0x359A45C Slot: 57
	protected override void OnBtnUp() { }

	// RVA: 0x359A57C Offset: 0x359A57C VA: 0x359A57C Slot: 75
	protected override bool BlockIceWallButtonWhenAirVortex() { }

	// RVA: 0x359A5DC Offset: 0x359A5DC VA: 0x359A5DC Slot: 56
	protected override void OnBtnDown() { }

	// RVA: 0x359A9F8 Offset: 0x359A9F8 VA: 0x359A9F8 Slot: 58
	protected override void OnBtnClick() { }

	// RVA: 0x359AF08 Offset: 0x359AF08 VA: 0x359AF08 Slot: 71
	protected override void UpdateAxisTouchingThroughArea() { }

	// RVA: 0x359B184 Offset: 0x359B184 VA: 0x359B184 Slot: 76
	protected override void Update() { }

	// RVA: 0x359B754 Offset: 0x359B754 VA: 0x359B754
	private bool CheckPressDrag() { }

	// RVA: 0x359BC1C Offset: 0x359BC1C VA: 0x359BC1C
	private bool CheckMoveDrag() { }

	// RVA: 0x3598A50 Offset: 0x3598A50 VA: 0x3598A50
	private void set_IsButtonDrag(bool value) { }

	// RVA: 0x359B840 Offset: 0x359B840 VA: 0x359B840
	private bool IsDragEnd(bool isDragMove) { }

	// RVA: 0x359A85C Offset: 0x359A85C VA: 0x359A85C
	private bool WeaponOnHandIsIceWall() { }

	// RVA: 0x359BECC Offset: 0x359BECC VA: 0x359BECC Slot: 59
	protected override string GetMappingName() { }

	// RVA: 0x359BF2C Offset: 0x359BF2C VA: 0x359BF2C
	private void OnPinBtnGrenadeMark() { }

	// RVA: 0x359C25C Offset: 0x359C25C VA: 0x359C25C Slot: 64
	protected override void tryClickPinMark() { }

	// RVA: 0x359C504 Offset: 0x359C504 VA: 0x359C504 Slot: 66
	protected override void OnShowGrenadeTutorialInForceTutorialGame() { }

	// RVA: 0x359C560 Offset: 0x359C560 VA: 0x359C560 Slot: 80
	protected override bool ShouldShowInfiniteRoot(bool showInfinite) { }

	// RVA: 0x359C6DC Offset: 0x359C6DC VA: 0x359C6DC Slot: 81
	protected override void OnStartInfiniteIceWall(GEvent data) { }

	// RVA: 0x359C8C8 Offset: 0x359C8C8 VA: 0x359C8C8 Slot: 82
	protected override void OnEndInfiniteIceWall() { }

	// RVA: 0x359CA0C Offset: 0x359CA0C VA: 0x359CA0C Slot: 83
	protected override void OnAddInfiniteGlooWall() { }

	// RVA: 0x359CB20 Offset: 0x359CB20 VA: 0x359CB20 Slot: 77
	protected override bool IsInfiniteIceWall() { }

	// RVA: 0x359AD90 Offset: 0x359AD90 VA: 0x359AD90
	private void TryStartInfiniteIceWall() { }

	// RVA: 0x359CD40 Offset: 0x359CD40 VA: 0x359CD40
	protected void OnShowIceWallBtnEffect(GEvent gEvent) { }

	// RVA: 0x359D000 Offset: 0x359D000 VA: 0x359D000
	protected void OnShowIceWallBtnEffectOneShot(GEvent gEvent) { }

	// RVA: 0x3598CE8 Offset: 0x3598CE8 VA: 0x3598CE8
	protected void RecyleAllIceWallBtnEffectMap() { }

	// RVA: 0x359D1B8 Offset: 0x359D1B8 VA: 0x359D1B8
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x359D2CC Offset: 0x359D2CC VA: 0x359D2CC
	private void <RefreshAddVfx>b__42_0() { }

	[CompilerGenerated]
	// RVA: 0x359D2F8 Offset: 0x359D2F8 VA: 0x359D2F8
	private void <OnGotGlooAirdropAward>b__43_0() { }

	// RVA: 0x359D36C Offset: 0x359D36C VA: 0x359D36C
	public bool <>iFixBaseProxy_RecyleDontDestroy() { }

	// RVA: 0x359D374 Offset: 0x359D374 VA: 0x359D374
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x359D37C Offset: 0x359D37C VA: 0x359D37C
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x359D384 Offset: 0x359D384 VA: 0x359D384
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x359D38C Offset: 0x359D38C VA: 0x359D38C
	public void <>iFixBaseProxy_InitRouletteAwake() { }

	// RVA: 0x359D394 Offset: 0x359D394 VA: 0x359D394
	public void <>iFixBaseProxy_RefreshGrenadeItemList() { }

	// RVA: 0x359D39C Offset: 0x359D39C VA: 0x359D39C
	public void <>iFixBaseProxy_ShowRouletteGuide() { }

	// RVA: 0x359D3A4 Offset: 0x359D3A4 VA: 0x359D3A4
	public void <>iFixBaseProxy_OnSideWeaponChange(int P0) { }

	// RVA: 0x359D3AC Offset: 0x359D3AC VA: 0x359D3AC
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x359D3B4 Offset: 0x359D3B4 VA: 0x359D3B4
	public void <>iFixBaseProxy_OnUpdateCustomGrenadeSlot() { }

	// RVA: 0x359D3BC Offset: 0x359D3BC VA: 0x359D3BC
	public bool <>iFixBaseProxy_ShouldShowSmartIceWallStyle() { }

	// RVA: 0x359D3C4 Offset: 0x359D3C4 VA: 0x359D3C4
	public UIHudGrenadeBtnController.ButtonType <>iFixBaseProxy_FindNextType(UIHudGrenadeBtnController.ButtonType P0) { }

	// RVA: 0x359D3CC Offset: 0x359D3CC VA: 0x359D3CC
	public bool <>iFixBaseProxy_NeedHideView(UIHudGrenadeBtnController.ButtonType P0, UIHudGrenadeBtnController.ButtonType P1) { }

	// RVA: 0x359D3D4 Offset: 0x359D3D4 VA: 0x359D3D4
	public void <>iFixBaseProxy_RefreshAddVfx(UIHudGrenadeBtnController.ButtonType P0) { }

	// RVA: 0x359D3DC Offset: 0x359D3DC VA: 0x359D3DC
	public void <>iFixBaseProxy_OnBuildingCountChange(int P0, int P1) { }

	// RVA: 0x359D3E4 Offset: 0x359D3E4 VA: 0x359D3E4
	public void <>iFixBaseProxy_RefershPlayerGrenadeBtn(Player P0) { }

	// RVA: 0x359D3EC Offset: 0x359D3EC VA: 0x359D3EC
	public bool <>iFixBaseProxy_IsDoubleSlotShow() { }

	// RVA: 0x359D3F4 Offset: 0x359D3F4 VA: 0x359D3F4
	public void <>iFixBaseProxy_OnBtnUp() { }

	// RVA: 0x359D3FC Offset: 0x359D3FC VA: 0x359D3FC
	public bool <>iFixBaseProxy_BlockIceWallButtonWhenAirVortex() { }

	// RVA: 0x359D404 Offset: 0x359D404 VA: 0x359D404
	public void <>iFixBaseProxy_OnBtnDown() { }

	// RVA: 0x359D40C Offset: 0x359D40C VA: 0x359D40C
	public void <>iFixBaseProxy_OnBtnClick() { }

	// RVA: 0x359D414 Offset: 0x359D414 VA: 0x359D414
	public void <>iFixBaseProxy_UpdateAxisTouchingThroughArea() { }

	// RVA: 0x359D41C Offset: 0x359D41C VA: 0x359D41C
	public void <>iFixBaseProxy_Update() { }

	// RVA: 0x359D424 Offset: 0x359D424 VA: 0x359D424
	public string <>iFixBaseProxy_GetMappingName() { }

	// RVA: 0x359D42C Offset: 0x359D42C VA: 0x359D42C
	public void <>iFixBaseProxy_tryClickPinMark() { }

	// RVA: 0x359D434 Offset: 0x359D434 VA: 0x359D434
	public void <>iFixBaseProxy_OnShowGrenadeTutorialInForceTutorialGame() { }

	// RVA: 0x359D43C Offset: 0x359D43C VA: 0x359D43C
	public bool <>iFixBaseProxy_ShouldShowInfiniteRoot(bool P0) { }

	// RVA: 0x359D444 Offset: 0x359D444 VA: 0x359D444
	public void <>iFixBaseProxy_OnStartInfiniteIceWall(GEvent P0) { }

	// RVA: 0x359D44C Offset: 0x359D44C VA: 0x359D44C
	public void <>iFixBaseProxy_OnEndInfiniteIceWall() { }

	// RVA: 0x359D454 Offset: 0x359D454 VA: 0x359D454
	public void <>iFixBaseProxy_OnAddInfiniteGlooWall() { }

	// RVA: 0x359D45C Offset: 0x359D45C VA: 0x359D45C
	public bool <>iFixBaseProxy_IsInfiniteIceWall() { }
}
