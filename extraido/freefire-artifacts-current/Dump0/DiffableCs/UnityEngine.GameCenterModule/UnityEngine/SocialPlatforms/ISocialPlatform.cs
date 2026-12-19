// Dll : UnityEngine.GameCenterModule.dll
// Namespace: UnityEngine.SocialPlatforms
public interface ISocialPlatform // TypeDefIndex: 44296
{

	// Methods

	//  Slot: 0
	public abstract void Authenticate(ILocalUser user, Action<bool> callback);

	//  Slot: 1
	public abstract void Authenticate(ILocalUser user, Action<bool, string> callback);

	//  Slot: 2
	public abstract void LoadFriends(ILocalUser user, Action<bool> callback);
}
