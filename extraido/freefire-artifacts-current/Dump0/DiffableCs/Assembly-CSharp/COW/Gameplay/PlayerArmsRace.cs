// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay
internal class PlayerArmsRace : PlayerNetwork // TypeDefIndex: 32726
{

	// Fields
	private UIModelMatch m_UIModelMatch; // 0x2A70
	private GameObject m_LeaderIcon; // 0x2A78

	// Methods

	// RVA: 0x56EBDCC Offset: 0x56EBDCC VA: 0x56EBDCC Slot: 34
	protected override void OnUserDefineReplicationInfo() { }

	// RVA: 0x56EC168 Offset: 0x56EC168 VA: 0x56EC168
	private void OnPlayerLevelAndPointsChange(ushort oldValue, ushort newValue) { }

	// RVA: 0x56EC7A8 Offset: 0x56EC7A8 VA: 0x56EC7A8
	private void OnPlayerRankChange(byte oldValue, byte newValue) { }

	// RVA: 0x56EC888 Offset: 0x56EC888 VA: 0x56EC888
	private void OnPlayerIsLeaderChange(bool oldValue, bool newValue) { }

	// RVA: 0x56ECC70 Offset: 0x56ECC70 VA: 0x56ECC70
	private void OnOpponentLevelChange(byte oldLevel, byte newLevel) { }

	// RVA: 0x56EC52C Offset: 0x56EC52C VA: 0x56EC52C
	private void UpdateMatchModeLocalPlayerArmsLevel(int level) { }

	// RVA: 0x56ECDC4 Offset: 0x56ECDC4 VA: 0x56ECDC4
	private void UpdateMatchModeOpponentArmsLevel(int level) { }

	// RVA: 0x56ECF8C Offset: 0x56ECF8C VA: 0x56ECF8C
	public void .ctor() { }

	// RVA: 0x56ED014 Offset: 0x56ED014 VA: 0x56ED014
	public void <>iFixBaseProxy_OnUserDefineReplicationInfo() { }
}
