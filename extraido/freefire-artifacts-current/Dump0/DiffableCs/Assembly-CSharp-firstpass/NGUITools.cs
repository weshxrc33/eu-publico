// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[Extension]
public static class NGUITools // TypeDefIndex: 41628
{

	// Fields
	private static AudioListener mListener; // 0x0
	private static bool mLoaded; // 0x8
	private static float mGlobalVolume; // 0xC
	public static NGUITools.OnLogCallback OnLog; // 0x10
	public static bool IsUltraWideScreen; // 0x18
	public static bool m_HasNotch; // 0x19
	public static float notchWidth; // 0x1C
	public static float NotchSizeForAndroid; // 0x20
	public static float NotchSizeForiOS; // 0x24
	public static float NotchForAndroidThreshold; // 0x28
	public static float uiRootDefaultWidth; // 0x2C
	public static float uiRootDefaultHeight; // 0x30
	public static float uiRootDefaultAspect; // 0x34
	public static float mScreenToFullRatio; // 0x38
	public static bool OptGetCompnentsGc; // 0x3C
	private static List<UIWidget> s_SharedWidgetList; // 0x40
	private static float mLastTimestamp; // 0x48
	private static AudioClip mLastClip; // 0x50
	private static Dictionary<Type, string> mTypeNames; // 0x58
	private static List<UIWidget> m_UIWidget; // 0x60
	private static Vector3[] mSides; // 0x68
	public static KeyCode[] keys; // 0x70
	private static Dictionary<string, UIWidget> mWidgets; // 0x78
	private static UIPanel mRoot; // 0x80
	private static GameObject mGo; // 0x88
	private static ColorSpace mColorSpace; // 0x90

	// Properties
	public static float soundVolume { get; set; }
	public static float ScreenToFullScreenRatio { get; }
	public static bool fileAccess { get; }
	public static string clipboard { get; set; }
	public static Vector2 screenSize { get; }

	// Methods

	// RVA: 0x14BA8B4 Offset: 0x14BA8B4 VA: 0x14BA8B4
	public static float get_soundVolume() { }

	// RVA: 0x14BA9AC Offset: 0x14BA9AC VA: 0x14BA9AC
	public static void set_soundVolume(float value) { }

	// RVA: 0x14BAA88 Offset: 0x14BAA88 VA: 0x14BAA88
	public static float GetScreenRatio() { }

	// RVA: 0x14BAC00 Offset: 0x14BAC00 VA: 0x14BAC00
	public static float get_ScreenToFullScreenRatio() { }

	// RVA: 0x14BAC7C Offset: 0x14BAC7C VA: 0x14BAC7C
	public static float ScreenSafeZoneRatio() { }

	// RVA: 0x14BACF0 Offset: 0x14BACF0 VA: 0x14BACF0
	public static bool get_fileAccess() { }

	// RVA: 0x14BAD50 Offset: 0x14BAD50 VA: 0x14BAD50
	public static AudioSource PlaySound(AudioClip clip) { }

	// RVA: 0x14BB508 Offset: 0x14BB508 VA: 0x14BB508
	public static AudioSource PlaySound(AudioClip clip, float volume) { }

	// RVA: 0x14BADB8 Offset: 0x14BADB8 VA: 0x14BADB8
	public static AudioSource PlaySound(AudioClip clip, float volume, float pitch) { }

	// RVA: 0x14BB57C Offset: 0x14BB57C VA: 0x14BB57C
	public static int RandomRange(int min, int max) { }

	// RVA: 0x14BB594 Offset: 0x14BB594 VA: 0x14BB594
	public static string GetHierarchy(GameObject obj) { }

	// RVA: -1 Offset: -1
	public static T[] FindActive<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7970F8C Offset: 0x7970F8C VA: 0x7970F8C
	|-NGUITools.FindActive<object>
	*/

	// RVA: 0x14B9E64 Offset: 0x14B9E64 VA: 0x14B9E64
	public static Camera FindCameraForLayer(int layer) { }

	// RVA: 0x14BB710 Offset: 0x14BB710 VA: 0x14BB710
	public static void AddWidgetCollider(GameObject go) { }

	// RVA: 0x14BB798 Offset: 0x14BB798 VA: 0x14BB798
	public static void AddWidgetCollider(GameObject go, bool considerInactive) { }

	// RVA: 0x14BC134 Offset: 0x14BC134 VA: 0x14BC134
	public static void UpdateWidgetCollider(GameObject go) { }

