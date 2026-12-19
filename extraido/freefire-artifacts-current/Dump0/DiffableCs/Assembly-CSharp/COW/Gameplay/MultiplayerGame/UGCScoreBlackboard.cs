// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.MultiplayerGame
public class UGCScoreBlackboard // TypeDefIndex: 32749
{

	// Fields
	private Dictionary<int, Dictionary<uint, Dictionary<uint, int>>> _playerScores; // 0x10
	private Dictionary<int, Dictionary<uint, Dictionary<uint, int>>> _teamScores; // 0x18

	// Methods

	// RVA: 0x56FF77C Offset: 0x56FF77C VA: 0x56FF77C
	public void .ctor() { }

	// RVA: 0x56FF82C Offset: 0x56FF82C VA: 0x56FF82C
	public void OnPlayerSyncScore(int roundIndex, uint playerID, uint scoreType, int score) { }

	// RVA: 0x56FFA5C Offset: 0x56FFA5C VA: 0x56FFA5C
	public void OnTeamSyncScore(int roundIndex, uint teamIndex, uint scoreType, int score) { }

	// RVA: 0x56FFD48 Offset: 0x56FFD48 VA: 0x56FFD48
	public int GetPlayerScore(uint playerID, uint scoreType) { }

	// RVA: 0x5700100 Offset: 0x5700100 VA: 0x5700100
	public int GetPlayerRoundScore(int roundIndex, uint playerID, uint scoreType) { }

	// RVA: 0x5700248 Offset: 0x5700248 VA: 0x5700248
	public int GetTeamScore(uint teamID, uint scoreType) { }

	// RVA: 0x5700580 Offset: 0x5700580 VA: 0x5700580
	public int GetTeamRoundScore(int roundIndex, uint teamIndex, uint scoreType) { }
}
