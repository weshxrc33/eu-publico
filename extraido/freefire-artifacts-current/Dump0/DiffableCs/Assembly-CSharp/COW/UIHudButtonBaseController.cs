// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public abstract class UIHudButtonBaseController : UIBaseController // TypeDefIndex: 21199
{

	// Fields
	protected bool IsButtonDown; // 0xAA
	private UIHudButtonBlockController m_BlockCtrl; // 0xB0

	// Methods

	// RVA: 0x3459F60 Offset: 0x3459F60 VA: 0x3459F60 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x345A038 Offset: 0x345A038 VA: 0x345A038 Slot: 56
	protected virtual void OnBtnDown() { }

	// RVA: 0x345A104 Offset: 0x345A104 VA: 0x345A104 Slot: 57
	protected virtual void OnBtnUp() { }

	// RVA: 0x345A1DC Offset: 0x345A1DC VA: 0x345A1DC Slot: 58
	protected virtual void OnBtnClick() { }

	// RVA: 0x345A2AC Offset: 0x345A2AC VA: 0x345A2AC
	protected void CancelFollowEmoteByOperationInput(bool cancelLeader = true) { }

	// RVA: 0x345A3E4 Offset: 0x345A3E4 VA: 0x345A3E4 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x345A45C Offset: 0x345A45C VA: 0x345A45C
	protected void InitEventTrigger(UIButton button) { }

	//  Slot: 59
	protected abstract string GetMappingName();

	// RVA: 0x345A838 Offset: 0x345A838 VA: 0x345A838
	public void SetBlockBtn(bool block) { }

	// RVA: 0x345AA98 Offset: 0x345AA98 VA: 0x345AA98
	protected void .ctor() { }

	// RVA: 0x345AB20 Offset: 0x345AB20 VA: 0x345AB20
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x345AB28 Offset: 0x345AB28 VA: 0x345AB28
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
