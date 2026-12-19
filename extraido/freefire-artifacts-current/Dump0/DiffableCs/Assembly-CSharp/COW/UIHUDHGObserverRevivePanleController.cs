// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHUDHGObserverRevivePanleController : UIBaseController // TypeDefIndex: 17025
{

	// Fields
	private UIHUDHGObserverRevivePanleView m_View; // 0xB0
	private bool m_IsHelped; // 0xB8
	private UIModelMatch m_ModelMatch; // 0xC0
	private MGPILKMOKDB m_CurReviveType; // 0xC8
	private bool m_IsEnough; // 0xCC

	// Properties
	private bool IsEnough { set; }
	public bool IsHelped { get; set; }

	// Methods

	// RVA: 0x205782C Offset: 0x205782C VA: 0x205782C
	private void set_IsEnough(bool value) { }

	// RVA: 0x20578BC Offset: 0x20578BC VA: 0x20578BC
	public bool get_IsHelped() { }

	// RVA: 0x205791C Offset: 0x205791C VA: 0x205791C
	public void set_IsHelped(bool value) { }

	// RVA: 0x20579AC Offset: 0x20579AC VA: 0x20579AC
	public static ResourceID GetResourceID() { }

	// RVA: 0x2057A58 Offset: 0x2057A58 VA: 0x2057A58 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2057D9C Offset: 0x2057D9C VA: 0x2057D9C Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2057E08 Offset: 0x2057E08 VA: 0x2057E08
	public void RefreshData() { }

	// RVA: 0x2057F10 Offset: 0x2057F10 VA: 0x2057F10
	private void SwitchShowStyle() { }

	// RVA: 0x205804C Offset: 0x205804C VA: 0x205804C
	private void ProcessReviveBtnClick() { }

	// RVA: 0x205816C Offset: 0x205816C VA: 0x205816C
	private void TryRequesetRevive() { }

	// RVA: 0x2058268 Offset: 0x2058268 VA: 0x2058268
	private void TryRequesetHelpRevive() { }

	// RVA: 0x2058400 Offset: 0x2058400 VA: 0x2058400
	public void .ctor() { }

	// RVA: 0x205848C Offset: 0x205848C VA: 0x205848C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2058494 Offset: 0x2058494 VA: 0x2058494
	public void <>iFixBaseProxy_OnUIOpen() { }
}
