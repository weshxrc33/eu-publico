// Dll : Assembly-CSharp.dll
// Namespace: COW
public interface IBigEventTemplateLobbyIconBanner // TypeDefIndex: 25399
{

	// Properties
	public abstract BigEventTemplateLobbyIconBannerStatus BannerStatus { get; }

	// Methods

	//  Slot: 0
	public abstract BigEventTemplateLobbyIconBannerStatus get_BannerStatus();

	//  Slot: 1
	public abstract void PlayFlyEffect(CustomEventLobbyIconDesc desc, Vector3 position);
}
