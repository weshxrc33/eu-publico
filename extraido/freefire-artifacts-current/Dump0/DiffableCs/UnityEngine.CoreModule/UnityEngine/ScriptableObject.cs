// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[NativeHeader("Runtime/Mono/MonoBehaviour.h")]
[ExtensionOfNativeClass]
[RequiredByNativeCode]
[NativeClass(null)]
public class ScriptableObject : Object // TypeDefIndex: 42443
{

	// Methods

	// RVA: 0x8D9F128 Offset: 0x8D9F128 VA: 0x8D9F128
	public void .ctor() { }

	// RVA: 0x8D9F23C Offset: 0x8D9F23C VA: 0x8D9F23C
	public static ScriptableObject CreateInstance(Type type) { }

	// RVA: -1 Offset: -1
	public static T CreateInstance<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79A94A4 Offset: 0x79A94A4 VA: 0x79A94A4
	|-ScriptableObject.CreateInstance<object>
	*/

	[NativeMethod(IsThreadSafe = true)]
	// RVA: 0x8D9F1EC Offset: 0x8D9F1EC VA: 0x8D9F1EC
	private static void CreateScriptableObject(ScriptableObject self) { }

	[NativeMethod(Name = "Scripting::CreateScriptableObjectWithType", IsFreeFunction = true, ThrowsException = true)]
	// RVA: 0x8D9F294 Offset: 0x8D9F294 VA: 0x8D9F294
	internal static ScriptableObject CreateScriptableObjectInstanceFromType(Type type, bool applyDefaultsAndReset) { }
}
