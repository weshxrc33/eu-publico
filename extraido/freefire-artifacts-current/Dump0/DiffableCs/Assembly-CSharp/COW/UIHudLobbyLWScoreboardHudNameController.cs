// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudLobbyLWScoreboardHudNameController : UIBaseController // TypeDefIndex: 17440
{

	// Fields
	private UIHudLobbyLWScoreboardHudNameView m_View; // 0xB0
	private UIHudLobbyLWScoreboardController m_ScoreboardCtrl; // 0xB8

	// Methods

	// RVA: 0x225AED0 Offset: 0x225AED0 VA: 0x225AED0
	public static ResourceID GetResourceID() { }

	// RVA: 0x225AF84 Offset: 0x225AF84 VA: 0x225AF84 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x225B4E0 Offset: 0x225B4E0 VA: 0x225B4E0
	public void SetData(byte zoneIndex) { }

	// RVA: 0x225B5C0 Offset: 0x225B5C0 VA: 0x225B5C0
	public void SetWorldPosition(Vector3 worldPos) { }

	// RVA: 0x225B114 Offset: 0x225B114 VA: 0x225B114
	private void CreateScoreboardChild() { }

	// RVA: 0x225B560 Offset: 0x225B560 VA: 0x225B560
	private void ResolveBattleAreaPosition(byte zoneIndex) { }

	// RVA: 0x225B798 Offset: 0x225B798 VA: 0x225B798
	private bool TryApplyConfigWorldPosition() { }

	// RVA: 0x225B970 Offset: 0x225B970 VA: 0x225B970
	private static bool TryParseVector3(string config, out Vector3 result) { }

	// RVA: 0x225BB60 Offset: 0x225BB60 VA: 0x225BB60
	public void ShowEmpty(byte zoneIndex) { }

	// RVA: 0x225BCC0 Offset: 0x225BCC0 VA: 0x225BCC0
	public void ShowDefender(byte zoneIndex, uint defenderPlayerID) { }

	// RVA: 0x225BE34 Offset: 0x225BE34 VA: 0x225BE34
	public void ShowBattle(byte zoneIndex, uint player1ID, uint player2ID) { }

	// RVA: 0x225BFC4 Offset: 0x225BFC4 VA: 0x225BFC4
	public void ShowResult(byte zoneIndex, uint player1ID, uint player2ID, uint winnerPlayerID) { }

	// RVA: 0x225C15C Offset: 0x225C15C VA: 0x225C15C
	public void .ctor() { }

	// RVA: 0x225C1E4 Offset: 0x225C1E4 VA: 0x225C1E4
	public void <>iFixBaseProxy_OnUIInit() { }
}
