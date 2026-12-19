// Dll : protobuf-net.dll
// Namespace: ProtoBuf
[Usage(InternalCurrent = , AllowMultiple = false)]
public class ProtoMemberAttribute : Attribute, IComparable, IComparable<ProtoMemberAttribute> // TypeDefIndex: 43481
{

	// Fields
	internal MemberInfo Member; // 0x10
	internal MemberInfo BackingMember; // 0x18
	internal bool TagIsPinned; // 0x20
	private string name; // 0x28
	private DataFormat dataFormat; // 0x30
	private int tag; // 0x34
	private MemberSerializationOptions options; // 0x38

	// Properties
	public string Name { get; set; }
	public DataFormat DataFormat { get; set; }
	public int Tag { get; }
	public bool IsRequired { get; set; }
	public bool IsPacked { get; set; }
	public bool OverwriteList { get; set; }
	public bool AsReference { get; set; }
	internal bool AsReferenceHasValue { get; set; }
	public bool DynamicType { get; set; }

	// Methods

	// RVA: 0x8C1C0F0 Offset: 0x8C1C0F0 VA: 0x8C1C0F0 Slot: 4
	public int CompareTo(object other) { }

	// RVA: 0x8C1C1D4 Offset: 0x8C1C1D4 VA: 0x8C1C1D4 Slot: 5
	public int CompareTo(ProtoMemberAttribute other) { }

	// RVA: 0x8C1C24C Offset: 0x8C1C24C VA: 0x8C1C24C
	public void .ctor(int tag) { }

	// RVA: 0x8C1C2C8 Offset: 0x8C1C2C8 VA: 0x8C1C2C8
	internal void .ctor(int tag, bool forced) { }

	// RVA: 0x8C1C354 Offset: 0x8C1C354 VA: 0x8C1C354
	public string get_Name() { }

	// RVA: 0x8C1C35C Offset: 0x8C1C35C VA: 0x8C1C35C
	public void set_Name(string value) { }

	// RVA: 0x8C1C364 Offset: 0x8C1C364 VA: 0x8C1C364
	public DataFormat get_DataFormat() { }

	// RVA: 0x8C1C36C Offset: 0x8C1C36C VA: 0x8C1C36C
	public void set_DataFormat(DataFormat value) { }

	// RVA: 0x8C1C374 Offset: 0x8C1C374 VA: 0x8C1C374
	public int get_Tag() { }

	// RVA: 0x8C1C37C Offset: 0x8C1C37C VA: 0x8C1C37C
	internal void Rebase(int tag) { }

	// RVA: 0x8C1C384 Offset: 0x8C1C384 VA: 0x8C1C384
	public bool get_IsRequired() { }

	// RVA: 0x8C1C390 Offset: 0x8C1C390 VA: 0x8C1C390
	public void set_IsRequired(bool value) { }

	// RVA: 0x8C1C3B0 Offset: 0x8C1C3B0 VA: 0x8C1C3B0
	public bool get_IsPacked() { }

	// RVA: 0x8C1C3BC Offset: 0x8C1C3BC VA: 0x8C1C3BC
	public void set_IsPacked(bool value) { }

	// RVA: 0x8C1C3D0 Offset: 0x8C1C3D0 VA: 0x8C1C3D0
	public bool get_OverwriteList() { }

	// RVA: 0x8C1C3DC Offset: 0x8C1C3DC VA: 0x8C1C3DC
	public void set_OverwriteList(bool value) { }

	// RVA: 0x8C1C3FC Offset: 0x8C1C3FC VA: 0x8C1C3FC
	public bool get_AsReference() { }

	// RVA: 0x8C1C408 Offset: 0x8C1C408 VA: 0x8C1C408
	public void set_AsReference(bool value) { }

	// RVA: 0x8C1C42C Offset: 0x8C1C42C VA: 0x8C1C42C
	internal bool get_AsReferenceHasValue() { }

	// RVA: 0x8C1C438 Offset: 0x8C1C438 VA: 0x8C1C438
	internal void set_AsReferenceHasValue(bool value) { }

	// RVA: 0x8C1C458 Offset: 0x8C1C458 VA: 0x8C1C458
	public bool get_DynamicType() { }

	// RVA: 0x8C1C464 Offset: 0x8C1C464 VA: 0x8C1C464
	public void set_DynamicType(bool value) { }
}
