// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILadderMatchLobbyEntryController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 17294
{

	// Fields
	private LadderMatchLobbyEntryView m_View; // 0xB0
	private UIModelLadderMatch m_LadderModel; // 0xB8
	private UIModelInventory m_InventoryModel; // 0xC0
	private UIModelCSLadderMatch m_ModelCSLadderMatch; // 0xC8
	private UIBRRankIconController m_BRRankIconController; // 0xD0
	private UILadderMatchSeasonCertificationMedalController m_SeasonCertificationMedalCtrl; // 0xD8

	// Methods

	// RVA: 0x21AD4C0 Offset: 0x21AD4C0 VA: 0x21AD4C0
	public static ResourceID GetResourceID() { }

	// RVA: 0x21AD56C Offset: 0x21AD56C VA: 0x21AD56C Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x21AD65C Offset: 0x21AD65C VA: 0x21AD65C Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x21ADDF0 Offset: 0x21ADDF0 VA: 0x21ADDF0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x21AE430 Offset: 0x21AE430 VA: 0x21AE430 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x21AE52C Offset: 0x21AE52C VA: 0x21AE52C
	private void OnEntryClick() { }

	// RVA: 0x21AD96C Offset: 0x21AD96C VA: 0x21AD96C
	private void RefreshView() { }

	// RVA: 0x21ADA78 Offset: 0x21ADA78 VA: 0x21ADA78
	private void RefreshSeasonCertificationBadge() { }

	// RVA: 0x21AE780 Offset: 0x21AE780 VA: 0x21AE780
	private void OnSeasonCertificationBadgeClick() { }

	// RVA: 0x21ADCBC Offset: 0x21ADCBC VA: 0x21ADCBC
	private void TryRefreshBRCrossModeView() { }

	// RVA: 0x21AE964 Offset: 0x21AE964 VA: 0x21AE964
	public void .ctor() { }

	// RVA: 0x21AE9EC Offset: 0x21AE9EC VA: 0x21AE9EC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x21AE9F4 Offset: 0x21AE9F4 VA: 0x21AE9F4
	public void <>iFixBaseProxy_OnUIDestory() { }
}
