// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[NativeHeader("Configuration/UnityConfigure.h")]
[NativeHeader("Runtime/Transform/ScriptBindings/TransformScriptBindings.h")]
[RequiredByNativeCode]
[NativeHeader("Runtime/Transform/Transform.h")]
public class Transform : Component, IEnumerable // TypeDefIndex: 42492
{

	// Properties
	public Vector3 position { get; set; }
	public Vector3 localPosition { get; set; }
	public Vector3 eulerAngles { get; set; }
	public Vector3 localEulerAngles { get; set; }
	public Vector3 right { get; set; }
	public Vector3 up { get; set; }
	public Vector3 forward { get; set; }
	public Quaternion rotation { get; set; }
	public Quaternion localRotation { get; set; }
	public Vector3 localScale { get; set; }
	public Transform parent { get; set; }
	internal Transform parentInternal { get; set; }
	public Matrix4x4 worldToLocalMatrix { get; }
	public Matrix4x4 localToWorldMatrix { get; }
	public Transform root { get; }
	public int childCount { get; }
	public Vector3 lossyScale { get; }
	[NativeProperty("HasChangedDeprecated")]
	public bool hasChanged { get; set; }

	// Methods

	// RVA: 0x8DA9D68 Offset: 0x8DA9D68 VA: 0x8DA9D68
	protected void .ctor() { }

	// RVA: 0x8DA9F3C Offset: 0x8DA9F3C VA: 0x8DA9F3C
	public Vector3 get_position() { }

	// RVA: 0x8DAA004 Offset: 0x8DAA004 VA: 0x8DAA004
	public void set_position(Vector3 value) { }

	// RVA: 0x8DA83D8 Offset: 0x8DA83D8 VA: 0x8DA83D8
	public Vector3 get_localPosition() { }

	// RVA: 0x8DA8508 Offset: 0x8DA8508 VA: 0x8DA8508
	public void set_localPosition(Vector3 value) { }

	// RVA: 0x8DAA1A4 Offset: 0x8DAA1A4 VA: 0x8DAA1A4
	public Vector3 get_eulerAngles() { }

	// RVA: 0x8DAA28C Offset: 0x8DAA28C VA: 0x8DAA28C
	public void set_eulerAngles(Vector3 value) { }

	// RVA: 0x8DAA378 Offset: 0x8DAA378 VA: 0x8DAA378
	public Vector3 get_localEulerAngles() { }

	// RVA: 0x8DAA460 Offset: 0x8DAA460 VA: 0x8DAA460
	public void set_localEulerAngles(Vector3 value) { }

	// RVA: 0x8DAA54C Offset: 0x8DAA54C VA: 0x8DAA54C
	public Vector3 get_right() { }

	// RVA: 0x8DAA60C Offset: 0x8DAA60C VA: 0x8DAA60C
	public void set_right(Vector3 value) { }

	// RVA: 0x8DAA6D4 Offset: 0x8DAA6D4 VA: 0x8DAA6D4
	public Vector3 get_up() { }

	// RVA: 0x8DAA794 Offset: 0x8DAA794 VA: 0x8DAA794
	public void set_up(Vector3 value) { }

	// RVA: 0x8DAA85C Offset: 0x8DAA85C VA: 0x8DAA85C
	public Vector3 get_forward() { }

	// RVA: 0x8DAA91C Offset: 0x8DAA91C VA: 0x8DAA91C
	public void set_forward(Vector3 value) { }

	// RVA: 0x8DAA22C Offset: 0x8DAA22C VA: 0x8DAA22C
	public Quaternion get_rotation() { }

	// RVA: 0x8DAA304 Offset: 0x8DAA304 VA: 0x8DAA304
	public void set_rotation(Quaternion value) { }

	// RVA: 0x8DAA400 Offset: 0x8DAA400 VA: 0x8DAA400
	public Quaternion get_localRotation() { }

	// RVA: 0x8DAA4D8 Offset: 0x8DAA4D8 VA: 0x8DAA4D8
	public void set_localRotation(Quaternion value) { }

	// RVA: 0x8DAAB0C Offset: 0x8DAAB0C VA: 0x8DAAB0C
	public Vector3 get_localScale() { }

	// RVA: 0x8DAABD4 Offset: 0x8DAABD4 VA: 0x8DAABD4
	public void set_localScale(Vector3 value) { }

	// RVA: 0x8DA9C90 Offset: 0x8DA9C90 VA: 0x8DA9C90
	public Transform get_parent() { }

