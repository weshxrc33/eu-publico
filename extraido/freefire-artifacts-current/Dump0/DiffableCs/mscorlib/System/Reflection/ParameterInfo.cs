// Dll : mscorlib.dll
// Namespace: System.Reflection
[Serializable]
public class ParameterInfo : ICustomAttributeProvider, IObjectReference, _ParameterInfo // TypeDefIndex: 41021
{

	// Fields
	protected ParameterAttributes AttrsImpl; // 0x10
	protected Type ClassImpl; // 0x18
	protected object DefaultValueImpl; // 0x20
	protected MemberInfo MemberImpl; // 0x28
	protected string NameImpl; // 0x30
	protected int PositionImpl; // 0x38
	private const int MetadataToken_ParamDef = 134217728;

	// Properties
	public virtual ParameterAttributes Attributes { get; }
	public virtual MemberInfo Member { get; }
	public virtual string Name { get; }
	public virtual Type ParameterType { get; }
	public virtual int Position { get; }
	public bool IsIn { get; }
	public bool IsLcid { get; }
	public bool IsOptional { get; }
	public bool IsOut { get; }
	public bool IsRetval { get; }
	public virtual object DefaultValue { get; }
	public virtual object RawDefaultValue { get; }
	public virtual bool HasDefaultValue { get; }
	public virtual IEnumerable<CustomAttributeData> CustomAttributes { get; }
	public virtual int MetadataToken { get; }

	// Methods

	// RVA: 0x8A6DD0C Offset: 0x8A6DD0C VA: 0x8A6DD0C
	protected void .ctor() { }

	// RVA: 0x8A6DD14 Offset: 0x8A6DD14 VA: 0x8A6DD14 Slot: 12
	public virtual ParameterAttributes get_Attributes() { }

	// RVA: 0x8A6DD1C Offset: 0x8A6DD1C VA: 0x8A6DD1C Slot: 13
	public virtual MemberInfo get_Member() { }

	// RVA: 0x8A6DD24 Offset: 0x8A6DD24 VA: 0x8A6DD24 Slot: 14
	public virtual string get_Name() { }

	// RVA: 0x8A6DD2C Offset: 0x8A6DD2C VA: 0x8A6DD2C Slot: 15
	public virtual Type get_ParameterType() { }

	// RVA: 0x8A6DD34 Offset: 0x8A6DD34 VA: 0x8A6DD34 Slot: 16
	public virtual int get_Position() { }

	// RVA: 0x8A6DD3C Offset: 0x8A6DD3C VA: 0x8A6DD3C
	public bool get_IsIn() { }

	// RVA: 0x8A6DD74 Offset: 0x8A6DD74 VA: 0x8A6DD74
	public bool get_IsLcid() { }

	// RVA: 0x8A6DDAC Offset: 0x8A6DDAC VA: 0x8A6DDAC
	public bool get_IsOptional() { }

	// RVA: 0x8A6DDE4 Offset: 0x8A6DDE4 VA: 0x8A6DDE4
	public bool get_IsOut() { }

	// RVA: 0x8A6DE1C Offset: 0x8A6DE1C VA: 0x8A6DE1C
	public bool get_IsRetval() { }

	// RVA: 0x8A6DE54 Offset: 0x8A6DE54 VA: 0x8A6DE54 Slot: 17
	public virtual object get_DefaultValue() { }

	// RVA: 0x8A6DE84 Offset: 0x8A6DE84 VA: 0x8A6DE84 Slot: 18
	public virtual object get_RawDefaultValue() { }

	// RVA: 0x8A6DEB4 Offset: 0x8A6DEB4 VA: 0x8A6DEB4 Slot: 19
	public virtual bool get_HasDefaultValue() { }

	// RVA: 0x8A6DEE4 Offset: 0x8A6DEE4 VA: 0x8A6DEE4 Slot: 20
	public virtual bool IsDefined(Type attributeType, bool inherit) { }

	// RVA: 0x8A6DFBC Offset: 0x8A6DFBC VA: 0x8A6DFBC Slot: 21
	public virtual IEnumerable<CustomAttributeData> get_CustomAttributes() { }

	// RVA: 0x8A6DFF0 Offset: 0x8A6DFF0 VA: 0x8A6DFF0 Slot: 22
	public virtual IList<CustomAttributeData> GetCustomAttributesData() { }

	// RVA: 0x8A6E020 Offset: 0x8A6E020 VA: 0x8A6E020 Slot: 23
	public virtual object[] GetCustomAttributes(bool inherit) { }

	// RVA: 0x8A6E064 Offset: 0x8A6E064 VA: 0x8A6E064 Slot: 24
	public virtual object[] GetCustomAttributes(Type attributeType, bool inherit) { }

	// RVA: 0x8A6E154 Offset: 0x8A6E154 VA: 0x8A6E154 Slot: 25
	public virtual Type[] GetOptionalCustomModifiers() { }

	// RVA: 0x8A6E198 Offset: 0x8A6E198 VA: 0x8A6E198 Slot: 26
	public virtual Type[] GetRequiredCustomModifiers() { }

	// RVA: 0x8A6E1DC Offset: 0x8A6E1DC VA: 0x8A6E1DC Slot: 27
	public virtual int get_MetadataToken() { }

	// RVA: 0x8A6E1E4 Offset: 0x8A6E1E4 VA: 0x8A6E1E4 Slot: 7
	public object GetRealObject(StreamingContext context) { }

	// RVA: 0x8A6E4F8 Offset: 0x8A6E4F8 VA: 0x8A6E4F8 Slot: 3
	public override string ToString() { }

	// RVA: 0x8A6E5A0 Offset: 0x8A6E5A0 VA: 0x8A6E5A0 Slot: 8
	private void System.Runtime.InteropServices._ParameterInfo.GetIDsOfNames(in Guid riid, IntPtr rgszNames, uint cNames, uint lcid, IntPtr rgDispId) { }

	// RVA: 0x8A6E5DC Offset: 0x8A6E5DC VA: 0x8A6E5DC Slot: 9
	private void System.Runtime.InteropServices._ParameterInfo.GetTypeInfo(uint iTInfo, uint lcid, IntPtr ppTInfo) { }

	// RVA: 0x8A6E618 Offset: 0x8A6E618 VA: 0x8A6E618 Slot: 10
	private void System.Runtime.InteropServices._ParameterInfo.GetTypeInfoCount(out uint pcTInfo) { }

	// RVA: 0x8A6E654 Offset: 0x8A6E654 VA: 0x8A6E654 Slot: 11
	private void System.Runtime.InteropServices._ParameterInfo.Invoke(uint dispIdMember, in Guid riid, uint lcid, short wFlags, IntPtr pDispParams, IntPtr pVarResult, IntPtr pExcepInfo, IntPtr puArgErr) { }
}
