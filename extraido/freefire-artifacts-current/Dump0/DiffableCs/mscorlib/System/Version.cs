// Dll : mscorlib.dll
// Namespace: System
[Serializable]
public sealed class Version : ICloneable, IComparable, IComparable<Version>, IEquatable<Version>, ISpanFormattable // TypeDefIndex: 40101
{

	// Fields
	private readonly int _Major; // 0x10
	private readonly int _Minor; // 0x14
	private readonly int _Build; // 0x18
	private readonly int _Revision; // 0x1C

	// Properties
	public int Major { get; }
	public int Minor { get; }
	public int Build { get; }
	public int Revision { get; }
	private int DefaultFormatFieldCount { get; }

	// Methods

	// RVA: 0x8B924B4 Offset: 0x8B924B4 VA: 0x8B924B4
	public void .ctor(int major, int minor, int build, int revision) { }

	// RVA: 0x8B925D4 Offset: 0x8B925D4 VA: 0x8B925D4
	public void .ctor() { }

	// RVA: 0x8B92604 Offset: 0x8B92604 VA: 0x8B92604
	private void .ctor(Version version) { }

	// RVA: 0x8B92644 Offset: 0x8B92644 VA: 0x8B92644 Slot: 4
	public object Clone() { }

	// RVA: 0x8B926C0 Offset: 0x8B926C0 VA: 0x8B926C0
	public int get_Major() { }

	// RVA: 0x8B926C8 Offset: 0x8B926C8 VA: 0x8B926C8
	public int get_Minor() { }

	// RVA: 0x8B926D0 Offset: 0x8B926D0 VA: 0x8B926D0
	public int get_Build() { }

	// RVA: 0x8B926D8 Offset: 0x8B926D8 VA: 0x8B926D8
	public int get_Revision() { }

	// RVA: 0x8B926E0 Offset: 0x8B926E0 VA: 0x8B926E0 Slot: 5
	public int CompareTo(object version) { }

	// RVA: 0x8B9288C Offset: 0x8B9288C VA: 0x8B9288C Slot: 6
	public int CompareTo(Version value) { }

	// RVA: 0x8B92900 Offset: 0x8B92900 VA: 0x8B92900 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x8B929F0 Offset: 0x8B929F0 VA: 0x8B929F0 Slot: 7
	public bool Equals(Version obj) { }

	// RVA: 0x8B92A50 Offset: 0x8B92A50 VA: 0x8B92A50 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8B92A90 Offset: 0x8B92A90 VA: 0x8B92A90 Slot: 3
	public override string ToString() { }

	// RVA: 0x8B92B40 Offset: 0x8B92B40 VA: 0x8B92B40
	public string ToString(int fieldCount) { }

	// RVA: 0x8B92E2C Offset: 0x8B92E2C VA: 0x8B92E2C
	public bool TryFormat(Span<char> destination, out int charsWritten) { }

	// RVA: 0x8B92E58 Offset: 0x8B92E58 VA: 0x8B92E58
	public bool TryFormat(Span<char> destination, int fieldCount, out int charsWritten) { }

	// RVA: 0x8B92FA8 Offset: 0x8B92FA8 VA: 0x8B92FA8 Slot: 8
	private bool System.ISpanFormattable.TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider provider) { }

	// RVA: 0x8B92B18 Offset: 0x8B92B18 VA: 0x8B92B18
	private int get_DefaultFormatFieldCount() { }

	// RVA: 0x8B92BE0 Offset: 0x8B92BE0 VA: 0x8B92BE0
	private StringBuilder ToCachedStringBuilder(int fieldCount) { }

	// RVA: 0x8B9281C Offset: 0x8B9281C VA: 0x8B9281C
	public static bool op_Equality(Version v1, Version v2) { }

	// RVA: 0x8B92FD4 Offset: 0x8B92FD4 VA: 0x8B92FD4
	public static bool op_Inequality(Version v1, Version v2) { }
}
