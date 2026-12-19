// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIOBPlayerNamePlateBaseController : UIBaseController // TypeDefIndex: 22899
{

	// Fields
	protected Dictionary<int, OBPlayerState_Base> m_OBStateCache; // 0xB0
	protected UIOBPlayerNamePlateView m_View; // 0xB8
	protected UIOBPlayerNamePlateCSView m_CSView; // 0xC0
	protected OBPlayerState_Base m_CurState; // 0xC8
	protected PlayerData m_PlayerData; // 0xD0
	protected bool m_EnableGoto; // 0xD8
	protected UIMapUtil.MapOffsetContext m_MapOffsetContext; // 0xE0
	protected uint m_FiringRayDelayCall; // 0xE8
	protected const int MAXDEPTH = 500;
	private uint m_HurtDelayCallID; // 0xEC
	protected UIWidget Widget; // 0xF0
	protected Transform ArrowContainer; // 0xF8
	protected UISprite playerArrowPeek; // 0x100
	protected UISprite SelectedDirection; // 0x108
	protected UISprite PlayerArrow; // 0x110
	protected UISprite FireIcon; // 0x118
	protected UISprite OutLight; // 0x120
	protected GameObject IndexLabelRot; // 0x128
	protected UISprite KnockDownIcon; // 0x130
	protected UISprite DeadIcon; // 0x138
	protected UISprite HurtWave; // 0x140
	protected UILabel IndexLabel; // 0x148
	protected UISprite HurtIcon; // 0x150
	protected UIWidget KokGo; // 0x158
	protected UIWidget TeamIconGo; // 0x160
	protected UIEffectSprite TeamIcon; // 0x168
	protected UISprite TeamFakeIcon; // 0x170
	protected GameObject NamePlateRot; // 0x178
	protected UISprite NamePlateBG; // 0x180
	protected UILabel NameLabel; // 0x188
	protected UISprite FiringRay; // 0x190
	protected UIButton GotoBtn; // 0x198
	protected UISprite PlayerSkillIcon; // 0x1A0
	protected UISprite Hunt; // 0x1A8
	protected string m_default_skill_icon_name; // 0x1B0
	protected Color m_CSLeftTeamColor; // 0x1B8
	protected Color m_CSRightTeamColor; // 0x1C8
	protected const string DEFAULT_HUNT_ICON_NAME = "FF_UI_PC_Icon_Hunt";
	protected const string DEFAULT_DEFEND_ICON_NAME = "FF_UI_PC_Icon_Guard";
	protected uint m_MissionID; // 0x1D8

	// Methods

	// RVA: 0x3D14998 Offset: 0x3D14998 VA: 0x3D14998
	public void SetMapOffsetContext(UIMapUtil.MapOffsetContext ctx) { }

	// RVA: 0x3D14A08 Offset: 0x3D14A08 VA: 0x3D14A08
	public EOBPlayerStateType CurrentStateType() { }

	// RVA: 0x3D14A90 Offset: 0x3D14A90 VA: 0x3D14A90 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3D14AFC Offset: 0x3D14AFC VA: 0x3D14AFC Slot: 56
	protected virtual void OnLoadView() { }

	// RVA: 0x3D152E0 Offset: 0x3D152E0 VA: 0x3D152E0
	public void InitDepth(int name_plate_depth) { }

	// RVA: 0x3D15360 Offset: 0x3D15360 VA: 0x3D15360 Slot: 57
	protected virtual void SetDepth(int name_plate_depth) { }

	// RVA: 0x3D151DC Offset: 0x3D151DC VA: 0x3D151DC
	public void SetShopNearbyAlpha(float alpha) { }

	// RVA: 0x3D15A88 Offset: 0x3D15A88 VA: 0x3D15A88
	public void BindPlayerData(PlayerData data, bool EnableGoto) { }

	// RVA: 0x3D160CC Offset: 0x3D160CC VA: 0x3D160CC Slot: 58
	public virtual void UpdatePlayerInfo(bool needName = true) { }

	// RVA: 0x3D16130 Offset: 0x3D16130 VA: 0x3D16130
	public void PlayHurtEffect() { }

	// RVA: 0x3D16304 Offset: 0x3D16304 VA: 0x3D16304
	public void FireEffectVisibleChange(bool isVisible) { }

	// RVA: 0x3D16404 Offset: 0x3D16404 VA: 0x3D16404
	public void DrawFiringRay(float scale) { }

	// RVA: 0x3D16798 Offset: 0x3D16798 VA: 0x3D16798
	public void SwithPlayerState(EOBPlayerStateType next_state_type) { }

	// RVA: 0x3D16978 Offset: 0x3D16978 VA: 0x3D16978 Slot: 59
	public virtual void UpdatePlayerRotation() { }

	// RVA: 0x3D169D4 Offset: 0x3D169D4 VA: 0x3D169D4
	public void UpdateNamePlateRotaion(float angle) { }

	// RVA: 0x3D16B98 Offset: 0x3D16B98 VA: 0x3D16B98
	public void UpdatePlayerPosition() { }

	// RVA: 0x3D16D1C Offset: 0x3D16D1C VA: 0x3D16D1C
	public void ToggleNameplateName(bool visible) { }

	// RVA: 0x3D16E10 Offset: 0x3D16E10 VA: 0x3D16E10
	protected void OnGotoBtnClcik() { }

	// RVA: 0x3D16F18 Offset: 0x3D16F18 VA: 0x3D16F18 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3D17104 Offset: 0x3D17104 VA: 0x3D17104
	protected void OnToggleShowTeamIcon(bool showTeamIcon) { }

	// RVA: 0x3D17170 Offset: 0x3D17170 VA: 0x3D17170
	protected void OnShowKok(byte teamId) { }

	// RVA: 0x3D15E24 Offset: 0x3D15E24 VA: 0x3D15E24
	protected void ShowTeamIcon(bool show) { }

	// RVA: 0x3D172C0 Offset: 0x3D172C0 VA: 0x3D172C0
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3D173E0 Offset: 0x3D173E0 VA: 0x3D173E0
	private void <PlayHurtEffect>b__49_0() { }

	[CompilerGenerated]
	// RVA: 0x3D174A8 Offset: 0x3D174A8 VA: 0x3D174A8
	private void <DrawFiringRay>b__51_0() { }

	// RVA: 0x3D174EC Offset: 0x3D174EC VA: 0x3D174EC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3D174F4 Offset: 0x3D174F4 VA: 0x3D174F4
	public void <>iFixBaseProxy_OnUIDestory() { }
}
