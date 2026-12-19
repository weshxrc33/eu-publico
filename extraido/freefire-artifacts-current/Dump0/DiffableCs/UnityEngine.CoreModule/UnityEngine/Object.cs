// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[NativeHeader("Runtime/GameCode/CloneObject.h")]
[RequiredByNativeCode(GenerateProxy = true)]
[NativeHeader("Runtime/Export/Scripting/UnityEngineObject.bindings.h")]
[NativeHeader("Runtime/SceneManager/SceneManager.h")]
public class Object // TypeDefIndex: 42458
{

	// Fields
	private IntPtr m_CachedPtr; // 0x10
	internal static int OffsetOfInstanceIDInCPlusPlusObject; // 0x0
	private const string objectIsNullMessage = "The Object you want to instantiate is null.";
	private const string cloneDestroyedMessage = "Instantiate failed because the clone was destroyed during creation. This can happen if DestroyImmediate is called in MonoBehaviour.Awake.";

	// Properties
	public string name { get; set; }
	public HideFlags hideFlags { get; set; }

	// Methods

	// RVA: 0x8DA17D0 Offset: 0x8DA17D0 VA: 0x8DA17D0
	public int GetInstanceID() { }

	// RVA: 0x8DA1960 Offset: 0x8DA1960 VA: 0x8DA1960 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8DA1968 Offset: 0x8DA1968 VA: 0x8DA1968 Slot: 0
	public override bool Equals(object other) { }

	// RVA: 0x8DA1BF0 Offset: 0x8DA1BF0 VA: 0x8DA1BF0
	public static bool op_Implicit(Object exists) { }

	// RVA: 0x8DA1B18 Offset: 0x8DA1B18 VA: 0x8DA1B18
	private static bool CompareBaseObjects(Object lhs, Object rhs) { }

	// RVA: 0x8DA1CBC Offset: 0x8DA1CBC VA: 0x8DA1CBC
	private static bool IsNativeObjectAlive(Object o) { }

	// RVA: 0x8DA1CDC Offset: 0x8DA1CDC VA: 0x8DA1CDC
	private IntPtr GetCachedPtr() { }

	// RVA: 0x8DA1CE4 Offset: 0x8DA1CE4 VA: 0x8DA1CE4
	public string get_name() { }

	// RVA: 0x8DA1DE0 Offset: 0x8DA1DE0 VA: 0x8DA1DE0
	public void set_name(string value) { }

	// RVA: -1 Offset: -1
	public static AsyncInstantiateOperation<T> InstantiateAsync<T>(T original) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7976014 Offset: 0x7976014 VA: 0x7976014
	|-Object.InstantiateAsync<object>
	*/

	// RVA: -1 Offset: -1
	public static AsyncInstantiateOperation<T> InstantiateAsync<T>(T original, Transform parent) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7976210 Offset: 0x7976210 VA: 0x7976210
	|-Object.InstantiateAsync<object>
	*/

	// RVA: -1 Offset: -1
	public static AsyncInstantiateOperation<T> InstantiateAsync<T>(T original, Vector3 position, Quaternion rotation) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x797641C Offset: 0x797641C VA: 0x797641C
	|-Object.InstantiateAsync<object>
	*/

	// RVA: -1 Offset: -1
	public static AsyncInstantiateOperation<T> InstantiateAsync<T>(T original, Transform parent, Vector3 position, Quaternion rotation) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79766D8 Offset: 0x79766D8 VA: 0x79766D8
	|-Object.InstantiateAsync<object>
	*/

	// RVA: -1 Offset: -1
	public static AsyncInstantiateOperation<T> InstantiateAsync<T>(T original, int count) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x797610C Offset: 0x797610C VA: 0x797610C
	|-Object.InstantiateAsync<object>
	*/

	// RVA: -1 Offset: -1
	public static AsyncInstantiateOperation<T> InstantiateAsync<T>(T original, int count, Transform parent) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7976314 Offset: 0x7976314 VA: 0x7976314
	|-Object.InstantiateAsync<object>
	*/

