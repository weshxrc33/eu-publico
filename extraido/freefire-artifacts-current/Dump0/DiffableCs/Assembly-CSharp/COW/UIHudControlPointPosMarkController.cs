// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudControlPointPosMarkController : UIHudNameBaseController // TypeDefIndex: 21257
{

	// Fields
	private UIHudControlPointPosMarkView m_View; // 0x108
	private Vector3 m_ControlPointPos; // 0x110
	private uint m_CurrentPointID; // 0x11C
	private UIModelMatch m_ModelMatch; // 0x120
	private const int NO_OCCUPY_COLOR = 139788288;
	private const int LOCAL_OCCUPY_COLOR = -137824913;
	private const int OPP_OCCUPY_COLOR = 136075359;
	private UITimeLabelHelper m_TimeHelper; // 0x128
	public bool m_NeedKeepInscreen; // 0x130
	public MeshRenderer m_TimeRender; // 0x138
	private ParticleSystem m_TimeUpParticle; // 0x140
	private bool m_TimeUpEffectPlayed; // 0x148
	private const float TIME_EMPTY = -0.5;
	private const float TIME_SPAN = 0.7;
	private uint m_WarehosueHitDelayCallID; // 0x14C
	private UIHudControlPointPosMarkController.MarkType m_MarkType; // 0x150

	// Methods

	// RVA: 0x349D2E8 Offset: 0x349D2E8 VA: 0x349D2E8
	public void UpdateMarkType(UIHudControlPointPosMarkController.MarkType markType) { }

	// RVA: 0x349D5A0 Offset: 0x349D5A0 VA: 0x349D5A0
	private void SetSimpleUI() { }

	// RVA: 0x349D87C Offset: 0x349D87C VA: 0x349D87C
	public static ResourceID GetResourceID() { }

	// RVA: 0x349D928 Offset: 0x349D928 VA: 0x349D928 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x349DF04 Offset: 0x349DF04 VA: 0x349DF04 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x349E1E0 Offset: 0x349E1E0 VA: 0x349E1E0 Slot: 56
	protected override Vector3 TargetPosition() { }

	// RVA: 0x349E34C Offset: 0x349E34C VA: 0x349E34C Slot: 58
	protected override bool NeedKeepInScreen() { }

	// RVA: 0x349E3B4 Offset: 0x349E3B4 VA: 0x349E3B4 Slot: 73
	protected override Vector2 GetWidgetBound() { }

	// RVA: 0x349E4E8 Offset: 0x349E4E8 VA: 0x349E4E8 Slot: 60
	protected override bool NeedShowDistance() { }

	// RVA: 0x349E548 Offset: 0x349E548 VA: 0x349E548
	private void OnMyWareHouseHit() { }

	// RVA: 0x349E69C Offset: 0x349E69C VA: 0x349E69C
	private void OnMyWareHouseHPChanged(ushort value, ushort value1) { }

	// RVA: 0x349E7E4 Offset: 0x349E7E4 VA: 0x349E7E4
	private void OnOccupateTeamChange(uint id, byte occuTeamIdx) { }

	// RVA: 0x349EAC0 Offset: 0x349EAC0 VA: 0x349EAC0
	public void InitControlPointPos(Vector3 pos) { }

	// RVA: 0x349D6B8 Offset: 0x349D6B8 VA: 0x349D6B8
	public void SetNormalStateIcon(string iconName) { }

	// RVA: 0x349EB70 Offset: 0x349EB70 VA: 0x349EB70
	private void Update() { }

	// RVA: 0x349EBD8 Offset: 0x349EBD8 VA: 0x349EBD8
	private void OnControlPointChange(uint id, int pointEndTime) { }

	// RVA: 0x349DD8C Offset: 0x349DD8C VA: 0x349DD8C
	private void ClearHudShow() { }

	// RVA: 0x349EF5C Offset: 0x349EF5C VA: 0x349EF5C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x349EFD4 Offset: 0x349EFD4 VA: 0x349EFD4
	private void <OnMyWareHouseHit>b__26_0() { }

	// RVA: 0x349F000 Offset: 0x349F000 VA: 0x349F000
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x349F008 Offset: 0x349F008 VA: 0x349F008
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x349F010 Offset: 0x349F010 VA: 0x349F010
	public Vector3 <>iFixBaseProxy_TargetPosition() { }

	// RVA: 0x349F018 Offset: 0x349F018 VA: 0x349F018
	public bool <>iFixBaseProxy_NeedKeepInScreen() { }

	// RVA: 0x349F020 Offset: 0x349F020 VA: 0x349F020
	public Vector2 <>iFixBaseProxy_GetWidgetBound() { }

	// RVA: 0x349F028 Offset: 0x349F028 VA: 0x349F028
	public bool <>iFixBaseProxy_NeedShowDistance() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum MarkType // TypeDefIndex: 21256
{

	// Fields
	public int value__; // 0x0
	public const UIHudControlPointPosMarkController.MarkType EMarkType_Default = 0;
	public const UIHudControlPointPosMarkController.MarkType EMarkType_GuildWar_Generator = 1;
	public const UIHudControlPointPosMarkController.MarkType EMarkType_GuildWar_Warehouse = 2;
}
