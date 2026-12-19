// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudJumpController : UIHudButtonBaseController // TypeDefIndex: 21575
{

	// Fields
	private const float AirVortexGlidingPositionOffset = 55;
	private const float AirVortexGlidingScaleCompensation = 0.84090906;
	private UIHudJumpController.State m_curState; // 0xB8
	private UIHudJumpView m_View; // 0xC0
	public const uint VISIBILITY_STATE_CARRY = 134217728;
	public const uint VISIBILITY_STATE_SKILL = 268435456;
	public const uint VISIBILITY_STATE_SNOW_OWL = 268435456;
	private const string m_JumpIcon = "UI_icon_jump";
	private const string m_JumpChooseIcon = "UI_icon_jump_choose";
	private const string m_JumpShoeIcon = "UI_icon_doublejump";
	private const string m_HumanTireJumpIcon = "UI_icon_humantire";
	private const string m_ClimbIcon = "UI_icon_climb";
	private const string m_SnowSlideJumpIcon = "UI_icon_hoverboard_jump";
	private const string m_SnowSlideGrabIcon = "FF_ingame_hud_GrabBoard";
	private const string m_SnowSlideGrabChooseIcon = "FF_ingame_hud_GrabBoard_choose";
	private const string m_JSGPGhostJumpIcon = "FF_ingame_hud_JS_GP_icon_Jump";
	private bool m_Isfalling; // 0xC8
	private bool m_IsInSnowSlideRotatePlayer; // 0xC9
	private bool m_IsSnowSlideGrabbing; // 0xCA
	private bool m_IsEquipJumpShoes; // 0xCB
	private bool m_IsDoubleJumpEnergyFull; // 0xCC
	private bool m_IsUsingAirVortexGlidingPosition; // 0xCD
	private Vector3 defatultpos; // 0xD0
	private Vector3 climbpos; // 0xDC
	private VisualInstanceHolder m_SnowSlideGrabNoticeVfx; // 0xE8
	private VisualInstanceHolder m_SnowSlideGrabRotateVfx; // 0xF0

	// Methods

	// RVA: 0x368ECD4 Offset: 0x368ECD4 VA: 0x368ECD4
	public static ResourceID GetResourceID() { }

	// RVA: 0x368ED80 Offset: 0x368ED80 VA: 0x368ED80 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x368FD60 Offset: 0x368FD60 VA: 0x368FD60 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x368F828 Offset: 0x368F828 VA: 0x368F828
	private void InitIsNewUI() { }

	// RVA: 0x36902A4 Offset: 0x36902A4 VA: 0x36902A4
	private void OnLocalPlayerJSGhostChanged(int ghostKind) { }

	// RVA: 0x3690370 Offset: 0x3690370 VA: 0x3690370
	private bool IsLocalDeadJSGhost() { }

	// RVA: 0x36904C0 Offset: 0x36904C0 VA: 0x36904C0
	private void ApplyDeadJSGhostJumpStyle() { }

	// RVA: 0x3690D84 Offset: 0x3690D84 VA: 0x3690D84
	private void OnLobbySocialHudStateChanged(bool visible) { }

	// RVA: 0x3690DF8 Offset: 0x3690DF8 VA: 0x3690DF8
	private void OnSnowSlideStateChanged() { }

	// RVA: 0x3691014 Offset: 0x3691014 VA: 0x3691014
	private void OnLocalSnowSlideCanGrabChanged(bool b) { }

	// RVA: 0x369123C Offset: 0x369123C VA: 0x369123C
	private void OnLocalSnowSlideGrabRotateChanged(bool b) { }

	// RVA: 0x3690A2C Offset: 0x3690A2C VA: 0x3690A2C
	private void UpdateGrabNoticeEffect(bool show) { }

	// RVA: 0x3690BD8 Offset: 0x3690BD8 VA: 0x3690BD8
	private void UpdateGrabRotateEffect(bool show) { }

	// RVA: 0x369139C Offset: 0x369139C VA: 0x369139C
	private void OnReadyToClimb(bool is_ready) { }

	[IDTag(1)]
	// RVA: 0x3690FAC Offset: 0x3690FAC VA: 0x3690FAC
	private void RefreshIconState(UIHudJumpController.State state) { }

	[IDTag(0)]
	// RVA: 0x3691590 Offset: 0x3691590 VA: 0x3691590
	private void RefreshIconState(UIHudJumpController.State state, bool allowFoldWingOverride) { }

	// RVA: 0x36909B0 Offset: 0x36909B0 VA: 0x36909B0
	private void ResetIconPos() { }

	// RVA: 0x3691D3C Offset: 0x3691D3C VA: 0x3691D3C
	private void OnReadyToGlide(int data) { }

	// RVA: 0x36923C8 Offset: 0x36923C8 VA: 0x36923C8
	private void OnEquipJumpShoes(bool flag) { }

	// RVA: 0x3692438 Offset: 0x3692438 VA: 0x3692438
	private void OnUnEquipJumpShoes(bool flag) { }

	// RVA: 0x36924A4 Offset: 0x36924A4 VA: 0x36924A4
	private void OnEnergyChange(int cur_energy, float max_energy) { }

	// RVA: 0x3692564 Offset: 0x3692564 VA: 0x3692564
	private void OnHumanTireJumpStateChange(bool enable) { }

	// RVA: 0x3692714 Offset: 0x3692714 VA: 0x3692714 Slot: 59
	protected override string GetMappingName() { }

	// RVA: 0x369279C Offset: 0x369279C VA: 0x369279C
	private void Update() { }

	// RVA: 0x3692B38 Offset: 0x3692B38 VA: 0x3692B38
	private void OnCarryStateChanged() { }

	// RVA: 0x369290C Offset: 0x369290C VA: 0x369290C
	private void SetHightlight(bool flag) { }

	// RVA: 0x36921E0 Offset: 0x36921E0 VA: 0x36921E0
	private void ApplyJumpVisual() { }

	// RVA: 0x36929B0 Offset: 0x36929B0 VA: 0x36929B0
	private void CheckSnowSlideRotateState(Player player) { }

	// RVA: 0x36906F4 Offset: 0x36906F4 VA: 0x36906F4
	private void SetBtnSpriteView(string spriteName, bool isHighlight) { }

	// RVA: 0x3692D70 Offset: 0x3692D70 VA: 0x3692D70
	private void OnLocalPlayerAdd() { }

	// RVA: 0x3692E24 Offset: 0x3692E24 VA: 0x3692E24
	private void RefreshSnowOwlVisibility() { }

	// RVA: 0x3692F60 Offset: 0x3692F60 VA: 0x3692F60
	public void ProcessUGCJumpStatus(Player.FDPFGOFGNMI status) { }

	// RVA: 0x3693004 Offset: 0x3693004 VA: 0x3693004
	private void OnHudSwimmingSurfVisibilityChanged(bool showSwimmingSurf) { }

	// RVA: 0x3693074 Offset: 0x3693074 VA: 0x3693074 Slot: 56
	protected override void OnBtnDown() { }

	// RVA: 0x3693230 Offset: 0x3693230 VA: 0x3693230 Slot: 57
	protected override void OnBtnUp() { }

	// RVA: 0x3693294 Offset: 0x3693294 VA: 0x3693294 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x3693370 Offset: 0x3693370 VA: 0x3693370
	private void OnVerticalCameraModeChanged(bool isVertical) { }

	// RVA: 0x368F960 Offset: 0x368F960 VA: 0x368F960
	private void RefreshAirVortexGlidingPosition() { }

	// RVA: 0x36934C8 Offset: 0x36934C8 VA: 0x36934C8
	private void OnShowGetOffSlideGuide() { }

	// RVA: 0x36935B4 Offset: 0x36935B4 VA: 0x36935B4
	private void OnCloseGetOffSlideGuide() { }

	// RVA: 0x369364C Offset: 0x369364C VA: 0x369364C
	private void OnPlayerGetOnVehicle(PlayerGetOnVehicleContext ctx) { }

	// RVA: 0x3693830 Offset: 0x3693830 VA: 0x3693830
	private void OnPlayerGetOffVehicle(PlayerGetOffVehicleContext ctx) { }

	// RVA: 0x3692C70 Offset: 0x3692C70 VA: 0x3692C70
	private string ResolveJumpSpriteName(bool isHighlight) { }

	// RVA: 0x36920E0 Offset: 0x36920E0 VA: 0x36920E0
	private bool IsJumpFamilySprite(string spriteName) { }

	// RVA: 0x3693978 Offset: 0x3693978 VA: 0x3693978
	private void OnJumpBtnSkillFlagChanged(bool flag) { }

	// RVA: 0x36939EC Offset: 0x36939EC VA: 0x36939EC
	public void .ctor() { }

	// RVA: 0x3693A04 Offset: 0x3693A04 VA: 0x3693A04
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3693A0C Offset: 0x3693A0C VA: 0x3693A0C
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x3693A14 Offset: 0x3693A14 VA: 0x3693A14
	public void <>iFixBaseProxy_OnBtnDown() { }

	// RVA: 0x3693A1C Offset: 0x3693A1C VA: 0x3693A1C
	public void <>iFixBaseProxy_OnBtnUp() { }

	// RVA: 0x3693A24 Offset: 0x3693A24 VA: 0x3693A24
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum State // TypeDefIndex: 21574
{

	// Fields
	public int value__; // 0x0
	public const UIHudJumpController.State Jump = 0;
	public const UIHudJumpController.State Climb = 1;
	public const UIHudJumpController.State SnowSlide = 2;
	public const UIHudJumpController.State MountableAnimal = 3;
}
