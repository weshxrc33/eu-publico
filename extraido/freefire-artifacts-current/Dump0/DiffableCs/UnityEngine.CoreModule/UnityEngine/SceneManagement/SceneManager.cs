// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine.SceneManagement
[NativeHeader("Runtime/Export/SceneManager/SceneManager.bindings.h")]
[RequiredByNativeCode]
public class SceneManager // TypeDefIndex: 42543
{

	// Fields
	internal static bool s_AllowLoadScene; // 0x0
	[CompilerGenerated]
	[DebuggerBrowsable]
	private static UnityAction<Scene, LoadSceneMode> sceneLoaded; // 0x8
	[DebuggerBrowsable]
	[CompilerGenerated]
	private static UnityAction<Scene> sceneUnloaded; // 0x10
	[CompilerGenerated]
	[DebuggerBrowsable]
	private static UnityAction<Scene, Scene> activeSceneChanged; // 0x18

	// Properties
	public static int sceneCount { get; }

	// Methods

	[NativeHeader("Runtime/SceneManager/SceneManager.h")]
	[StaticAccessor("GetSceneManager()")]
	[NativeMethod(IntermediateScriptingStructName = )]
	// RVA: 0x8DB4E78 Offset: 0x8DB4E78 VA: 0x8DB4E78
	public static int get_sceneCount() { }

	[StaticAccessor("SceneManagerBindings")]
	// RVA: 0x8DB4EB8 Offset: 0x8DB4EB8 VA: 0x8DB4EB8
	public static Scene GetActiveScene() { }

	[StaticAccessor("SceneManagerBindings")]
	// RVA: 0x8DB4FB0 Offset: 0x8DB4FB0 VA: 0x8DB4FB0
	public static Scene GetSceneByName(string name) { }

	[StaticAccessor("SceneManagerBindings")]
	[NativeThrows()]
	// RVA: 0x8DB50CC Offset: 0x8DB50CC VA: 0x8DB50CC
	public static Scene GetSceneAt(int index) { }

	[StaticAccessor("SceneManagerBindings")]
	[NativeThrows()]
	// RVA: 0x8DB51E8 Offset: 0x8DB51E8 VA: 0x8DB51E8
	public static Scene CreateScene(string sceneName, CreateSceneParameters parameters) { }

	[NativeThrows]
	[StaticAccessor("SceneManagerBindings")]
	// RVA: 0x8DB5314 Offset: 0x8DB5314 VA: 0x8DB5314
	private static AsyncOperation UnloadSceneAsyncInternal(Scene scene, UnloadSceneOptions options) { }

	// RVA: 0x8DB5428 Offset: 0x8DB5428 VA: 0x8DB5428
	private static AsyncOperation LoadSceneAsyncNameIndexInternal(string sceneName, int sceneBuildIndex, LoadSceneParameters parameters, bool mustCompleteNextFrame) { }

	// RVA: 0x8DB5534 Offset: 0x8DB5534 VA: 0x8DB5534
	private static AsyncOperation UnloadSceneNameIndexInternal(string sceneName, int sceneBuildIndex, bool immediately, UnloadSceneOptions options, out bool outSuccess) { }

	[StaticAccessor("SceneManagerBindings")]
	[NativeThrows()]
	// RVA: 0x8DB5658 Offset: 0x8DB5658 VA: 0x8DB5658
	public static void MoveGameObjectToScene(GameObject go, Scene scene) { }

	[RequiredByNativeCode]
	// RVA: 0x8DB576C Offset: 0x8DB576C VA: 0x8DB576C
	internal static AsyncOperation LoadFirstScene_Internal(bool async) { }

	[CompilerGenerated]
	// RVA: 0x8DB5808 Offset: 0x8DB5808 VA: 0x8DB5808
	public static void add_sceneLoaded(UnityAction<Scene, LoadSceneMode> value) { }

	[CompilerGenerated]
	// RVA: 0x8DB591C Offset: 0x8DB591C VA: 0x8DB591C
	public static void remove_sceneLoaded(UnityAction<Scene, LoadSceneMode> value) { }

	[CompilerGenerated]
	// RVA: 0x8DB5A30 Offset: 0x8DB5A30 VA: 0x8DB5A30
	public static void add_activeSceneChanged(UnityAction<Scene, Scene> value) { }

	[CompilerGenerated]
	// RVA: 0x8DB5B44 Offset: 0x8DB5B44 VA: 0x8DB5B44
	public static void remove_activeSceneChanged(UnityAction<Scene, Scene> value) { }

