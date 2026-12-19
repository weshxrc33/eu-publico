// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine.SceneManagement
public class SceneManagerAPI // TypeDefIndex: 42542
{

	// Fields
	private static SceneManagerAPI s_DefaultAPI; // 0x0
	[CompilerGenerated]
	[DebuggerBrowsable]
	private static SceneManagerAPI <overrideAPI>k__BackingField; // 0x8

	// Properties
	internal static SceneManagerAPI ActiveAPI { get; }
	public static SceneManagerAPI overrideAPI { get; }

	// Methods

	// RVA: 0x8DB4BAC Offset: 0x8DB4BAC VA: 0x8DB4BAC
	internal static SceneManagerAPI get_ActiveAPI() { }

	[CompilerGenerated]
	// RVA: 0x8DB4CAC Offset: 0x8DB4CAC VA: 0x8DB4CAC
	public static SceneManagerAPI get_overrideAPI() { }

	// RVA: 0x8DB4D28 Offset: 0x8DB4D28 VA: 0x8DB4D28
	protected internal void .ctor() { }

	// RVA: 0x8DB4D30 Offset: 0x8DB4D30 VA: 0x8DB4D30 Slot: 4
	protected internal virtual AsyncOperation LoadSceneAsyncByNameOrIndex(string sceneName, int sceneBuildIndex, LoadSceneParameters parameters, bool mustCompleteNextFrame) { }

	// RVA: 0x8DB4D9C Offset: 0x8DB4D9C VA: 0x8DB4D9C Slot: 5
	protected internal virtual AsyncOperation UnloadSceneAsyncByNameOrIndex(string sceneName, int sceneBuildIndex, bool immediately, UnloadSceneOptions options, out bool outSuccess) { }

	// RVA: 0x8DB4E0C Offset: 0x8DB4E0C VA: 0x8DB4E0C Slot: 6
	protected internal virtual AsyncOperation LoadFirstScene(bool mustLoadAsync) { }

	// RVA: 0x8DB4E14 Offset: 0x8DB4E14 VA: 0x8DB4E14
	private static void .cctor() { }
}
