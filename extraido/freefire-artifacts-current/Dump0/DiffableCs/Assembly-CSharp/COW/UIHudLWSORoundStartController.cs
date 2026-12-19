// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudLWSORoundStartController : UIBaseController // TypeDefIndex: 17638
{

	// Fields
	private UIHudLWSORoundStartView m_View; // 0xB0
	private UIModelMatch m_ModelMatch; // 0xB8
	private OOIAPDCANGF m_Game; // 0xC0
	private byte m_MyTeamID; // 0xC8
	private List<UISprite> m_MyTeamHP; // 0xD0
	private List<UISprite> m_OppoTeamHP; // 0xD8
	private bool m_Inited; // 0xE0

	// Methods

	// RVA: 0x239F780 Offset: 0x239F780 VA: 0x239F780
	public static ResourceID GetResourceID() { }

	// RVA: 0x239F82C Offset: 0x239F82C VA: 0x239F82C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x239FB30 Offset: 0x239FB30 VA: 0x239FB30 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x239FB94 Offset: 0x239FB94 VA: 0x239FB94 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x23A01B0 Offset: 0x23A01B0 VA: 0x23A01B0
	private void SetCurrRound() { }

	// RVA: 0x23A0344 Offset: 0x23A0344 VA: 0x23A0344
	private void SetGameZoneInfo() { }

	// RVA: 0x23A0484 Offset: 0x23A0484 VA: 0x23A0484
	private void SetTeamInfo() { }

	// RVA: 0x23A09E4 Offset: 0x23A09E4 VA: 0x23A09E4
	private void SetTeamFactionIcon(UISprite sprite, AGKCJIGPCED identity, bool isSelf) { }

	// RVA: 0x23A0724 Offset: 0x23A0724 VA: 0x23A0724
	private void SetTeamName(byte teamID, UILabel teamNameLabel) { }

	// RVA: 0x239FE20 Offset: 0x239FE20 VA: 0x239FE20
	private void InitTeamHP() { }

	// RVA: 0x23A0AF8 Offset: 0x23A0AF8 VA: 0x23A0AF8
	private void ProcessAnimEvt(string data) { }

	// RVA: 0x23A0C50 Offset: 0x23A0C50 VA: 0x23A0C50
	public void .ctor() { }

	// RVA: 0x23A0D2C Offset: 0x23A0D2C VA: 0x23A0D2C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x23A0D34 Offset: 0x23A0D34 VA: 0x23A0D34
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x23A0D3C Offset: 0x23A0D3C VA: 0x23A0D3C
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
