// Dll : mscorlib.dll
// Namespace: System.Reflection
internal sealed class SignatureConstructedGenericType : SignatureType // TypeDefIndex: 41034
{

	// Fields
	private readonly Type _genericTypeDefinition; // 0x18
	private readonly Type[] _genericTypeArguments; // 0x20

	// Properties
	public sealed override bool IsTypeDefinition { get; }
	public sealed override bool IsGenericTypeDefinition { get; }
	public sealed override bool IsByRefLike { get; }
	public sealed override bool IsSZArray { get; }
	public sealed override bool IsVariableBoundArray { get; }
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

	// Methods

	// RVA: 0x8A6FC90 Offset: 0x8A6FC90 VA: 0x8A6FC90
	internal void .ctor(Type genericTypeDefinition, Type[] typeArguments) { }

	// RVA: 0x8A6FF48 Offset: 0x8A6FF48 VA: 0x8A6FF48 Slot: 58
	public sealed override bool get_IsTypeDefinition() { }

	// RVA: 0x8A6FF50 Offset: 0x8A6FF50 VA: 0x8A6FF50 Slot: 70
	public sealed override bool get_IsGenericTypeDefinition() { }

	// RVA: 0x8A6FF58 Offset: 0x8A6FF58 VA: 0x8A6FF58 Slot: 75
	protected sealed override bool HasElementTypeImpl() { }

	// RVA: 0x8A6FF60 Offset: 0x8A6FF60 VA: 0x8A6FF60 Slot: 60
	protected sealed override bool IsArrayImpl() { }

	// RVA: 0x8A6FF68 Offset: 0x8A6FF68 VA: 0x8A6FF68 Slot: 62
	protected sealed override bool IsByRefImpl() { }

	// RVA: 0x8A6FF70 Offset: 0x8A6FF70 VA: 0x8A6FF70 Slot: 73
	public sealed override bool get_IsByRefLike() { }

	// RVA: 0x8A6FFAC Offset: 0x8A6FFAC VA: 0x8A6FFAC Slot: 64
	protected sealed override bool IsPointerImpl() { }

	// RVA: 0x8A6FFB4 Offset: 0x8A6FFB4 VA: 0x8A6FFB4 Slot: 71
	public sealed override bool get_IsSZArray() { }

	// RVA: 0x8A6FFBC Offset: 0x8A6FFBC VA: 0x8A6FFBC Slot: 72
	public sealed override bool get_IsVariableBoundArray() { }

	// RVA: 0x8A6FFC4 Offset: 0x8A6FFC4 VA: 0x8A6FFC4 Slot: 65
	public sealed override bool get_IsConstructedGenericType() { }

	// RVA: 0x8A6FFCC Offset: 0x8A6FFCC VA: 0x8A6FFCC Slot: 66
	public sealed override bool get_IsGenericParameter() { }

	// RVA: 0x8A6FFD4 Offset: 0x8A6FFD4 VA: 0x8A6FFD4 Slot: 67
	public sealed override bool get_IsGenericTypeParameter() { }

	// RVA: 0x8A6FFDC Offset: 0x8A6FFDC VA: 0x8A6FFDC Slot: 68
	public sealed override bool get_IsGenericMethodParameter() { }

	// RVA: 0x8A6FFE4 Offset: 0x8A6FFE4 VA: 0x8A6FFE4 Slot: 45
	public sealed override bool get_ContainsGenericParameters() { }

	// RVA: 0x8A70064 Offset: 0x8A70064 VA: 0x8A70064 Slot: 196
	internal sealed override SignatureType get_ElementType() { }

	// RVA: 0x8A7006C Offset: 0x8A7006C VA: 0x8A7006C Slot: 77
	public sealed override int GetArrayRank() { }

	// RVA: 0x8A700C0 Offset: 0x8A700C0 VA: 0x8A700C0 Slot: 78
	public sealed override Type GetGenericTypeDefinition() { }

	// RVA: 0x8A700C8 Offset: 0x8A700C8 VA: 0x8A700C8 Slot: 80
	public sealed override Type[] GetGenericArguments() { }

	// RVA: 0x8A700FC Offset: 0x8A700FC VA: 0x8A700FC Slot: 79
	public sealed override Type[] get_GenericTypeArguments() { }

	// RVA: 0x8A70178 Offset: 0x8A70178 VA: 0x8A70178 Slot: 81
	public sealed override int get_GenericParameterPosition() { }

	// RVA: 0x8A701CC Offset: 0x8A701CC VA: 0x8A701CC Slot: 13
	public sealed override string get_Name() { }

	// RVA: 0x8A70208 Offset: 0x8A70208 VA: 0x8A70208 Slot: 51
	public sealed override string get_Namespace() { }

	// RVA: 0x8A70244 Offset: 0x8A70244 VA: 0x8A70244 Slot: 3
	public sealed override string ToString() { }
}
