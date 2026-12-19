// Dll : mscorlib.dll
// Namespace: Mono.Security
[DefaultMember("Item")]
internal class ASN1 // TypeDefIndex: 39878
{

	// Fields
	private byte m_nTag; // 0x10
	private byte[] m_aValue; // 0x18
	private ArrayList elist; // 0x20

	// Properties
	public int Count { get; }
	public byte[] Value { get; }

	// Methods

	// RVA: 0x898AD1C Offset: 0x898AD1C VA: 0x898AD1C
	public void .ctor(byte tag) { }

	// RVA: 0x898AD54 Offset: 0x898AD54 VA: 0x898AD54
	public void .ctor(byte tag, byte[] data) { }

	// RVA: 0x898AD98 Offset: 0x898AD98 VA: 0x898AD98
	public void .ctor(byte[] data) { }

	// RVA: 0x898B04C Offset: 0x898B04C VA: 0x898B04C
	public int get_Count() { }

	// RVA: 0x898B094 Offset: 0x898B094 VA: 0x898B094
	public byte[] get_Value() { }

	// RVA: 0x898B130 Offset: 0x898B130 VA: 0x898B130
	public ASN1 Add(ASN1 asn1) { }

	// RVA: 0x898B1E0 Offset: 0x898B1E0 VA: 0x898B1E0 Slot: 4
	public virtual byte[] GetBytes() { }

	// RVA: 0x898AF1C Offset: 0x898AF1C VA: 0x898AF1C
	protected void Decode(byte[] asn1, ref int anPos, int anLength) { }

	// RVA: 0x898B92C Offset: 0x898B92C VA: 0x898B92C
	protected void DecodeTLV(byte[] asn1, ref int pos, out byte tag, out int length, out byte[] content) { }

	// RVA: 0x898BA58 Offset: 0x898BA58 VA: 0x898BA58 Slot: 3
	public override string ToString() { }
}
