// Dll : UnityEngine.AndroidJNIModule.dll
// Namespace: UnityEngine
public class AndroidJavaObject : IDisposable // TypeDefIndex: 44014
{

	// Fields
	private static bool enableDebugPrints; // 0x0
	internal GlobalJavaObjectRef m_jobject; // 0x10
	internal GlobalJavaObjectRef m_jclass; // 0x18

	// Methods

	// RVA: 0x8D0B5A0 Offset: 0x8D0B5A0 VA: 0x8D0B5A0
	public void .ctor(string className, object[] args) { }

	// RVA: 0x8D09C7C Offset: 0x8D09C7C VA: 0x8D09C7C
	public void .ctor(IntPtr jobject) { }

	// RVA: 0x8D0A8D8 Offset: 0x8D0A8D8 VA: 0x8D0A8D8 Slot: 4
	public void Dispose() { }

	// RVA: 0x8D0B920 Offset: 0x8D0B920 VA: 0x8D0B920
	public void Call(string methodName, object[] args) { }

	// RVA: 0x8D0B9E8 Offset: 0x8D0B9E8 VA: 0x8D0B9E8
	public void CallStatic(string methodName, object[] args) { }

	// RVA: -1 Offset: -1
	public FieldType Get<FieldType>(string fieldName) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7864CA4 Offset: 0x7864CA4 VA: 0x7864CA4
	|-AndroidJavaObject.Get<object>
	|
	|-RVA: 0x7864D20 Offset: 0x7864D20 VA: 0x7864D20
	|-AndroidJavaObject.Get<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public FieldType GetStatic<FieldType>(string fieldName) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7864E48 Offset: 0x7864E48 VA: 0x7864E48
	|-AndroidJavaObject.GetStatic<object>
	|
	|-RVA: 0x7864EC4 Offset: 0x7864EC4 VA: 0x7864EC4
	|-AndroidJavaObject.GetStatic<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x8D0AC60 Offset: 0x8D0AC60 VA: 0x8D0AC60
	public IntPtr GetRawObject() { }

	// RVA: 0x8D0BAC8 Offset: 0x8D0BAC8 VA: 0x8D0BAC8
	public IntPtr GetRawClass() { }

	// RVA: -1 Offset: -1
	public ReturnType Call<ReturnType>(string methodName, object[] args) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78630EC Offset: 0x78630EC VA: 0x78630EC
	|-AndroidJavaObject.Call<bool>
	|
	|-RVA: 0x786315C Offset: 0x786315C VA: 0x786315C
	|-AndroidJavaObject.Call<char>
	|
	|-RVA: 0x78631CC Offset: 0x78631CC VA: 0x78631CC
	|-AndroidJavaObject.Call<double>
	|
	|-RVA: 0x786323C Offset: 0x786323C VA: 0x786323C
	|-AndroidJavaObject.Call<short>
	|
	|-RVA: 0x78632AC Offset: 0x78632AC VA: 0x78632AC
	|-AndroidJavaObject.Call<int>
	|
	|-RVA: 0x786331C Offset: 0x786331C VA: 0x786331C
	|-AndroidJavaObject.Call<long>
	|
	|-RVA: 0x786338C Offset: 0x786338C VA: 0x786338C
	|-AndroidJavaObject.Call<object>
	|
	|-RVA: 0x78633FC Offset: 0x78633FC VA: 0x78633FC
	|-AndroidJavaObject.Call<sbyte>
	|
	|-RVA: 0x786346C Offset: 0x786346C VA: 0x786346C
	|-AndroidJavaObject.Call<float>
	|
	|-RVA: 0x78634DC Offset: 0x78634DC VA: 0x78634DC
	|-AndroidJavaObject.Call<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public ReturnType CallStatic<ReturnType>(string methodName, object[] args) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7863614 Offset: 0x7863614 VA: 0x7863614
	|-AndroidJavaObject.CallStatic<bool>
	|
	|-RVA: 0x7863684 Offset: 0x7863684 VA: 0x7863684
	|-AndroidJavaObject.CallStatic<double>
	|
	|-RVA: 0x78636F4 Offset: 0x78636F4 VA: 0x78636F4
	|-AndroidJavaObject.CallStatic<int>
	|
	|-RVA: 0x7863764 Offset: 0x7863764 VA: 0x7863764
	|-AndroidJavaObject.CallStatic<object>
	|
	|-RVA: 0x78637D4 Offset: 0x78637D4 VA: 0x78637D4
	|-AndroidJavaObject.CallStatic<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x8D0BB00 Offset: 0x8D0BB00 VA: 0x8D0BB00
	protected void DebugPrint(string msg) { }

	// RVA: 0x8D0B5E8 Offset: 0x8D0B5E8 VA: 0x8D0B5E8
	private void _AndroidJavaObject(string className, object[] args) { }

	// RVA: 0x8D0BBDC Offset: 0x8D0BBDC VA: 0x8D0BBDC
	private void _AndroidJavaObject(IntPtr constructorID, object[] args) { }

