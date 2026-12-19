// Dll : mscorlib.dll
// Namespace: System.Runtime.Serialization
internal sealed class ObjectHolder // TypeDefIndex: 40747
{

	// Fields
	private object m_object; // 0x10
	internal long m_id; // 0x18
	private int m_missingElementsRemaining; // 0x20
	private int m_missingDecendents; // 0x24
	internal SerializationInfo m_serInfo; // 0x28
	internal ISerializationSurrogate m_surrogate; // 0x30
	internal FixupHolderList m_missingElements; // 0x38
	internal LongList m_dependentObjects; // 0x40
	internal ObjectHolder m_next; // 0x48
	internal int m_flags; // 0x50
	private bool m_markForFixupWhenAvailable; // 0x54
	private ValueTypeFixupInfo m_valueFixup; // 0x58
	private TypeLoadExceptionHolder m_typeLoad; // 0x60
	private bool m_reachable; // 0x68

	// Properties
	internal bool IsIncompleteObjectReference { get; set; }
	internal bool RequiresDelayedFixup { get; }
	internal bool RequiresValueTypeFixup { get; }
	internal bool ValueTypeFixupPerformed { get; set; }
	internal bool HasISerializable { get; }
	internal bool HasSurrogate { get; }
	internal bool CanSurrogatedObjectValueChange { get; }
	internal bool CanObjectValueChange { get; }
	internal int DirectlyDependentObjects { get; }
	internal int TotalDependentObjects { get; }
	internal bool Reachable { get; set; }
	internal bool TypeLoadExceptionReachable { get; }
	internal TypeLoadExceptionHolder TypeLoadException { get; set; }
	internal object ObjectValue { get; }
	internal SerializationInfo SerializationInfo { get; set; }
	internal ISerializationSurrogate Surrogate { get; }
	internal LongList DependentObjects { get; set; }
	internal bool RequiresSerInfoFixup { get; set; }
	internal ValueTypeFixupInfo ValueFixup { get; }
	internal bool CompletelyFixed { get; }
	internal long ContainerID { get; }

	// Methods

	// RVA: 0x8A32F20 Offset: 0x8A32F20 VA: 0x8A32F20
	internal void .ctor(long objID) { }

	// RVA: 0x8A35E80 Offset: 0x8A35E80 VA: 0x8A35E80
	internal void .ctor(object obj, long objID, SerializationInfo info, ISerializationSurrogate surrogate, long idOfContainingObj, FieldInfo field, int[] arrayIndex) { }

	// RVA: 0x8A356A4 Offset: 0x8A356A4 VA: 0x8A356A4
	internal void .ctor(string obj, long objID, SerializationInfo info, ISerializationSurrogate surrogate, long idOfContainingObj, FieldInfo field, int[] arrayIndex) { }

	// RVA: 0x8A376B8 Offset: 0x8A376B8 VA: 0x8A376B8
	private void IncrementDescendentFixups(int amount) { }

	// RVA: 0x8A352AC Offset: 0x8A352AC VA: 0x8A352AC
	internal void DecrementFixupsRemaining(ObjectManager manager) { }

	// RVA: 0x8A35324 Offset: 0x8A35324 VA: 0x8A35324
	internal void RemoveDependency(long id) { }

	// RVA: 0x8A36BAC Offset: 0x8A36BAC VA: 0x8A36BAC
	internal void AddFixup(FixupHolder fixup, ObjectManager manager) { }

	// RVA: 0x8A376C8 Offset: 0x8A376C8 VA: 0x8A376C8
	private void UpdateDescendentDependencyChain(int amount, ObjectManager manager) { }

	// RVA: 0x8A36D1C Offset: 0x8A36D1C VA: 0x8A36D1C
	internal void AddDependency(long dependentObject) { }

	// RVA: 0x8A360E4 Offset: 0x8A360E4 VA: 0x8A360E4
	internal void UpdateData(object obj, SerializationInfo info, ISerializationSurrogate surrogate, long idOfContainer, FieldInfo field, int[] arrayIndex, ObjectManager manager) { }

	// RVA: 0x8A35424 Offset: 0x8A35424 VA: 0x8A35424
	internal void MarkForCompletionWhenAvailable() { }

	// RVA: 0x8A3398C Offset: 0x8A3398C VA: 0x8A3398C
	internal void SetFlags() { }

	// RVA: 0x8A334B4 Offset: 0x8A334B4 VA: 0x8A334B4
	internal bool get_IsIncompleteObjectReference() { }

