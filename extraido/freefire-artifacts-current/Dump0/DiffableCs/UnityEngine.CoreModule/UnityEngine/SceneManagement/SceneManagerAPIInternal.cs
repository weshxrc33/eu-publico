// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine.SceneManagement
[NativeHeader("Runtime/Export/SceneManager/SceneManager.bindings.h")]
[StaticAccessor("SceneManagerBindings")]
[NativeHeader(<HasExplicitThis>k__BackingField = , swigCPtr = , nullReferenceDelegate = , SpawnPointList = , )]
internal static class SceneManagerAPIInternal // TypeDefIndex: 42541
{

	// Methods

	[NativeThrows]
	// RVA: 0x8DB4A34 Offset: 0x8DB4A34 VA: 0x8DB4A34
	public static AsyncOperation LoadSceneAsyncNameIndexInternal(string sceneName, int sceneBuildIndex, LoadSceneParameters parameters, bool mustCompleteNextFrame) { }

	[NativeThrows]
	// RVA: 0x8DB4B24 Offset: 0x8DB4B24 VA: 0x8DB4B24
	public static AsyncOperation UnloadSceneNameIndexInternal(string sceneName, int sceneBuildIndex, bool immediately, UnloadSceneOptions options, out bool outSuccess) { }

	// RVA: 0x8DB4AA4 Offset: 0x8DB4AA4 VA: 0x8DB4AA4
	private static AsyncOperation LoadSceneAsyncNameIndexInternal_Injected(string sceneName, int sceneBuildIndex, ref LoadSceneParameters parameters, bool mustCompleteNextFrame) { }
}