	// RVA: -1 Offset: -1
	public static AsyncInstantiateOperation<T> InstantiateAsync<T>(T original, int count, Vector3 position, Quaternion rotation) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79765E4 Offset: 0x79765E4 VA: 0x79765E4
	|-Object.InstantiateAsync<object>
	*/

	// RVA: -1 Offset: -1
	public static AsyncInstantiateOperation<T> InstantiateAsync<T>(T original, int count, ReadOnlySpan<Vector3> positions, ReadOnlySpan<Quaternion> rotations) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7976504 Offset: 0x7976504 VA: 0x7976504
	|-Object.InstantiateAsync<object>
	*/

	// RVA: -1 Offset: -1
	public static AsyncInstantiateOperation<T> InstantiateAsync<T>(T original, int count, Transform parent, Vector3 position, Quaternion rotation) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7976A20 Offset: 0x7976A20 VA: 0x7976A20
	|-Object.InstantiateAsync<object>
	*/

	// RVA: -1 Offset: -1
	public static AsyncInstantiateOperation<T> InstantiateAsync<T>(T original, int count, Transform parent, ReadOnlySpan<Vector3> positions, ReadOnlySpan<Quaternion> rotations) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79767CC Offset: 0x79767CC VA: 0x79767CC
	|-Object.InstantiateAsync<object>
	*/

	[TypeInferenceRule]
	// RVA: 0x8DA1EFC Offset: 0x8DA1EFC VA: 0x8DA1EFC
	public static Object Instantiate(Object original, Vector3 position, Quaternion rotation) { }

	[TypeInferenceRule]
	// RVA: 0x8DA2318 Offset: 0x8DA2318 VA: 0x8DA2318
	public static Object Instantiate(Object original, Vector3 position, Quaternion rotation, Transform parent) { }

	[TypeInferenceRule]
	// RVA: 0x8DA2764 Offset: 0x8DA2764 VA: 0x8DA2764
	public static Object Instantiate(Object original) { }

	[TypeInferenceRule]
	// RVA: 0x8DA2998 Offset: 0x8DA2998 VA: 0x8DA2998
	public static Object Instantiate(Object original, Scene scene) { }

	[TypeInferenceRule]
	// RVA: 0x8DA2C74 Offset: 0x8DA2C74 VA: 0x8DA2C74
	public static Object Instantiate(Object original, Transform parent) { }

	[TypeInferenceRule]
	// RVA: 0x8DA2CE0 Offset: 0x8DA2CE0 VA: 0x8DA2CE0
	public static Object Instantiate(Object original, Transform parent, bool instantiateInWorldSpace) { }

	// RVA: -1 Offset: -1
	public static T Instantiate<T>(T original) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7975A2C Offset: 0x7975A2C VA: 0x7975A2C
	|-Object.Instantiate<object>
	*/

	// RVA: -1 Offset: -1
	public static T Instantiate<T>(T original, Vector3 position, Quaternion rotation) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7975D74 Offset: 0x7975D74 VA: 0x7975D74
	|-Object.Instantiate<object>
	*/

	// RVA: -1 Offset: -1
	public static T Instantiate<T>(T original, Vector3 position, Quaternion rotation, Transform parent) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7975EC0 Offset: 0x7975EC0 VA: 0x7975EC0
	|-Object.Instantiate<object>
	*/

	// RVA: -1 Offset: -1
	public static T Instantiate<T>(T original, Transform parent) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7975BB0 Offset: 0x7975BB0 VA: 0x7975BB0
	|-Object.Instantiate<object>
	*/

	// RVA: -1 Offset: -1
	public static T Instantiate<T>(T original, Transform parent, bool worldPositionStays) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7975C60 Offset: 0x7975C60 VA: 0x7975C60
	|-Object.Instantiate<object>
	*/

