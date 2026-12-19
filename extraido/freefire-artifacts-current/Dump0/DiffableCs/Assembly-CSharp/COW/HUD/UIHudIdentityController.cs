// Dll : Assembly-CSharp.dll
// Namespace: COW.HUD
[AddComponentMenu("")]
public class UIHudIdentityController : UIHudNameBaseController, IHudNameController // TypeDefIndex: 32189
{

	// Fields
	private UIHudIdentityView m_View; // 0x108
	private HMGPJFPFGNN m_BindPlayer; // 0x110
	private int m_EndServerTime; // 0x128
	private int m_Identity; // 0x12C
	public bool IsUsing; // 0x130

	// Methods

	// RVA: 0x55726B4 Offset: 0x55726B4 VA: 0x55726B4
	public static ResourceID GetResourceID() { }

	// RVA: 0x5572760 Offset: 0x5572760 VA: 0x5572760 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x5572974 Offset: 0x5572974 VA: 0x5572974 Slot: 57
	protected override bool NeedAutoScaleByDistance() { }

	// RVA: 0x55729D4 Offset: 0x55729D4 VA: 0x55729D4 Slot: 59
	protected override bool NeedUpdatePosition() { }

	// RVA: 0x5572A34 Offset: 0x5572A34 VA: 0x5572A34 Slot: 56
	protected override Vector3 TargetPosition() { }

	// RVA: 0x5572CE0 Offset: 0x5572CE0 VA: 0x5572CE0 Slot: 58
	protected override bool NeedKeepInScreen() { }

	// RVA: 0x5572C70 Offset: 0x5572C70 VA: 0x5572C70
	private Vector3 GetRefPos(Player p) { }

	// RVA: 0x5572D40 Offset: 0x5572D40 VA: 0x5572D40 Slot: 78
	public void BindPlayer(HMGPJFPFGNN pID) { }

	// RVA: 0x557312C Offset: 0x557312C VA: 0x557312C Slot: 79
	public void UnbindPlayer() { }

	// RVA: 0x5573260 Offset: 0x5573260 VA: 0x5573260 Slot: 65
	protected override void OnHudOutScreen(OUTSCREEN_DIRCTION_TYPE OutType) { }

	// RVA: 0x5572F48 Offset: 0x5572F48 VA: 0x5572F48
	private void SetViewData(int identity) { }

	// RVA: 0x55734E0 Offset: 0x55734E0 VA: 0x55734E0
	public void .ctor() { }

	// RVA: 0x557355C Offset: 0x557355C VA: 0x557355C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x5573564 Offset: 0x5573564 VA: 0x5573564
	public bool <>iFixBaseProxy_NeedAutoScaleByDistance() { }

	// RVA: 0x557356C Offset: 0x557356C VA: 0x557356C
	public bool <>iFixBaseProxy_NeedUpdatePosition() { }

	// RVA: 0x5573574 Offset: 0x5573574 VA: 0x5573574
	public Vector3 <>iFixBaseProxy_TargetPosition() { }

	// RVA: 0x557357C Offset: 0x557357C VA: 0x557357C
	public bool <>iFixBaseProxy_NeedKeepInScreen() { }

	// RVA: 0x5573584 Offset: 0x5573584 VA: 0x5573584
	public void <>iFixBaseProxy_OnHudOutScreen(OUTSCREEN_DIRCTION_TYPE P0) { }
}
