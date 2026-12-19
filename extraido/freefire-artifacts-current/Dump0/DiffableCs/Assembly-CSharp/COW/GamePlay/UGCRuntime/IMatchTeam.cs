// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public interface IMatchTeam : IBridgingEntity // TypeDefIndex: 38385
{

	// Methods

	//  Slot: 0
	public abstract uint GetTeamIndex();

	//  Slot: 1
	public abstract bool IsACE();

	//  Slot: 2
	public abstract int GetAliveTeammateCount();

	//  Slot: 3
	public abstract List<IUGCMatchHumanPlayer> GetUGCAllPlayers();
}
