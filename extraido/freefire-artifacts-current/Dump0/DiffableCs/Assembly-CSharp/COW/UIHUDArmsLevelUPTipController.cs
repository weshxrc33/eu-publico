// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHUDArmsLevelUPTipController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 21109
{

	// Fields
	private UIHUDArmsLevelUPTipView m_View; // 0xB0
	private int m_DelayHandle; // 0xB8

	// Methods

	// RVA: 0x33EE7C4 Offset: 0x33EE7C4 VA: 0x33EE7C4
	public static ResourceID GetResourceID() { }

	// RVA: 0x33EE870 Offset: 0x33EE870 VA: 0x33EE870 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x33EEA6C Offset: 0x33EEA6C VA: 0x33EEA6C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x33EEB30 Offset: 0x33EEB30 VA: 0x33EEB30 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x33EED6C Offset: 0x33EED6C VA: 0x33EED6C Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x33EEBF8 Offset: 0x33EEBF8 VA: 0x33EEBF8
	public void ShowTip() { }

	// RVA: 0x33EEDF8 Offset: 0x33EEDF8 VA: 0x33EEDF8
	public void HideTip() { }

	// RVA: 0x33EEE6C Offset: 0x33EEE6C VA: 0x33EEE6C
	public void .ctor() { }

	// RVA: 0x33EEF04 Offset: 0x33EEF04 VA: 0x33EEF04
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x33EEF0C Offset: 0x33EEF0C VA: 0x33EEF0C
	public void <>iFixBaseProxy_OnUIDestory() { }
}
