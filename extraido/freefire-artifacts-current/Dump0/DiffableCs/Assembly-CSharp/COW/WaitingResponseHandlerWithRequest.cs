// Dll : Assembly-CSharp.dll
// Namespace: COW
public class WaitingResponseHandlerWithRequest // TypeDefIndex: 31973
{

	// Fields
	private Dictionary<string, HttpRequest> m_WaitingHttpRequestDict; // 0x10

	// Methods

	// RVA: 0x5496334 Offset: 0x5496334 VA: 0x5496334
	public void Clear() { }

	// RVA: 0x54963C4 Offset: 0x54963C4 VA: 0x54963C4
	public void WaitWithRequest(string id, HttpRequest req) { }

	// RVA: 0x5496518 Offset: 0x5496518 VA: 0x5496518
	public void CancelWaitWithRequest(string id) { }

	// RVA: 0x54965F4 Offset: 0x54965F4 VA: 0x54965F4
	public bool IsPendingWithRequest(string id, out HttpRequest req) { }

	// RVA: 0x54966B0 Offset: 0x54966B0 VA: 0x54966B0
	public void .ctor() { }
}
