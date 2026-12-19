// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[NativeHeader("Runtime/Export/Scripting/GameObject.bindings.h")]
[ExcludeFromPreset]
[UsedByNativeCode]
public sealed class GameObject : Object // TypeDefIndex: 42435
{

	// Properties
	public Transform transform { get; }
	public int layer { get; set; }
	public int extraRenderLayer { get; set; }
	public int extraPhysicsLayer { set; }
	public bool activeSelf { get; }
	public bool activeInHierarchy { get; }
	public string tag { get; set; }
	public Scene scene { get; }
	public GameObject gameObject { get; }

	// Methods

	[FreeFunction("GameObjectBindings::CreatePrimitive")]
	// RVA: 0x8D9C560 Offset: 0x8D9C560 VA: 0x8D9C560
	public static GameObject CreatePrimitive(PrimitiveType type) { }

	// RVA: -1 Offset: -1
	public T GetComponent<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79509D4 Offset: 0x79509D4 VA: 0x79509D4
	|-GameObject.GetComponent<object>
	|
	|-RVA: 0x7950A8C Offset: 0x7950A8C VA: 0x7950A8C
	|-GameObject.GetComponent<__Il2CppFullySharedGenericType>
	*/

	[FreeFunction(Name = "GameObjectBindings::GetComponentFromType", HasExplicitThis = true, ThrowsException = true)]
	[TypeInferenceRule]
	// RVA: 0x8D9AB60 Offset: 0x8D9AB60 VA: 0x8D9AB60
	public Component GetComponent(Type type) { }

	[FreeFunction(Name = "GameObjectBindings::GetComponentFastPath", HasExplicitThis = true, ThrowsException = true)]
	[NativeWritableSelf]
	// RVA: 0x8D9C5B0 Offset: 0x8D9C5B0 VA: 0x8D9C5B0
	internal void GetComponentFastPath(Type type, IntPtr oneFurtherThanResultValue) { }

	[FreeFunction(Name = "Scripting::GetScriptingWrapperOfComponentOfGameObject", HasExplicitThis = true)]
	// RVA: 0x8D9C61C Offset: 0x8D9C61C VA: 0x8D9C61C
	internal Component GetComponentByName(string type) { }

	// RVA: 0x8D9C680 Offset: 0x8D9C680 VA: 0x8D9C680
	public Component GetComponent(string type) { }

	[FreeFunction(Name = "GameObjectBindings::GetComponentInChildren", HasExplicitThis = true, ThrowsException = true)]
	[TypeInferenceRule]
	// RVA: 0x8D9AF04 Offset: 0x8D9AF04 VA: 0x8D9AF04
	public Component GetComponentInChildren(Type type, bool includeInactive) { }

	[TypeInferenceRule]
	// RVA: 0x8D9C6E4 Offset: 0x8D9C6E4 VA: 0x8D9C6E4
	public Component GetComponentInChildren(Type type) { }

	[ExcludeFromDocs]
	// RVA: -1 Offset: -1
	public T GetComponentInChildren<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7950CA0 Offset: 0x7950CA0 VA: 0x7950CA0
	|-GameObject.GetComponentInChildren<object>
	|
	|-RVA: 0x7950D0C Offset: 0x7950D0C VA: 0x7950D0C
	|-GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public T GetComponentInChildren<T>(bool includeInactive) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7950E38 Offset: 0x7950E38 VA: 0x7950E38
	|-GameObject.GetComponentInChildren<object>
	|
	|-RVA: 0x7950F68 Offset: 0x7950F68 VA: 0x7950F68
	|-GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType>
	*/

	[FreeFunction(Name = "GameObjectBindings::GetComponentInParent", HasExplicitThis = true, ThrowsException = true)]
	[TypeInferenceRule]
	// RVA: 0x8D9B358 Offset: 0x8D9B358 VA: 0x8D9B358
	public Component GetComponentInParent(Type type, bool includeInactive) { }

