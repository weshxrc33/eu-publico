// Dll : mscorlib.dll
// Namespace: System.Reflection
[Serializable]
internal class RuntimePropertyInfo : PropertyInfo, ISerializable // TypeDefIndex: 41098
{

	// Fields
	internal IntPtr klass; // 0x10
	internal IntPtr prop; // 0x18
	private MonoPropertyInfo info; // 0x20
	private PInfo cached; // 0x50
	private RuntimePropertyInfo.GetterAdapter cached_getter; // 0x58

	// Properties
	internal BindingFlags BindingFlags { get; }
	public override Module Module { get; }
	private RuntimeType ReflectedTypeInternal { get; }
	public override PropertyAttributes Attributes { get; }
	public override bool CanRead { get; }
	public override bool CanWrite { get; }
	public override Type PropertyType { get; }
	public override Type ReflectedType { get; }
	public override Type DeclaringType { get; }
	public override string Name { get; }
	public override int MetadataToken { get; }

	// Methods

	// RVA: 0x8A8BA04 Offset: 0x8A8BA04 VA: 0x8A8BA04
	internal static void get_property_info(RuntimePropertyInfo prop, ref MonoPropertyInfo info, PInfo req_info) { }

	// RVA: 0x8A8BA08 Offset: 0x8A8BA08 VA: 0x8A8BA08
	internal static Type[] GetTypeModifiers(RuntimePropertyInfo prop, bool optional) { }

	// RVA: 0x8A8BA0C Offset: 0x8A8BA0C VA: 0x8A8BA0C
	internal static object get_default_value(RuntimePropertyInfo prop) { }

	// RVA: 0x8A8BA10 Offset: 0x8A8BA10 VA: 0x8A8BA10
	internal BindingFlags get_BindingFlags() { }

	// RVA: 0x8A8BA18 Offset: 0x8A8BA18 VA: 0x8A8BA18 Slot: 16
	public override Module get_Module() { }

	// RVA: 0x8A8BAB8 Offset: 0x8A8BAB8 VA: 0x8A8BAB8
	internal RuntimeType GetDeclaringTypeInternal() { }

	// RVA: 0x8A8BB4C Offset: 0x8A8BB4C VA: 0x8A8BB4C
	private RuntimeType get_ReflectedTypeInternal() { }

	// RVA: 0x8A8BA1C Offset: 0x8A8BA1C VA: 0x8A8BA1C
	internal RuntimeModule GetRuntimeModule() { }

	// RVA: 0x8A8BBE0 Offset: 0x8A8BBE0 VA: 0x8A8BBE0 Slot: 3
	public override string ToString() { }

	// RVA: 0x8A8BBE8 Offset: 0x8A8BBE8 VA: 0x8A8BBE8
	private string FormatNameAndSig(bool serialization) { }

	// RVA: 0x8A8BD98 Offset: 0x8A8BD98 VA: 0x8A8BD98 Slot: 52
	public void GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8A8BEFC Offset: 0x8A8BEFC VA: 0x8A8BEFC
	internal string SerializationToString() { }

	// RVA: 0x8A8BF04 Offset: 0x8A8BF04 VA: 0x8A8BF04
	private void CachePropertyInfo(PInfo flags) { }

	// RVA: 0x8A8BF48 Offset: 0x8A8BF48 VA: 0x8A8BF48 Slot: 32
	public override PropertyAttributes get_Attributes() { }

	// RVA: 0x8A8BF8C Offset: 0x8A8BF8C VA: 0x8A8BF8C Slot: 34
	public override bool get_CanRead() { }

	// RVA: 0x8A8BFD8 Offset: 0x8A8BFD8 VA: 0x8A8BFD8 Slot: 35
	public override bool get_CanWrite() { }

	// RVA: 0x8A8C024 Offset: 0x8A8C024 VA: 0x8A8C024 Slot: 30
	public override Type get_PropertyType() { }

	// RVA: 0x8A8C108 Offset: 0x8A8C108 VA: 0x8A8C108 Slot: 15
	public override Type get_ReflectedType() { }

	// RVA: 0x8A8C14C Offset: 0x8A8C14C VA: 0x8A8C14C Slot: 14
	public override Type get_DeclaringType() { }

	// RVA: 0x8A8C190 Offset: 0x8A8C190 VA: 0x8A8C190 Slot: 13
	public override string get_Name() { }

