// Dll : Assembly-CSharp.dll
// Namespace: COW
public sealed class UiTeamScoreChangeContext : IEventContext // TypeDefIndex: 12728
{

	// Fields
	public readonly int TeamIndex; // 0x10
	public readonly int Score; // 0x14
	public readonly int DeltaScore; // 0x18
	public readonly bool HasDeltaScore; // 0x1C

	// Methods

	// RVA: 0x54FBAC8 Offset: 0x54FBAC8 VA: 0x54FBAC8
	public void .ctor() { }

	// RVA: 0x54FBAF4 Offset: 0x54FBAF4 VA: 0x54FBAF4
	public void .ctor(int teamIndex) { }

	// RVA: 0x54FBB28 Offset: 0x54FBB28 VA: 0x54FBB28
	public void .ctor(int teamIndex, int score) { }

	// RVA: 0x54FBB68 Offset: 0x54FBB68 VA: 0x54FBB68
	public void .ctor(int teamIndex, int score, int deltaScore) { }
}
