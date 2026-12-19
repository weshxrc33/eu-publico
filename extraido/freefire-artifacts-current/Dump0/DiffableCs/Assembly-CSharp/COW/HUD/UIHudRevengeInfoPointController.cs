// Dll : Assembly-CSharp.dll
// Namespace: COW.HUD
[AddComponentMenu("")]
public class UIHudRevengeInfoPointController : UIHudNameBaseController // TypeDefIndex: 32224
{

	// Fields
	private UIHudRevengeInfoPointView m_View; // 0x108
	private HMGPJFPFGNN m_BindPlayer; // 0x110
	[CompilerGenerated]
	private bool <NeedUpdate>k__BackingField; // 0x128

	// Properties
	public bool NeedUpdate { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x5599698 Offset: 0x5599698 VA: 0x5599698
	public bool get_NeedUpdate() { }

	[CompilerGenerated]
	// RVA: 0x55996A0 Offset: 0x55996A0 VA: 0x55996A0
	public void set_NeedUpdate(bool value) { }

	// RVA: 0x55996A8 Offset: 0x55996A8 VA: 0x55996A8
	public static ResourceID GetResourceID() { }

	// RVA: 0x5599754 Offset: 0x5599754 VA: 0x5599754 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x55998FC Offset: 0x55998FC VA: 0x55998FC
	public void BindEnermy(HMGPJFPFGNN pID) { }

	// RVA: 0x55999A8 Offset: 0x55999A8 VA: 0x55999A8
	public void UnBindEnermy() { }

	// RVA: 0x5599A64 Offset: 0x5599A64 VA: 0x5599A64 Slot: 57
	protected override bool NeedAutoScaleByDistance() { }

	// RVA: 0x5599AC4 Offset: 0x5599AC4 VA: 0x5599AC4 Slot: 59
	protected override bool NeedUpdatePosition() { }

	// RVA: 0x5599EF8 Offset: 0x5599EF8 VA: 0x5599EF8 Slot: 56
	protected override Vector3 TargetPosition() { }

	// RVA: 0x559A0F4 Offset: 0x559A0F4 VA: 0x559A0F4
	private Vector3 GetRefPos(Player p) { }

	// RVA: 0x559A25C Offset: 0x559A25C VA: 0x559A25C
	public void .ctor() { }

	// RVA: 0x559A2D8 Offset: 0x559A2D8 VA: 0x559A2D8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x559A2E0 Offset: 0x559A2E0 VA: 0x559A2E0
	public bool <>iFixBaseProxy_NeedAutoScaleByDistance() { }

	// RVA: 0x559A2E8 Offset: 0x559A2E8 VA: 0x559A2E8
	public bool <>iFixBaseProxy_NeedUpdatePosition() { }

	// RVA: 0x559A2F0 Offset: 0x559A2F0 VA: 0x559A2F0
	public Vector3 <>iFixBaseProxy_TargetPosition() { }
}