	// RVA: 0x8A34990 Offset: 0x8A34990 VA: 0x8A34990
	internal void set_IsIncompleteObjectReference(bool value) { }

	// RVA: 0x8A360D4 Offset: 0x8A360D4 VA: 0x8A360D4
	internal bool get_RequiresDelayedFixup() { }

	// RVA: 0x8A33D00 Offset: 0x8A33D00 VA: 0x8A33D00
	internal bool get_RequiresValueTypeFixup() { }

	// RVA: 0x8A33D0C Offset: 0x8A33D0C VA: 0x8A33D0C
	internal bool get_ValueTypeFixupPerformed() { }

	// RVA: 0x8A353CC Offset: 0x8A353CC VA: 0x8A353CC
	internal void set_ValueTypeFixupPerformed(bool value) { }

	// RVA: 0x8A351AC Offset: 0x8A351AC VA: 0x8A351AC
	internal bool get_HasISerializable() { }

	// RVA: 0x8A337A4 Offset: 0x8A337A4 VA: 0x8A337A4
	internal bool get_HasSurrogate() { }

	// RVA: 0x8A337B0 Offset: 0x8A337B0 VA: 0x8A337B0
	internal bool get_CanSurrogatedObjectValueChange() { }

	// RVA: 0x8A333D8 Offset: 0x8A333D8 VA: 0x8A333D8
	internal bool get_CanObjectValueChange() { }

	// RVA: 0x8A379D0 Offset: 0x8A379D0 VA: 0x8A379D0
	internal int get_DirectlyDependentObjects() { }

	// RVA: 0x8A362EC Offset: 0x8A362EC VA: 0x8A362EC
	internal int get_TotalDependentObjects() { }

	// RVA: 0x8A379D8 Offset: 0x8A379D8 VA: 0x8A379D8
	internal bool get_Reachable() { }

	// RVA: 0x8A379E0 Offset: 0x8A379E0 VA: 0x8A379E0
	internal void set_Reachable(bool value) { }

	// RVA: 0x8A353BC Offset: 0x8A353BC VA: 0x8A353BC
	internal bool get_TypeLoadExceptionReachable() { }

	// RVA: 0x8A379E8 Offset: 0x8A379E8 VA: 0x8A379E8
	internal TypeLoadExceptionHolder get_TypeLoadException() { }

	// RVA: 0x8A379F0 Offset: 0x8A379F0 VA: 0x8A379F0
	internal void set_TypeLoadException(TypeLoadExceptionHolder value) { }

	// RVA: 0x8A379F8 Offset: 0x8A379F8 VA: 0x8A379F8
	internal object get_ObjectValue() { }

	// RVA: 0x8A33864 Offset: 0x8A33864 VA: 0x8A33864
	internal void SetObjectValue(object obj, ObjectManager manager) { }

	// RVA: 0x8A37A00 Offset: 0x8A37A00 VA: 0x8A37A00
	internal SerializationInfo get_SerializationInfo() { }

	// RVA: 0x8A37A08 Offset: 0x8A37A08 VA: 0x8A37A08
	internal void set_SerializationInfo(SerializationInfo value) { }

	// RVA: 0x8A37A10 Offset: 0x8A37A10 VA: 0x8A37A10
	internal ISerializationSurrogate get_Surrogate() { }

	// RVA: 0x8A37A18 Offset: 0x8A37A18 VA: 0x8A37A18
	internal LongList get_DependentObjects() { }

	// RVA: 0x8A37A20 Offset: 0x8A37A20 VA: 0x8A37A20
	internal void set_DependentObjects(LongList value) { }

	// RVA: 0x8A369D0 Offset: 0x8A369D0 VA: 0x8A369D0
	internal bool get_RequiresSerInfoFixup() { }

	// RVA: 0x8A33CE0 Offset: 0x8A33CE0 VA: 0x8A33CE0
	internal void set_RequiresSerInfoFixup(bool value) { }

	// RVA: 0x8A37A28 Offset: 0x8A37A28 VA: 0x8A37A28
	internal ValueTypeFixupInfo get_ValueFixup() { }

	// RVA: 0x8A333B8 Offset: 0x8A333B8 VA: 0x8A333B8
	internal bool get_CompletelyFixed() { }

	// RVA: 0x8A37848 Offset: 0x8A37848 VA: 0x8A37848
	internal long get_ContainerID() { }
}
