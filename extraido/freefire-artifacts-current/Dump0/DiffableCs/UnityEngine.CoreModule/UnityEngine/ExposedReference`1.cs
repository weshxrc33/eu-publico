// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[UsedByNativeCode(Name = "ExposedReference")]
[Serializable]
public struct ExposedReference<T> // TypeDefIndex: 42243
{

	// Fields
	[SerializeField]
	public PropertyName exposedName; // 0x0
	[SerializeField]
	public Object defaultValue; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public T Resolve(IExposedPropertyTable resolver) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80A1BB8 Offset: 0x80A1BB8 VA: 0x80A1BB8
	|-ExposedReference<object>.Resolve
	*/
}
