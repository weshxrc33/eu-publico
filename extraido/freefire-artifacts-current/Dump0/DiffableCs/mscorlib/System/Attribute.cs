// Dll : mscorlib.dll
// Namespace: System
[Usage(, Inherited = true)]
[Serializable]
public abstract class Attribute // TypeDefIndex: 40135
{

	// Methods

	// RVA: 0x8BA01A8 Offset: 0x8BA01A8 VA: 0x8BA01A8
	private static Attribute[] InternalGetCustomAttributes(PropertyInfo element, Type type, bool inherit) { }

	// RVA: 0x8BA0288 Offset: 0x8BA0288 VA: 0x8BA0288
	private static Attribute[] InternalGetCustomAttributes(EventInfo element, Type type, bool inherit) { }

	// RVA: 0x8BA0368 Offset: 0x8BA0368 VA: 0x8BA0368
	private static Attribute[] InternalParamGetCustomAttributes(ParameterInfo parameter, Type attributeType, bool inherit) { }

	// RVA: 0x8BA0954 Offset: 0x8BA0954 VA: 0x8BA0954
	private static bool InternalIsDefined(PropertyInfo element, Type attributeType, bool inherit) { }

	// RVA: 0x8BA09D0 Offset: 0x8BA09D0 VA: 0x8BA09D0
	private static bool InternalIsDefined(EventInfo element, Type attributeType, bool inherit) { }

	// RVA: 0x8BA0A4C Offset: 0x8BA0A4C VA: 0x8BA0A4C
	private static bool InternalParamIsDefined(ParameterInfo parameter, Type attributeType, bool inherit) { }

	// RVA: 0x8BA0CB8 Offset: 0x8BA0CB8 VA: 0x8BA0CB8
	public static Attribute[] GetCustomAttributes(MemberInfo element, Type type) { }

	// RVA: 0x8BA0CC0 Offset: 0x8BA0CC0 VA: 0x8BA0CC0
	public static Attribute[] GetCustomAttributes(MemberInfo element, Type type, bool inherit) { }

	// RVA: 0x8BA1090 Offset: 0x8BA1090 VA: 0x8BA1090
	public static Attribute[] GetCustomAttributes(MemberInfo element) { }

	// RVA: 0x8BA1098 Offset: 0x8BA1098 VA: 0x8BA1098
	public static Attribute[] GetCustomAttributes(MemberInfo element, bool inherit) { }

	// RVA: 0x8BA13A0 Offset: 0x8BA13A0 VA: 0x8BA13A0
	public static bool IsDefined(MemberInfo element, Type attributeType) { }

	// RVA: 0x8BA13A8 Offset: 0x8BA13A8 VA: 0x8BA13A8
	public static bool IsDefined(MemberInfo element, Type attributeType, bool inherit) { }

	// RVA: 0x8BA16FC Offset: 0x8BA16FC VA: 0x8BA16FC
	public static Attribute GetCustomAttribute(MemberInfo element, Type attributeType) { }

	// RVA: 0x8BA1704 Offset: 0x8BA1704 VA: 0x8BA1704
	public static Attribute GetCustomAttribute(MemberInfo element, Type attributeType, bool inherit) { }

	// RVA: 0x8BA1798 Offset: 0x8BA1798 VA: 0x8BA1798
	public static Attribute[] GetCustomAttributes(ParameterInfo element) { }

	// RVA: 0x8BA19B4 Offset: 0x8BA19B4 VA: 0x8BA19B4
	public static Attribute[] GetCustomAttributes(ParameterInfo element, Type attributeType) { }

	// RVA: 0x8BA19BC Offset: 0x8BA19BC VA: 0x8BA19BC
	public static Attribute[] GetCustomAttributes(ParameterInfo element, Type attributeType, bool inherit) { }

	// RVA: 0x8BA17A0 Offset: 0x8BA17A0 VA: 0x8BA17A0
	public static Attribute[] GetCustomAttributes(ParameterInfo element, bool inherit) { }

	// RVA: 0x8BA1CD0 Offset: 0x8BA1CD0 VA: 0x8BA1CD0
	public static bool IsDefined(ParameterInfo element, Type attributeType) { }

