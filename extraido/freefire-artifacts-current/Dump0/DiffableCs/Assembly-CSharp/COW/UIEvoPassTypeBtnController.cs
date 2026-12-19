// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIEvoPassTypeBtnController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 20457
{

	// Fields
	private UIEvoPassTypeBtnView m_View; // 0xB0
	private ClientEvoPassData m_Data; // 0xB8
	private UIModelEvoPass m_ModelEvoPass; // 0xC0

	// Methods

	// RVA: 0x30A4038 Offset: 0x30A4038 VA: 0x30A4038
	public static ResourceID GetResourceID() { }

	// RVA: 0x30A40E4 Offset: 0x30A40E4 VA: 0x30A40E4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x30A4384 Offset: 0x30A4384 VA: 0x30A4384
	public void SetData(ClientEvoPassData data) { }

	// RVA: 0x30A48B0 Offset: 0x30A48B0 VA: 0x30A48B0
	private void OnTypeClick() { }

	// RVA: 0x30A43FC Offset: 0x30A43FC VA: 0x30A43FC
	public void Refresh() { }

	// RVA: 0x30A4A9C Offset: 0x30A4A9C VA: 0x30A4A9C
	public UIToggleButton GetToggleButton() { }

	// RVA: 0x30A4B04 Offset: 0x30A4B04 VA: 0x30A4B04 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x30A4BD0 Offset: 0x30A4BD0 VA: 0x30A4BD0 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x30A4C5C Offset: 0x30A4C5C VA: 0x30A4C5C
	public void .ctor() { }

	// RVA: 0x30A4CE4 Offset: 0x30A4CE4 VA: 0x30A4CE4
	public void <>iFixBaseProxy_OnUIInit() { }
}
