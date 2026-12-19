// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal abstract class UIHudVehicleButtonBaseController : UIHudButtonBaseController // TypeDefIndex: 22245
{

	// Fields
	protected GameObject clickEffectGo; // 0xB8
	protected ResourceID clickEffectResId; // 0xC0
	protected GameObject extendCollider; // 0xC8

	// Methods

	//  Slot: 60
	protected abstract EControlMode ShowInControlMode();

	// RVA: 0x39D2028 Offset: 0x39D2028 VA: 0x39D2028 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x39D40A0 Offset: 0x39D40A0 VA: 0x39D40A0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x39D42F4 Offset: 0x39D42F4 VA: 0x39D42F4 Slot: 34
	protected override void OnUIActiveGroupSwitch(UInt128 activeGroup) { }

	[IDTag(1)]
	// RVA: 0x39D43A0 Offset: 0x39D43A0 VA: 0x39D43A0 Slot: 61
	protected virtual void RefreshVisibleWithControlMode() { }

	[IDTag(0)]
	// RVA: 0x39D44B4 Offset: 0x39D44B4 VA: 0x39D44B4 Slot: 62
	protected virtual void RefreshVisibleWithControlMode(UInt128 active_group) { }

	// RVA: 0x39D4774 Offset: 0x39D4774 VA: 0x39D4774 Slot: 56
	protected override void OnBtnDown() { }

	// RVA: 0x39D49AC Offset: 0x39D49AC VA: 0x39D49AC Slot: 57
	protected override void OnBtnUp() { }

	// RVA: 0x39D4A1C Offset: 0x39D4A1C VA: 0x39D4A1C Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x39D4A8C Offset: 0x39D4A8C VA: 0x39D4A8C
	private void OnDisable() { }

	// RVA: 0x39D41D4 Offset: 0x39D41D4 VA: 0x39D41D4
	protected void ClearClickEffect() { }

	// RVA: 0x39D47EC Offset: 0x39D47EC VA: 0x39D47EC
	protected void ShowClickEffect() { }

	// RVA: 0x39D4AF8 Offset: 0x39D4AF8 VA: 0x39D4AF8
	protected void HideClickEffect() { }

	// RVA: 0x39D3D5C Offset: 0x39D3D5C VA: 0x39D3D5C
	protected void ShowExtendCollider(bool isShow) { }

	// RVA: 0x39D3EC8 Offset: 0x39D3EC8 VA: 0x39D3EC8
	private void TrySetLockInputState() { }

	// RVA: 0x39D266C Offset: 0x39D266C VA: 0x39D266C Slot: 63
	protected virtual bool CanLockInput() { }

	// RVA: 0x39D258C Offset: 0x39D258C VA: 0x39D258C
	protected void .ctor() { }

	// RVA: 0x39D4BD4 Offset: 0x39D4BD4 VA: 0x39D4BD4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x39D4BDC Offset: 0x39D4BDC VA: 0x39D4BDC
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x39D4BE4 Offset: 0x39D4BE4 VA: 0x39D4BE4
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x39D4BEC Offset: 0x39D4BEC VA: 0x39D4BEC
	public void <>iFixBaseProxy_OnUIActiveGroupSwitch(UInt128 P0) { }

	// RVA: 0x39D4BF4 Offset: 0x39D4BF4 VA: 0x39D4BF4
	public void <>iFixBaseProxy_OnBtnDown() { }

	// RVA: 0x39D4BFC Offset: 0x39D4BFC VA: 0x39D4BFC
	public void <>iFixBaseProxy_OnBtnUp() { }
}
