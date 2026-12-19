// Dll : mscorlib.dll
// Namespace: System.Reflection
[Serializable]
public abstract class MemberInfo : ICustomAttributeProvider, _MemberInfo // TypeDefIndex: 41009
{

	// Properties
	public abstract MemberTypes MemberType { get; }
	public abstract string Name { get; }
	public abstract Type DeclaringType { get; }
	public abstract Type ReflectedType { get; }
	public virtual Module Module { get; }
	public virtual IEnumerable<CustomAttributeData> CustomAttributes { get; }
	public virtual int MetadataToken { get; }

	// Methods

	// RVA: 0x8A67510 Offset: 0x8A67510 VA: 0x8A67510
	protected void .ctor() { }

	//  Slot: 12
	public abstract MemberTypes get_MemberType();

	//  Slot: 13
	public abstract string get_Name();

	//  Slot: 14
	public abstract Type get_DeclaringType();

	//  Slot: 15
	public abstract Type get_ReflectedType();

	// RVA: 0x8A6A2C0 Offset: 0x8A6A2C0 VA: 0x8A6A2C0 Slot: 16
	public virtual Module get_Module() { }

	// RVA: 0x8A6A3B0 Offset: 0x8A6A3B0 VA: 0x8A6A3B0 Slot: 17
	public virtual bool HasSameMetadataDefinitionAs(MemberInfo other) { }

	//  Slot: 18
	public abstract bool IsDefined(Type attributeType, bool inherit);

	//  Slot: 19
	public abstract object[] GetCustomAttributes(bool inherit);

	//  Slot: 20
	public abstract object[] GetCustomAttributes(Type attributeType, bool inherit);

	// RVA: 0x8A6A3E0 Offset: 0x8A6A3E0 VA: 0x8A6A3E0 Slot: 21
	public virtual IEnumerable<CustomAttributeData> get_CustomAttributes() { }

	// RVA: 0x8A6A414 Offset: 0x8A6A414 VA: 0x8A6A414 Slot: 22
	public virtual IList<CustomAttributeData> GetCustomAttributesData() { }

	// RVA: 0x8A6A444 Offset: 0x8A6A444 VA: 0x8A6A444 Slot: 23
	public virtual int get_MetadataToken() { }

	// RVA: 0x8A67B40 Offset: 0x8A67B40 VA: 0x8A67B40 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x8A67B50 Offset: 0x8A67B50 VA: 0x8A67B50 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8A6A484 Offset: 0x8A6A484 VA: 0x8A6A484
	public static bool op_Equality(MemberInfo left, MemberInfo right) { }

	// RVA: 0x8A6AB80 Offset: 0x8A6AB80 VA: 0x8A6AB80
	public static bool op_Inequality(MemberInfo left, MemberInfo right) { }

	// RVA: 0x8A6AB98 Offset: 0x8A6AB98 VA: 0x8A6AB98 Slot: 24
	internal virtual bool CacheEquals(object o) { }

	// RVA: -1 Offset: -1
	internal bool HasSameMetadataDefinitionAsCore<TOther>(MemberInfo other) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7966198 Offset: 0x7966198 VA: 0x7966198
	|-MemberInfo.HasSameMetadataDefinitionAsCore<object>
	*/

	// RVA: 0x8A6ABD8 Offset: 0x8A6ABD8 VA: 0x8A6ABD8 Slot: 8
	private void System.Runtime.InteropServices._MemberInfo.GetIDsOfNames(in Guid riid, IntPtr rgszNames, uint cNames, uint lcid, IntPtr rgDispId) { }

	// RVA: 0x8A6AC14 Offset: 0x8A6AC14 VA: 0x8A6AC14 Slot: 7
	private Type System.Runtime.InteropServices._MemberInfo.GetType() { }

	// RVA: 0x8A6AC50 Offset: 0x8A6AC50 VA: 0x8A6AC50 Slot: 9
	private void System.Runtime.InteropServices._MemberInfo.GetTypeInfo(uint iTInfo, uint lcid, IntPtr ppTInfo) { }

	// RVA: 0x8A6AC8C Offset: 0x8A6AC8C VA: 0x8A6AC8C Slot: 10
	private void System.Runtime.InteropServices._MemberInfo.GetTypeInfoCount(out uint pcTInfo) { }

	// RVA: 0x8A6ACC8 Offset: 0x8A6ACC8 VA: 0x8A6ACC8 Slot: 11
	private void System.Runtime.InteropServices._MemberInfo.Invoke(uint dispIdMember, in Guid riid, uint lcid, short wFlags, IntPtr pDispParams, IntPtr pVarResult, IntPtr pExcepInfo, IntPtr puArgErr) { }
}
