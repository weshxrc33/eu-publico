// Dll : mscorlib.dll
// Namespace: System.Text
[Serializable]
public class ASCIIEncoding : Encoding // TypeDefIndex: 40398
{

	// Fields
	internal static readonly ASCIIEncoding.ASCIIEncodingSealed s_default; // 0x0

	// Methods

	// RVA: 0x8C0C288 Offset: 0x8C0C288 VA: 0x8C0C288
	public void .ctor() { }

	// RVA: 0x8C0C294 Offset: 0x8C0C294 VA: 0x8C0C294 Slot: 5
	internal override void SetDefaultFallbacks() { }

	// RVA: 0x8C0C4A0 Offset: 0x8C0C4A0 VA: 0x8C0C4A0 Slot: 13
	public override int GetByteCount(char[] chars, int index, int count) { }

	// RVA: 0x8C0C668 Offset: 0x8C0C668 VA: 0x8C0C668 Slot: 12
	public override int GetByteCount(string chars) { }

	[CLSCompliant(false)]
	// RVA: 0x8C0C710 Offset: 0x8C0C710 VA: 0x8C0C710 Slot: 14
	public override int GetByteCount(char* chars, int count) { }

	// RVA: 0x8C0C824 Offset: 0x8C0C824 VA: 0x8C0C824 Slot: 20
	public override int GetBytes(string chars, int charIndex, int charCount, byte[] bytes, int byteIndex) { }

	// RVA: 0x8C0CA9C Offset: 0x8C0CA9C VA: 0x8C0CA9C Slot: 18
	public override int GetBytes(char[] chars, int charIndex, int charCount, byte[] bytes, int byteIndex) { }

	[CLSCompliant(false)]
	// RVA: 0x8C0CD38 Offset: 0x8C0CD38 VA: 0x8C0CD38 Slot: 22
	public override int GetBytes(char* chars, int charCount, byte* bytes, int byteCount) { }

	// RVA: 0x8C0CE8C Offset: 0x8C0CE8C VA: 0x8C0CE8C Slot: 23
	public override int GetCharCount(byte[] bytes, int index, int count) { }

	[CLSCompliant(false)]
	// RVA: 0x8C0D054 Offset: 0x8C0D054 VA: 0x8C0D054 Slot: 24
	public override int GetCharCount(byte* bytes, int count) { }

	// RVA: 0x8C0D168 Offset: 0x8C0D168 VA: 0x8C0D168 Slot: 27
	public override int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex) { }

	[CLSCompliant(false)]
	// RVA: 0x8C0D408 Offset: 0x8C0D408 VA: 0x8C0D408 Slot: 28
	public override int GetChars(byte* bytes, int byteCount, char* chars, int charCount) { }

	// RVA: 0x8C0D55C Offset: 0x8C0D55C VA: 0x8C0D55C Slot: 37
	public override string GetString(byte[] bytes, int byteIndex, int byteCount) { }

	// RVA: 0x8C0D74C Offset: 0x8C0D74C VA: 0x8C0D74C Slot: 15
	internal override int GetByteCount(char* chars, int charCount, EncoderNLS encoder) { }

	// RVA: 0x8C0DC70 Offset: 0x8C0DC70 VA: 0x8C0DC70 Slot: 21
	internal override int GetBytes(char* chars, int charCount, byte* bytes, int byteCount, EncoderNLS encoder) { }

	// RVA: 0x8C0E27C Offset: 0x8C0E27C VA: 0x8C0E27C Slot: 25
	internal override int GetCharCount(byte* bytes, int count, DecoderNLS decoder) { }

	// RVA: 0x8C0E5B0 Offset: 0x8C0E5B0 VA: 0x8C0E5B0 Slot: 29
	internal override int GetChars(byte* bytes, int byteCount, char* chars, int charCount, DecoderNLS decoder) { }

	// RVA: 0x8C0EA6C Offset: 0x8C0EA6C VA: 0x8C0EA6C Slot: 34
	public override int GetMaxByteCount(int charCount) { }

	// RVA: 0x8C0EB88 Offset: 0x8C0EB88 VA: 0x8C0EB88 Slot: 35
	public override int GetMaxCharCount(int byteCount) { }

	// RVA: 0x8C0ECA4 Offset: 0x8C0ECA4 VA: 0x8C0ECA4 Slot: 32
	public override Decoder GetDecoder() { }

	// RVA: 0x8C0EDC4 Offset: 0x8C0EDC4 VA: 0x8C0EDC4 Slot: 33
	public override Encoder GetEncoder() { }

	// RVA: 0x8C0EEE4 Offset: 0x8C0EEE4 VA: 0x8C0EEE4
	private static void .cctor() { }
}

// Dll : mscorlib.dll
// Namespace: 
internal sealed class ASCIIEncodingSealed : ASCIIEncoding // TypeDefIndex: 40397
{

	// Methods

	// RVA: 0x8C0EF9C Offset: 0x8C0EF9C VA: 0x8C0EF9C
	public void .ctor() { }
}
