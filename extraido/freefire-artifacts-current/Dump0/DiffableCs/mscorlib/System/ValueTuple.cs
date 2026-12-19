// Dll : mscorlib.dll
// Namespace: System
[Serializable]
public struct ValueTuple : IEquatable<ValueTuple>, IStructuralEquatable, IStructuralComparable, IComparable, IComparable<ValueTuple>, IValueTupleInternal, ITuple // TypeDefIndex: 40095
{

	// Properties
	private int System.Runtime.CompilerServices.ITuple.Length { get; }

	// Methods

	// RVA: 0x8B91994 Offset: 0x8B91994 VA: 0x8B91994 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x8B91A64 Offset: 0x8B91A64 VA: 0x8B91A64 Slot: 4
	public bool Equals(ValueTuple other) { }

	// RVA: 0x8B91A74 Offset: 0x8B91A74 VA: 0x8B91A74 Slot: 5
	private bool System.Collections.IStructuralEquatable.Equals(object other, IEqualityComparer comparer) { }

	// RVA: 0x8B91B44 Offset: 0x8B91B44 VA: 0x8B91B44 Slot: 8
	private int System.IComparable.CompareTo(object other) { }

	// RVA: 0x8B91C78 Offset: 0x8B91C78 VA: 0x8B91C78 Slot: 9
	public int CompareTo(ValueTuple other) { }

	// RVA: 0x8B91C88 Offset: 0x8B91C88 VA: 0x8B91C88 Slot: 7
	private int System.Collections.IStructuralComparable.CompareTo(object other, IComparer comparer) { }

	// RVA: 0x8B91DBC Offset: 0x8B91DBC VA: 0x8B91DBC Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8B91DCC Offset: 0x8B91DCC VA: 0x8B91DCC Slot: 6
	private int System.Collections.IStructuralEquatable.GetHashCode(IEqualityComparer comparer) { }

	// RVA: 0x8B91DDC Offset: 0x8B91DDC VA: 0x8B91DDC Slot: 10
	private int System.IValueTupleInternal.GetHashCode(IEqualityComparer comparer) { }

	// RVA: 0x8B91DEC Offset: 0x8B91DEC VA: 0x8B91DEC Slot: 3
	public override string ToString() { }

	// RVA: 0x8B91E74 Offset: 0x8B91E74 VA: 0x8B91E74 Slot: 11
	private string System.IValueTupleInternal.ToStringEnd() { }

	// RVA: 0x8B91EFC Offset: 0x8B91EFC VA: 0x8B91EFC Slot: 12
	private int System.Runtime.CompilerServices.ITuple.get_Length() { }

	// RVA: 0x8B91F0C Offset: 0x8B91F0C VA: 0x8B91F0C
	internal static int CombineHashCodes(int h1, int h2) { }

	// RVA: 0x8B91F8C Offset: 0x8B91F8C VA: 0x8B91F8C
	internal static int CombineHashCodes(int h1, int h2, int h3) { }

	// RVA: 0x8B92084 Offset: 0x8B92084 VA: 0x8B92084
	internal static int CombineHashCodes(int h1, int h2, int h3, int h4) { }

	// RVA: 0x8B9211C Offset: 0x8B9211C VA: 0x8B9211C
	internal static int CombineHashCodes(int h1, int h2, int h3, int h4, int h5) { }

	// RVA: 0x8B92220 Offset: 0x8B92220 VA: 0x8B92220
	internal static int CombineHashCodes(int h1, int h2, int h3, int h4, int h5, int h6) { }

	// RVA: 0x8B922D0 Offset: 0x8B922D0 VA: 0x8B922D0
	internal static int CombineHashCodes(int h1, int h2, int h3, int h4, int h5, int h6, int h7) { }

	// RVA: 0x8B923EC Offset: 0x8B923EC VA: 0x8B923EC
	internal static int CombineHashCodes(int h1, int h2, int h3, int h4, int h5, int h6, int h7, int h8) { }
}
