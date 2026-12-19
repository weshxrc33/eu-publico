// Dll : zxing.unity.dll
// Namespace: ZXing.Common
public class ECIStringBuilder // TypeDefIndex: 43073
{

	// Fields
	private StringBuilder currentBytes; // 0x10
	private StringBuilder result; // 0x18
	private Encoding currentCharset; // 0x20
	private Encoding standardEncoding; // 0x28

	// Properties
	public int Length { get; }
	public bool isEmpty { get; }

	// Methods

	// RVA: 0x8EE49C8 Offset: 0x8EE49C8 VA: 0x8EE49C8
	public void .ctor() { }

	// RVA: 0x8EE49D0 Offset: 0x8EE49D0 VA: 0x8EE49D0
	public void .ctor(Encoding standardEncoding) { }

	// RVA: 0x8ED6454 Offset: 0x8ED6454 VA: 0x8ED6454
	public void .ctor(int initialCapacity) { }

	// RVA: 0x8EE4ACC Offset: 0x8EE4ACC VA: 0x8EE4ACC
	public void .ctor(int initialCapacity, Encoding standardEncoding, Encoding startWithEncoding) { }

	// RVA: 0x8ED8064 Offset: 0x8ED8064 VA: 0x8ED8064
	public void Append(char value) { }

	// RVA: 0x8EE4C00 Offset: 0x8EE4C00 VA: 0x8EE4C00
	public void Append(byte value) { }

	// RVA: 0x8ED7DC0 Offset: 0x8ED7DC0 VA: 0x8ED7DC0
	public void Append(string value) { }

	// RVA: 0x8ED8084 Offset: 0x8ED8084 VA: 0x8ED8084
	public void Append(int value) { }

	// RVA: 0x8ED81D8 Offset: 0x8ED81D8 VA: 0x8ED81D8
	public bool AppendECI(int value) { }

	// RVA: 0x8EE4C1C Offset: 0x8EE4C1C VA: 0x8EE4C1C
	private void encodeCurrentBytesIfAny() { }

	// RVA: 0x8ED80D0 Offset: 0x8ED80D0 VA: 0x8ED80D0
	public int get_Length() { }

	// RVA: 0x8EE4E28 Offset: 0x8EE4E28 VA: 0x8EE4E28
	public bool get_isEmpty() { }

	// RVA: 0x8EE4E94 Offset: 0x8EE4E94 VA: 0x8EE4E94 Slot: 3
	public override string ToString() { }
}