	// RVA: 0x8DAACFC Offset: 0x8DAACFC VA: 0x8DAACFC
	public void set_parent(Transform value) { }

	// RVA: 0x8DAACAC Offset: 0x8DAACAC VA: 0x8DAACAC
	internal Transform get_parentInternal() { }

	// RVA: 0x8DAADE4 Offset: 0x8DAADE4 VA: 0x8DAADE4
	internal void set_parentInternal(Transform value) { }

	// RVA: 0x8DAAE50 Offset: 0x8DAAE50 VA: 0x8DAAE50
	private Transform GetParent() { }

	// RVA: 0x8DAAEA0 Offset: 0x8DAAEA0 VA: 0x8DAAEA0
	public void SetParent(Transform p) { }

	[FreeFunction("SetParent", HasExplicitThis = true)]
	// RVA: 0x8DAAF0C Offset: 0x8DAAF0C VA: 0x8DAAF0C
	public void SetParent(Transform parent, bool worldPositionStays) { }

	// RVA: 0x8DAAF78 Offset: 0x8DAAF78 VA: 0x8DAAF78
	public Matrix4x4 get_worldToLocalMatrix() { }

	// RVA: 0x8DA90CC Offset: 0x8DA90CC VA: 0x8DA90CC
	public Matrix4x4 get_localToWorldMatrix() { }

	// RVA: 0x8DAB0BC Offset: 0x8DAB0BC VA: 0x8DAB0BC
	public void SetPositionAndRotation(Vector3 position, Quaternion rotation) { }

	// RVA: 0x8DAB190 Offset: 0x8DAB190 VA: 0x8DAB190
	public void Translate(Vector3 translation, Space relativeTo) { }

	// RVA: 0x8DAB368 Offset: 0x8DAB368 VA: 0x8DAB368
	public void Translate(Vector3 translation) { }

	// RVA: 0x8DAB370 Offset: 0x8DAB370 VA: 0x8DAB370
	public void Translate(float x, float y, float z, Space relativeTo) { }

	// RVA: 0x8DAB374 Offset: 0x8DAB374 VA: 0x8DAB374
	public void Translate(float x, float y, float z) { }

	// RVA: 0x8DAB37C Offset: 0x8DAB37C VA: 0x8DAB37C
	public void Rotate(Vector3 eulers, Space relativeTo) { }

	// RVA: 0x8DAB768 Offset: 0x8DAB768 VA: 0x8DAB768
	public void Rotate(Vector3 eulers) { }

	// RVA: 0x8DAB770 Offset: 0x8DAB770 VA: 0x8DAB770
	public void Rotate(float xAngle, float yAngle, float zAngle, Space relativeTo) { }

	// RVA: 0x8DAB774 Offset: 0x8DAB774 VA: 0x8DAB774
	public void Rotate(float xAngle, float yAngle, float zAngle) { }

	[NativeMethod("RotateAround")]
	// RVA: 0x8DAB77C Offset: 0x8DAB77C VA: 0x8DAB77C
	internal void RotateAroundInternal(Vector3 axis, float angle) { }

	// RVA: 0x8DAB860 Offset: 0x8DAB860 VA: 0x8DAB860
	public void Rotate(Vector3 axis, float angle, Space relativeTo) { }

	// RVA: 0x8DAB9A4 Offset: 0x8DAB9A4 VA: 0x8DAB9A4
	public void Rotate(Vector3 axis, float angle) { }

	// RVA: 0x8DAB9AC Offset: 0x8DAB9AC VA: 0x8DAB9AC
	public void RotateAround(Vector3 point, Vector3 axis, float angle) { }

	// RVA: 0x8DABB04 Offset: 0x8DABB04 VA: 0x8DABB04
	public void LookAt(Transform target) { }

	// RVA: 0x8DABD04 Offset: 0x8DABD04 VA: 0x8DABD04
	public void LookAt(Vector3 worldPosition, Vector3 worldUp) { }

	// RVA: 0x8DABDD4 Offset: 0x8DABDD4 VA: 0x8DABDD4
	public void LookAt(Vector3 worldPosition) { }

	[FreeFunction("Internal_LookAt", HasExplicitThis = true)]
	// RVA: 0x8DABD6C Offset: 0x8DABD6C VA: 0x8DABD6C
	private void Internal_LookAt(Vector3 worldPosition, Vector3 worldUp) { }

	// RVA: 0x8DAB2F8 Offset: 0x8DAB2F8 VA: 0x8DAB2F8
	public Vector3 TransformDirection(Vector3 direction) { }

