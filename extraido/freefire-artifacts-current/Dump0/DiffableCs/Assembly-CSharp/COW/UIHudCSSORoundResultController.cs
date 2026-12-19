// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudCSSORoundResultController : UIBaseController // TypeDefIndex: 16330
{

	// Fields
	private UIHudCSSORoundResultView m_View; // 0xB0
	private UIModelMatch m_ModelMatch; // 0xB8
	private List<GameObject> m_BonusItemList; // 0xC0
	private byte m_MyTeamID; // 0xC8
	private byte m_CurrRoundOppoTeamID; // 0xC9
	private const string BONUESCOINSKEY = "${0}";
	private bool m_LocalPlayerWin; // 0xCA
	private bool m_IsSpecial; // 0xCB
	private bool m_HasMVP; // 0xCC

	// Methods

	// RVA: 0x1D40D48 Offset: 0x1D40D48 VA: 0x1D40D48
	public static ResourceID GetResourceID() { }

	// RVA: 0x1D40DEC Offset: 0x1D40DEC VA: 0x1D40DEC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1D41140 Offset: 0x1D41140 VA: 0x1D41140 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1D412D0 Offset: 0x1D412D0 VA: 0x1D412D0
	private void OnEarnedCoinChanged(int coin) { }

	// RVA: 0x1D413C0 Offset: 0x1D413C0 VA: 0x1D413C0 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x1D41AF8 Offset: 0x1D41AF8 VA: 0x1D41AF8
	public void SetBonusDetailsView(HGKPDMKMNKA res) { }

	// RVA: 0x1D423A4 Offset: 0x1D423A4 VA: 0x1D423A4
	private string GetDescriptionOfBonusType(FOHACPECMEO bonusType) { }

	// RVA: 0x1D41794 Offset: 0x1D41794 VA: 0x1D41794
	private void SetTeamInfo() { }

	// RVA: 0x1D42658 Offset: 0x1D42658 VA: 0x1D42658
	private void ProcessAnimEvt(string data) { }

	// RVA: 0x1D42988 Offset: 0x1D42988 VA: 0x1D42988
	public void .ctor() { }

	// RVA: 0x1D42A40 Offset: 0x1D42A40 VA: 0x1D42A40
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1D42A48 Offset: 0x1D42A48 VA: 0x1D42A48
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x1D42A50 Offset: 0x1D42A50 VA: 0x1D42A50
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
