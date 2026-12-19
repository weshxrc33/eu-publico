// Dll : zxing.unity.dll
// Namespace: ZXing.QrCode.Internal
internal static class DecodedBitStreamParser // TypeDefIndex: 42898
{

	// Fields
	private static readonly char[] ALPHANUMERIC_CHARS; // 0x0

	// Methods

	// RVA: 0x8E58258 Offset: 0x8E58258 VA: 0x8E58258
	internal static DecoderResult decode(byte[] bytes, Version version, ErrorCorrectionLevel ecLevel, IDictionary<DecodeHintType, object> hints) { }

	// RVA: 0x8E58E04 Offset: 0x8E58E04 VA: 0x8E58E04
	private static bool decodeHanziSegment(BitSource bits, StringBuilder result, int count) { }

	// RVA: 0x8E59844 Offset: 0x8E59844 VA: 0x8E59844
	private static bool decodeKanjiSegment(BitSource bits, StringBuilder result, int count) { }

	// RVA: 0x8E595A0 Offset: 0x8E595A0 VA: 0x8E595A0
	private static bool decodeByteSegment(BitSource bits, StringBuilder result, int count, CharacterSetECI currentCharacterSetECI, IList<byte[]> byteSegments, IDictionary<DecodeHintType, object> hints) { }

	// RVA: 0x8E59A60 Offset: 0x8E59A60 VA: 0x8E59A60
	private static char toAlphaNumericChar(int value) { }

	// RVA: 0x8E59300 Offset: 0x8E59300 VA: 0x8E59300
	private static bool decodeAlphanumericSegment(BitSource bits, StringBuilder result, int count, bool fc1InEffect) { }

	// RVA: 0x8E5901C Offset: 0x8E5901C VA: 0x8E5901C
	private static bool decodeNumericSegment(BitSource bits, StringBuilder result, int count) { }

	// RVA: 0x8E58C50 Offset: 0x8E58C50 VA: 0x8E58C50
	private static int parseECIValue(BitSource bits) { }

	// RVA: 0x8E59B5C Offset: 0x8E59B5C VA: 0x8E59B5C
	private static void .cctor() { }
}