	// RVA: 0x8A8C1D4 Offset: 0x8A8C1D4 VA: 0x8A8C1D4 Slot: 37
	public override MethodInfo[] GetAccessors(bool nonPublic) { }

	// RVA: 0x8A8C45C Offset: 0x8A8C45C VA: 0x8A8C45C Slot: 40
	public override MethodInfo GetGetMethod(bool nonPublic) { }

	// RVA: 0x8A8C4E4 Offset: 0x8A8C4E4 VA: 0x8A8C4E4 Slot: 31
	public override ParameterInfo[] GetIndexParameters() { }

	// RVA: 0x8A8C78C Offset: 0x8A8C78C VA: 0x8A8C78C Slot: 43
	public override MethodInfo GetSetMethod(bool nonPublic) { }

	// RVA: 0x8A8C814 Offset: 0x8A8C814 VA: 0x8A8C814 Slot: 48
	public override object GetConstantValue() { }

	// RVA: 0x8A8C818 Offset: 0x8A8C818 VA: 0x8A8C818 Slot: 49
	public override object GetRawConstantValue() { }

	// RVA: 0x8A8C81C Offset: 0x8A8C81C VA: 0x8A8C81C Slot: 18
	public override bool IsDefined(Type attributeType, bool inherit) { }

	// RVA: 0x8A8C88C Offset: 0x8A8C88C VA: 0x8A8C88C Slot: 19
	public override object[] GetCustomAttributes(bool inherit) { }

	// RVA: 0x8A8C8F4 Offset: 0x8A8C8F4 VA: 0x8A8C8F4 Slot: 20
	public override object[] GetCustomAttributes(Type attributeType, bool inherit) { }

	// RVA: -1 Offset: -1
	private static object GetterAdapterFrame<T, R>(RuntimePropertyInfo.Getter<T, R> getter, object obj) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79A820C Offset: 0x79A820C VA: 0x79A820C
	|-RuntimePropertyInfo.GetterAdapterFrame<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	private static object StaticGetterAdapterFrame<R>(RuntimePropertyInfo.StaticGetter<R> getter, object obj) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79A8420 Offset: 0x79A8420 VA: 0x79A8420
	|-RuntimePropertyInfo.StaticGetterAdapterFrame<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x8A8C964 Offset: 0x8A8C964 VA: 0x8A8C964
	private static RuntimePropertyInfo.GetterAdapter CreateGetterDelegate(MethodInfo method) { }

	// RVA: 0x8A8CCBC Offset: 0x8A8CCBC VA: 0x8A8CCBC Slot: 46
	public override object GetValue(object obj, object[] index) { }

	// RVA: 0x8A8CD14 Offset: 0x8A8CD14 VA: 0x8A8CD14 Slot: 47
	public override object GetValue(object obj, BindingFlags invokeAttr, Binder binder, object[] index, CultureInfo culture) { }

	// RVA: 0x8A8CF4C Offset: 0x8A8CF4C VA: 0x8A8CF4C Slot: 51
	public override void SetValue(object obj, object value, BindingFlags invokeAttr, Binder binder, object[] index, CultureInfo culture) { }

	// RVA: 0x8A8D164 Offset: 0x8A8D164 VA: 0x8A8D164 Slot: 44
	public override Type[] GetOptionalCustomModifiers() { }

	// RVA: 0x8A8D2B4 Offset: 0x8A8D2B4 VA: 0x8A8D2B4 Slot: 45
	public override Type[] GetRequiredCustomModifiers() { }

	// RVA: 0x8A8D204 Offset: 0x8A8D204 VA: 0x8A8D204
	private Type[] GetCustomModifiers(bool optional) { }

	// RVA: 0x8A8D354 Offset: 0x8A8D354 VA: 0x8A8D354 Slot: 22
	public override IList<CustomAttributeData> GetCustomAttributesData() { }

	// RVA: 0x8A8D35C Offset: 0x8A8D35C VA: 0x8A8D35C Slot: 17
	public sealed override bool HasSameMetadataDefinitionAs(MemberInfo other) { }

	// RVA: 0x8A8D3BC Offset: 0x8A8D3BC VA: 0x8A8D3BC Slot: 23
	public override int get_MetadataToken() { }

