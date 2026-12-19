// Dll : Mono.Security.dll
// Namespace: Mono.Security
[DefaultMember("Item")]
public class ASN1 // TypeDefIndex: 44405
{

	// Fields
	private byte m_nTag; // 0x10
	private byte[] m_aValue; // 0x18
	private ArrayList elist; // 0x20

	// Properties
	public int Count { get; }
	public byte Tag { get; }
	public byte[] Value { get; set; }
	public ASN1 Item { get; }

	// Methods

	// RVA: 0x8975030 Offset: 0x8975030 VA: 0x8975030
	public void .ctor(byte tag) { }

	// RVA: 0x8975068 Offset: 0x8975068 VA: 0x8975068
	public void .ctor(byte tag, byte[] data) { }

	// RVA: 0x89750AC Offset: 0x89750AC VA: 0x89750AC
	public void .ctor(byte[] data) { }

	// RVA: 0x8975360 Offset: 0x8975360 VA: 0x8975360
	public int get_Count() { }

	// RVA: 0x89753A8 Offset: 0x89753A8 VA: 0x89753A8
	public byte get_Tag() { }

	// RVA: 0x89753B0 Offset: 0x89753B0 VA: 0x89753B0
	public byte[] get_Value() { }

	// RVA: 0x897544C Offset: 0x897544C VA: 0x897544C
	public void set_Value(byte[] value) { }

	// RVA: 0x897551C Offset: 0x897551C VA: 0x897551C
	public ASN1 Add(ASN1 asn1) { }

	// RVA: 0x89755CC Offset: 0x89755CC VA: 0x89755CC Slot: 4
	public virtual byte[] GetBytes() { }

	// RVA: 0x8975230 Offset: 0x8975230 VA: 0x8975230
	protected void Decode(byte[] asn1, ref int anPos, int anLength) { }

	// RVA: 0x8975D18 Offset: 0x8975D18 VA: 0x8975D18
	protected void DecodeTLV(byte[] asn1, ref int pos, out byte tag, out int length, out byte[] content) { }

	// RVA: 0x8975E44 Offset: 0x8975E44 VA: 0x8975E44
	public ASN1 get_Item(int index) { }

	// RVA: 0x8975FB4 Offset: 0x8975FB4 VA: 0x8975FB4 Slot: 3
	public override string ToString() { }
}
