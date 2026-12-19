// Dll : zxing.unity.dll
// Namespace: ZXing.Common
[DefaultMember("Item")]
public sealed class BitArray // TypeDefIndex: 43061
{

	// Fields
	private static int[] EMPTY_BITS; // 0x0
	private static float LOAD_FACTOR; // 0x8
	private int[] bits; // 0x10
	private int size; // 0x18
	private static readonly int[] _lookup; // 0x10

	// Properties
	public int Size { get; }
	public int SizeInBytes { get; }
	public bool Item { get; set; }
	public int[] Array { get; }

	// Methods

	// RVA: 0x8EDD4E8 Offset: 0x8EDD4E8 VA: 0x8EDD4E8
	public int get_Size() { }

	// RVA: 0x8EDD4F0 Offset: 0x8EDD4F0 VA: 0x8EDD4F0
	public int get_SizeInBytes() { }

	// RVA: 0x8EDD500 Offset: 0x8EDD500 VA: 0x8EDD500
	public bool get_Item(int i) { }

	// RVA: 0x8EDD540 Offset: 0x8EDD540 VA: 0x8EDD540
	public void set_Item(int i, bool value) { }

	// RVA: 0x8EDD58C Offset: 0x8EDD58C VA: 0x8EDD58C
	public void .ctor() { }

	// RVA: 0x8EDD60C Offset: 0x8EDD60C VA: 0x8EDD60C
	public void .ctor(int size) { }

	// RVA: 0x8EDD780 Offset: 0x8EDD780 VA: 0x8EDD780
	private void ensureCapacity(int newSize) { }

	// RVA: 0x8EDD8D0 Offset: 0x8EDD8D0 VA: 0x8EDD8D0
	private static int numberOfTrailingZeros(int num) { }

	// RVA: 0x8EDD98C Offset: 0x8EDD98C VA: 0x8EDD98C
	public int getNextSet(int from) { }

	// RVA: 0x8EDDAF8 Offset: 0x8EDDAF8 VA: 0x8EDDAF8
	public int getNextUnset(int from) { }

	// RVA: 0x8EDDC80 Offset: 0x8EDDC80 VA: 0x8EDDC80
	public void setBulk(int blockIndex, int newBits) { }

	// RVA: 0x8EDDCB4 Offset: 0x8EDDCB4 VA: 0x8EDDCB4
	public void clear() { }

	// RVA: 0x8EDDCE4 Offset: 0x8EDDCE4 VA: 0x8EDDCE4
	public bool isRange(int start, int end, bool value) { }

	// RVA: 0x8EDDE9C Offset: 0x8EDDE9C VA: 0x8EDDE9C
	public void appendBit(bool bit) { }

	// RVA: 0x8EDDF14 Offset: 0x8EDDF14 VA: 0x8EDDF14
	public int[] get_Array() { }

	// RVA: 0x8EDDF1C Offset: 0x8EDDF1C VA: 0x8EDDF1C
	public void appendBits(int value, int numBits) { }

	// RVA: 0x8EDE014 Offset: 0x8EDE014 VA: 0x8EDE014
	public void appendBitArray(BitArray other) { }

	// RVA: 0x8EDE0F4 Offset: 0x8EDE0F4 VA: 0x8EDE0F4
	public void xor(BitArray other) { }

	// RVA: 0x8EDE230 Offset: 0x8EDE230 VA: 0x8EDE230
	public void toBytes(int bitOffset, byte[] array, int offset, int numBytes) { }

	// RVA: 0x8EDE444 Offset: 0x8EDE444 VA: 0x8EDE444
	public void reverse() { }

	// RVA: 0x8EDD728 Offset: 0x8EDD728 VA: 0x8EDD728
	private static int[] makeArray(int size) { }

	// RVA: 0x8EDE5A0 Offset: 0x8EDE5A0 VA: 0x8EDE5A0 Slot: 0
	public override bool Equals(object o) { }

	// RVA: 0x8EDE69C Offset: 0x8EDE69C VA: 0x8EDE69C Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8EDE718 Offset: 0x8EDE718 VA: 0x8EDE718 Slot: 3
	public override string ToString() { }

	// RVA: 0x8EDE834 Offset: 0x8EDE834 VA: 0x8EDE834
	private static void .cctor() { }
}
