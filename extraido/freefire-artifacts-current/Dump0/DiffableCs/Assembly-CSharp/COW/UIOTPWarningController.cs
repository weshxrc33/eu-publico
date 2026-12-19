// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIOTPWarningController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 18158
{

	// Fields
	private UIOTPWarningView m_View; // 0xB0
	private UIModelOTP m_ModelOTP; // 0xB8

	// Methods

	// RVA: 0x2666278 Offset: 0x2666278 VA: 0x2666278
	public static ResourceID GetResourceID() { }

	// RVA: 0x2666324 Offset: 0x2666324 VA: 0x2666324 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2666684 Offset: 0x2666684 VA: 0x2666684 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x26666E8 Offset: 0x26666E8 VA: 0x26666E8
	private void OnConfirmBtnClick() { }

	// RVA: 0x2666864 Offset: 0x2666864 VA: 0x2666864
	private void OnExitBtnClick() { }

	// RVA: 0x26668F4 Offset: 0x26668F4 VA: 0x26668F4 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x266698C Offset: 0x266698C VA: 0x266698C Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2666A18 Offset: 0x2666A18 VA: 0x2666A18
	public void .ctor() { }

	// RVA: 0x2666AA0 Offset: 0x2666AA0 VA: 0x2666AA0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2666AA8 Offset: 0x2666AA8 VA: 0x2666AA8
	public void <>iFixBaseProxy_OnUIDestory() { }
}