	// RVA: 0x8D0B5E0 Offset: 0x8D0B5E0 VA: 0x8D0B5E0
	internal void .ctor() { }

	// RVA: 0x8D0C108 Offset: 0x8D0C108 VA: 0x8D0C108 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x8D0C1B4 Offset: 0x8D0C1B4 VA: 0x8D0C1B4 Slot: 5
	protected virtual void Dispose(bool disposing) { }

	// RVA: 0x8D0B984 Offset: 0x8D0B984 VA: 0x8D0B984
	protected void _Call(string methodName, object[] args) { }

	// RVA: 0x8D0C324 Offset: 0x8D0C324 VA: 0x8D0C324
	protected void _Call(IntPtr methodID, object[] args) { }

	// RVA: -1 Offset: -1
	protected ReturnType _Call<ReturnType>(string methodName, object[] args) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7866160 Offset: 0x7866160 VA: 0x7866160
	|-AndroidJavaObject._Call<bool>
	|
	|-RVA: 0x786737C Offset: 0x786737C VA: 0x786737C
	|-AndroidJavaObject._Call<char>
	|
	|-RVA: 0x78685A8 Offset: 0x78685A8 VA: 0x78685A8
	|-AndroidJavaObject._Call<double>
	|
	|-RVA: 0x78697C4 Offset: 0x78697C4 VA: 0x78697C4
	|-AndroidJavaObject._Call<short>
	|
	|-RVA: 0x786A9E0 Offset: 0x786A9E0 VA: 0x786A9E0
	|-AndroidJavaObject._Call<int>
	|
	|-RVA: 0x786BBFC Offset: 0x786BBFC VA: 0x786BBFC
	|-AndroidJavaObject._Call<long>
	|
	|-RVA: 0x786CDA0 Offset: 0x786CDA0 VA: 0x786CDA0
	|-AndroidJavaObject._Call<object>
	|
	|-RVA: 0x786DFBC Offset: 0x786DFBC VA: 0x786DFBC
	|-AndroidJavaObject._Call<sbyte>
	|
	|-RVA: 0x786F1E8 Offset: 0x786F1E8 VA: 0x786F1E8
	|-AndroidJavaObject._Call<float>
	|
	|-RVA: 0x787075C Offset: 0x787075C VA: 0x787075C
	|-AndroidJavaObject._Call<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	protected ReturnType _Call<ReturnType>(IntPtr methodID, object[] args) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7864FEC Offset: 0x7864FEC VA: 0x7864FEC
	|-AndroidJavaObject._Call<bool>
	|
	|-RVA: 0x7866248 Offset: 0x7866248 VA: 0x7866248
	|-AndroidJavaObject._Call<char>
	|
	|-RVA: 0x7867464 Offset: 0x7867464 VA: 0x7867464
	|-AndroidJavaObject._Call<double>
	|
	|-RVA: 0x7868690 Offset: 0x7868690 VA: 0x7868690
	|-AndroidJavaObject._Call<short>
	|
	|-RVA: 0x78698AC Offset: 0x78698AC VA: 0x78698AC
	|-AndroidJavaObject._Call<int>
	|
	|-RVA: 0x786AAC8 Offset: 0x786AAC8 VA: 0x786AAC8
	|-AndroidJavaObject._Call<long>
	|
	|-RVA: 0x786BCE4 Offset: 0x786BCE4 VA: 0x786BCE4
	|-AndroidJavaObject._Call<object>
	|
	|-RVA: 0x786CE88 Offset: 0x786CE88 VA: 0x786CE88
	|-AndroidJavaObject._Call<sbyte>
	|
	|-RVA: 0x786E0A4 Offset: 0x786E0A4 VA: 0x786E0A4
	|-AndroidJavaObject._Call<float>
	|
	|-RVA: 0x786F2D0 Offset: 0x786F2D0 VA: 0x786F2D0
	|-AndroidJavaObject._Call<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	protected FieldType _Get<FieldType>(string fieldName) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x787702C Offset: 0x787702C VA: 0x787702C
	|-AndroidJavaObject._Get<object>
	|
	|-RVA: 0x7877E34 Offset: 0x7877E34 VA: 0x7877E34
	|-AndroidJavaObject._Get<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	protected FieldType _Get<FieldType>(IntPtr fieldID) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7876454 Offset: 0x7876454 VA: 0x7876454
	|-AndroidJavaObject._Get<object>
	|
	|-RVA: 0x78770E4 Offset: 0x78770E4 VA: 0x78770E4
	|-AndroidJavaObject._Get<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x8D0BA4C Offset: 0x8D0BA4C VA: 0x8D0BA4C
	protected void _CallStatic(string methodName, object[] args) { }

	// RVA: 0x8D0C61C Offset: 0x8D0C61C VA: 0x8D0C61C
	protected void _CallStatic(IntPtr methodID, object[] args) { }