	[NativeMethod(Name = "Scripting::DestroyObjectFromScripting", IsFreeFunction = true, ThrowsException = true)]
	// RVA: 0x8DA300C Offset: 0x8DA300C VA: 0x8DA300C
	public static void Destroy(Object obj, float t) { }

	[ExcludeFromDocs]
	// RVA: 0x8DA3070 Offset: 0x8DA3070 VA: 0x8DA3070
	public static void Destroy(Object obj) { }

	[NativeMethod(Name = "Scripting::DestroyObjectFromScriptingImmediate", IsFreeFunction = true, ThrowsException = true)]
	// RVA: 0x8DA3124 Offset: 0x8DA3124 VA: 0x8DA3124
	public static void DestroyImmediate(Object obj, bool allowDestroyingAssets) { }

	[ExcludeFromDocs]
	// RVA: 0x8DA3188 Offset: 0x8DA3188 VA: 0x8DA3188
	public static void DestroyImmediate(Object obj) { }

	// RVA: 0x8DA323C Offset: 0x8DA323C VA: 0x8DA323C
	public static Object[] FindObjectsOfType(Type type) { }

	[FreeFunction("UnityEngineObjectBindings::FindObjectsOfType")]
	[TypeInferenceRule]
	// RVA: 0x8DA32F0 Offset: 0x8DA32F0 VA: 0x8DA32F0
	public static Object[] FindObjectsOfType(Type type, bool includeInactive) { }

	// RVA: 0x8DA3354 Offset: 0x8DA3354 VA: 0x8DA3354
	public static Object[] FindObjectsByType(Type type, FindObjectsSortMode sortMode) { }

	[FreeFunction("UnityEngineObjectBindings::FindObjectsByType")]
	[TypeInferenceRule]
	// RVA: 0x8DA33FC Offset: 0x8DA33FC VA: 0x8DA33FC
	public static Object[] FindObjectsByType(Type type, FindObjectsInactive findObjectsInactive, FindObjectsSortMode sortMode) { }

	[FreeFunction("GetSceneManager().DontDestroyOnLoad", ThrowsException = true)]
	// RVA: 0x8DA3468 Offset: 0x8DA3468 VA: 0x8DA3468
	public static void DontDestroyOnLoad(Object target) { }

	// RVA: 0x8DA34B8 Offset: 0x8DA34B8 VA: 0x8DA34B8
	public HideFlags get_hideFlags() { }

	// RVA: 0x8DA3508 Offset: 0x8DA3508 VA: 0x8DA3508
	public void set_hideFlags(HideFlags value) { }

	[Obsolete("use Object.Destroy instead.")]
	// RVA: 0x8DA356C Offset: 0x8DA356C VA: 0x8DA356C
	public static void DestroyObject(Object obj, float t) { }

	[ExcludeFromDocs]
	[Obsolete("use Object.Destroy instead.")]
	// RVA: 0x8DA3618 Offset: 0x8DA3618 VA: 0x8DA3618
	public static void DestroyObject(Object obj) { }

	[Obsolete("warning use Object.FindObjectsByType instead.")]
	// RVA: 0x8DA36CC Offset: 0x8DA36CC VA: 0x8DA36CC
	public static Object[] FindSceneObjectsOfType(Type type) { }

	[FreeFunction("UnityEngineObjectBindings::FindObjectsOfTypeIncludingAssets")]
	[Obsolete("use Resources.FindObjectsOfTypeAll instead.")]
	// RVA: 0x8DA37C8 Offset: 0x8DA37C8 VA: 0x8DA37C8
	public static Object[] FindObjectsOfTypeIncludingAssets(Type type) { }

	// RVA: -1 Offset: -1
	public static T[] FindObjectsOfType<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79757F4 Offset: 0x79757F4 VA: 0x79757F4
	|-Object.FindObjectsOfType<object>
	*/

	// RVA: -1 Offset: -1
	public static T[] FindObjectsByType<T>(FindObjectsSortMode sortMode) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79755F0 Offset: 0x79755F0 VA: 0x79755F0
	|-Object.FindObjectsByType<object>
	*/

