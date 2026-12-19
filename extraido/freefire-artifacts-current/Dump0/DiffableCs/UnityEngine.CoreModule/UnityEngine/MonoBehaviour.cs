// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[NativeHeader("Runtime/Mono/MonoBehaviour.h")]
[NativeHeader("Runtime/Scripting/DelayedCallUtility.h")]
[NativeHeader("Runtime/Mono/MonoScript.h")]
[RequiredByNativeCode]
[ExtensionOfNativeClass]
public class MonoBehaviour : Behaviour // TypeDefIndex: 42439
{

	// Fields
	private CancellationTokenSource m_CancellationTokenSource; // 0x18

	// Properties
	public CancellationToken destroyCancellationToken { get; }
	public bool useGUILayout { get; set; }

	// Methods

	// RVA: 0x8D9DD34 Offset: 0x8D9DD34 VA: 0x8D9DD34
	public CancellationToken get_destroyCancellationToken() { }

	[RequiredByNativeCode]
	// RVA: 0x8D9E058 Offset: 0x8D9E058 VA: 0x8D9E058
	private void RaiseCancellation() { }

	// RVA: 0x8D9E06C Offset: 0x8D9E06C VA: 0x8D9E06C
	public bool IsInvoking() { }

	// RVA: 0x8D9E10C Offset: 0x8D9E10C VA: 0x8D9E10C
	public void CancelInvoke() { }

	// RVA: 0x8D9E1AC Offset: 0x8D9E1AC VA: 0x8D9E1AC
	public void Invoke(string methodName, float time) { }

	// RVA: 0x8D9E2AC Offset: 0x8D9E2AC VA: 0x8D9E2AC
	public void InvokeRepeating(string methodName, float time, float repeatRate) { }

	// RVA: 0x8D9E408 Offset: 0x8D9E408 VA: 0x8D9E408
	public void CancelInvoke(string methodName) { }

	// RVA: 0x8D9E4D0 Offset: 0x8D9E4D0 VA: 0x8D9E4D0
	public bool IsInvoking(string methodName) { }

	[ExcludeFromDocs]
	// RVA: 0x8D9E598 Offset: 0x8D9E598 VA: 0x8D9E598
	public Coroutine StartCoroutine(string methodName) { }

	// RVA: 0x8D9E5A0 Offset: 0x8D9E5A0 VA: 0x8D9E5A0
	public Coroutine StartCoroutine(string methodName, object value) { }

	// RVA: 0x8D9E780 Offset: 0x8D9E780 VA: 0x8D9E780
	public Coroutine StartCoroutine(IEnumerator routine) { }

	[Obsolete("StartCoroutine_Auto has been deprecated. Use StartCoroutine instead (UnityUpgradable) -> StartCoroutine([mscorlib] System.Collections.IEnumerator)", false)]
	// RVA: 0x8D9E90C Offset: 0x8D9E90C VA: 0x8D9E90C
	public Coroutine StartCoroutine_Auto(IEnumerator routine) { }

	// RVA: 0x8D9E910 Offset: 0x8D9E910 VA: 0x8D9E910
	public void StopCoroutine(IEnumerator routine) { }

	// RVA: 0x8D9EA9C Offset: 0x8D9EA9C VA: 0x8D9EA9C
	public void StopCoroutine(Coroutine routine) { }

	// RVA: 0x8D9EC28 Offset: 0x8D9EC28 VA: 0x8D9EC28
	public void StopCoroutine(string methodName) { }

	// RVA: 0x8D9EC8C Offset: 0x8D9EC8C VA: 0x8D9EC8C
	public void StopAllCoroutines() { }

	// RVA: 0x8D9ECDC Offset: 0x8D9ECDC VA: 0x8D9ECDC
	public bool get_useGUILayout() { }

	// RVA: 0x8D9ED2C Offset: 0x8D9ED2C VA: 0x8D9ED2C
	public void set_useGUILayout(bool value) { }

	// RVA: 0x8D9ED90 Offset: 0x8D9ED90 VA: 0x8D9ED90
	public static void print(object message) { }

	[FreeFunction("PrewarmScriptClass")]
	// RVA: 0x8D9EE18 Offset: 0x8D9EE18 VA: 0x8D9EE18
	public static bool PrewarmScript(string assemblyName, string fullTypeName) { }

	[FreeFunction("SetLazyScriptResolveTracking")]
	// RVA: 0x8D9EE7C Offset: 0x8D9EE7C VA: 0x8D9EE7C
	public static void SetLazyScriptResolveTracking(bool enabled) { }

	[FreeFunction("GetLazyScriptResolveReport")]
	// RVA: 0x8D9EECC Offset: 0x8D9EECC VA: 0x8D9EECC
	public static string GetLazyScriptResolveReport() { }

	[FreeFunction("CancelInvoke")]
	// RVA: 0x8D9E15C Offset: 0x8D9E15C VA: 0x8D9E15C
	private static void Internal_CancelInvokeAll(MonoBehaviour self) { }

	[FreeFunction("IsInvoking")]
	// RVA: 0x8D9E0BC Offset: 0x8D9E0BC VA: 0x8D9E0BC
	private static bool Internal_IsInvokingAll(MonoBehaviour self) { }

	[FreeFunction]
	// RVA: 0x8D9E22C Offset: 0x8D9E22C VA: 0x8D9E22C
	private static void InvokeDelayed(MonoBehaviour self, string methodName, float time, float repeatRate) { }

	[FreeFunction]
	// RVA: 0x8D9E46C Offset: 0x8D9E46C VA: 0x8D9E46C
	private static void CancelInvoke(MonoBehaviour self, string methodName) { }

	[FreeFunction]
	// RVA: 0x8D9E534 Offset: 0x8D9E534 VA: 0x8D9E534
	private static bool IsInvoking(MonoBehaviour self, string methodName) { }

	[FreeFunction]
	// RVA: 0x8D9E6C4 Offset: 0x8D9E6C4 VA: 0x8D9E6C4
	private static bool IsObjectMonoBehaviour(Object obj) { }

	// RVA: 0x8D9E714 Offset: 0x8D9E714 VA: 0x8D9E714
	private Coroutine StartCoroutineManaged(string methodName, object value) { }

	// RVA: 0x8D9E8A8 Offset: 0x8D9E8A8 VA: 0x8D9E8A8
	private Coroutine StartCoroutineManaged2(IEnumerator enumerator) { }

	// RVA: 0x8D9EBC4 Offset: 0x8D9EBC4 VA: 0x8D9EBC4
	private void StopCoroutineManaged(Coroutine routine) { }

	// RVA: 0x8D9EA38 Offset: 0x8D9EA38 VA: 0x8D9EA38
	private void StopCoroutineFromEnumeratorManaged(IEnumerator routine) { }

	// RVA: 0x8D9EF0C Offset: 0x8D9EF0C VA: 0x8D9EF0C
	internal string GetScriptClassName() { }

	// RVA: 0x8D9E008 Offset: 0x8D9E008 VA: 0x8D9E008
	private void OnCancellationTokenCreated() { }

	// RVA: 0x8D9EF5C Offset: 0x8D9EF5C VA: 0x8D9EF5C
	public void .ctor() { }
}