	// RVA: -1 Offset: -1
	protected ReturnType _CallStatic<ReturnType>(string methodName, object[] args) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7871A3C Offset: 0x7871A3C VA: 0x7871A3C
	|-AndroidJavaObject._CallStatic<bool>
	|
	|-RVA: 0x7872C4C Offset: 0x7872C4C VA: 0x7872C4C
	|-AndroidJavaObject._CallStatic<double>
	|
	|-RVA: 0x7873E4C Offset: 0x7873E4C VA: 0x7873E4C
	|-AndroidJavaObject._CallStatic<int>
	|
	|-RVA: 0x7874FD4 Offset: 0x7874FD4 VA: 0x7874FD4
	|-AndroidJavaObject._CallStatic<object>
	|
	|-RVA: 0x78762A8 Offset: 0x78762A8 VA: 0x78762A8
	|-AndroidJavaObject._CallStatic<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	protected ReturnType _CallStatic<ReturnType>(IntPtr methodID, object[] args) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7870908 Offset: 0x7870908 VA: 0x7870908
	|-AndroidJavaObject._CallStatic<bool>
	|
	|-RVA: 0x7871B08 Offset: 0x7871B08 VA: 0x7871B08
	|-AndroidJavaObject._CallStatic<double>
	|
	|-RVA: 0x7872D18 Offset: 0x7872D18 VA: 0x7872D18
	|-AndroidJavaObject._CallStatic<int>
	|
	|-RVA: 0x7873F18 Offset: 0x7873F18 VA: 0x7873F18
	|-AndroidJavaObject._CallStatic<object>
	|
	|-RVA: 0x78750A0 Offset: 0x78750A0 VA: 0x78750A0
	|-AndroidJavaObject._CallStatic<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	protected FieldType _GetStatic<FieldType>(string fieldName) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7878BA8 Offset: 0x7878BA8 VA: 0x7878BA8
	|-AndroidJavaObject._GetStatic<object>
	|
	|-RVA: 0x78799B0 Offset: 0x78799B0 VA: 0x78799B0
	|-AndroidJavaObject._GetStatic<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	protected FieldType _GetStatic<FieldType>(IntPtr fieldID) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7877FD0 Offset: 0x7877FD0 VA: 0x7877FD0
	|-AndroidJavaObject._GetStatic<object>
	|
	|-RVA: 0x7878C60 Offset: 0x7878C60 VA: 0x7878C60
	|-AndroidJavaObject._GetStatic<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x8D0AB38 Offset: 0x8D0AB38 VA: 0x8D0AB38
	internal static AndroidJavaObject AndroidJavaObjectDeleteLocalRef(IntPtr jobject) { }

	// RVA: 0x8D0C98C Offset: 0x8D0C98C VA: 0x8D0C98C
	internal static AndroidJavaClass AndroidJavaClassDeleteLocalRef(IntPtr jclass) { }

	// RVA: -1 Offset: -1
	internal static ReturnType FromJavaArrayDeleteLocalRef<ReturnType>(IntPtr jobject) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x786390C Offset: 0x786390C VA: 0x786390C
	|-AndroidJavaObject.FromJavaArrayDeleteLocalRef<bool>
	|
	|-RVA: 0x7863B2C Offset: 0x7863B2C VA: 0x7863B2C
	|-AndroidJavaObject.FromJavaArrayDeleteLocalRef<char>
	|
	|-RVA: 0x7863D10 Offset: 0x7863D10 VA: 0x7863D10
	|-AndroidJavaObject.FromJavaArrayDeleteLocalRef<double>
	|
	|-RVA: 0x7863EF0 Offset: 0x7863EF0 VA: 0x7863EF0
	|-AndroidJavaObject.FromJavaArrayDeleteLocalRef<short>
	|
	|-RVA: 0x78640D4 Offset: 0x78640D4 VA: 0x78640D4
	|-AndroidJavaObject.FromJavaArrayDeleteLocalRef<int>
	|
	|-RVA: 0x78642B8 Offset: 0x78642B8 VA: 0x78642B8
	|-AndroidJavaObject.FromJavaArrayDeleteLocalRef<long>
	|
	|-RVA: 0x78644A4 Offset: 0x78644A4 VA: 0x78644A4
	|-AndroidJavaObject.FromJavaArrayDeleteLocalRef<object>
	|
	|-RVA: 0x7864650 Offset: 0x7864650 VA: 0x7864650
	|-AndroidJavaObject.FromJavaArrayDeleteLocalRef<sbyte>
	|
	|-RVA: 0x7864834 Offset: 0x7864834 VA: 0x7864834
	|-AndroidJavaObject.FromJavaArrayDeleteLocalRef<float>
	|
	|-RVA: 0x7864A14 Offset: 0x7864A14 VA: 0x7864A14
	|-AndroidJavaObject.FromJavaArrayDeleteLocalRef<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x8D0BAB0 Offset: 0x8D0BAB0 VA: 0x8D0BAB0
	protected IntPtr _GetRawObject() { }

	// RVA: 0x8D0BAE4 Offset: 0x8D0BAE4 VA: 0x8D0BAE4
	protected IntPtr _GetRawClass() { }
}
