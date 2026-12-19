// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class UGCObjectPool<T> // TypeDefIndex: 38321
{

	// Fields
	private SimplePool simplePool; // 0x0
	private int InitCountPerFrame; // 0x0
	private int initLeft; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x864A384 Offset: 0x864A384 VA: 0x864A384
	|-UGCObjectPool<object>..ctor
	|
	|-RVA: 0x864AA7C Offset: 0x864AA7C VA: 0x864AA7C
	|-UGCObjectPool<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	public UGCObjectPool<T> Create(Func<object> New) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x864A404 Offset: 0x864A404 VA: 0x864A404
	|-UGCObjectPool<object>.Create
	|
	|-RVA: 0x864AAFC Offset: 0x864AAFC VA: 0x864AAFC
	|-UGCObjectPool<__Il2CppFullySharedGenericType>.Create
	*/

	// RVA: -1 Offset: -1
	public UGCObjectPool<T> Create(int initCount = 0) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x864A438 Offset: 0x864A438 VA: 0x864A438
	|-UGCObjectPool<object>.Create
	|
	|-RVA: 0x864AB30 Offset: 0x864AB30 VA: 0x864AB30
	|-UGCObjectPool<__Il2CppFullySharedGenericType>.Create
	*/

	// RVA: -1 Offset: -1
	public void StartWarmUp(int addCount, int perFrameCount) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x864A714 Offset: 0x864A714 VA: 0x864A714
	|-UGCObjectPool<object>.StartWarmUp
	|
	|-RVA: 0x864AE0C Offset: 0x864AE0C VA: 0x864AE0C
	|-UGCObjectPool<__Il2CppFullySharedGenericType>.StartWarmUp
	*/

	// RVA: -1 Offset: -1
	public void StopWarmUp() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x864A724 Offset: 0x864A724 VA: 0x864A724
	|-UGCObjectPool<object>.StopWarmUp
	|
	|-RVA: 0x864AE1C Offset: 0x864AE1C VA: 0x864AE1C
	|-UGCObjectPool<__Il2CppFullySharedGenericType>.StopWarmUp
	*/

	// RVA: -1 Offset: -1
	public bool IsInitFinish() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x864A72C Offset: 0x864A72C VA: 0x864A72C
	|-UGCObjectPool<object>.IsInitFinish
	|
	|-RVA: 0x864AE24 Offset: 0x864AE24 VA: 0x864AE24
	|-UGCObjectPool<__Il2CppFullySharedGenericType>.IsInitFinish
	*/

	// RVA: -1 Offset: -1
	public void AddInitItemOnTick() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x864A73C Offset: 0x864A73C VA: 0x864A73C
	|-UGCObjectPool<object>.AddInitItemOnTick
	|
	|-RVA: 0x864AE34 Offset: 0x864AE34 VA: 0x864AE34
	|-UGCObjectPool<__Il2CppFullySharedGenericType>.AddInitItemOnTick
	*/

	// RVA: -1 Offset: -1
	public void Put(IUGCObjectPoolItem item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x864A7E4 Offset: 0x864A7E4 VA: 0x864A7E4
	|-UGCObjectPool<object>.Put
	|
	|-RVA: 0x864AEDC Offset: 0x864AEDC VA: 0x864AEDC
	|-UGCObjectPool<__Il2CppFullySharedGenericType>.Put
	*/

	// RVA: -1 Offset: -1
	public T Get() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x864A954 Offset: 0x864A954 VA: 0x864A954
	|-UGCObjectPool<object>.Get
	|
	|-RVA: 0x864B098 Offset: 0x864B098 VA: 0x864B098
	|-UGCObjectPool<__Il2CppFullySharedGenericType>.Get
	*/

	// RVA: -1 Offset: -1
	public void EnableStatistics() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x864AA0C Offset: 0x864AA0C VA: 0x864AA0C
	|-UGCObjectPool<object>.EnableStatistics
	|
	|-RVA: 0x864B1A4 Offset: 0x864B1A4 VA: 0x864B1A4
	|-UGCObjectPool<__Il2CppFullySharedGenericType>.EnableStatistics
	*/

	// RVA: -1 Offset: -1
	public void GetStatistics(out int poolHits, out int newCreates) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x864AA28 Offset: 0x864AA28 VA: 0x864AA28
	|-UGCObjectPool<object>.GetStatistics
	|
	|-RVA: 0x864B1C0 Offset: 0x864B1C0 VA: 0x864B1C0
	|-UGCObjectPool<__Il2CppFullySharedGenericType>.GetStatistics
	*/

	// RVA: -1 Offset: -1
	public void ResetStatistics() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x864AA44 Offset: 0x864AA44 VA: 0x864AA44
	|-UGCObjectPool<object>.ResetStatistics
	|
	|-RVA: 0x864B1DC Offset: 0x864B1DC VA: 0x864B1DC
	|-UGCObjectPool<__Il2CppFullySharedGenericType>.ResetStatistics
	*/

	// RVA: -1 Offset: -1
	public int GetPoolCount() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x864AA60 Offset: 0x864AA60 VA: 0x864AA60
	|-UGCObjectPool<object>.GetPoolCount
	|
	|-RVA: 0x864B1F8 Offset: 0x864B1F8 VA: 0x864B1F8
	|-UGCObjectPool<__Il2CppFullySharedGenericType>.GetPoolCount
	*/
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c<T> // TypeDefIndex: 38320
{

	// Fields
	public static readonly UGCObjectPool.<>c<T> <>9; // 0x0
	public static Func<object> <>9__5_0; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	private static void .cctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B2E90C Offset: 0x7B2E90C VA: 0x7B2E90C
	|-UGCObjectPool.<>c<object>..cctor
	|
	|-RVA: 0x7B2F9AC Offset: 0x7B2F9AC VA: 0x7B2F9AC
	|-UGCObjectPool.<>c<__Il2CppFullySharedGenericType>..cctor
	*/

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B2EADC Offset: 0x7B2EADC VA: 0x7B2EADC
	|-UGCObjectPool.<>c<object>..ctor
	|
	|-RVA: 0x7B2FBE0 Offset: 0x7B2FBE0 VA: 0x7B2FBE0
	|-UGCObjectPool.<>c<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	internal object <Create>b__5_0() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B2EAE4 Offset: 0x7B2EAE4 VA: 0x7B2EAE4
	|-UGCObjectPool.<>c<object>.<Create>b__5_0
	|
	|-RVA: 0x7B2FBE8 Offset: 0x7B2FBE8 VA: 0x7B2FBE8
	|-UGCObjectPool.<>c<__Il2CppFullySharedGenericType>.<Create>b__5_0
	*/
}
