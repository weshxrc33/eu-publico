// Dll : UnityEngine.UnityWebRequestWWWModule.dll
// Namespace: UnityEngine
[Obsolete("Use UnityWebRequest, a fully featured replacement which is more efficient and has additional features")]
public class WWW : CustomYieldInstruction, IDisposable // TypeDefIndex: 44531
{

	// Fields
	[CompilerGenerated]
	[DebuggerBrowsable]
	private ThreadPriority <threadPriority>k__BackingField; // 0x10
	private UnityWebRequest _uwr; // 0x18
	private AssetBundle _assetBundle; // 0x20
	private Dictionary<string, string> _responseHeaders; // 0x28

	// Properties
	public byte[] bytes { get; }
	public string error { get; }
	public bool isDone { get; }
	public float progress { get; }
	public Dictionary<string, string> responseHeaders { get; }
	public string text { get; }
	public string url { get; }
	public override bool keepWaiting { get; }

	// Methods

	// RVA: 0x8E3CE04 Offset: 0x8E3CE04 VA: 0x8E3CE04
	public void .ctor(string url) { }

	// RVA: 0x8E3CE58 Offset: 0x8E3CE58 VA: 0x8E3CE58
	public void .ctor(string url, byte[] postData, Dictionary<string, string> headers) { }

	// RVA: 0x8E3D120 Offset: 0x8E3D120 VA: 0x8E3D120
	public byte[] get_bytes() { }

	// RVA: 0x8E3D2B8 Offset: 0x8E3D2B8 VA: 0x8E3D2B8
	public string get_error() { }

	// RVA: 0x8E3D3E0 Offset: 0x8E3D3E0 VA: 0x8E3D3E0
	public bool get_isDone() { }

	// RVA: 0x8E3D3FC Offset: 0x8E3D3FC VA: 0x8E3D3FC
	public float get_progress() { }

	// RVA: 0x8E3D42C Offset: 0x8E3D42C VA: 0x8E3D42C
	public Dictionary<string, string> get_responseHeaders() { }

	// RVA: 0x8E3D618 Offset: 0x8E3D618 VA: 0x8E3D618
	public string get_text() { }

	// RVA: 0x8E3D6AC Offset: 0x8E3D6AC VA: 0x8E3D6AC
	public string get_url() { }

	// RVA: 0x8E3D6C8 Offset: 0x8E3D6C8 VA: 0x8E3D6C8 Slot: 7
	public override bool get_keepWaiting() { }

	// RVA: 0x8E3D6EC Offset: 0x8E3D6EC VA: 0x8E3D6EC Slot: 9
	public void Dispose() { }

	// RVA: 0x8E3D1B8 Offset: 0x8E3D1B8 VA: 0x8E3D1B8
	private bool WaitUntilDoneIfPossible() { }
}