	// RVA: 0x8DABF6C Offset: 0x8DABF6C VA: 0x8DABF6C
	public Vector3 InverseTransformDirection(Vector3 direction) { }

	// RVA: 0x8DAC048 Offset: 0x8DAC048 VA: 0x8DAC048
	public Vector3 TransformVector(Vector3 vector) { }

	// RVA: 0x8DAC124 Offset: 0x8DAC124 VA: 0x8DAC124
	public Vector3 InverseTransformVector(Vector3 vector) { }

	// RVA: 0x8DAC200 Offset: 0x8DAC200 VA: 0x8DAC200
	public Vector3 TransformPoint(Vector3 position) { }

	// RVA: 0x8DAC2DC Offset: 0x8DAC2DC VA: 0x8DAC2DC
	public Vector3 TransformPoint(float x, float y, float z) { }

	// RVA: 0x8DAC34C Offset: 0x8DAC34C VA: 0x8DAC34C
	public Vector3 InverseTransformPoint(Vector3 position) { }

	// RVA: 0x8DAC428 Offset: 0x8DAC428 VA: 0x8DAC428
	public Vector3 InverseTransformPoint(float x, float y, float z) { }

	// RVA: 0x8DAC498 Offset: 0x8DAC498 VA: 0x8DAC498
	public Transform get_root() { }

	// RVA: 0x8DAC4E8 Offset: 0x8DAC4E8 VA: 0x8DAC4E8
	private Transform GetRoot() { }

	[NativeMethod("GetChildrenCount")]
	// RVA: 0x8DAC538 Offset: 0x8DAC538 VA: 0x8DAC538
	public int get_childCount() { }

	[FreeFunction("DetachChildren", HasExplicitThis = true)]
	// RVA: 0x8DAC588 Offset: 0x8DAC588 VA: 0x8DAC588
	public void DetachChildren() { }

	// RVA: 0x8DAC5D8 Offset: 0x8DAC5D8 VA: 0x8DAC5D8
	public void SetAsFirstSibling() { }

	// RVA: 0x8DAC628 Offset: 0x8DAC628 VA: 0x8DAC628
	public void SetAsLastSibling() { }

	// RVA: 0x8DAC678 Offset: 0x8DAC678 VA: 0x8DAC678
	public void SetSiblingIndex(int index) { }

	// RVA: 0x8DAC6DC Offset: 0x8DAC6DC VA: 0x8DAC6DC
	public int GetSiblingIndex() { }

	[FreeFunction]
	// RVA: 0x8DAC72C Offset: 0x8DAC72C VA: 0x8DAC72C
	private static Transform FindRelativeTransformWithPath(Transform transform, string path, bool isActiveOnly) { }

	// RVA: 0x8DAC798 Offset: 0x8DAC798 VA: 0x8DAC798
	public Transform Find(string n) { }

	[NativeMethod("GetWorldScaleLossy")]
	// RVA: 0x8DAC850 Offset: 0x8DAC850 VA: 0x8DAC850
	public Vector3 get_lossyScale() { }

	[FreeFunction("Internal_IsChildOrSameTransform", HasExplicitThis = true)]
	// RVA: 0x8DAC918 Offset: 0x8DAC918 VA: 0x8DAC918
	public bool IsChildOf(Transform parent) { }

	// RVA: 0x8DAC97C Offset: 0x8DAC97C VA: 0x8DAC97C
	public bool get_hasChanged() { }

	// RVA: 0x8DAC9CC Offset: 0x8DAC9CC VA: 0x8DAC9CC
	public void set_hasChanged(bool value) { }

	// RVA: 0x8DACA30 Offset: 0x8DACA30 VA: 0x8DACA30 Slot: 4
	public IEnumerator GetEnumerator() { }

	[NativeThrows]
	[FreeFunction("GetChild", HasExplicitThis = true)]
	// RVA: 0x8DACAE8 Offset: 0x8DACAE8 VA: 0x8DACAE8
	public Transform GetChild(int index) { }

	// RVA: 0x8DA9FA0 Offset: 0x8DA9FA0 VA: 0x8DA9FA0
	private void get_position_Injected(out Vector3 ret) { }

	// RVA: 0x8DAA078 Offset: 0x8DAA078 VA: 0x8DAA078
	private void set_position_Injected(ref Vector3 value) { }

	// RVA: 0x8DAA0DC Offset: 0x8DAA0DC VA: 0x8DAA0DC
	private void get_localPosition_Injected(out Vector3 ret) { }