	// RVA: -1 Offset: -1
	public static T[] FindObjectsOfType<T>(bool includeInactive) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7975908 Offset: 0x7975908 VA: 0x7975908
	|-Object.FindObjectsOfType<object>
	*/

	// RVA: -1 Offset: -1
	public static T[] FindObjectsByType<T>(FindObjectsInactive findObjectsInactive, FindObjectsSortMode sortMode) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79756F0 Offset: 0x79756F0 VA: 0x79756F0
	|-Object.FindObjectsByType<object>
	*/

	// RVA: -1 Offset: -1
	public static T FindObjectOfType<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x797534C Offset: 0x797534C VA: 0x797534C
	|-Object.FindObjectOfType<object>
	*/

	// RVA: -1 Offset: -1
	public static T FindObjectOfType<T>(bool includeInactive) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x797549C Offset: 0x797549C VA: 0x797549C
	|-Object.FindObjectOfType<object>
	*/

	// RVA: -1 Offset: -1
	public static T FindFirstObjectByType<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79750A8 Offset: 0x79750A8 VA: 0x79750A8
	|-Object.FindFirstObjectByType<object>
	*/

	// RVA: -1 Offset: -1
	public static T FindAnyObjectByType<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7974E04 Offset: 0x7974E04 VA: 0x7974E04
	|-Object.FindAnyObjectByType<object>
	*/

	// RVA: -1 Offset: -1
	public static T FindFirstObjectByType<T>(FindObjectsInactive findObjectsInactive) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79751F8 Offset: 0x79751F8 VA: 0x79751F8
	|-Object.FindFirstObjectByType<object>
	*/

	// RVA: -1 Offset: -1
	public static T FindAnyObjectByType<T>(FindObjectsInactive findObjectsInactive) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7974F54 Offset: 0x7974F54 VA: 0x7974F54
	|-Object.FindAnyObjectByType<object>
	*/

	[Obsolete("Please use Resources.FindObjectsOfTypeAll instead")]
	// RVA: 0x8DA3818 Offset: 0x8DA3818 VA: 0x8DA3818
	public static Object[] FindObjectsOfTypeAll(Type type) { }

	// RVA: 0x8DA2208 Offset: 0x8DA2208 VA: 0x8DA2208
	private static void CheckNullArgument(object arg, string message) { }

	[TypeInferenceRule]
	// RVA: 0x8DA38B4 Offset: 0x8DA38B4 VA: 0x8DA38B4
	public static Object FindObjectOfType(Type type) { }

	// RVA: 0x8DA398C Offset: 0x8DA398C VA: 0x8DA398C
	public static Object FindFirstObjectByType(Type type) { }

	// RVA: 0x8DA3A74 Offset: 0x8DA3A74 VA: 0x8DA3A74
	public static Object FindAnyObjectByType(Type type) { }

	[TypeInferenceRule]
	// RVA: 0x8DA3B5C Offset: 0x8DA3B5C VA: 0x8DA3B5C
	public static Object FindObjectOfType(Type type, bool includeInactive) { }

	// RVA: 0x8DA3C38 Offset: 0x8DA3C38 VA: 0x8DA3C38
	public static Object FindFirstObjectByType(Type type, FindObjectsInactive findObjectsInactive) { }

	// RVA: 0x8DA3D24 Offset: 0x8DA3D24 VA: 0x8DA3D24
	public static Object FindAnyObjectByType(Type type, FindObjectsInactive findObjectsInactive) { }

	// RVA: 0x8DA3E10 Offset: 0x8DA3E10 VA: 0x8DA3E10 Slot: 3
	public override string ToString() { }

	// RVA: 0x8D9DF00 Offset: 0x8D9DF00 VA: 0x8D9DF00
	public static bool op_Equality(Object x, Object y) { }

	// RVA: 0x8D9C858 Offset: 0x8D9C858 VA: 0x8D9C858
	public static bool op_Inequality(Object x, Object y) { }