	// RVA: 0x14BC1BC Offset: 0x14BC1BC VA: 0x14BC1BC
	public static void UpdateWidgetCollider(GameObject go, bool considerInactive) { }

	// RVA: 0x14BBBE4 Offset: 0x14BBBE4 VA: 0x14BBBE4
	public static void UpdateWidgetCollider(BoxCollider box, bool considerInactive) { }

	// RVA: 0x14BBEF0 Offset: 0x14BBEF0 VA: 0x14BBEF0
	public static void UpdateWidgetCollider(BoxCollider2D box, bool considerInactive) { }

	// RVA: -1 Offset: -1
	public static string GetTypeName<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7971374 Offset: 0x7971374 VA: 0x7971374
	|-NGUITools.GetTypeName<object>
	|
	|-RVA: 0x79714D8 Offset: 0x79714D8 VA: 0x79714D8
	|-NGUITools.GetTypeName<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x14BC3B0 Offset: 0x14BC3B0 VA: 0x14BC3B0
	public static string GetTypeName(Object obj) { }

	// RVA: 0x14BC520 Offset: 0x14BC520 VA: 0x14BC520
	public static void RegisterUndo(Object obj, string name) { }

	// RVA: 0x14BC524 Offset: 0x14BC524 VA: 0x14BC524
	public static void CheckForPrefabStage(GameObject gameObject) { }

	// RVA: 0x14BC528 Offset: 0x14BC528 VA: 0x14BC528
	public static void SetDirty(Object obj) { }

	[Extension]
	// RVA: 0x14BC52C Offset: 0x14BC52C VA: 0x14BC52C
	public static GameObject AddChild(GameObject parent) { }

	[Extension]
	// RVA: 0x14BC5B4 Offset: 0x14BC5B4 VA: 0x14BC5B4
	public static GameObject AddChild(GameObject parent, bool undo) { }

	[Extension]
	// RVA: 0x14BC7A0 Offset: 0x14BC7A0 VA: 0x14BC7A0
	public static GameObject AddChild(GameObject parent, GameObject prefab) { }

	// RVA: 0x14BC9AC Offset: 0x14BC9AC VA: 0x14BC9AC
	public static int CalculateRaycastDepth(GameObject go) { }

	// RVA: 0x14BCCB4 Offset: 0x14BCCB4 VA: 0x14BCCB4
	public static int CalculateNextDepth(GameObject go) { }

	// RVA: 0x14BCDC4 Offset: 0x14BCDC4 VA: 0x14BCDC4
	public static int CalculateNextDepth(GameObject go, bool ignoreChildrenWithColliders) { }

	// RVA: 0x14BD04C Offset: 0x14BD04C VA: 0x14BD04C
	public static int AdjustDepth(GameObject go, int adjustment) { }

	// RVA: 0x14BD320 Offset: 0x14BD320 VA: 0x14BD320
	public static void BringForward(GameObject go) { }

	// RVA: 0x14BD6A0 Offset: 0x14BD6A0 VA: 0x14BD6A0
	public static void PushBack(GameObject go) { }

	// RVA: 0x14BD80C Offset: 0x14BD80C VA: 0x14BD80C
	public static void NormalizeDepths() { }

	// RVA: 0x14BD60C Offset: 0x14BD60C VA: 0x14BD60C
	public static void NormalizeWidgetDepths() { }

	// RVA: 0x14BDA0C Offset: 0x14BDA0C VA: 0x14BDA0C
	public static void NormalizeWidgetDepths(GameObject go) { }

	// RVA: 0x14BD8F0 Offset: 0x14BD8F0 VA: 0x14BD8F0
	public static void NormalizeWidgetDepths(UIWidget[] list) { }

	// RVA: 0x14BD48C Offset: 0x14BD48C VA: 0x14BD48C
	public static void NormalizePanelDepths() { }

	// RVA: 0x14BDAA4 Offset: 0x14BDAA4 VA: 0x14BDAA4
	public static UIPanel CreateUI(bool advanced3D) { }

	// RVA: 0x14BE794 Offset: 0x14BE794 VA: 0x14BE794
	public static UIPanel CreateUI(bool advanced3D, int layer) { }

	// RVA: 0x14BDB0C Offset: 0x14BDB0C VA: 0x14BDB0C
	public static UIPanel CreateUI(Transform trans, bool advanced3D, int layer) { }

