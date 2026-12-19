// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class MutableStringBinaryReader : BinaryReader // TypeDefIndex: 39013
{

	// Fields
	private MutableString m_Str; // 0x48
	private Dictionary<string, string> m_CommonStrings; // 0x50
	private static readonly Encoding s_DirectStringEncoding; // 0x0

	// Methods

	// RVA: 0x71AF234 Offset: 0x71AF234 VA: 0x71AF234
	public void .ctor(Stream input) { }

	// RVA: 0x71AF260 Offset: 0x71AF260 VA: 0x71AF260
	private void Init(bool allowDirectStrings = true) { }

	// RVA: 0x71AF5C4 Offset: 0x71AF5C4 VA: 0x71AF5C4 Slot: 7
	protected override void Dispose(bool disposing) { }

	// RVA: 0x71AF5FC Offset: 0x71AF5FC VA: 0x71AF5FC Slot: 23
	public override string ReadString() { }

	// RVA: 0x71AF604 Offset: 0x71AF604 VA: 0x71AF604
	private string ReadString(bool acquire) { }

	// RVA: 0x71AFA38 Offset: 0x71AFA38 VA: 0x71AFA38
	private bool TryReadDirectString(byte firstByte, byte* pointer, long available, out string result, out int remainingBytes) { }

	// RVA: 0x71AFCE8 Offset: 0x71AFCE8 VA: 0x71AFCE8 Slot: 9
	public override int Read() { }

	// RVA: 0x71AFD18 Offset: 0x71AFD18 VA: 0x71AFD18 Slot: 13
	public override char ReadChar() { }

	// RVA: 0x71AFD48 Offset: 0x71AFD48 VA: 0x71AFD48 Slot: 25
	public override char[] ReadChars(int count) { }

	// RVA: 0x71AFD90 Offset: 0x71AFD90 VA: 0x71AFD90 Slot: 24
	public override int Read(char[] buffer, int index, int count) { }

	// RVA: 0x71AFE0C Offset: 0x71AFE0C VA: 0x71AFE0C Slot: 26
	public override int Read(Span<char> buffer) { }

	// RVA: 0x71AFE54 Offset: 0x71AFE54 VA: 0x71AFE54 Slot: 8
	public override int PeekChar() { }

	// RVA: 0x71AFE84 Offset: 0x71AFE84 VA: 0x71AFE84
	public string ReadStringNoAquire() { }

	// RVA: 0x71AFECC Offset: 0x71AFECC VA: 0x71AFECC
	public void SkipString() { }

	// RVA: 0x71AFF90 Offset: 0x71AFF90 VA: 0x71AFF90
	public void SkipBinaryHeader() { }

	// RVA: 0x71B0058 Offset: 0x71B0058 VA: 0x71B0058
	public ResourceID ReadResourceID(Type resVarType) { }

	// RVA: 0x71B0130 Offset: 0x71B0130 VA: 0x71B0130
	public string ReadLoc() { }

	// RVA: 0x71B01FC Offset: 0x71B01FC VA: 0x71B01FC
	public Vector3 ReadVector3() { }

	// RVA: 0x71B0318 Offset: 0x71B0318 VA: 0x71B0318
	public Vector3 ReadVector3(float x, float y, float z, VectorCalculateType calculateType = 0) { }

	// RVA: 0x71B0500 Offset: 0x71B0500 VA: 0x71B0500
	public Vector4 ReadVector4() { }

	// RVA: 0x71B0638 Offset: 0x71B0638 VA: 0x71B0638
	public string ReadCommonString() { }

	// RVA: 0x71B0788 Offset: 0x71B0788 VA: 0x71B0788
	public void CRC32WithStringPrefix(out string hashString, out int hash) { }

	// RVA: 0x71AFF88 Offset: 0x71AFF88 VA: 0x71AFF88
	public int Read7BitEncodedInt() { }

	// RVA: 0x71B0800 Offset: 0x71B0800 VA: 0x71B0800
	public int[] ReadIntArray(bool defaultReturnEmpty = false) { }

	// RVA: 0x71B094C Offset: 0x71B094C VA: 0x71B094C
	public uint[] ReadUIntArray(bool defaultReturnEmpty = false) { }

	// RVA: 0x71B03B4 Offset: 0x71B03B4 VA: 0x71B03B4
	public float[] ReadFloatArray(bool defaultReturnEmpty = false) { }

	// RVA: 0x71B0A98 Offset: 0x71B0A98 VA: 0x71B0A98
	public bool[] ReadBooleanArray(bool defaultReturnEmpty = false) { }

	// RVA: 0x71B0BDC Offset: 0x71B0BDC VA: 0x71B0BDC
	public string[] ReadStringArray(bool defaultReturnEmpty = false) { }

	// RVA: 0x71B0D90 Offset: 0x71B0D90 VA: 0x71B0D90
	public ResourceID[] ReadResourceIDArray(Type resVarType, bool defaultReturnNull = false, bool defaultReturnEmpty = false) { }

	// RVA: 0x71B0F40 Offset: 0x71B0F40 VA: 0x71B0F40
	private static void .cctor() { }
}
