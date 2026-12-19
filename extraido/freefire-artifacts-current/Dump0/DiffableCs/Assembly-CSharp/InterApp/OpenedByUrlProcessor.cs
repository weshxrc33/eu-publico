// Dll : Assembly-CSharp.dll
// Namespace: InterApp
[DefaultMember("Item")]
public class OpenedByUrlProcessor // TypeDefIndex: 945
{

	// Fields
	public OpenedByUrlProcessor.WillProcessDelegate WillProcessFallback; // 0x10
	public OpenedByUrlProcessor.ProcessDelegate ProcessFallback; // 0x18
	public OpenedByUrlProcessor.CheckVersionDelegate CheckClientVersion; // 0x20
	public Action CheckVersionFallback; // 0x28
	public const string STRING_VERSION = "version";
	public string ClientVersion; // 0x30
	private string _Url; // 0x38
	private string _ActionKey; // 0x40
	private Dictionary<string, InterAppActionType> _ActionToType; // 0x48
	private static readonly char[] PARAMETER_PAIR_SEPARATOR; // 0x0
	private static readonly char[] PARAMETER_KEY_VALUE_SEPARATOR; // 0x8

	// Properties
	public string Url { get; }
	public string ActionKey { get; }
	public InterAppActionType Item { get; set; }

	// Methods

	// RVA: 0x16BBB34 Offset: 0x16BBB34 VA: 0x16BBB34
	public string get_Url() { }

	// RVA: 0x16BBB3C Offset: 0x16BBB3C VA: 0x16BBB3C
	public string get_ActionKey() { }

	// RVA: 0x16BBB44 Offset: 0x16BBB44 VA: 0x16BBB44
	public void .ctor(string url, string actionKey) { }

	// RVA: 0x16BBC54 Offset: 0x16BBC54 VA: 0x16BBC54
	public InterAppActionType get_Item(string action) { }

	// RVA: 0x16BBCF8 Offset: 0x16BBCF8 VA: 0x16BBCF8
	public void set_Item(string action, InterAppActionType value) { }

	// RVA: 0x16BBD64 Offset: 0x16BBD64 VA: 0x16BBD64
	public string Prepare(string url, string action, Dictionary<string, string> parameters, bool isDeepLink = false) { }

	// RVA: 0x16BC648 Offset: 0x16BC648 VA: 0x16BC648
	private bool ExtractParameters(string url, out InterAppActionType actionType, out InterAppAction action) { }

	// RVA: 0x16BCB9C Offset: 0x16BCB9C VA: 0x16BCB9C
	public bool WillProcess(string url) { }

	// RVA: 0x16BCC54 Offset: 0x16BCC54 VA: 0x16BCC54
	public void Process(string url, string deferredDeepLink, bool isDeepLink = true) { }

	// RVA: 0x16BCD94 Offset: 0x16BCD94 VA: 0x16BCD94
	public InterAppAction PeekInterAppAction(string url, string deferredDeepLink) { }

	// RVA: 0x16BCF30 Offset: 0x16BCF30 VA: 0x16BCF30
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class WillProcessDelegate : MulticastDelegate // TypeDefIndex: 942
{

	// Methods

	// RVA: 0x16BD0C8 Offset: 0x16BD0C8 VA: 0x16BD0C8
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x16BD17C Offset: 0x16BD17C VA: 0x16BD17C Slot: 13
	public virtual bool Invoke(string url);

	// RVA: 0x16BD190 Offset: 0x16BD190 VA: 0x16BD190 Slot: 14
	public virtual IAsyncResult BeginInvoke(string url, AsyncCallback callback, object object);

	// RVA: 0x16BD1E0 Offset: 0x16BD1E0 VA: 0x16BD1E0 Slot: 15
	public virtual bool EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class ProcessDelegate : MulticastDelegate // TypeDefIndex: 943
{

	// Methods

	// RVA: 0x16BD2C0 Offset: 0x16BD2C0 VA: 0x16BD2C0
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x16BD374 Offset: 0x16BD374 VA: 0x16BD374 Slot: 13
	public virtual void Invoke(string url);

	// RVA: 0x16BD388 Offset: 0x16BD388 VA: 0x16BD388 Slot: 14
	public virtual IAsyncResult BeginInvoke(string url, AsyncCallback callback, object object);

	// RVA: 0x16BD3D8 Offset: 0x16BD3D8 VA: 0x16BD3D8 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class CheckVersionDelegate : MulticastDelegate // TypeDefIndex: 944
{

	// Methods

	// RVA: 0x16BD6A4 Offset: 0x16BD6A4 VA: 0x16BD6A4
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x16BD7B8 Offset: 0x16BD7B8 VA: 0x16BD7B8 Slot: 13
	public virtual bool Invoke(InterAppActionType actionType, InterAppAction action);

	// RVA: 0x16BD7CC Offset: 0x16BD7CC VA: 0x16BD7CC Slot: 14
	public virtual IAsyncResult BeginInvoke(InterAppActionType actionType, InterAppAction action, AsyncCallback callback, object object);

	// RVA: 0x16BD828 Offset: 0x16BD828 VA: 0x16BD828 Slot: 15
	public virtual bool EndInvoke(IAsyncResult result);
}