	[Extension]
	// RVA: 0x14BE9A0 Offset: 0x14BE9A0 VA: 0x14BE9A0
	public static void SetChildLayer(Transform t, int layer) { }

	[Extension]
	// RVA: -1 Offset: -1
	public static T AddChild<T>(GameObject parent) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x796FF60 Offset: 0x796FF60 VA: 0x796FF60
	|-NGUITools.AddChild<object>
	*/

	[Extension]
	// RVA: -1 Offset: -1
	public static T AddChild<T>(GameObject parent, bool undo) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79701C8 Offset: 0x79701C8 VA: 0x79701C8
	|-NGUITools.AddChild<object>
	*/

	[Extension]
	// RVA: -1 Offset: -1
	public static T AddWidget<T>(GameObject go, int depth = 259981313) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7970520 Offset: 0x7970520 VA: 0x7970520
	|-NGUITools.AddWidget<object>
	*/

	[Extension]
	// RVA: 0x14BEA84 Offset: 0x14BEA84 VA: 0x14BEA84
	public static UISprite AddSprite(GameObject go, UIAtlas atlas, string spriteName, int depth = 251658498) { }

	// RVA: 0x14BEC20 Offset: 0x14BEC20 VA: 0x14BEC20
	public static GameObject GetRoot(GameObject go) { }

	// RVA: -1 Offset: -1
	public static T FindInParents<T>(GameObject go) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79710C4 Offset: 0x79710C4 VA: 0x79710C4
	|-NGUITools.FindInParents<object>
	*/

	// RVA: -1 Offset: -1
	public static T FindInParents<T>(Transform trans) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79712A8 Offset: 0x79712A8 VA: 0x79712A8
	|-NGUITools.FindInParents<object>
	*/

	// RVA: 0x14BECD4 Offset: 0x14BECD4 VA: 0x14BECD4
	public static void Destroy(Object obj) { }

	[Extension]
	// RVA: 0x14BEF60 Offset: 0x14BEF60 VA: 0x14BEF60
	public static void DestroyChildren(Transform t) { }

	// RVA: 0x14BF0E4 Offset: 0x14BF0E4 VA: 0x14BF0E4
	public static void DestroyImmediate(Object obj) { }

	// RVA: 0x14BF238 Offset: 0x14BF238 VA: 0x14BF238
	public static void Broadcast(string funcName) { }

	// RVA: 0x14BF368 Offset: 0x14BF368 VA: 0x14BF368
	public static void Broadcast(string funcName, object param) { }

	// RVA: 0x14BE840 Offset: 0x14BE840 VA: 0x14BE840
	public static bool IsChild(Transform parent, Transform child) { }

	// RVA: 0x14BF4A0 Offset: 0x14BF4A0 VA: 0x14BF4A0
	private static void Activate(Transform t) { }

	// RVA: 0x14BF578 Offset: 0x14BF578 VA: 0x14BF578
	private static void Activate(Transform t, bool compatibilityMode) { }

	// RVA: 0x14BF6E4 Offset: 0x14BF6E4 VA: 0x14BF6E4
	private static void Deactivate(Transform t) { }

	// RVA: 0x14AE2F8 Offset: 0x14AE2F8 VA: 0x14AE2F8
	public static void SetActive(GameObject go, bool state) { }

	// RVA: 0x14AF7A4 Offset: 0x14AF7A4 VA: 0x14AF7A4
	public static void SetActive(GameObject go, bool state, bool compatibilityMode) { }

	[DebuggerStepThrough]
	[DebuggerHidden]
	// RVA: 0x14BF768 Offset: 0x14BF768 VA: 0x14BF768
	private static void CallCreatePanel(Transform t) { }

	// RVA: 0x14BFA3C Offset: 0x14BFA3C VA: 0x14BFA3C
	public static void SetActiveChildren(GameObject go, bool state) { }

	[Obsolete("Use NGUITools.GetActive instead")]
	// RVA: 0x14BFBE0 Offset: 0x14BFBE0 VA: 0x14BFBE0
	public static bool IsActive(Behaviour mb) { }

	[DebuggerStepThrough]
	[DebuggerHidden]
	// RVA: 0x14AC418 Offset: 0x14AC418 VA: 0x14AC418
	public static bool GetActive(Behaviour mb) { }

	[DebuggerStepThrough]
	[DebuggerHidden]
	// RVA: 0x14B1650 Offset: 0x14B1650 VA: 0x14B1650
	public static bool GetActive(GameObject go) { }