	// RVA: 0x8BA1CD8 Offset: 0x8BA1CD8 VA: 0x8BA1CD8
	public static bool IsDefined(ParameterInfo element, Type attributeType, bool inherit) { }

	// RVA: 0x8BA1F58 Offset: 0x8BA1F58 VA: 0x8BA1F58
	public static Attribute GetCustomAttribute(ParameterInfo element, Type attributeType) { }

	// RVA: 0x8BA1F60 Offset: 0x8BA1F60 VA: 0x8BA1F60
	public static Attribute GetCustomAttribute(ParameterInfo element, Type attributeType, bool inherit) { }

	// RVA: 0x8BA1FF4 Offset: 0x8BA1FF4 VA: 0x8BA1FF4
	public static Attribute[] GetCustomAttributes(Module element, Type attributeType) { }

	// RVA: 0x8BA228C Offset: 0x8BA228C VA: 0x8BA228C
	public static Attribute[] GetCustomAttributes(Module element) { }

	// RVA: 0x8BA2294 Offset: 0x8BA2294 VA: 0x8BA2294
	public static Attribute[] GetCustomAttributes(Module element, bool inherit) { }

	// RVA: 0x8BA1FFC Offset: 0x8BA1FFC VA: 0x8BA1FFC
	public static Attribute[] GetCustomAttributes(Module element, Type attributeType, bool inherit) { }

	// RVA: 0x8BA2420 Offset: 0x8BA2420 VA: 0x8BA2420
	public static bool IsDefined(Module element, Type attributeType) { }

	// RVA: 0x8BA2428 Offset: 0x8BA2428 VA: 0x8BA2428
	public static bool IsDefined(Module element, Type attributeType, bool inherit) { }

	// RVA: 0x8BA2678 Offset: 0x8BA2678 VA: 0x8BA2678
	public static Attribute GetCustomAttribute(Module element, Type attributeType) { }

	// RVA: 0x8BA2680 Offset: 0x8BA2680 VA: 0x8BA2680
	public static Attribute GetCustomAttribute(Module element, Type attributeType, bool inherit) { }

	// RVA: 0x8BA2714 Offset: 0x8BA2714 VA: 0x8BA2714
	public static Attribute[] GetCustomAttributes(Assembly element, Type attributeType) { }

	// RVA: 0x8BA271C Offset: 0x8BA271C VA: 0x8BA271C
	public static Attribute[] GetCustomAttributes(Assembly element, Type attributeType, bool inherit) { }

	// RVA: 0x8BA2968 Offset: 0x8BA2968 VA: 0x8BA2968
	public static Attribute[] GetCustomAttributes(Assembly element) { }

	// RVA: 0x8BA2970 Offset: 0x8BA2970 VA: 0x8BA2970
	public static Attribute[] GetCustomAttributes(Assembly element, bool inherit) { }

	// RVA: 0x8BA2AB8 Offset: 0x8BA2AB8 VA: 0x8BA2AB8
	public static bool IsDefined(Assembly element, Type attributeType) { }

	// RVA: 0x8BA2AC0 Offset: 0x8BA2AC0 VA: 0x8BA2AC0
	public static bool IsDefined(Assembly element, Type attributeType, bool inherit) { }

	// RVA: 0x8BA2CCC Offset: 0x8BA2CCC VA: 0x8BA2CCC
	public static Attribute GetCustomAttribute(Assembly element, Type attributeType) { }

	// RVA: 0x8BA2CD4 Offset: 0x8BA2CD4 VA: 0x8BA2CD4
	public static Attribute GetCustomAttribute(Assembly element, Type attributeType, bool inherit) { }

	// RVA: 0x8B9DB7C Offset: 0x8B9DB7C VA: 0x8B9DB7C
	protected void .ctor() { }

	// RVA: 0x8BA2D68 Offset: 0x8BA2D68 VA: 0x8BA2D68 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x8BA3004 Offset: 0x8BA3004 VA: 0x8BA3004
	private static bool AreFieldValuesEqual(object thisValue, object thatValue) { }

	// RVA: 0x8BA31FC Offset: 0x8BA31FC VA: 0x8BA31FC Slot: 2
	public override int GetHashCode() { }
}