	// RVA: 0x8DB5C58 Offset: 0x8DB5C58 VA: 0x8DB5C58
	public static void LoadScene(string sceneName, LoadSceneMode mode) { }

	// RVA: 0x8DB5CEC Offset: 0x8DB5CEC VA: 0x8DB5CEC
	public static Scene LoadScene(string sceneName, LoadSceneParameters parameters) { }

	// RVA: 0x8DB5E24 Offset: 0x8DB5E24 VA: 0x8DB5E24
	public static void LoadScene(int sceneBuildIndex, LoadSceneMode mode) { }

	// RVA: 0x8DB5EB0 Offset: 0x8DB5EB0 VA: 0x8DB5EB0
	public static Scene LoadScene(int sceneBuildIndex, LoadSceneParameters parameters) { }

	// RVA: 0x8DB5FE8 Offset: 0x8DB5FE8 VA: 0x8DB5FE8
	public static AsyncOperation LoadSceneAsync(int sceneBuildIndex, LoadSceneMode mode) { }

	// RVA: 0x8DB60B0 Offset: 0x8DB60B0 VA: 0x8DB60B0
	public static AsyncOperation LoadSceneAsync(int sceneBuildIndex, LoadSceneParameters parameters) { }

	// RVA: 0x8DB6120 Offset: 0x8DB6120 VA: 0x8DB6120
	public static AsyncOperation LoadSceneAsync(string sceneName, LoadSceneMode mode) { }

	// RVA: 0x8DB61E8 Offset: 0x8DB61E8 VA: 0x8DB61E8
	public static AsyncOperation LoadSceneAsync(string sceneName, LoadSceneParameters parameters) { }

	[Obsolete("Use SceneManager.UnloadSceneAsync. This function is not safe to use during triggers and under other circumstances. See Scripting reference for more details.")]
	// RVA: 0x8DB6258 Offset: 0x8DB6258 VA: 0x8DB6258
	public static bool UnloadScene(string sceneName) { }

	// RVA: 0x8DB62DC Offset: 0x8DB62DC VA: 0x8DB62DC
	public static AsyncOperation UnloadSceneAsync(string sceneName) { }

	// RVA: 0x8DB635C Offset: 0x8DB635C VA: 0x8DB635C
	public static AsyncOperation UnloadSceneAsync(Scene scene) { }

	// RVA: 0x8DB6458 Offset: 0x8DB6458 VA: 0x8DB6458
	public static AsyncOperation UnloadSceneAsync(string sceneName, UnloadSceneOptions options) { }

	[RequiredByNativeCode]
	// RVA: 0x8DB64DC Offset: 0x8DB64DC VA: 0x8DB64DC
	private static void Internal_SceneLoaded(Scene scene, LoadSceneMode mode) { }

	[RequiredByNativeCode]
	// RVA: 0x8DB65A8 Offset: 0x8DB65A8 VA: 0x8DB65A8
	private static void Internal_SceneUnloaded(Scene scene) { }

	[RequiredByNativeCode]
	// RVA: 0x8DB666C Offset: 0x8DB666C VA: 0x8DB666C
	private static void Internal_ActiveSceneChanged(Scene previousActiveScene, Scene newActiveScene) { }

	// RVA: 0x8DB6738 Offset: 0x8DB6738 VA: 0x8DB6738
	private static void .cctor() { }

	// RVA: 0x8DB4F60 Offset: 0x8DB4F60 VA: 0x8DB4F60
	private static void GetActiveScene_Injected(out Scene ret) { }

	// RVA: 0x8DB5068 Offset: 0x8DB5068 VA: 0x8DB5068
	private static void GetSceneByName_Injected(string name, out Scene ret) { }

	// RVA: 0x8DB5184 Offset: 0x8DB5184 VA: 0x8DB5184
	private static void GetSceneAt_Injected(int index, out Scene ret) { }

	// RVA: 0x8DB52A8 Offset: 0x8DB52A8 VA: 0x8DB52A8
	private static void CreateScene_Injected(string sceneName, ref CreateSceneParameters parameters, out Scene ret) { }

	// RVA: 0x8DB53C4 Offset: 0x8DB53C4 VA: 0x8DB53C4
	private static AsyncOperation UnloadSceneAsyncInternal_Injected(ref Scene scene, UnloadSceneOptions options) { }

	// RVA: 0x8DB5708 Offset: 0x8DB5708 VA: 0x8DB5708
	private static void MoveGameObjectToScene_Injected(GameObject go, ref Scene scene) { }
}
