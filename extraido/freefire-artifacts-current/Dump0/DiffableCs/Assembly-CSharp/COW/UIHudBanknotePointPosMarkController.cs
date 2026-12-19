// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudBanknotePointPosMarkController : UIHudNameBaseController // TypeDefIndex: 21126
{

	// Fields
	private UIHudBanknotePointPosMarkView m_View; // 0x108
	private Vector3 m_ControlPointPos; // 0x110
	private uint m_CurrentPointID; // 0x11C
	private UIModelMatch m_ModelMatch; // 0x120
	private const int NO_OCCUPY_COLOR = 139788288;
	private const int LOCAL_OCCUPY_COLOR = -137824913;
	private const int OPP_OCCUPY_COLOR = 136075359;

	// Methods

	// RVA: 0x340046C Offset: 0x340046C VA: 0x340046C
	public static ResourceID GetResourceID() { }

	// RVA: 0x3400518 Offset: 0x3400518 VA: 0x3400518 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3400A8C Offset: 0x3400A8C VA: 0x3400A8C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3400C9C Offset: 0x3400C9C VA: 0x3400C9C Slot: 56
	protected override Vector3 TargetPosition() { }

	// RVA: 0x3400D58 Offset: 0x3400D58 VA: 0x3400D58 Slot: 58
	protected override bool NeedKeepInScreen() { }

	// RVA: 0x3400DB8 Offset: 0x3400DB8 VA: 0x3400DB8 Slot: 73
	protected override Vector2 GetWidgetBound() { }

	// RVA: 0x3400ED8 Offset: 0x3400ED8 VA: 0x3400ED8 Slot: 60
	protected override bool NeedShowDistance() { }

	// RVA: 0x3400F38 Offset: 0x3400F38 VA: 0x3400F38
	private void OnOccupateTeamChange(uint id, byte occuTeamIdx) { }

	// RVA: 0x340112C Offset: 0x340112C VA: 0x340112C
	private void OnRestAmountChange(int restAmount) { }

	// RVA: 0x34011CC Offset: 0x34011CC VA: 0x34011CC
	private void OnControlPointChange(uint id, int MaxAmount) { }

	// RVA: 0x3400944 Offset: 0x3400944 VA: 0x3400944
	private void ClearHudShow() { }

	// RVA: 0x3401428 Offset: 0x3401428 VA: 0x3401428
	public void .ctor() { }

	// RVA: 0x3401498 Offset: 0x3401498 VA: 0x3401498
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x34014A0 Offset: 0x34014A0 VA: 0x34014A0
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x34014A8 Offset: 0x34014A8 VA: 0x34014A8
	public Vector3 <>iFixBaseProxy_TargetPosition() { }

	// RVA: 0x34014B0 Offset: 0x34014B0 VA: 0x34014B0
	public bool <>iFixBaseProxy_NeedKeepInScreen() { }

	// RVA: 0x34014B8 Offset: 0x34014B8 VA: 0x34014B8
	public Vector2 <>iFixBaseProxy_GetWidgetBound() { }

	// RVA: 0x34014C0 Offset: 0x34014C0 VA: 0x34014C0
	public bool <>iFixBaseProxy_NeedShowDistance() { }
}
