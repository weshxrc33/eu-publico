// Dll : mscorlib.dll
// Namespace: System.Reflection
internal abstract class SignatureGenericParameterType : SignatureType // TypeDefIndex: 41036
{

	// Fields
	private readonly int _position; // 0x18

	// Properties
	public sealed override bool IsTypeDefinition { get; }
	public sealed override bool IsGenericTypeDefinition { get; }
	public sealed override bool IsByRefLike { get; }
	public sealed override bool IsSZArray { get; }
	public sealed override bool IsVariableBoundArray { get; }
	public sealed override bool IsConstructedGenericType { get; }
	public sealed override bool IsGenericParameter { get; }
	public abstract override bool IsGenericMethodParameter { get; }
	public sealed override bool ContainsGenericParameters { get; }
	internal sealed override SignatureType ElementType { get; }
	public sealed override Type[] GenericTypeArguments { get; }
	public sealed override int GenericParameterPosition { get; }
	public abstract override string Name { get; }
	public sealed override string Namespace { get; }

	// Methods

	// RVA: 0x8A70444 Offset: 0x8A70444 VA: 0x8A70444
	protected void .ctor(int position) { }

	// RVA: 0x8A70554 Offset: 0x8A70554 VA: 0x8A70554 Slot: 58
	public sealed override bool get_IsTypeDefinition() { }

	// RVA: 0x8A7055C Offset: 0x8A7055C VA: 0x8A7055C Slot: 70
	public sealed override bool get_IsGenericTypeDefinition() { }

	// RVA: 0x8A70564 Offset: 0x8A70564 VA: 0x8A70564 Slot: 75
	protected sealed override bool HasElementTypeImpl() { }

	// RVA: 0x8A7056C Offset: 0x8A7056C VA: 0x8A7056C Slot: 60
	protected sealed override bool IsArrayImpl() { }

	// RVA: 0x8A70574 Offset: 0x8A70574 VA: 0x8A70574 Slot: 62
	protected sealed override bool IsByRefImpl() { }

	// RVA: 0x8A7057C Offset: 0x8A7057C VA: 0x8A7057C Slot: 73
	public sealed override bool get_IsByRefLike() { }

	// RVA: 0x8A70584 Offset: 0x8A70584 VA: 0x8A70584 Slot: 64
	protected sealed override bool IsPointerImpl() { }

	// RVA: 0x8A7058C Offset: 0x8A7058C VA: 0x8A7058C Slot: 71
	public sealed override bool get_IsSZArray() { }

	// RVA: 0x8A70594 Offset: 0x8A70594 VA: 0x8A70594 Slot: 72
	public sealed override bool get_IsVariableBoundArray() { }

	// RVA: 0x8A7059C Offset: 0x8A7059C VA: 0x8A7059C Slot: 65
	public sealed override bool get_IsConstructedGenericType() { }

	// RVA: 0x8A705A4 Offset: 0x8A705A4 VA: 0x8A705A4 Slot: 66
	public sealed override bool get_IsGenericParameter() { }

	//  Slot: 68
	public abstract override bool get_IsGenericMethodParameter();

	// RVA: 0x8A705AC Offset: 0x8A705AC VA: 0x8A705AC Slot: 45
	public sealed override bool get_ContainsGenericParameters() { }

	// RVA: 0x8A705B4 Offset: 0x8A705B4 VA: 0x8A705B4 Slot: 196
	internal sealed override SignatureType get_ElementType() { }

	// RVA: 0x8A705BC Offset: 0x8A705BC VA: 0x8A705BC Slot: 77
	public sealed override int GetArrayRank() { }

	// RVA: 0x8A70610 Offset: 0x8A70610 VA: 0x8A70610 Slot: 78
	public sealed override Type GetGenericTypeDefinition() { }

	// RVA: 0x8A70664 Offset: 0x8A70664 VA: 0x8A70664 Slot: 80
	public sealed override Type[] GetGenericArguments() { }

	// RVA: 0x8A706A8 Offset: 0x8A706A8 VA: 0x8A706A8 Slot: 79
	public sealed override Type[] get_GenericTypeArguments() { }

	// RVA: 0x8A706EC Offset: 0x8A706EC VA: 0x8A706EC Slot: 81
	public sealed override int get_GenericParameterPosition() { }

	//  Slot: 13
	public abstract override string get_Name();

	// RVA: 0x8A706F4 Offset: 0x8A706F4 VA: 0x8A706F4 Slot: 51
	public sealed override string get_Namespace() { }

	// RVA: 0x8A706FC Offset: 0x8A706FC VA: 0x8A706FC Slot: 3
	public sealed override string ToString() { }
}
