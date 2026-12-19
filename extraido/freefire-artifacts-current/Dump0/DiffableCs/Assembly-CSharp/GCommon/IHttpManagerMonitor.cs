// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public interface IHttpManagerMonitor // TypeDefIndex: 39034
{

	// Methods

	//  Slot: 0
	public abstract void OnStartRequest(HttpManager.EHttpChannel channel, HttpRequest curHttpReq);

	//  Slot: 1
	public abstract void OnEndRequest(HttpManager.EHttpChannel channel, string cmd, bool hasNext, IHttpRequest curHttpReq);

	//  Slot: 2
	public abstract void OnUnauthorized(HttpManager.EHttpChannel channel);

	//  Slot: 3
	public abstract void OnRetryFailed(HttpManager.EHttpChannel channel, HttpRequest curHttpReq);
}