	[DebuggerHidden]
	[DebuggerStepThrough]
	// RVA: 0x14BF6CC Offset: 0x14BF6CC VA: 0x14BF6CC
	public static void SetActiveSelf(GameObject go, bool state) { }

	// RVA: 0x14BFCB4 Offset: 0x14BFCB4 VA: 0x14BFCB4
	public static void SetLayer(GameObject go, int layer) { }

	// RVA: 0x14BFDA4 Offset: 0x14BFDA4 VA: 0x14BFDA4
	public static Vector3 Round(Vector3 v) { }

	// RVA: 0x14BFF9C Offset: 0x14BFF9C VA: 0x14BFF9C
	public static void MakePixelPerfect(Transform t) { }

	[Extension]
	// RVA: 0x14C0234 Offset: 0x14C0234 VA: 0x14C0234
	public static void FitOnScreen(Camera cam, Transform transform, Vector3 pos) { }

	[Extension]
	// RVA: 0x14C0340 Offset: 0x14C0340 VA: 0x14C0340
	public static void FitOnScreen(Camera cam, Transform transform, Transform content, Vector3 pos) { }

	[Extension]
	// RVA: 0x14C03F8 Offset: 0x14C03F8 VA: 0x14C03F8
	public static void FitOnScreen(Camera cam, Transform transform, Transform content, Vector3 pos, out Bounds bounds) { }

	// RVA: 0x14C0784 Offset: 0x14C0784 VA: 0x14C0784
	public static bool Save(string fileName, byte[] bytes) { }

	// RVA: 0x14C0A28 Offset: 0x14C0A28 VA: 0x14C0A28
	public static byte[] Load(string fileName) { }

	// RVA: 0x14C0B80 Offset: 0x14C0B80 VA: 0x14C0B80
	public static Color ApplyPMA(Color c) { }

	// RVA: 0x14C0BA4 Offset: 0x14C0BA4 VA: 0x14C0BA4
	public static void MarkParentAsChanged(GameObject go) { }

	// RVA: 0x14C0C6C Offset: 0x14C0C6C VA: 0x14C0C6C
	public static string get_clipboard() { }

	// RVA: 0x14C0CDC Offset: 0x14C0CDC VA: 0x14C0CDC
	public static void set_clipboard(string value) { }

	[Obsolete("Use NGUIText.EncodeColor instead")]
	// RVA: 0x14C0D68 Offset: 0x14C0D68 VA: 0x14C0D68
	public static string EncodeColor(Color c) { }

	[Obsolete("Use NGUIText.ParseColor instead")]
	// RVA: 0x14C0DEC Offset: 0x14C0DEC VA: 0x14C0DEC
	public static Color ParseColor(string text, int offset) { }

	[Obsolete("Use NGUIText.StripSymbols instead")]
	// RVA: 0x14C0E58 Offset: 0x14C0E58 VA: 0x14C0E58
	public static string StripSymbols(string text) { }

	[Extension]
	// RVA: -1 Offset: -1
	public static T AddMissingComponent<T>(GameObject go) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7970438 Offset: 0x7970438 VA: 0x7970438
	|-NGUITools.AddMissingComponent<object>
	*/

	[Extension]
	// RVA: 0x14C0EE0 Offset: 0x14C0EE0 VA: 0x14C0EE0
	public static Vector3[] GetSides(Camera cam) { }

	[Extension]
	// RVA: 0x14C1080 Offset: 0x14C1080 VA: 0x14C1080
	public static Vector3[] GetSides(Camera cam, float depth) { }

	[Extension]
	// RVA: 0x14C1168 Offset: 0x14C1168 VA: 0x14C1168
	public static Vector3[] GetSides(Camera cam, Transform relativeTo) { }

	[Extension]
	// RVA: 0x14C1278 Offset: 0x14C1278 VA: 0x14C1278
	public static void GetSides(Camera cam, Vector3[] dst, Transform relativeTo) { }

	[Extension]
	// RVA: 0x14C0FEC Offset: 0x14C0FEC VA: 0x14C0FEC
	public static Vector3[] GetSides(Camera cam, float depth, Transform relativeTo) { }

	[Extension]
	// RVA: 0x14C1328 Offset: 0x14C1328 VA: 0x14C1328
	public static void GetSides(Camera cam, Vector3[] dst, float depth, Transform relativeTo) { }

	[Extension]
	// RVA: 0x14C1900 Offset: 0x14C1900 VA: 0x14C1900
	public static Vector3[] GetWorldCorners(Camera cam) { }

