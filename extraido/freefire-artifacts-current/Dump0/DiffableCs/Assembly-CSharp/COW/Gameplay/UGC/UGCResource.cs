// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCResource // TypeDefIndex: 33329
{

	// Fields
	protected string m_uuid; // 0x10
	protected bool m_isLoading; // 0x18
	protected int m_refCount; // 0x1C
	protected bool m_isUnloaded; // 0x20
	protected bool m_unloadAfterLoadFinished; // 0x21
	public bool UnloadAble; // 0x22
	protected int m_loadingDependCound_; // 0x24
	[CompilerGenerated]
	private bool <AutoInvokeLoadCallback>k__BackingField; // 0x28
	private List<object> m_loadCallbackList; // 0x30
	public Action<bool> LoadCallbackInvoker; // 0x38
	protected List<UGCResource.OnUGCResourceChanged> onUGCResourceChangeds; // 0x40
	protected List<UGCCompConnectGameObject> ConnectGameObjects; // 0x48

	// Properties
	public bool IsLoadedAfterNextCompleted { get; }
	public bool IsLoaded { get; set; }
	public string UUID { get; set; }
	public bool IsUnloaded { get; }
	protected int m_loadingDependCound { get; set; }
	public bool AutoInvokeLoadCallback { get; set; }
	public List<object> LoadCallbackList { get; }
	public int RefCount { get; }

	// Methods

	// RVA: 0x59068E0 Offset: 0x59068E0 VA: 0x59068E0
	public bool get_IsLoadedAfterNextCompleted() { }

	// RVA: 0x5909678 Offset: 0x5909678 VA: 0x5909678
	public bool get_IsLoaded() { }

	// RVA: 0x59096D8 Offset: 0x59096D8 VA: 0x59096D8
	public void set_IsLoaded(bool value) { }

	// RVA: 0x5909744 Offset: 0x5909744 VA: 0x5909744
	public string get_UUID() { }

	// RVA: 0x590979C Offset: 0x590979C VA: 0x590979C
	public void set_UUID(string value) { }

	// RVA: 0x590980C Offset: 0x590980C VA: 0x590980C
	public bool get_IsUnloaded() { }

	// RVA: 0x590986C Offset: 0x590986C VA: 0x590986C Slot: 4
	public virtual void SetLoadParams(IUGCResourceLoadParams loadParams) { }

	// RVA: 0x59098D0 Offset: 0x59098D0 VA: 0x59098D0 Slot: 5
	public virtual string[] GetDependenceResources() { }

	// RVA: 0x5907A50 Offset: 0x5907A50 VA: 0x5907A50 Slot: 6
	public virtual bool LoadFromData(byte[] data) { }

	// RVA: 0x5907B30 Offset: 0x5907B30 VA: 0x5907B30 Slot: 7
	public virtual void OnUnityObjectLoaded(bool isSucc, Object resObject) { }

	// RVA: 0x5909930 Offset: 0x5909930 VA: 0x5909930 Slot: 8
	public virtual void OnUnityObjectLoadedWithSub(bool isSucc, Object resObject, string subIndex) { }

	// RVA: 0x59078B8 Offset: 0x59078B8 VA: 0x59078B8 Slot: 9
	public virtual void ReleaseUnityResRef() { }

	// RVA: 0x59099CC Offset: 0x59099CC VA: 0x59099CC Slot: 10
	public virtual void Unload() { }

	// RVA: 0x5906518 Offset: 0x5906518 VA: 0x5906518
	protected int get_m_loadingDependCound() { }

	// RVA: 0x59064A4 Offset: 0x59064A4 VA: 0x59064A4
	protected void set_m_loadingDependCound(int value) { }

	// RVA: 0x5906D64 Offset: 0x5906D64 VA: 0x5906D64 Slot: 11
	protected virtual void AfterOneDependLoaded() { }

	[CompilerGenerated]
	// RVA: 0x5909B48 Offset: 0x5909B48 VA: 0x5909B48
	public bool get_AutoInvokeLoadCallback() { }

	[CompilerGenerated]
	// RVA: 0x5909B50 Offset: 0x5909B50 VA: 0x5909B50
	public void set_AutoInvokeLoadCallback(bool value) { }

	// RVA: 0x5909B58 Offset: 0x5909B58 VA: 0x5909B58
	public List<object> get_LoadCallbackList() { }

	// RVA: 0x5909BB8 Offset: 0x5909BB8 VA: 0x5909BB8
	public void AddLoadCallback(object callback) { }

	// RVA: 0x5909A50 Offset: 0x5909A50 VA: 0x5909A50
	public void CallbackLoadFinished(bool isSucc) { }

	// RVA: 0x590A024 Offset: 0x590A024 VA: 0x590A024
	public void AddRef() { }

	// RVA: 0x590A0A4 Offset: 0x590A0A4 VA: 0x590A0A4
	public int get_RefCount() { }

	// RVA: 0x5905C68 Offset: 0x5905C68 VA: 0x5905C68
	public void DecRef() { }

	// RVA: 0x590A0FC Offset: 0x590A0FC VA: 0x590A0FC Slot: 12
	protected virtual void OnZeroRef() { }

	// RVA: 0x590A1D4 Offset: 0x590A1D4 VA: 0x590A1D4
	public bool AddChangeNotify(UGCResource.OnUGCResourceChanged callback) { }

	// RVA: 0x590A418 Offset: 0x590A418 VA: 0x590A418
	public void RemoveChangeNotify(UGCResource.OnUGCResourceChanged callback) { }

	// RVA: 0x590A5A8 Offset: 0x590A5A8 VA: 0x590A5A8
	public void NotifyChangedWhoUseMe() { }

	// RVA: 0x590A758 Offset: 0x590A758 VA: 0x590A758
	public void AddGameObjectConnect(GameObject obj) { }

	// RVA: 0x590A970 Offset: 0x590A970 VA: 0x590A970
	public void RemoveGameObjectConnect(UGCCompConnectGameObject conn) { }

	// RVA: 0x59079A0 Offset: 0x59079A0 VA: 0x59079A0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class OnUGCResourceChanged : MulticastDelegate // TypeDefIndex: 33328
{

	// Methods

	// RVA: 0x590ACA0 Offset: 0x590ACA0 VA: 0x590ACA0
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x590ADC4 Offset: 0x590ADC4 VA: 0x590ADC4 Slot: 13
	public virtual void Invoke(UGCResource res);

	// RVA: 0x590ADD8 Offset: 0x590ADD8 VA: 0x590ADD8 Slot: 14
	public virtual IAsyncResult BeginInvoke(UGCResource res, AsyncCallback callback, object object);

	// RVA: 0x590AE28 Offset: 0x590AE28 VA: 0x590AE28 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
