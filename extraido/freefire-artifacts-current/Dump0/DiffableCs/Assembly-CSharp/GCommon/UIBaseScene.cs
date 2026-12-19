// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class UIBaseScene // TypeDefIndex: 39337
{

	// Fields
	private const int DefaultUIWidth = 1334;
	private const int DefaultUIHeight = 750;
	private const string NavigationTransferPanelName = "NavigationTransferPanel";
	private const string NavigationTransferMaskName = "NavigationTransferMask";
	public static Transform UIRoot; // 0x0
	private static UIPanelThreadTrigger m_UIPanelThreadTrigger; // 0x8
	private static UIPanelThreadWait m_UIPanelThreadWait; // 0x10
	public static UICamera HUD_UICamera; // 0x18
	public static UIBaseScene Instance; // 0x20
	public static UISprite TransferMask; // 0x28
	protected List<UIBaseController> m_RootControllers; // 0x10
	protected List<UIBaseNavigationController> m_NavigationControllers; // 0x18
	protected List<UIPopupWindowController> m_InGamePopupWindows; // 0x20
	protected HashSet<UIPanel> m_IndependentPanels; // 0x28
	private Dictionary<Type, ResourceID> m_ControllerResourceIDs; // 0x30
	private Dictionary<Type, bool> m_ControllerDontDestroy; // 0x38
	private List<UInt128> m_ActiveGroupStack; // 0x40
	protected Vector2 m_WindowsSize; // 0x48
	protected bool isDuringSceneDestroy; // 0x50
	private UIPopupWindowBGBlur cbBlur; // 0x58
	private bool m_EnableInitControllerReflectionData; // 0x60
	private bool mIsInitialzied; // 0x61
	[CompilerGenerated]
	private bool <IsPrePopNavigationCleanAssets>k__BackingField; // 0x62
	private List<UIBaseScene.EscapeHandle> m_EscapeHandles; // 0x68
	private List<UIBaseScene.EnterHandle> m_EnterHandles; // 0x70
	private static Stopwatch m_StopWatch; // 0x30
	private IEnumerator m_SetActiveGroupCoroutine; // 0x78
	private IEnumerator m_UIGroupSwitchOptCoroutine; // 0x80
	private UInt128 m_InActiveGroup; // 0x88
	private bool m_Immediate; // 0x98

	// Properties
	public bool Initialized { get; }
	public bool IsPrePopNavigationCleanAssets { get; set; }
	public Vector2 WindowsSize { get; }
	public UIPopupWindowController CurrentPopupController { get; }
	public Type CurrentNavigationType { get; }

	// Methods

	// RVA: 0x72CDCE4 Offset: 0x72CDCE4 VA: 0x72CDCE4
	public bool get_Initialized() { }

	[CompilerGenerated]
	// RVA: 0x72CDCEC Offset: 0x72CDCEC VA: 0x72CDCEC
	public bool get_IsPrePopNavigationCleanAssets() { }

	[CompilerGenerated]
	// RVA: 0x72CDCF4 Offset: 0x72CDCF4 VA: 0x72CDCF4
	private void set_IsPrePopNavigationCleanAssets(bool value) { }

	// RVA: 0x72CDCFC Offset: 0x72CDCFC VA: 0x72CDCFC
	public Vector2 get_WindowsSize() { }

	// RVA: 0x72CDD04 Offset: 0x72CDD04 VA: 0x72CDD04
	public UIPopupWindowController get_CurrentPopupController() { }

	// RVA: 0x72CDE00 Offset: 0x72CDE00 VA: 0x72CDE00
	public void Init() { }

	// RVA: 0x72CF2D0 Offset: 0x72CF2D0 VA: 0x72CF2D0
	protected void AddBgBlur() { }

	// RVA: 0x72CF450 Offset: 0x72CF450 VA: 0x72CF450 Slot: 4
	public virtual void Destory() { }

	// RVA: 0x72CF2AC Offset: 0x72CF2AC VA: 0x72CF2AC
	private void InitControllerData() { }

	// RVA: 0x72CF8B8 Offset: 0x72CF8B8 VA: 0x72CF8B8
	private void InitControllerResourceID() { }

	// RVA: 0x72D1670 Offset: 0x72D1670 VA: 0x72D1670
	private void AddControllerResourceID(Type controllerType, ResourceID rerourceID) { }

	// RVA: 0x72D0834 Offset: 0x72D0834 VA: 0x72D0834
	private void InitControllerDontDestroy() { }

	// RVA: 0x72D17A4 Offset: 0x72D17A4 VA: 0x72D17A4
	private void AddControllerDontDestroy(Type controllerType, bool dontDestroy) { }

	// RVA: 0x72D18D8 Offset: 0x72D18D8 VA: 0x72D18D8
	public bool IsDuringSceneDestroy() { }

	// RVA: 0x72D18E0 Offset: 0x72D18E0 VA: 0x72D18E0 Slot: 5
	public virtual UIBaseNavigationController PushNavigation(Type type, UINavigationData navigationData, bool isRoot = false, UIControllerContext listener) { }

	// RVA: 0x72D2170 Offset: 0x72D2170 VA: 0x72D2170
	private void NotifyContext(UIControllerContext listener, UIBaseNavigationController navigationController, bool afterOpenOrNavigationShowed) { }

	// RVA: 0x72D2254 Offset: 0x72D2254 VA: 0x72D2254 Slot: 6
	public virtual bool NavigationCanAccess(string navigationName) { }

	// RVA: 0x72D225C Offset: 0x72D225C VA: 0x72D225C
	public void PopNavigationsCannotAccess() { }

	// RVA: 0x72D2724 Offset: 0x72D2724 VA: 0x72D2724 Slot: 7
	public virtual UINavigationData PopNavigation() { }

	// RVA: 0x72D2944 Offset: 0x72D2944 VA: 0x72D2944
	public void CloseNavigation(Type type) { }

	// RVA: 0x72D2AD8 Offset: 0x72D2AD8 VA: 0x72D2AD8
	public void PopToNavigation(Type type) { }

	// RVA: 0x72D2D50 Offset: 0x72D2D50 VA: 0x72D2D50
	private UIBaseNavigationController GetPreviousUINavigationController() { }

	// RVA: 0x72D2DCC Offset: 0x72D2DCC VA: 0x72D2DCC
	public bool HasNavigation(Type type) { }

	// RVA: 0x72D2EC0 Offset: 0x72D2EC0 VA: 0x72D2EC0
	public Type get_CurrentNavigationType() { }

	// RVA: 0x72D2FD8 Offset: 0x72D2FD8 VA: 0x72D2FD8
	public UINavigationData GetCurrentUINavigationData() { }

	// RVA: 0x72D26A8 Offset: 0x72D26A8 VA: 0x72D26A8
	public UIBaseNavigationController GetCurrentUINavigationController() { }

	// RVA: 0x72D30D4 Offset: 0x72D30D4 VA: 0x72D30D4
	public List<UIPopupWindowController> GetInGamePopupWindows() { }

	// RVA: 0x72D30DC Offset: 0x72D30DC VA: 0x72D30DC Slot: 8
	public virtual UIPopupWindowController ShowPopupWindow(Type type, Transform root) { }

	// RVA: 0x72D3548 Offset: 0x72D3548 VA: 0x72D3548
	protected void NotifyInGamePopupWindowListChange() { }

	// RVA: 0x72D3630 Offset: 0x72D3630 VA: 0x72D3630
	public void CloseAllPopups() { }

	// RVA: 0x72D36C8 Offset: 0x72D36C8 VA: 0x72D36C8
	public void CloseAllPopups(Type type) { }

	// RVA: 0x72D37EC Offset: 0x72D37EC VA: 0x72D37EC
	public void CloseInGamePopup(Type type) { }

	// RVA: 0x72D3928 Offset: 0x72D3928 VA: 0x72D3928
	public bool IsIndependentPanel(UIPanel panel) { }

	// RVA: 0x72D39F4 Offset: 0x72D39F4 VA: 0x72D39F4
	public void SetIndependentPanel(UIPanel panel) { }

	// RVA: 0x72D3AC0 Offset: 0x72D3AC0 VA: 0x72D3AC0
	public void RemoveIndependentPanel(UIPanel panel) { }

	// RVA: -1 Offset: -1
	public T Open3DUI<T>(Transform parent, bool isChildCon = false, bool isQueued = false, Type forceType) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79CDA0C Offset: 0x79CDA0C VA: 0x79CDA0C
	|-UIBaseScene.Open3DUI<object>
	*/

	// RVA: -1 Offset: -1
	public T Open3DUI<T>(Transform parent, Vector3 localPosition, EUIAnchor anchor, bool isChildCon = false, bool isQueued = false) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79CDBB4 Offset: 0x79CDBB4 VA: 0x79CDBB4
	|-UIBaseScene.Open3DUI<object>
	*/

	[Obsolete("use OpenUI(Type uiBaseControllerType, Transform parent, bool isChildCon = false, bool noCache = false) instead")]
	// RVA: -1 Offset: -1
	public T OpenUI<T>(Transform parent, bool isChildCon = false, bool noCache = false) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79CDDC4 Offset: 0x79CDDC4 VA: 0x79CDDC4
	|-UIBaseScene.OpenUI<object>
	*/

	// RVA: 0x72D1E40 Offset: 0x72D1E40 VA: 0x72D1E40
	public UIBaseController OpenUI(Type uiBaseControllerType, Transform parent, bool isChildCon = false, bool noCache = false) { }

	// RVA: 0x72C8E24 Offset: 0x72C8E24 VA: 0x72C8E24
	internal UIBaseScene.AsyncUICreationRequest OpenOwnedUIAsync(Type type, Transform parent, Func<bool> valid, Action<UIBaseController> completed, PoolCreationScheduler scheduler, bool requireActiveParent = true) { }

	// RVA: 0x72C8790 Offset: 0x72C8790 VA: 0x72C8790
	public UIBaseController OpenUI(Type type, Transform parent, Vector3 localPosition, EUIAnchor anchor, bool isChildCon = false, bool noCache = false) { }

	[Obsolete("use OpenUI(Type type,Transform parent, Vector3 localPosition, EUIAnchor anchor, bool isChildCon = false, bool noCache = false) instead")]
	// RVA: -1 Offset: -1
	public T OpenUI<T>(Transform parent, Vector3 localPosition, EUIAnchor anchor, bool isChildCon = false, bool noCache = false) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79CDF74 Offset: 0x79CDF74 VA: 0x79CDF74
	|-UIBaseScene.OpenUI<object>
	*/

	// RVA: 0x72D4594 Offset: 0x72D4594 VA: 0x72D4594 Slot: 9
	public virtual void RemoveRootController(UIBaseController uiController) { }

	// RVA: 0x72D429C Offset: 0x72D429C VA: 0x72D429C
	public Transform GetAnchor(Transform parent, EUIAnchor anchor, bool autoCreate = true) { }

	// RVA: 0x72CC428 Offset: 0x72CC428 VA: 0x72CC428
	public void AddUINavigationController(UIBaseNavigationController navigation) { }

	// RVA: 0x72CDB68 Offset: 0x72CDB68 VA: 0x72CDB68
	public void RemoveUINavigationController(UIBaseNavigationController navigation) { }

	// RVA: 0x72D4604 Offset: 0x72D4604 VA: 0x72D4604
	public void RemovePopupWindow(UIPopupWindowController popupWindow) { }

	// RVA: 0x72D4690 Offset: 0x72D4690 VA: 0x72D4690
	public void AddPopupWindow(UIPopupWindowController popupWindow) { }

	// RVA: -1 Offset: -1
	private T CreateUI<T>(bool isChildCon, bool noCache = false) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79CD864 Offset: 0x79CD864 VA: 0x79CD864
	|-UIBaseScene.CreateUI<object>
	*/

	// RVA: 0x72D3BBC Offset: 0x72D3BBC VA: 0x72D3BBC
	private UIBaseController CreateUI(Type uiBaseControllerType, bool isChildCon, bool noCache = false) { }

	// RVA: 0x72D4B5C Offset: 0x72D4B5C VA: 0x72D4B5C
	private static UIBaseController PrepareUIInstance(GameObject go, Type uiBaseControllerType, bool removeRigidbodies = true) { }

	// RVA: 0x72D481C Offset: 0x72D481C VA: 0x72D481C
	public GameObject InstantiateUIPrefab(ResourceID InPrefabResID, bool noCache = false, Type type, bool dontDestroy = false) { }

	// RVA: 0x72D4DC8 Offset: 0x72D4DC8 VA: 0x72D4DC8 Slot: 10
	protected virtual Transform FindUIRoot() { }

	// RVA: 0x72CEF10 Offset: 0x72CEF10 VA: 0x72CEF10
	private UISprite GetNavigationTransferMask() { }

	// RVA: 0x72D4E20 Offset: 0x72D4E20 VA: 0x72D4E20
	public bool PlayTransferTweenAlpha() { }

	// RVA: 0x72D4FC8 Offset: 0x72D4FC8 VA: 0x72D4FC8
	public void SetPreviousActiveGroup(ulong requestCurGroup = 0, byte groupSort = 0) { }

	// RVA: 0x72D56E8 Offset: 0x72D56E8 VA: 0x72D56E8 Slot: 11
	public virtual void SetActiveGroup(ulong InActiveGroupParam, bool immediate = false, bool isForceRefresh = false, byte groupSort = 0) { }

	[IteratorStateMachine]
	// RVA: 0x72D5908 Offset: 0x72D5908 VA: 0x72D5908
	protected IEnumerator SetActiveGroupFCoroutine() { }

	// RVA: 0x72D520C Offset: 0x72D520C VA: 0x72D520C
	private void SetActiveGroupInternal(UInt128 InActiveGroup, bool immediate = false) { }

	[IteratorStateMachine]
	// RVA: 0x72D5988 Offset: 0x72D5988 VA: 0x72D5988
	private IEnumerator SetActiveGroupInternalFCO() { }

	// RVA: 0x72D5A08 Offset: 0x72D5A08 VA: 0x72D5A08
	public UInt128 CurActiveGroup() { }

	// RVA: 0x72D5A88 Offset: 0x72D5A88 VA: 0x72D5A88
	public bool IsGroupActive(UInt128 flag) { }

	// RVA: 0x72D5B60 Offset: 0x72D5B60 VA: 0x72D5B60 Slot: 12
	protected virtual void OnInit() { }

	// RVA: 0x72D5B64 Offset: 0x72D5B64 VA: 0x72D5B64 Slot: 13
	protected virtual void OnDestory() { }

	// RVA: 0x72D5B68 Offset: 0x72D5B68 VA: 0x72D5B68 Slot: 14
	public virtual bool UseUIPreInstancePool() { }

	// RVA: 0x72D5B70 Offset: 0x72D5B70 VA: 0x72D5B70 Slot: 15
	public virtual bool UseInGamePreInstancePoolReturn() { }

	// RVA: 0x72D5B78 Offset: 0x72D5B78 VA: 0x72D5B78
	public float GetPixelSizeAdjustment() { }

	// RVA: 0x72D5C1C Offset: 0x72D5C1C VA: 0x72D5C1C
	public void RegisterEscapeHandle(UIBaseScene.EscapeHandle handle) { }

	// RVA: 0x72D5D3C Offset: 0x72D5D3C VA: 0x72D5D3C
	public void UnRegisterEscapeHandle(UIBaseScene.EscapeHandle handle) { }

	// RVA: 0x72D5DC4 Offset: 0x72D5DC4 VA: 0x72D5DC4
	public bool DispatchEscapeHandle() { }

	// RVA: 0x72D5E88 Offset: 0x72D5E88 VA: 0x72D5E88
	public float GetDefaultScreenRatio() { }

	// RVA: 0x72D5E98 Offset: 0x72D5E98 VA: 0x72D5E98
	public void RegisterEnterHandle(UIBaseScene.EnterHandle handle) { }

	// RVA: 0x72D5FB8 Offset: 0x72D5FB8 VA: 0x72D5FB8
	public void UnRegisterEnterHandle(UIBaseScene.EnterHandle handle) { }

	// RVA: 0x72D6040 Offset: 0x72D6040 VA: 0x72D6040
	public bool DispatchEnterHandle() { }

	// RVA: 0x72D6130 Offset: 0x72D6130 VA: 0x72D6130
	public void SetBGBlur(UIPopupWindowBGBlur blur) { }

	// RVA: 0x72D6138 Offset: 0x72D6138 VA: 0x72D6138
	public void ExecuteBGBlur(GameObject root) { }

	// RVA: 0x72CC938 Offset: 0x72CC938 VA: 0x72CC938
	public void ExecuteBGBlur(List<GameObject> roots) { }

	// RVA: 0x72D61F8 Offset: 0x72D61F8 VA: 0x72D61F8
	public void ForceExecuteBGBlur() { }

	// RVA: 0x72D62B0 Offset: 0x72D62B0 VA: 0x72D62B0
	public RenderTexture ForceExecuteBGBlurWithBackup() { }

	// RVA: 0x72D6408 Offset: 0x72D6408 VA: 0x72D6408
	public static void RestoreBGBlurOrRegrab(UIBaseScene scene, ref RenderTexture backup, UIBaseNavigationController navigation) { }

	// RVA: 0x72D655C Offset: 0x72D655C VA: 0x72D655C
	public UIBaseController GetOpenUIByType(Type uiType) { }

	// RVA: 0x72D664C Offset: 0x72D664C VA: 0x72D664C
	public bool PlayUIFly(string fromUIName, string fromViewName, string toUIName, string toViewName, ResourceID fxResource, Action endCallBack, float speed = 1, float fromAlpha = 1, float toAlpha = 1, float fromScale = 1, float toScale = 1, float endHoldTime = 0) { }

	// RVA: 0x72D68BC Offset: 0x72D68BC VA: 0x72D68BC
	public bool PlayUIFly(Vector3 fromPoint, Vector3 toPoint, ResourceID fxResource, Action endCallBack, float speed = 1, float fromAlpha = 1, float toAlpha = 1, float fromScale = 1, float toScale = 1, float delay = 0) { }

	// RVA: 0x72D6B1C Offset: 0x72D6B1C VA: 0x72D6B1C
	public void .ctor() { }

	// RVA: 0x72D6E2C Offset: 0x72D6E2C VA: 0x72D6E2C
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class EscapeHandle : MulticastDelegate // TypeDefIndex: 39326
{

	// Methods

	// RVA: 0x72D6FB0 Offset: 0x72D6FB0 VA: 0x72D6FB0
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x72D7050 Offset: 0x72D7050 VA: 0x72D7050 Slot: 13
	public virtual bool Invoke();

	// RVA: 0x72D7064 Offset: 0x72D7064 VA: 0x72D7064 Slot: 14
	public virtual IAsyncResult BeginInvoke(AsyncCallback callback, object object);

	// RVA: 0x72D70BC Offset: 0x72D70BC VA: 0x72D70BC Slot: 15
	public virtual bool EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class EnterHandle : MulticastDelegate // TypeDefIndex: 39327
{

	// Methods

	// RVA: 0x72D7168 Offset: 0x72D7168 VA: 0x72D7168
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x72D7208 Offset: 0x72D7208 VA: 0x72D7208 Slot: 13
	public virtual bool Invoke();

	// RVA: 0x72D721C Offset: 0x72D721C VA: 0x72D721C Slot: 14
	public virtual IAsyncResult BeginInvoke(AsyncCallback callback, object object);

	// RVA: 0x72D7274 Offset: 0x72D7274 VA: 0x72D7274 Slot: 15
	public virtual bool EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class AsyncUICreationRequest // TypeDefIndex: 39328
{

	// Fields
	internal uint ResourceTicket; // 0x10
	internal Func<bool> Valid; // 0x18
	internal Action<UIBaseController> Completed; // 0x20
	internal Action ResourceCancel; // 0x28
	[CompilerGenerated]
	private bool <IsPending>k__BackingField; // 0x30
	[CompilerGenerated]
	private float <CreationStartedAt>k__BackingField; // 0x34

	// Properties
	public bool IsPending { get; set; }
	internal float CreationStartedAt { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x72D72A0 Offset: 0x72D72A0 VA: 0x72D72A0
	public bool get_IsPending() { }

	[CompilerGenerated]
	// RVA: 0x72D72A8 Offset: 0x72D72A8 VA: 0x72D72A8
	private void set_IsPending(bool value) { }

	[CompilerGenerated]
	// RVA: 0x72D72B0 Offset: 0x72D72B0 VA: 0x72D72B0
	internal float get_CreationStartedAt() { }

	[CompilerGenerated]
	// RVA: 0x72D72B8 Offset: 0x72D72B8 VA: 0x72D72B8
	private void set_CreationStartedAt(float value) { }

	// RVA: 0x72D72C0 Offset: 0x72D72C0 VA: 0x72D72C0
	internal void MarkCreationStarted() { }

	// RVA: 0x72D72E8 Offset: 0x72D72E8 VA: 0x72D72E8
	internal void .ctor(Func<bool> valid, Action<UIBaseController> completed) { }

	// RVA: 0x72D7350 Offset: 0x72D7350 VA: 0x72D7350
	internal bool CheckValid() { }

	// RVA: 0x72D7564 Offset: 0x72D7564 VA: 0x72D7564
	internal void Finish(UIBaseController controller) { }

	// RVA: 0x72D73C0 Offset: 0x72D73C0 VA: 0x72D73C0
	public void Cancel() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 39329
{

	// Fields
	public static readonly UIBaseScene.<>c <>9; // 0x0
	public static Action <>9__73_4; // 0x8

	// Methods

	// RVA: 0x72D767C Offset: 0x72D767C VA: 0x72D767C
	private static void .cctor() { }

	// RVA: 0x72D76E0 Offset: 0x72D76E0 VA: 0x72D76E0
	public void .ctor() { }

	// RVA: 0x72D76E8 Offset: 0x72D76E8 VA: 0x72D76E8
	internal void <OpenOwnedUIAsync>b__73_4() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass118_0 // TypeDefIndex: 39330
{

	// Fields
	public Type uiType; // 0x10

	// Methods

	// RVA: 0x72D76EC Offset: 0x72D76EC VA: 0x72D76EC
	public void .ctor() { }

	// RVA: 0x72D76F4 Offset: 0x72D76F4 VA: 0x72D76F4
	internal bool <GetOpenUIByType>b__0(UIBaseController c) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass73_0 // TypeDefIndex: 39331
{

	// Fields
	public UIBaseScene <>4__this; // 0x10
	public Transform parent; // 0x18
	public bool requireActiveParent; // 0x20
	public Func<bool> valid; // 0x28
	public bool resourceCompleted; // 0x30
	public UIBaseScene.AsyncUICreationRequest request; // 0x38
	public Type type; // 0x40
	public PoolCreationScheduler scheduler; // 0x48
	public Action<uint, bool, Object> resourceLoaded; // 0x50

	// Methods

	// RVA: 0x72D7798 Offset: 0x72D7798 VA: 0x72D7798
	public void .ctor() { }

	// RVA: 0x72D77A0 Offset: 0x72D77A0 VA: 0x72D77A0
	internal bool <OpenOwnedUIAsync>b__0() { }

	// RVA: 0x72D78FC Offset: 0x72D78FC VA: 0x72D78FC
	internal void <OpenOwnedUIAsync>b__1(uint ticket, bool success, Object resource) { }

	// RVA: 0x72D7CE4 Offset: 0x72D7CE4 VA: 0x72D7CE4
	internal void <OpenOwnedUIAsync>b__3() { }

	// RVA: 0x72D7D70 Offset: 0x72D7D70 VA: 0x72D7D70
	internal void <OpenOwnedUIAsync>b__6(bool success, Object resource) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass73_1 // TypeDefIndex: 39332
{

	// Fields
	public GameObject prefab; // 0x10
	public UIBaseScene.<>c__DisplayClass73_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x72D7CDC Offset: 0x72D7CDC VA: 0x72D7CDC
	public void .ctor() { }

	// RVA: 0x72D7DA0 Offset: 0x72D7DA0 VA: 0x72D7DA0
	internal void <OpenOwnedUIAsync>b__2(Action finished) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass73_2 // TypeDefIndex: 39333
{

	// Fields
	public Action finished; // 0x10
	public UIBaseScene.<>c__DisplayClass73_1 CS$<>8__locals2; // 0x18

	// Methods

	// RVA: 0x72D80A8 Offset: 0x72D80A8 VA: 0x72D80A8
	public void .ctor() { }

	// RVA: 0x72D8104 Offset: 0x72D8104 VA: 0x72D8104
	internal void <OpenOwnedUIAsync>b__5(GameObject go) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass89_0 // TypeDefIndex: 39334
{

	// Fields
	public UInt128 requestCurGroup128; // 0x10

	// Methods

	// RVA: 0x72D8968 Offset: 0x72D8968 VA: 0x72D8968
	public void .ctor() { }

	// RVA: 0x72D8970 Offset: 0x72D8970 VA: 0x72D8970
	internal bool <SetPreviousActiveGroup>b__0(UInt128 a) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <SetActiveGroupFCoroutine>d__92 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 39335
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIBaseScene <>4__this; // 0x20
	private List.Enumerator<UIBaseController> <>7__wrap1; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x72D8988 Offset: 0x72D8988 VA: 0x72D8988
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x72D89B4 Offset: 0x72D89B4 VA: 0x72D89B4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x72D8A2C Offset: 0x72D8A2C VA: 0x72D8A2C Slot: 6
	private bool MoveNext() { }

	// RVA: 0x72D8CF4 Offset: 0x72D8CF4 VA: 0x72D8CF4
	private void <>m__Finally1() { }

	[DebuggerHidden]
	// RVA: 0x72D8D84 Offset: 0x72D8D84 VA: 0x72D8D84 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x72D8D8C Offset: 0x72D8D8C VA: 0x72D8D8C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x72D8DCC Offset: 0x72D8DCC VA: 0x72D8DCC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <SetActiveGroupInternalFCO>d__97 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 39336
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIBaseScene <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x72D8DD4 Offset: 0x72D8DD4 VA: 0x72D8DD4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x72D8E00 Offset: 0x72D8E00 VA: 0x72D8E00 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x72D8E04 Offset: 0x72D8E04 VA: 0x72D8E04 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x72D9248 Offset: 0x72D9248 VA: 0x72D9248 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x72D9250 Offset: 0x72D9250 VA: 0x72D9250 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x72D9290 Offset: 0x72D9290 VA: 0x72D9290 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
