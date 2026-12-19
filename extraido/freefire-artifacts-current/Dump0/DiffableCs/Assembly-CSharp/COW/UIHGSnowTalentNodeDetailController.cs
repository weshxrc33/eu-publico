// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHGSnowTalentNodeDetailController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 17064
{

	// Fields
	private UIHGSnowTalentNodeDetailView m_View; // 0xB0
	private UIModelHuntingGround m_Model; // 0xB8
	private uint m_TalentId; // 0xC0
	private bool m_EnoughToken; // 0xC4

	// Methods

	// RVA: 0x2075418 Offset: 0x2075418 VA: 0x2075418
	public static ResourceID GetResourceID() { }

	// RVA: 0x20754C4 Offset: 0x20754C4 VA: 0x20754C4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x20757BC Offset: 0x20757BC VA: 0x20757BC
	public void SetUIData(uint talentId) { }

	// RVA: 0x2075C30 Offset: 0x2075C30 VA: 0x2075C30
	public int GetWidth() { }

	// RVA: 0x2075CA0 Offset: 0x2075CA0 VA: 0x2075CA0
	public int GetHeight() { }

	// RVA: 0x2075D10 Offset: 0x2075D10 VA: 0x2075D10
	private void OnBtnActivateClick() { }

	// RVA: 0x2075E1C Offset: 0x2075E1C VA: 0x2075E1C
	private void OnBtnHideClick() { }

	// RVA: 0x2075FA8 Offset: 0x2075FA8 VA: 0x2075FA8 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x20760E8 Offset: 0x20760E8 VA: 0x20760E8 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2076174 Offset: 0x2076174 VA: 0x2076174
	public void .ctor() { }

	// RVA: 0x20761FC Offset: 0x20761FC VA: 0x20761FC
	public void <>iFixBaseProxy_OnUIInit() { }
}