	[ExcludeFromDocs]
	// RVA: -1 Offset: -1
	public T GetComponentInParent<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79510FC Offset: 0x79510FC VA: 0x79510FC
	|-GameObject.GetComponentInParent<object>
	|
	|-RVA: 0x7951168 Offset: 0x7951168 VA: 0x7951168
	|-GameObject.GetComponentInParent<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public T GetComponentInParent<T>(bool includeInactive) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7951294 Offset: 0x7951294 VA: 0x7951294
	|-GameObject.GetComponentInParent<object>
	|
	|-RVA: 0x79513C4 Offset: 0x79513C4 VA: 0x79513C4
	|-GameObject.GetComponentInParent<__Il2CppFullySharedGenericType>
	*/

	[FreeFunction(Name = "GameObjectBindings::GetComponentsInternal", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8D9C750 Offset: 0x8D9C750 VA: 0x8D9C750
	private Array GetComponentsInternal(Type type, bool useSearchTypeAsArrayReturnType, bool recursive, bool includeInactive, bool reverse, object resultList) { }

	// RVA: 0x8D9B708 Offset: 0x8D9B708 VA: 0x8D9B708
	public Component[] GetComponents(Type type) { }

	// RVA: -1 Offset: -1
	public T[] GetComponents<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7951558 Offset: 0x7951558 VA: 0x7951558
	|-GameObject.GetComponents<object>
	|
	|-RVA: 0x7951694 Offset: 0x7951694 VA: 0x7951694
	|-GameObject.GetComponents<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public void GetComponents<T>(List<T> results) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79517D0 Offset: 0x79517D0 VA: 0x79517D0
	|-GameObject.GetComponents<object>
	|
	|-RVA: 0x7951890 Offset: 0x7951890 VA: 0x7951890
	|-GameObject.GetComponents<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x8D9B108 Offset: 0x8D9B108 VA: 0x8D9B108
	public Component[] GetComponentsInChildren(Type type, bool includeInactive) { }

	// RVA: -1 Offset: -1
	public T[] GetComponentsInChildren<T>(bool includeInactive) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7951A4C Offset: 0x7951A4C VA: 0x7951A4C
	|-GameObject.GetComponentsInChildren<object>
	|
	|-RVA: 0x7951BF8 Offset: 0x7951BF8 VA: 0x7951BF8
	|-GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public void GetComponentsInChildren<T>(bool includeInactive, List<T> results) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7951DD8 Offset: 0x7951DD8 VA: 0x7951DD8
	|-GameObject.GetComponentsInChildren<object>
	|
	|-RVA: 0x7951E9C Offset: 0x7951E9C VA: 0x7951E9C
	|-GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public T[] GetComponentsInChildren<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7951950 Offset: 0x7951950 VA: 0x7951950
	|-GameObject.GetComponentsInChildren<object>
	|
	|-RVA: 0x79519BC Offset: 0x79519BC VA: 0x79519BC
	|-GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public void GetComponentsInChildren<T>(List<T> results) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7951B8C Offset: 0x7951B8C VA: 0x7951B8C
	|-GameObject.GetComponentsInChildren<object>
	|
	|-RVA: 0x7951D38 Offset: 0x7951D38 VA: 0x7951D38
	|-GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x8D9B55C Offset: 0x8D9B55C VA: 0x8D9B55C
	public Component[] GetComponentsInParent(Type type, bool includeInactive) { }

	// RVA: -1 Offset: -1
	public void GetComponentsInParent<T>(bool includeInactive, List<T> results) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79522DC Offset: 0x79522DC VA: 0x79522DC
	|-GameObject.GetComponentsInParent<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public T[] GetComponentsInParent<T>(bool includeInactive) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x795205C Offset: 0x795205C VA: 0x795205C
	|-GameObject.GetComponentsInParent<object>
	|
	|-RVA: 0x795219C Offset: 0x795219C VA: 0x795219C
	|-GameObject.GetComponentsInParent<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public T[] GetComponentsInParent<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7951F60 Offset: 0x7951F60 VA: 0x7951F60
	|-GameObject.GetComponentsInParent<object>
	|
	|-RVA: 0x7951FCC Offset: 0x7951FCC VA: 0x7951FCC
	|-GameObject.GetComponentsInParent<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public bool TryGetComponent<T>(out T component) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79523A0 Offset: 0x79523A0 VA: 0x79523A0
	|-GameObject.TryGetComponent<object>
	|
	|-RVA: 0x795247C Offset: 0x795247C VA: 0x795247C
	|-GameObject.TryGetComponent<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x8D9AC98 Offset: 0x8D9AC98 VA: 0x8D9AC98
	public bool TryGetComponent(Type type, out Component component) { }

	[TypeInferenceRule]
	[FreeFunction]
	// RVA: 0x8D9C7F4 Offset: 0x8D9C7F4 VA: 0x8D9C7F4
	internal Component TryGetComponentInternal(Type type) { }

	[FreeFunction(Name = "GameObjectBindings::TryGetComponentFastPath", HasExplicitThis = true, ThrowsException = true)]
	[NativeWritableSelf]
	// RVA: 0x8D9C8C8 Offset: 0x8D9C8C8 VA: 0x8D9C8C8
	internal void TryGetComponentFastPath(Type type, IntPtr oneFurtherThanResultValue) { }

	// RVA: 0x8D9C934 Offset: 0x8D9C934 VA: 0x8D9C934
	public static GameObject FindWithTag(string tag) { }

	// RVA: 0x8D9C9D4 Offset: 0x8D9C9D4 VA: 0x8D9C9D4
	public void SendMessage(string methodName, SendMessageOptions options) { }

	[FreeFunction(Name = "MonoAddComponentWithType", HasExplicitThis = true)]
	// RVA: 0x8D9CACC Offset: 0x8D9CACC VA: 0x8D9CACC
	private Component Internal_AddComponentWithType(Type componentType) { }

	[TypeInferenceRule]
	// RVA: 0x8D9CB30 Offset: 0x8D9CB30 VA: 0x8D9CB30
	public Component AddComponent(Type componentType) { }

	// RVA: -1 Offset: -1
	public T AddComponent<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7950848 Offset: 0x7950848 VA: 0x7950848
	|-GameObject.AddComponent<object>
	*/

	[FreeFunction("GameObjectBindings::GetTransform", HasExplicitThis = true)]
	// RVA: 0x8D9CB94 Offset: 0x8D9CB94 VA: 0x8D9CB94
	public Transform get_transform() { }

	// RVA: 0x8D9CBE4 Offset: 0x8D9CBE4 VA: 0x8D9CBE4
	public int get_layer() { }

	// RVA: 0x8D9CC34 Offset: 0x8D9CC34 VA: 0x8D9CC34
	public void set_layer(int value) { }

	// RVA: 0x8D9CC98 Offset: 0x8D9CC98 VA: 0x8D9CC98
	public int get_extraRenderLayer() { }

	// RVA: 0x8D9CCE8 Offset: 0x8D9CCE8 VA: 0x8D9CCE8
	public void set_extraRenderLayer(int value) { }

	// RVA: 0x8D9CD4C Offset: 0x8D9CD4C VA: 0x8D9CD4C
	public void set_extraPhysicsLayer(int value) { }

	[NativeMethod(Name = "SetSelfActive")]
	// RVA: 0x8D9CDB0 Offset: 0x8D9CDB0 VA: 0x8D9CDB0
	public void SetActive(bool value) { }

	[NativeMethod(Name = "IsSelfActive")]
	// RVA: 0x8D9CE14 Offset: 0x8D9CE14 VA: 0x8D9CE14
	public bool get_activeSelf() { }

	[NativeMethod(Name = "IsActive")]
	// RVA: 0x8D9CE64 Offset: 0x8D9CE64 VA: 0x8D9CE64
	public bool get_activeInHierarchy() { }

	[FreeFunction("GameObjectBindings::GetTag", HasExplicitThis = true)]
	// RVA: 0x8D9B91C Offset: 0x8D9B91C VA: 0x8D9B91C
	public string get_tag() { }

	[FreeFunction("GameObjectBindings::SetTag", HasExplicitThis = true)]
	// RVA: 0x8D9BA0C Offset: 0x8D9BA0C VA: 0x8D9BA0C
	public void set_tag(string value) { }

	[FreeFunction(Name = "GameObjectBindings::CompareTag", HasExplicitThis = true)]
	// RVA: 0x8D9BB60 Offset: 0x8D9BB60 VA: 0x8D9BB60
	public bool CompareTag(string tag) { }

	// RVA: 0x8D9CEB4 Offset: 0x8D9CEB4 VA: 0x8D9CEB4
	public bool IsName(string name) { }

	[FreeFunction(Name = "GameObjectBindings::IsName", HasExplicitThis = true)]
	// RVA: 0x8D9CF24 Offset: 0x8D9CF24 VA: 0x8D9CF24
	private bool IsNameInternal(string name) { }

	// RVA: 0x8D9CF88 Offset: 0x8D9CF88 VA: 0x8D9CF88
	public int GetNameNoAlloc(char[] buffer, out bool isValid) { }

	[FreeFunction(Name = "GameObjectBindings::GetNameNoAlloc", HasExplicitThis = true)]
	// RVA: 0x8D9D080 Offset: 0x8D9D080 VA: 0x8D9D080
	private int GetNameNoAllocInternal(IntPtr buffer, int bufferLength, IntPtr isValid) { }

	[FreeFunction(Name = "GameObjectBindings::FindGameObjectWithTag", ThrowsException = true)]
	// RVA: 0x8D9C984 Offset: 0x8D9C984 VA: 0x8D9C984
	public static GameObject FindGameObjectWithTag(string tag) { }

	[FreeFunction(Name = "GameObjectBindings::FindGameObjectsWithTag", ThrowsException = true)]
	// RVA: 0x8D9D100 Offset: 0x8D9D100 VA: 0x8D9D100
	public static GameObject[] FindGameObjectsWithTag(string tag) { }

	[FreeFunction(Name = "Scripting::SendScriptingMessage", HasExplicitThis = true)]
	// RVA: 0x8D9CA4C Offset: 0x8D9CA4C VA: 0x8D9CA4C
	public void SendMessage(string methodName, object value, SendMessageOptions options) { }

	[ExcludeFromDocs]
	// RVA: 0x8D9D150 Offset: 0x8D9D150 VA: 0x8D9D150
	public void SendMessage(string methodName, object value) { }

	[FreeFunction(Name = "Scripting::BroadcastScriptingMessage", HasExplicitThis = true)]
	// RVA: 0x8D9D1C4 Offset: 0x8D9D1C4 VA: 0x8D9D1C4
	public void BroadcastMessage(string methodName, object parameter, SendMessageOptions options) { }

	[ExcludeFromDocs]
	// RVA: 0x8D9D244 Offset: 0x8D9D244 VA: 0x8D9D244
	public void BroadcastMessage(string methodName) { }

	// RVA: 0x8D9D2B8 Offset: 0x8D9D2B8 VA: 0x8D9D2B8
	public void .ctor(string name) { }

	// RVA: 0x8D9D3EC Offset: 0x8D9D3EC VA: 0x8D9D3EC
	public void .ctor() { }

	// RVA: 0x8D9D4B8 Offset: 0x8D9D4B8 VA: 0x8D9D4B8
	public void .ctor(string name, Type[] components) { }

	[FreeFunction(Name = "GameObjectBindings::Internal_CreateGameObject")]
	// RVA: 0x8D9D388 Offset: 0x8D9D388 VA: 0x8D9D388
	private static void Internal_CreateGameObject(GameObject self, string name) { }

	[FreeFunction(Name = "GameObjectBindings::Find")]
	// RVA: 0x8D9D600 Offset: 0x8D9D600 VA: 0x8D9D600
	public static GameObject Find(string name) { }

	[FreeFunction("GameObjectBindings::GetScene", HasExplicitThis = true)]
	// RVA: 0x8D9D650 Offset: 0x8D9D650 VA: 0x8D9D650
	public Scene get_scene() { }

	// RVA: 0x8D9D710 Offset: 0x8D9D710 VA: 0x8D9D710
	public GameObject get_gameObject() { }

	[NativeMethod(Name = "IsDelayDestroying")]
	// RVA: 0x8D9D714 Offset: 0x8D9D714 VA: 0x8D9D714
	public bool IsDelayDestroying() { }

	[FreeFunction(Name = "GameObjectBindings::EnableDefaultExtraLayerToOne")]
	// RVA: 0x8D9D764 Offset: 0x8D9D764 VA: 0x8D9D764
	public static void EnableDefaultExtraLayerToOne(bool flag) { }

	// RVA: 0x8D9D6AC Offset: 0x8D9D6AC VA: 0x8D9D6AC
	private void get_scene_Injected(out Scene ret) { }
}
