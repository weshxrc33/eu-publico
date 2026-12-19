// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UICrossMatchModeRankInfoController : UIBaseController // TypeDefIndex: 20314
{

	// Fields
	private UICrossMatchModeRankInfoView m_View; // 0xB0
	private UIModelLadderMatch m_ModelLadderBR; // 0xB8
	private UIModelCSLadderMatch m_ModelLadderCS; // 0xC0
	private UIBRRankIconController m_BRCrossModeIconCtrl; // 0xC8
	private UICSRankIconController m_CSCrossModeIconCtrl; // 0xD0

	// Methods

	// RVA: 0x3009A74 Offset: 0x3009A74 VA: 0x3009A74
	public static ResourceID GetResourceID() { }

	// RVA: 0x3009B20 Offset: 0x3009B20 VA: 0x3009B20 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3009D54 Offset: 0x3009D54 VA: 0x3009D54 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3009DB8 Offset: 0x3009DB8 VA: 0x3009DB8
	public void SetCSView(uint csRank, uint rankStage) { }

	// RVA: 0x300A320 Offset: 0x300A320 VA: 0x300A320
	public void SetBRView(uint brRank, uint rankStage) { }

	// RVA: 0x300A1F8 Offset: 0x300A1F8 VA: 0x300A1F8
	private void ShowRankIcon(bool isBR) { }

	// RVA: 0x300A764 Offset: 0x300A764 VA: 0x300A764
	public void .ctor() { }

	// RVA: 0x300A7EC Offset: 0x300A7EC VA: 0x300A7EC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x300A7F4 Offset: 0x300A7F4 VA: 0x300A7F4
	public void <>iFixBaseProxy_OnUIDestory() { }
}
