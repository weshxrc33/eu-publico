// Dll : UnityEngine.PhysicsModule.dll
// Namespace: UnityEngine
[Extension]
public static class PhysicsSceneExtensions // TypeDefIndex: 43972
{

	// Methods

	[Extension]
	// RVA: 0x8E27014 Offset: 0x8E27014 VA: 0x8E27014
	public static PhysicsScene GetPhysicsScene(Scene scene) { }

	[StaticAccessor("GetPhysicsManager()")]
	[NativeMethod(IntermediateScriptingStructName = )]
	// RVA: 0x8E27158 Offset: 0x8E27158 VA: 0x8E27158
	private static PhysicsScene GetPhysicsScene_Internal(Scene scene) { }

	// RVA: 0x8E271AC Offset: 0x8E271AC VA: 0x8E271AC
	private static void GetPhysicsScene_Internal_Injected(ref Scene scene, out PhysicsScene ret) { }
}
