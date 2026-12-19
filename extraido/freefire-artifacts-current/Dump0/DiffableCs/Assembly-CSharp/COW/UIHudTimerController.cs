// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudTimerController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 22141
{

	// Fields
	private UIHudTimerViewExt m_View; // 0xB0
	private UIModelMatch m_MatchModel; // 0xB8

	// Methods

	// RVA: 0x395B8D4 Offset: 0x395B8D4 VA: 0x395B8D4
	public static ResourceID GetResourceID() { }

	// RVA: 0x395B980 Offset: 0x395B980 VA: 0x395B980 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x395BBC4 Offset: 0x395BBC4 VA: 0x395BBC4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x395BC3C Offset: 0x395BC3C VA: 0x395BC3C Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x395BD24 Offset: 0x395BD24 VA: 0x395BD24 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x395BDB0 Offset: 0x395BDB0 VA: 0x395BDB0
	public void .ctor() { }

	// RVA: 0x395BE38 Offset: 0x395BE38 VA: 0x395BE38
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x395BE40 Offset: 0x395BE40 VA: 0x395BE40
	public void <>iFixBaseProxy_OnUIDestory() { }
}
