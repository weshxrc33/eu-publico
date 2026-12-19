// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudLockAirDropPosMarkController : UIHudNameBaseController // TypeDefIndex: 21622
{

	// Fields
	private UIHudLockAirDropPosMarkView m_View; // 0x108
	private LockAirDropIcon m_Icon; // 0x110
	private uint m_PointId; // 0x118
	private int m_PointMarkShowDis; // 0x11C
	private bool m_NeedUpdatePosition; // 0x120
	private uint m_MaxProcess; // 0x124
	private string m_SpriteName; // 0x128
	private CEPHHKLOMAI m_LastPhase; // 0x130
	private uint m_DelayCallID; // 0x134
	private uint m_CloseDelayCallID; // 0x138
	private UIHudCSTeamGoalBtnController m_CSTeamGoalBtnCtrl; // 0x140
	private VisualInstanceHolder m_AbilityPosMarkUIFX; // 0x148
	private VisualInstanceHolder m_TechAirdropSpecialBgVfx; // 0x150
	private TechAirdropSpecialBg m_TechAirdropSpecialBgComponent; // 0x158
	private bool m_ShowItemIcon; // 0x160
	private bool m_ShowTechAirdropSpecialBg; // 0x161
	private Vector3 m_PointPos; // 0x164
	private Vector3 m_DistancePos; // 0x170
	private GKECLCBKHEJ m_Type; // 0x17C
	private uint m_ExtraId; // 0x180
	private uint m_SubType; // 0x184
	private BaseLevelObject m_BindLvlObject; // 0x188
	private string m_BaseProcessSprite; // 0x190
	private Color m_BaseProcessColor; // 0x198

	// Properties
	public Vector3 PointPos { get; }
	public GKECLCBKHEJ PointType { get; }
	public uint ExtraCombineId { get; }

	// Methods

	// RVA: 0x36CC2C0 Offset: 0x36CC2C0 VA: 0x36CC2C0
	public Vector3 get_PointPos() { }

	// RVA: 0x36CC3AC Offset: 0x36CC3AC VA: 0x36CC3AC
	public GKECLCBKHEJ get_PointType() { }

	// RVA: 0x36CC404 Offset: 0x36CC404 VA: 0x36CC404
	public uint get_ExtraCombineId() { }

	// RVA: 0x36CC464 Offset: 0x36CC464 VA: 0x36CC464
	public static ResourceID GetResourceID() { }

	// RVA: 0x36CC510 Offset: 0x36CC510 VA: 0x36CC510 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x36CC8F0 Offset: 0x36CC8F0 VA: 0x36CC8F0
	public void OnPinMark() { }

	// RVA: 0x36CCD4C Offset: 0x36CCD4C VA: 0x36CCD4C
	private void OnNewPhaseStarted(UiHudStartnewphaseContext ctx) { }

	// RVA: 0x36CD01C Offset: 0x36CD01C VA: 0x36CD01C
	private void SetDefaultDistanceShow() { }

	// RVA: 0x36CCF68 Offset: 0x36CCF68 VA: 0x36CCF68
	private void CancelDelay() { }

	// RVA: 0x36CD234 Offset: 0x36CD234 VA: 0x36CD234
	public void SetDistanceShow(int dis) { }

	// RVA: 0x36CD294 Offset: 0x36CD294 VA: 0x36CD294 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x36CD640 Offset: 0x36CD640 VA: 0x36CD640 Slot: 56
	protected override Vector3 TargetPosition() { }

	// RVA: 0x36CD700 Offset: 0x36CD700 VA: 0x36CD700 Slot: 58
	protected override bool NeedKeepInScreen() { }

	// RVA: 0x36CD760 Offset: 0x36CD760 VA: 0x36CD760 Slot: 73
	protected override Vector2 GetWidgetBound() { }

	// RVA: 0x36CD800 Offset: 0x36CD800 VA: 0x36CD800 Slot: 60
	protected override bool NeedShowDistance() { }

	// RVA: 0x36CD860 Offset: 0x36CD860 VA: 0x36CD860 Slot: 59
	protected override bool NeedUpdatePosition() { }

	// RVA: 0x36CD8C0 Offset: 0x36CD8C0 VA: 0x36CD8C0
	public void BindLvlObject(BaseLevelObject obj) { }

	// RVA: 0x36CD928 Offset: 0x36CD928 VA: 0x36CD928
	private void Update() { }

	// RVA: 0x36CDA10 Offset: 0x36CDA10 VA: 0x36CDA10
	public void BindTarget(uint id, Vector3 target, uint param, GKECLCBKHEJ type, bool showPos, string spriteName = "", uint extraId = 0, uint subType = 0, bool isVariant = false, bool isRewardItemIcon = false) { }

	// RVA: 0x36CE760 Offset: 0x36CE760 VA: 0x36CE760
	public void SwitchToSpecialStateBg(UIHudLockAirDropPosMarkController.ESpecialType specialType) { }

	// RVA: 0x36CECA4 Offset: 0x36CECA4 VA: 0x36CECA4
	private void OnEnable() { }

	// RVA: 0x36CEAE4 Offset: 0x36CEAE4 VA: 0x36CEAE4
	private void RefreshTechAirdropSpecialBgVfx() { }

	// RVA: 0x36CED04 Offset: 0x36CED04 VA: 0x36CED04
	private void OnTechAirdropSpecialBgLoaded(GameObject instance) { }

	// RVA: 0x36CE088 Offset: 0x36CE088 VA: 0x36CE088
	private void RefreshTechAirdropSpecialBgSprite() { }

	// RVA: 0x36CE298 Offset: 0x36CE298 VA: 0x36CE298
	private void RefreshTechAirdropSpecialBgVisibility() { }

	// RVA: 0x36CD5B4 Offset: 0x36CD5B4 VA: 0x36CD5B4
	private void ReleaseTechAirdropSpecialBgVfx() { }

	// RVA: 0x36CEE1C Offset: 0x36CEE1C VA: 0x36CEE1C
	public void RefreshAbilityPosMarkVfx(uint triggerID) { }

	// RVA: 0x36CD538 Offset: 0x36CD538 VA: 0x36CD538
	private void ReleaseAbilityPosMarkVfx() { }

	// RVA: 0x36CF15C Offset: 0x36CF15C VA: 0x36CF15C
	public void DelayClose(float time) { }

	// RVA: 0x36CF2B8 Offset: 0x36CF2B8 VA: 0x36CF2B8
	private void RemoveFromScene() { }

	// RVA: 0x36CF374 Offset: 0x36CF374 VA: 0x36CF374
	public void Reset() { }

	// RVA: 0x36CF614 Offset: 0x36CF614 VA: 0x36CF614
	public void SetState(InteractiveState state) { }

	// RVA: 0x36CF858 Offset: 0x36CF858 VA: 0x36CF858 Slot: 62
	protected override void OnDistanceChanged(float distance) { }

	// RVA: 0x36CF944 Offset: 0x36CF944 VA: 0x36CF944
	private void OnEnterInteract(GEvent param) { }

	// RVA: 0x36CFA84 Offset: 0x36CFA84 VA: 0x36CFA84
	public void SetTime(int time) { }

	// RVA: 0x36CE220 Offset: 0x36CE220 VA: 0x36CE220
	public void SetStep(int step) { }

	// RVA: 0x36CFAFC Offset: 0x36CFAFC VA: 0x36CFAFC Slot: 61
	protected override bool NeedOptDistanceUpdate() { }

	// RVA: 0x36CFB5C Offset: 0x36CFB5C VA: 0x36CFB5C Slot: 72
	protected override void OnDistanceLabelChanged() { }

	// RVA: 0x36CD430 Offset: 0x36CD430 VA: 0x36CD430
	private void CloseTeamGoalBtnCtrl() { }

	// RVA: 0x36CE464 Offset: 0x36CE464 VA: 0x36CE464
	private void ResetTeamGoalBtnCtrl() { }

	// RVA: 0x36CE578 Offset: 0x36CE578 VA: 0x36CE578
	private void BindTeamGoalTarget(uint id, string hintTxt, GKECLCBKHEJ type, uint subType) { }

	// RVA: 0x36CFBD8 Offset: 0x36CFBD8 VA: 0x36CFBD8
	public void TryRefreshTeamGoalSelectItemView(uint id, int playerIndex, bool show, bool showSelectUIFX = false) { }

	// RVA: 0x36CFD2C Offset: 0x36CFD2C VA: 0x36CFD2C
	public float GetPositionXAxis() { }

	// RVA: 0x36CF540 Offset: 0x36CF540 VA: 0x36CF540
	private void ResetStyle() { }

	// RVA: 0x36CFDA0 Offset: 0x36CFDA0 VA: 0x36CFDA0
	public void ChangeStyle(string processSpr, Color processCol) { }

	// RVA: 0x36D0010 Offset: 0x36D0010 VA: 0x36D0010
	private void ChangeSprite(string spriteName, UISprite sprite, UIAtlas atlas) { }

	// RVA: 0x36D0128 Offset: 0x36D0128 VA: 0x36D0128
	public void .ctor() { }

	// RVA: 0x36D0230 Offset: 0x36D0230 VA: 0x36D0230
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x36D0238 Offset: 0x36D0238 VA: 0x36D0238
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x36D0240 Offset: 0x36D0240 VA: 0x36D0240
	public Vector3 <>iFixBaseProxy_TargetPosition() { }

	// RVA: 0x36D0248 Offset: 0x36D0248 VA: 0x36D0248
	public bool <>iFixBaseProxy_NeedKeepInScreen() { }

	// RVA: 0x36D0250 Offset: 0x36D0250 VA: 0x36D0250
	public Vector2 <>iFixBaseProxy_GetWidgetBound() { }

	// RVA: 0x36D0258 Offset: 0x36D0258 VA: 0x36D0258
	public bool <>iFixBaseProxy_NeedShowDistance() { }

	// RVA: 0x36D0260 Offset: 0x36D0260 VA: 0x36D0260
	public bool <>iFixBaseProxy_NeedUpdatePosition() { }

	// RVA: 0x36D0268 Offset: 0x36D0268 VA: 0x36D0268
	public void <>iFixBaseProxy_OnDistanceChanged(float P0) { }

	// RVA: 0x36D0270 Offset: 0x36D0270 VA: 0x36D0270
	public bool <>iFixBaseProxy_NeedOptDistanceUpdate() { }

	// RVA: 0x36D0278 Offset: 0x36D0278 VA: 0x36D0278
	public void <>iFixBaseProxy_OnDistanceLabelChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ESpecialType // TypeDefIndex: 21621
{

	// Fields
	public int value__; // 0x0
	public const UIHudLockAirDropPosMarkController.ESpecialType None = 0;
	public const UIHudLockAirDropPosMarkController.ESpecialType Airdrop = 1;
	public const UIHudLockAirDropPosMarkController.ESpecialType TechAirDrop = 2;
	public const UIHudLockAirDropPosMarkController.ESpecialType AirDropVariant = 3;
	public const UIHudLockAirDropPosMarkController.ESpecialType NormalAirDropVariant = 4;
}