	// RVA: 0x8DAA140 Offset: 0x8DAA140 VA: 0x8DAA140
	private void set_localPosition_Injected(ref Vector3 value) { }

	// RVA: 0x8DAA97C Offset: 0x8DAA97C VA: 0x8DAA97C
	private void get_rotation_Injected(out Quaternion ret) { }

	// RVA: 0x8DAA9E0 Offset: 0x8DAA9E0 VA: 0x8DAA9E0
	private void set_rotation_Injected(ref Quaternion value) { }

	// RVA: 0x8DAAA44 Offset: 0x8DAAA44 VA: 0x8DAAA44
	private void get_localRotation_Injected(out Quaternion ret) { }

	// RVA: 0x8DAAAA8 Offset: 0x8DAAAA8 VA: 0x8DAAAA8
	private void set_localRotation_Injected(ref Quaternion value) { }

	// RVA: 0x8DAAB70 Offset: 0x8DAAB70 VA: 0x8DAAB70
	private void get_localScale_Injected(out Vector3 ret) { }

	// RVA: 0x8DAAC48 Offset: 0x8DAAC48 VA: 0x8DAAC48
	private void set_localScale_Injected(ref Vector3 value) { }

	// RVA: 0x8DAAFF4 Offset: 0x8DAAFF4 VA: 0x8DAAFF4
	private void get_worldToLocalMatrix_Injected(out Matrix4x4 ret) { }

	// RVA: 0x8DAB058 Offset: 0x8DAB058 VA: 0x8DAB058
	private void get_localToWorldMatrix_Injected(out Matrix4x4 ret) { }

	// RVA: 0x8DAB124 Offset: 0x8DAB124 VA: 0x8DAB124
	private void SetPositionAndRotation_Injected(ref Vector3 position, ref Quaternion rotation) { }

	// RVA: 0x8DAB7E8 Offset: 0x8DAB7E8 VA: 0x8DAB7E8
	private void RotateAroundInternal_Injected(ref Vector3 axis, float angle) { }

	// RVA: 0x8DABE94 Offset: 0x8DABE94 VA: 0x8DABE94
	private void Internal_LookAt_Injected(ref Vector3 worldPosition, ref Vector3 worldUp) { }

	// RVA: 0x8DABF00 Offset: 0x8DABF00 VA: 0x8DABF00
	private void TransformDirection_Injected(ref Vector3 direction, out Vector3 ret) { }

	// RVA: 0x8DABFDC Offset: 0x8DABFDC VA: 0x8DABFDC
	private void InverseTransformDirection_Injected(ref Vector3 direction, out Vector3 ret) { }

	// RVA: 0x8DAC0B8 Offset: 0x8DAC0B8 VA: 0x8DAC0B8
	private void TransformVector_Injected(ref Vector3 vector, out Vector3 ret) { }

	// RVA: 0x8DAC194 Offset: 0x8DAC194 VA: 0x8DAC194
	private void InverseTransformVector_Injected(ref Vector3 vector, out Vector3 ret) { }

	// RVA: 0x8DAC270 Offset: 0x8DAC270 VA: 0x8DAC270
	private void TransformPoint_Injected(ref Vector3 position, out Vector3 ret) { }

	// RVA: 0x8DAC3BC Offset: 0x8DAC3BC VA: 0x8DAC3BC
	private void InverseTransformPoint_Injected(ref Vector3 position, out Vector3 ret) { }

	// RVA: 0x8DAC8B4 Offset: 0x8DAC8B4 VA: 0x8DAC8B4
	private void get_lossyScale_Injected(out Vector3 ret) { }
}

// Dll : UnityEngine.CoreModule.dll
// Namespace: 
private class Enumerator : IEnumerator // TypeDefIndex: 42491
{

	// Fields
	private Transform outer; // 0x10
	private int currentIndex; // 0x18

	// Properties
	public object Current { get; }

	// Methods

	// RVA: 0x8DACAAC Offset: 0x8DACAAC VA: 0x8DACAAC
	internal void .ctor(Transform outer) { }

	// RVA: 0x8DACB4C Offset: 0x8DACB4C VA: 0x8DACB4C Slot: 5
	public object get_Current() { }

	// RVA: 0x8DACBBC Offset: 0x8DACBBC VA: 0x8DACBBC Slot: 4
	public bool MoveNext() { }

	// RVA: 0x8DACC28 Offset: 0x8DACC28 VA: 0x8DACC28 Slot: 6
	public void Reset() { }
}
