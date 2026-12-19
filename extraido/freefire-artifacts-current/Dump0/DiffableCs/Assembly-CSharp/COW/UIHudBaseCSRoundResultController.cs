// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudBaseCSRoundResultController : UIBaseController // TypeDefIndex: 16233
{

	// Fields
	protected UIModelMatch m_ModelMatch; // 0xB0
	protected List<GameObject> m_BonusItemList; // 0xB8
	protected GameObject bonusItem; // 0xC0
	protected UIGrid bonusGrid; // 0xC8
	protected UILabel LabelReason; // 0xD0

	// Methods

	// RVA: 0x1C91470 Offset: 0x1C91470 VA: 0x1C91470
	public void SetBonusDetailsView(MCOMPNIAHBO res) { }

	// RVA: 0x1C91954 Offset: 0x1C91954 VA: 0x1C91954
	protected string GetDescriptionOfBonusType(FOHACPECMEO bonusType, object[] param) { }

	// RVA: 0x1C91C48 Offset: 0x1C91C48 VA: 0x1C91C48
	public void SetRoundWinLoseReason(byte winReason) { }

	// RVA: 0x1C91D80 Offset: 0x1C91D80 VA: 0x1C91D80
	public void .ctor() { }
}
