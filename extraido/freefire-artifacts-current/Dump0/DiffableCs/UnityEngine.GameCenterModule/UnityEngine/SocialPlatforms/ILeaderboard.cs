// Dll : UnityEngine.GameCenterModule.dll
// Namespace: UnityEngine.SocialPlatforms
public interface ILeaderboard // TypeDefIndex: 44306
{

	// Properties
	public abstract string id { get; }
	public abstract UserScope userScope { get; }
	public abstract Range range { get; }
	public abstract TimeScope timeScope { get; }

	// Methods

	//  Slot: 0
	public abstract string get_id();

	//  Slot: 1
	public abstract UserScope get_userScope();

	//  Slot: 2
	public abstract Range get_range();

	//  Slot: 3
	public abstract TimeScope get_timeScope();
}
