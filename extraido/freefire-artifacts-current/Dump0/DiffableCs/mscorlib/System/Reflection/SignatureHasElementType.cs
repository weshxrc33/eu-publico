// Dll : mscorlib.dll
// Namespace: System.Reflection
internal abstract class SignatureHasElementType : SignatureType // TypeDefIndex: 41037
{

	// Fields
	private readonly SignatureType _elementType; // 0x18

	// Properties
	public sealed override bool IsTypeDefinition { get; }
	public sealed override bool IsGenericTypeDefinition { get; }
	public sealed override bool IsByRefLike { get; }
	public abstract override bool IsSZArray { get; }
	public abstract override bool IsVariableBoundArray { get; }
	public sealed override bool IsConstructedGenericType { get; }
	public sealed override bool IsGenericParameter { get; }
	public sealed override bool IsGenericTypeParameter { get; }
	public sealed override bool IsGenericMethodParameter { get; }
	public sealed override bool ContainsGenericParameters { get; }
	internal sealed override SignatureType ElementType { get; }
	public sealed override Type[] GenericTypeArguments { get; }
	public sealed override int GenericParameterPosition { get; }
	public sealed override string Name { get; }
	public sealed override string Namespace { get; }
	protected abstract string Suffix { get; }

	// Methods

	// RVA: 0x8A6F9D4 Offset: 0x8A6F9D4 VA: 0x8A6F9D4
	protected void .ctor(SignatureType elementType) { }

	// RVA: 0x8A70730 Offset: 0x8A70730 VA: 0x8A70730 Slot: 58
	public sealed override bool get_IsTypeDefinition() { }

	// RVA: 0x8A70738 Offset: 0x8A70738 VA: 0x8A70738 Slot: 70
	public sealed override bool get_IsGenericTypeDefinition() { }

	// RVA: 0x8A70740 Offset: 0x8A70740 VA: 0x8A70740 Slot: 75
	protected sealed override bool HasElementTypeImpl() { }

	//  Slot: 60
	protected abstract override bool IsArrayImpl();

	//  Slot: 62
	protected abstract override bool IsByRefImpl();

	// RVA: 0x8A70748 Offset: 0x8A70748 VA: 0x8A70748 Slot: 73
	public sealed override bool get_IsByRefLike() { }

	//  Slot: 64
	protected abstract override bool IsPointerImpl();

	//  Slot: 71
	public abstract override bool get_IsSZArray();

	//  Slot: 72
	public abstract override bool get_IsVariableBoundArray();

	// RVA: 0x8A70750 Offset: 0x8A70750 VA: 0x8A70750 Slot: 65
	public sealed override bool get_IsConstructedGenericType() { }

	// RVA: 0x8A70758 Offset: 0x8A70758 VA: 0x8A70758 Slot: 66
	public sealed override bool get_IsGenericParameter() { }

	// RVA: 0x8A70760 Offset: 0x8A70760 VA: 0x8A70760 Slot: 67
	public sealed override bool get_IsGenericTypeParameter() { }

	// RVA: 0x8A70768 Offset: 0x8A70768 VA: 0x8A70768 Slot: 68
	public sealed override bool get_IsGenericMethodParameter() { }

	// RVA: 0x8A70770 Offset: 0x8A70770 VA: 0x8A70770 Slot: 45
	public sealed override bool get_ContainsGenericParameters() { }

	// RVA: 0x8A707AC Offset: 0x8A707AC VA: 0x8A707AC Slot: 196
	internal sealed override SignatureType get_ElementType() { }

	//  Slot: 77
	public abstract override int GetArrayRank();

	// RVA: 0x8A707B4 Offset: 0x8A707B4 VA: 0x8A707B4 Slot: 78
	public sealed override Type GetGenericTypeDefinition() { }

	// RVA: 0x8A70808 Offset: 0x8A70808 VA: 0x8A70808 Slot: 80
	public sealed override Type[] GetGenericArguments() { }

	// RVA: 0x8A7084C Offset: 0x8A7084C VA: 0x8A7084C Slot: 79
	public sealed override Type[] get_GenericTypeArguments() { }

	// RVA: 0x8A70890 Offset: 0x8A70890 VA: 0x8A70890 Slot: 81
	public sealed override int get_GenericParameterPosition() { }

	// RVA: 0x8A708E4 Offset: 0x8A708E4 VA: 0x8A708E4 Slot: 13
	public sealed override string get_Name() { }

	// RVA: 0x8A70954 Offset: 0x8A70954 VA: 0x8A70954 Slot: 51
	public sealed override string get_Namespace() { }

	// RVA: 0x8A70990 Offset: 0x8A70990 VA: 0x8A70990 Slot: 3
	public sealed override string ToString() { }

	//  Slot: 197
	protected abstract string get_Suffix();
}