	[NativeMethod(Name = "Object::GetOffsetOfInstanceIdMember", IsFreeFunction = true, IsThreadSafe = true)]
	// RVA: 0x8DA1920 Offset: 0x8DA1920 VA: 0x8DA1920
	private static int GetOffsetOfInstanceIDInCPlusPlusObject() { }

	[NativeMethod(Name = "CloneObject", IsFreeFunction = true, ThrowsException = true)]
	// RVA: 0x8DA2948 Offset: 0x8DA2948 VA: 0x8DA2948
	private static Object Internal_CloneSingle(Object data) { }

	[FreeFunction("CloneObjectToScene")]
	// RVA: 0x8DA2BC4 Offset: 0x8DA2BC4 VA: 0x8DA2BC4
	private static Object Internal_CloneSingleWithScene(Object data, Scene scene) { }

	[FreeFunction("CloneObject")]
	// RVA: 0x8DA2FA0 Offset: 0x8DA2FA0 VA: 0x8DA2FA0
	private static Object Internal_CloneSingleWithParent(Object data, Transform parent, bool worldPositionStays) { }

	[FreeFunction("InstantiateAsyncObjects")]
	// RVA: 0x8DA3F70 Offset: 0x8DA3F70 VA: 0x8DA3F70
	private static AsyncInstantiateOperation Internal_InstantiateAsyncWithParent(Object original, int count, Transform parent, IntPtr positions, int positionsCount, IntPtr rotations, int rotationsCount) { }

	[FreeFunction("InstantiateObject")]
	// RVA: 0x8DA2258 Offset: 0x8DA2258 VA: 0x8DA2258
	private static Object Internal_InstantiateSingle(Object data, Vector3 pos, Quaternion rot) { }

	[FreeFunction("InstantiateObject")]
	// RVA: 0x8DA269C Offset: 0x8DA269C VA: 0x8DA269C
	private static Object Internal_InstantiateSingleWithParent(Object data, Transform parent, Vector3 pos, Quaternion rot) { }

	[FreeFunction("UnityEngineObjectBindings::ToString")]
	// RVA: 0x8DA3EBC Offset: 0x8DA3EBC VA: 0x8DA3EBC
	private static string ToString(Object obj) { }

	[FreeFunction("UnityEngineObjectBindings::GetName")]
	// RVA: 0x8DA1D90 Offset: 0x8DA1D90 VA: 0x8DA1D90
	private static string GetName(Object obj) { }

	[FreeFunction("UnityEngineObjectBindings::SetName")]
	// RVA: 0x8DA1E98 Offset: 0x8DA1E98 VA: 0x8DA1E98
	private static void SetName(Object obj, string name) { }

	[VisibleToOtherModules]
	[FreeFunction("UnityEngineObjectBindings::FindObjectFromInstanceID")]
	// RVA: 0x8DA4100 Offset: 0x8DA4100 VA: 0x8DA4100
	internal static Object FindObjectFromInstanceID(int instanceID) { }

	// RVA: 0x8D9C164 Offset: 0x8D9C164 VA: 0x8D9C164
	public void .ctor() { }

	// RVA: 0x8DA4150 Offset: 0x8DA4150 VA: 0x8DA4150
	private static void .cctor() { }

	// RVA: 0x8DA3F0C Offset: 0x8DA3F0C VA: 0x8DA3F0C
	private static Object Internal_CloneSingleWithScene_Injected(Object data, ref Scene scene) { }

	// RVA: 0x8DA4014 Offset: 0x8DA4014 VA: 0x8DA4014
	private static Object Internal_InstantiateSingle_Injected(Object data, ref Vector3 pos, ref Quaternion rot) { }

	// RVA: 0x8DA4080 Offset: 0x8DA4080 VA: 0x8DA4080
	private static Object Internal_InstantiateSingleWithParent_Injected(Object data, Transform parent, ref Vector3 pos, ref Quaternion rot) { }
}