	// RVA: 0x8A8D3C0 Offset: 0x8A8D3C0 VA: 0x8A8D3C0
	internal static int get_metadata_token(RuntimePropertyInfo monoProperty) { }

	// RVA: 0x8A8D3C4 Offset: 0x8A8D3C4 VA: 0x8A8D3C4
	private static PropertyInfo internal_from_handle_type(IntPtr event_handle, IntPtr type_handle) { }

	// RVA: 0x8A8D3C8 Offset: 0x8A8D3C8 VA: 0x8A8D3C8
	internal static PropertyInfo GetPropertyFromHandle(RuntimePropertyHandle handle, RuntimeTypeHandle reflectedType) { }

	// RVA: 0x8A8D484 Offset: 0x8A8D484 VA: 0x8A8D484
	public void .ctor() { }
}

// Dll : mscorlib.dll
// Namespace: 
private sealed class GetterAdapter : MulticastDelegate // TypeDefIndex: 41095
{

	// Methods

	// RVA: 0x8A8D718 Offset: 0x8A8D718 VA: 0x8A8D718
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x8A8D83C Offset: 0x8A8D83C VA: 0x8A8D83C Slot: 13
	public virtual object Invoke(object _this);

	// RVA: 0x8A8D850 Offset: 0x8A8D850 VA: 0x8A8D850 Slot: 14
	public virtual IAsyncResult BeginInvoke(object _this, AsyncCallback callback, object object);

	// RVA: 0x8A8D8A0 Offset: 0x8A8D8A0 VA: 0x8A8D8A0 Slot: 15
	public virtual object EndInvoke(IAsyncResult result);
}

// Dll : mscorlib.dll
// Namespace: 
private sealed class Getter<T, R> : MulticastDelegate // TypeDefIndex: 41096
{

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(object object, IntPtr method) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80CA198 Offset: 0x80CA198 VA: 0x80CA198
	|-RuntimePropertyInfo.Getter<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public virtual R Invoke(T _this);
	/* GenericInstMethod :
	|
	|-RVA: 0x80CA2AC Offset: 0x80CA2AC VA: 0x80CA2AC
	|-RuntimePropertyInfo.Getter<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Invoke
	*/

	// RVA: -1 Offset: -1 Slot: 14
	public virtual IAsyncResult BeginInvoke(T _this, AsyncCallback callback, object object);
	/* GenericInstMethod :
	|
	|-RVA: 0x80CA2C0 Offset: 0x80CA2C0 VA: 0x80CA2C0
	|-RuntimePropertyInfo.Getter<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.BeginInvoke
	*/

	// RVA: -1 Offset: -1 Slot: 15
	public virtual R EndInvoke(IAsyncResult result);
	/* GenericInstMethod :
	|
	|-RVA: 0x80CA374 Offset: 0x80CA374 VA: 0x80CA374
	|-RuntimePropertyInfo.Getter<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.EndInvoke
	*/
}

// Dll : mscorlib.dll
// Namespace: 
private sealed class StaticGetter<R> : MulticastDelegate // TypeDefIndex: 41097
{

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(object object, IntPtr method) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x860A568 Offset: 0x860A568 VA: 0x860A568
	|-RuntimePropertyInfo.StaticGetter<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public virtual R Invoke();
	/* GenericInstMethod :
	|
	|-RVA: 0x860A60C Offset: 0x860A60C VA: 0x860A60C
	|-RuntimePropertyInfo.StaticGetter<__Il2CppFullySharedGenericType>.Invoke
	*/

	// RVA: -1 Offset: -1 Slot: 14
	public virtual IAsyncResult BeginInvoke(AsyncCallback callback, object object);
	/* GenericInstMethod :
	|
	|-RVA: 0x860A620 Offset: 0x860A620 VA: 0x860A620
	|-RuntimePropertyInfo.StaticGetter<__Il2CppFullySharedGenericType>.BeginInvoke
	*/

	// RVA: -1 Offset: -1 Slot: 15
	public virtual R EndInvoke(IAsyncResult result);
	/* GenericInstMethod :
	|
	|-RVA: 0x860A678 Offset: 0x860A678 VA: 0x860A678
	|-RuntimePropertyInfo.StaticGetter<__Il2CppFullySharedGenericType>.EndInvoke
	*/
}
