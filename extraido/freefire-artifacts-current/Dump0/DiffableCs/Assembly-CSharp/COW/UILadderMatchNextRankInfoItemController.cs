// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UILadderMatchNextRankInfoItemController : UIBaseController // TypeDefIndex: 22425
{

	// Fields
	private UILadderMatchNextRankInfoItemView m_View; // 0xB0
	private UIBRRankIconController m_BRRankIconController; // 0xB8
	private UICSRankIconController m_CSRankIconController; // 0xC0
	private UIHippoCrisisRankIconController m_HippoCrisisRankIconController; // 0xC8
	private UIModelLadderMatch m_ModelLadderBR; // 0xD0
	private UIModelCSLadderMatch m_ModelLadderCS; // 0xD8
	private int m_ZeroPeakRankPos; // 0xE0

	// Methods

	// RVA: 0x3AB57F0 Offset: 0x3AB57F0 VA: 0x3AB57F0
	public static ResourceID GetResourceID() { }

	// RVA: 0x3AB589C Offset: 0x3AB589C VA: 0x3AB589C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3AB5AF8 Offset: 0x3AB5AF8 VA: 0x3AB5AF8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3AB5B5C Offset: 0x3AB5B5C VA: 0x3AB5B5C
	public void SetViewData(uint rank, uint rankMasterLevel, ENextRankInfoType labelType, bool isCurRank) { }

	// RVA: 0x3AB69B8 Offset: 0x3AB69B8 VA: 0x3AB69B8
	private void SetStarRankInfoState(bool isStarInfo) { }

	// RVA: 0x3AB6710 Offset: 0x3AB6710 VA: 0x3AB6710
	private void SetCSRankIcon(uint rank, uint rankMasterLevel) { }

	// RVA: 0x3AB6A5C Offset: 0x3AB6A5C VA: 0x3AB6A5C
	private void SetBRRankIcon(uint rank, uint rankMasterLevel) { }

	// RVA: 0x3AB6D04 Offset: 0x3AB6D04 VA: 0x3AB6D04
	private void SetHCRankIcon(uint rank) { }

	// RVA: 0x3AB6F6C Offset: 0x3AB6F6C VA: 0x3AB6F6C
	public void .ctor() { }

	// RVA: 0x3AB6FF4 Offset: 0x3AB6FF4 VA: 0x3AB6FF4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3AB6FFC Offset: 0x3AB6FFC VA: 0x3AB6FFC
	public void <>iFixBaseProxy_OnUIDestory() { }
}
