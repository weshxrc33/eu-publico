// Dll : Assembly-CSharp.dll
// Namespace: COW.HUD
[AddComponentMenu("")]
internal class UIHudInfectionHPController : UIHudNameBaseController, IHudNameController // TypeDefIndex: 32190
{

	// Fields
	private UIHudInfectionHPView m_View; // 0x108
	private HMGPJFPFGNN m_BindPlayer; // 0x110
	private float m_Counter; // 0x128

	// Methods

	// RVA: 0x557358C Offset: 0x557358C VA: 0x557358C
	public static ResourceID GetResourceID() { }

	// RVA: 0x5573638 Offset: 0x5573638 VA: 0x5573638 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x55738C8 Offset: 0x55738C8 VA: 0x55738C8 Slot: 57
	protected override bool NeedAutoScaleByDistance() { }

	// RVA: 0x5573928 Offset: 0x5573928 VA: 0x5573928 Slot: 59
	protected override bool NeedUpdatePosition() { }

	// RVA: 0x5573988 Offset: 0x5573988 VA: 0x5573988 Slot: 56
	protected override Vector3 TargetPosition() { }

	// RVA: 0x5573C34 Offset: 0x5573C34 VA: 0x5573C34 Slot: 58
	protected override bool NeedKeepInScreen() { }

	// RVA: 0x5573BC4 Offset: 0x5573BC4 VA: 0x5573BC4
	private Vector3 GetRefPos(Player p) { }

	// RVA: 0x5573C90 Offset: 0x5573C90 VA: 0x5573C90 Slot: 78
	public void BindPlayer(HMGPJFPFGNN pID) { }

	// RVA: 0x5573EC0 Offset: 0x5573EC0 VA: 0x5573EC0 Slot: 79
	public void UnbindPlayer() { }

	// RVA: 0x5573FF0 Offset: 0x5573FF0 VA: 0x5573FF0
	public void OnHpChanged(GEvent data) { }

	// RVA: 0x55744C4 Offset: 0x55744C4 VA: 0x55744C4
	private void Update() { }

	// RVA: 0x5574578 Offset: 0x5574578 VA: 0x5574578
	public void .ctor() { }

	// RVA: 0x5574628 Offset: 0x5574628 VA: 0x5574628
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x5574630 Offset: 0x5574630 VA: 0x5574630
	public bool <>iFixBaseProxy_NeedAutoScaleByDistance() { }

	// RVA: 0x5574638 Offset: 0x5574638 VA: 0x5574638
	public bool <>iFixBaseProxy_NeedUpdatePosition() { }

	// RVA: 0x5574640 Offset: 0x5574640 VA: 0x5574640
	public Vector3 <>iFixBaseProxy_TargetPosition() { }

	// RVA: 0x5574648 Offset: 0x5574648 VA: 0x5574648
	public bool <>iFixBaseProxy_NeedKeepInScreen() { }
}
