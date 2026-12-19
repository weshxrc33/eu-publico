// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UICupMatchTeamOverviewController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 16384
{

	// Fields
	private UICupMatchTeamOverviewView m_View; // 0xB0
	private UIModelCupMatch m_ModelCupMatch; // 0xB8
	private bool m_CanEdit; // 0xC0
	private int m_CupMatchKey; // 0xC4

	// Methods

	// RVA: 0x1D705A0 Offset: 0x1D705A0 VA: 0x1D705A0
	public static ResourceID GetResourceID() { }

	// RVA: 0x1D70644 Offset: 0x1D70644 VA: 0x1D70644 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1D70A08 Offset: 0x1D70A08 VA: 0x1D70A08
	public void SetData(CupTeamInfo teamInfo, int key, bool showEditButton = false) { }

	// RVA: 0x1D70C18 Offset: 0x1D70C18 VA: 0x1D70C18
	public void SetNationFlag(UISprite flagSprite, CupTeamInfo teamInfo) { }

	// RVA: 0x1D70DD0 Offset: 0x1D70DD0 VA: 0x1D70DD0
	private void EditInfo() { }

	// RVA: 0x1D70F2C Offset: 0x1D70F2C VA: 0x1D70F2C
	private void OnTipsBtnClick() { }

	// RVA: 0x1D7105C Offset: 0x1D7105C VA: 0x1D7105C Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1D71218 Offset: 0x1D71218 VA: 0x1D71218 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1D7129C Offset: 0x1D7129C VA: 0x1D7129C
	public void .ctor() { }

	// RVA: 0x1D71324 Offset: 0x1D71324 VA: 0x1D71324
	public void <>iFixBaseProxy_OnUIInit() { }
}
