// Dll : Assembly-CSharp.dll
// Namespace: COW
public sealed class UgcModuleTeamScoreChangedContext : IEventContext // TypeDefIndex: 12388
{

	// Fields
	public readonly int RoundIndex; // 0x10
	public readonly uint TeamIndex; // 0x14
	public readonly uint ScoreType; // 0x18
	public readonly int Score; // 0x1C

	// Methods

	// RVA: 0x54067D4 Offset: 0x54067D4 VA: 0x54067D4
	public void .ctor() { }

	// RVA: 0x54067FC Offset: 0x54067FC VA: 0x54067FC
	public void .ctor(int roundIndex) { }

	// RVA: 0x540682C Offset: 0x540682C VA: 0x540682C
	public void .ctor(int roundIndex, uint teamIndex) { }

	// RVA: 0x5406868 Offset: 0x5406868 VA: 0x5406868
	public void .ctor(int roundIndex, uint teamIndex, uint scoreType) { }

	// RVA: 0x54068A8 Offset: 0x54068A8 VA: 0x54068A8
	public void .ctor(int roundIndex, uint teamIndex, uint scoreType, int score) { }
}
