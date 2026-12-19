// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[NativeHeader("Runtime/Export/Scripting/Component.bindings.h")]
[RequiredByNativeCode]
[NativeClass("Unity::Component")]
public class Component : Object // TypeDefIndex: 42428
{

	// Properties
	public Transform transform { get; }
	public GameObject gameObject { get; }
	public string tag { get; set; }

	// Methods

	[FreeFunction("GetTransform", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8D9AA20 Offset: 0x8D9AA20 VA: 0x8D9AA20
	public Transform get_transform() { }

	[FreeFunction("GetGameObject", HasExplicitThis = true)]
	// RVA: 0x8D9AA70 Offset: 0x8D9AA70 VA: 0x8D9AA70
	public GameObject get_gameObject() { }

	[TypeInferenceRule]
	// RVA: 0x8D9AAC0 Offset: 0x8D9AAC0 VA: 0x8D9AAC0
	public Component GetComponent(Type type) { }

	[FreeFunction(HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8D9ABC4 Offset: 0x8D9ABC4 VA: 0x8D9ABC4
	internal void GetComponentFastPath(Type type, IntPtr oneFurtherThanResultValue) { }

	// RVA: -1 Offset: -1
	public T GetComponent<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78EBD54 Offset: 0x78EBD54 VA: 0x78EBD54
	|-Component.GetComponent<object>
	|
	|-RVA: 0x78EBE0C Offset: 0x78EBE0C VA: 0x78EBE0C
	|-Component.GetComponent<__Il2CppFullySharedGenericType>
	*/

	[TypeInferenceRule]
	// RVA: 0x8D9AC30 Offset: 0x8D9AC30 VA: 0x8D9AC30
	public bool TryGetComponent(Type type, out Component component) { }

	// RVA: -1 Offset: -1
	public bool TryGetComponent<T>(out T component) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78ED4DC Offset: 0x78ED4DC VA: 0x78ED4DC
	|-Component.TryGetComponent<__Il2CppFullySharedGenericType>
	*/

	[FreeFunction(HasExplicitThis = true)]
	// RVA: 0x8D9ADF4 Offset: 0x8D9ADF4 VA: 0x8D9ADF4
	public Component GetComponent(string type) { }

	[TypeInferenceRule]
	// RVA: 0x8D9AE58 Offset: 0x8D9AE58 VA: 0x8D9AE58
	public Component GetComponentInChildren(Type t, bool includeInactive) { }

	[TypeInferenceRule]
	// RVA: 0x8D9AF70 Offset: 0x8D9AF70 VA: 0x8D9AF70
	public Component GetComponentInChildren(Type t) { }

	// RVA: -1 Offset: -1
	public T GetComponentInChildren<T>(bool includeInactive) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78EC2D4 Offset: 0x78EC2D4 VA: 0x78EC2D4
	|-Component.GetComponentInChildren<object>
	|
	|-RVA: 0x78EC404 Offset: 0x78EC404 VA: 0x78EC404
	|-Component.GetComponentInChildren<__Il2CppFullySharedGenericType>
	*/

	[ExcludeFromDocs]
	// RVA: -1 Offset: -1
	public T GetComponentInChildren<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78EC020 Offset: 0x78EC020 VA: 0x78EC020
	|-Component.GetComponentInChildren<object>
	|
	|-RVA: 0x78EC14C Offset: 0x78EC14C VA: 0x78EC14C
	|-Component.GetComponentInChildren<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x8D9B018 Offset: 0x8D9B018 VA: 0x8D9B018
	public Component[] GetComponentsInChildren(Type t, bool includeInactive) { }

	[ExcludeFromDocs]
	// RVA: 0x8D9B1C0 Offset: 0x8D9B1C0 VA: 0x8D9B1C0
	public Component[] GetComponentsInChildren(Type t) { }

	// RVA: -1 Offset: -1
	public T[] GetComponentsInChildren<T>(bool includeInactive) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78ECEB8 Offset: 0x78ECEB8 VA: 0x78ECEB8
	|-Component.GetComponentsInChildren<object>
	|
	|-RVA: 0x78ECFF4 Offset: 0x78ECFF4 VA: 0x78ECFF4
	|-Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public void GetComponentsInChildren<T>(bool includeInactive, List<T> result) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78ED140 Offset: 0x78ED140 VA: 0x78ED140
	|-Component.GetComponentsInChildren<object>
	|
	|-RVA: 0x78ED1C0 Offset: 0x78ED1C0 VA: 0x78ED1C0
	|-Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public T[] GetComponentsInChildren<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78ECD74 Offset: 0x78ECD74 VA: 0x78ECD74
	|-Component.GetComponentsInChildren<object>
	|
	|-RVA: 0x78ECE28 Offset: 0x78ECE28 VA: 0x78ECE28
	|-Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public void GetComponentsInChildren<T>(List<T> results) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78ECF30 Offset: 0x78ECF30 VA: 0x78ECF30
	|-Component.GetComponentsInChildren<object>
	|
	|-RVA: 0x78ED0A0 Offset: 0x78ED0A0 VA: 0x78ED0A0
	|-Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>
	*/

	[TypeInferenceRule]
	// RVA: 0x8D9B2AC Offset: 0x8D9B2AC VA: 0x8D9B2AC
	public Component GetComponentInParent(Type t, bool includeInactive) { }

	[TypeInferenceRule]
	// RVA: 0x8D9B3C4 Offset: 0x8D9B3C4 VA: 0x8D9B3C4
	public Component GetComponentInParent(Type t) { }

	// RVA: -1 Offset: -1
	public T GetComponentInParent<T>(bool includeInactive) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78EC84C Offset: 0x78EC84C VA: 0x78EC84C
	|-Component.GetComponentInParent<object>
	|
	|-RVA: 0x78EC97C Offset: 0x78EC97C VA: 0x78EC97C
	|-Component.GetComponentInParent<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public T GetComponentInParent<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78EC598 Offset: 0x78EC598 VA: 0x78EC598
	|-Component.GetComponentInParent<object>
	|
	|-RVA: 0x78EC6C4 Offset: 0x78EC6C4 VA: 0x78EC6C4
	|-Component.GetComponentInParent<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x8D9B46C Offset: 0x8D9B46C VA: 0x8D9B46C
	public Component[] GetComponentsInParent(Type t, bool includeInactive) { }

	[ExcludeFromDocs]
	// RVA: 0x8D9B614 Offset: 0x8D9B614 VA: 0x8D9B614
	public Component[] GetComponentsInParent(Type t) { }

	// RVA: -1 Offset: -1
	public T[] GetComponentsInParent<T>(bool includeInactive) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78ED304 Offset: 0x78ED304 VA: 0x78ED304
	|-Component.GetComponentsInParent<object>
	|
	|-RVA: 0x78ED37C Offset: 0x78ED37C VA: 0x78ED37C
	|-Component.GetComponentsInParent<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public void GetComponentsInParent<T>(bool includeInactive, List<T> results) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78ED428 Offset: 0x78ED428 VA: 0x78ED428
	|-Component.GetComponentsInParent<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public T[] GetComponentsInParent<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78ED274 Offset: 0x78ED274 VA: 0x78ED274
	|-Component.GetComponentsInParent<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x8D9B61C Offset: 0x8D9B61C VA: 0x8D9B61C
	public Component[] GetComponents(Type type) { }

	[FreeFunction(HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8D9B7BC Offset: 0x8D9B7BC VA: 0x8D9B7BC
	private void GetComponentsForListInternal(Type searchType, object resultList) { }

	// RVA: 0x8D9B828 Offset: 0x8D9B828 VA: 0x8D9B828
	public void GetComponents(Type type, List<Component> results) { }

	// RVA: -1 Offset: -1
	public void GetComponents<T>(List<T> results) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78ECC14 Offset: 0x78ECC14 VA: 0x78ECC14
	|-Component.GetComponents<object>
	|
	|-RVA: 0x78ECCC4 Offset: 0x78ECCC4 VA: 0x78ECCC4
	|-Component.GetComponents<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x8D9B894 Offset: 0x8D9B894 VA: 0x8D9B894
	public string get_tag() { }

	// RVA: 0x8D9B96C Offset: 0x8D9B96C VA: 0x8D9B96C
	public void set_tag(string value) { }

	// RVA: -1 Offset: -1
	public T[] GetComponents<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78ECB10 Offset: 0x78ECB10 VA: 0x78ECB10
	|-Component.GetComponents<object>
	|
	|-RVA: 0x78ECB78 Offset: 0x78ECB78 VA: 0x78ECB78
	|-Component.GetComponents<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x8D9BA70 Offset: 0x8D9BA70 VA: 0x8D9BA70
	public int GetComponentIndex() { }

	// RVA: 0x8D9BAC0 Offset: 0x8D9BAC0 VA: 0x8D9BAC0
	public bool CompareTag(string tag) { }

	[FreeFunction(HasExplicitThis = true)]
	// RVA: 0x8D9BBC4 Offset: 0x8D9BBC4 VA: 0x8D9BBC4
	public void SendMessageUpwards(string methodName, object value, SendMessageOptions options) { }

	[ExcludeFromDocs]
	// RVA: 0x8D9BC44 Offset: 0x8D9BC44 VA: 0x8D9BC44
	public void SendMessageUpwards(string methodName, object value) { }

	[ExcludeFromDocs]
	// RVA: 0x8D9BCB8 Offset: 0x8D9BCB8 VA: 0x8D9BCB8
	public void SendMessageUpwards(string methodName) { }

	// RVA: 0x8D9BD2C Offset: 0x8D9BD2C VA: 0x8D9BD2C
	public void SendMessageUpwards(string methodName, SendMessageOptions options) { }

	// RVA: 0x8D9BDA4 Offset: 0x8D9BDA4 VA: 0x8D9BDA4
	public void SendMessage(string methodName, object value) { }

	// RVA: 0x8D9BE98 Offset: 0x8D9BE98 VA: 0x8D9BE98
	public void SendMessage(string methodName) { }

	[FreeFunction("SendMessage", HasExplicitThis = true)]
	// RVA: 0x8D9BE18 Offset: 0x8D9BE18 VA: 0x8D9BE18
	public void SendMessage(string methodName, object value, SendMessageOptions options) { }

	// RVA: 0x8D9BF0C Offset: 0x8D9BF0C VA: 0x8D9BF0C
	public void SendMessage(string methodName, SendMessageOptions options) { }

	[FreeFunction("BroadcastMessage", HasExplicitThis = true)]
	// RVA: 0x8D9BF84 Offset: 0x8D9BF84 VA: 0x8D9BF84
	public void BroadcastMessage(string methodName, object parameter, SendMessageOptions options) { }

	[ExcludeFromDocs]
	// RVA: 0x8D9C004 Offset: 0x8D9C004 VA: 0x8D9C004
	public void BroadcastMessage(string methodName, object parameter) { }

	[ExcludeFromDocs]
	// RVA: 0x8D9C078 Offset: 0x8D9C078 VA: 0x8D9C078
	public void BroadcastMessage(string methodName) { }

	// RVA: 0x8D9C0EC Offset: 0x8D9C0EC VA: 0x8D9C0EC
	public void BroadcastMessage(string methodName, SendMessageOptions options) { }

	// RVA: 0x8D99B98 Offset: 0x8D99B98 VA: 0x8D99B98
	public void .ctor() { }
}
