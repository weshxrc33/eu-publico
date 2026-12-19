// Dll : Assembly-CSharp.dll
// Namespace: AppsFlyerSDK
public interface IAppsFlyerUserInvite // TypeDefIndex: 1536
{

	// Methods

	//  Slot: 0
	public abstract void onInviteLinkGenerated(string link);

	//  Slot: 1
	public abstract void onInviteLinkGeneratedFailure(string error);

	//  Slot: 2
	public abstract void onOpenStoreLinkGenerated(string link);
}