	[Extension]
	// RVA: 0x14C1F14 Offset: 0x14C1F14 VA: 0x14C1F14
	public static Vector3[] GetWorldCorners(Camera cam, float depth) { }

	[Extension]
	// RVA: 0x14C1F88 Offset: 0x14C1F88 VA: 0x14C1F88
	public static Vector3[] GetWorldCorners(Camera cam, Transform relativeTo) { }

	[Extension]
	// RVA: 0x14C199C Offset: 0x14C199C VA: 0x14C199C
	public static Vector3[] GetWorldCorners(Camera cam, float depth, Transform relativeTo) { }

	// RVA: 0x14C2030 Offset: 0x14C2030 VA: 0x14C2030
	public static string GetFuncName(object obj, string method) { }

	// RVA: -1 Offset: -1
	public static void Execute<T>(GameObject go, string funcName) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7970D18 Offset: 0x7970D18 VA: 0x7970D18
	|-NGUITools.Execute<object>
	*/

	// RVA: -1 Offset: -1
	public static void ExecuteAll<T>(GameObject root, string funcName) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7970E10 Offset: 0x7970E10 VA: 0x7970E10
	|-NGUITools.ExecuteAll<object>
	*/

	// RVA: 0x14C2138 Offset: 0x14C2138 VA: 0x14C2138
	public static void ImmediatelyCreateDrawCalls(GameObject root) { }

	// RVA: 0x14C2254 Offset: 0x14C2254 VA: 0x14C2254
	public static Vector2 RawScreenSize() { }

	// RVA: 0x14BAB00 Offset: 0x14BAB00 VA: 0x14BAB00
	public static Vector2 get_screenSize() { }

	// RVA: 0x14C2330 Offset: 0x14C2330 VA: 0x14C2330
	public static string KeyToCaption(KeyCode key) { }

	// RVA: -1 Offset: -1
	public static T Draw<T>(string id, NGUITools.OnInitFunc<T> onInit) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7970648 Offset: 0x7970648 VA: 0x7970648
	|-NGUITools.Draw<object>
	*/

	[Extension]
	// RVA: 0x14C3784 Offset: 0x14C3784 VA: 0x14C3784
	public static Color GammaToLinearSpace(Color c) { }

	[Extension]
	// RVA: 0x14C38EC Offset: 0x14C38EC VA: 0x14C38EC
	public static Color GammaToLinearSpace(Vector4 v) { }

	// RVA: 0x14C3A54 Offset: 0x14C3A54 VA: 0x14C3A54
	private static void .cctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public sealed class OnLogCallback : MulticastDelegate // TypeDefIndex: 41626
{

	// Methods

	// RVA: 0x14C3D2C Offset: 0x14C3D2C VA: 0x14C3D2C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x14C3DD0 Offset: 0x14C3DD0 VA: 0x14C3DD0 Slot: 13
	public virtual void Invoke(DebugLogType type, string content);

	// RVA: 0x14C3DE4 Offset: 0x14C3DE4 VA: 0x14C3DE4 Slot: 14
	public virtual IAsyncResult BeginInvoke(DebugLogType type, string content, AsyncCallback callback, object object);

	// RVA: 0x14C3EA4 Offset: 0x14C3EA4 VA: 0x14C3EA4 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public sealed class OnInitFunc<T> : MulticastDelegate // TypeDefIndex: 41627
{

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(object object, IntPtr method) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84A2AE4 Offset: 0x84A2AE4 VA: 0x84A2AE4
	|-NGUITools.OnInitFunc<object>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public virtual void Invoke(T w);
	/* GenericInstMethod :
	|
	|-RVA: 0x84A2C08 Offset: 0x84A2C08 VA: 0x84A2C08
	|-NGUITools.OnInitFunc<object>.Invoke
	*/

	// RVA: -1 Offset: -1 Slot: 14
	public virtual IAsyncResult BeginInvoke(T w, AsyncCallback callback, object object);
	/* GenericInstMethod :
	|
	|-RVA: 0x84A2C1C Offset: 0x84A2C1C VA: 0x84A2C1C
	|-NGUITools.OnInitFunc<object>.BeginInvoke
	*/

	// RVA: -1 Offset: -1 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
	/* GenericInstMethod :
	|
	|-RVA: 0x84A2C6C Offset: 0x84A2C6C VA: 0x84A2C6C
	|-NGUITools.OnInitFunc<object>.EndInvoke
	*/
}
