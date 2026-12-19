// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
internal struct TransformDispatchData : IDisposable // TypeDefIndex: 42380
{

	// Fields
	public NativeArray<int> transformedID; // 0x0
	public NativeArray<int> parentID; // 0x10
	public NativeArray<Matrix4x4> localToWorldMatrices; // 0x20
	public NativeArray<Vector3> positions; // 0x30
	public NativeArray<Quaternion> rotations; // 0x40
	public NativeArray<Vector3> scales; // 0x50

	// Methods

	// RVA: 0x8D950BC Offset: 0x8D950BC VA: 0x8D950BC Slot: 4
	public void Dispose() { }
}
