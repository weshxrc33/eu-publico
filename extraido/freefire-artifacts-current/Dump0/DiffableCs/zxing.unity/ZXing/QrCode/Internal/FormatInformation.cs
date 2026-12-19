// Dll : zxing.unity.dll
// Namespace: ZXing.QrCode.Internal
internal sealed class FormatInformation // TypeDefIndex: 42901
{

	// Fields
	private static readonly int[][] FORMAT_INFO_DECODE_LOOKUP; // 0x0
	private static readonly int[] BITS_SET_IN_HALF_BYTE; // 0x8
	private readonly ErrorCorrectionLevel errorCorrectionLevel; // 0x10
	private readonly byte dataMask; // 0x18

	// Properties
	internal ErrorCorrectionLevel ErrorCorrectionLevel { get; }
	internal byte DataMask { get; }

	// Methods

	// RVA: 0x8E5A39C Offset: 0x8E5A39C VA: 0x8E5A39C
	private void .ctor(int formatInfo) { }

	// RVA: 0x8E5A428 Offset: 0x8E5A428 VA: 0x8E5A428
	internal static int numBitsDiffering(int a, int b) { }

	// RVA: 0x8E56628 Offset: 0x8E56628 VA: 0x8E56628
	internal static FormatInformation decodeFormatInformation(int maskedFormatInfo1, int maskedFormatInfo2) { }

	// RVA: 0x8E5A560 Offset: 0x8E5A560 VA: 0x8E5A560
	private static FormatInformation doDecodeFormatInformation(int maskedFormatInfo1, int maskedFormatInfo2) { }

	// RVA: 0x8E5A894 Offset: 0x8E5A894 VA: 0x8E5A894
	internal ErrorCorrectionLevel get_ErrorCorrectionLevel() { }

	// RVA: 0x8E5A89C Offset: 0x8E5A89C VA: 0x8E5A89C
	internal byte get_DataMask() { }

	// RVA: 0x8E5A8A4 Offset: 0x8E5A8A4 VA: 0x8E5A8A4 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8E5A8C8 Offset: 0x8E5A8C8 VA: 0x8E5A8C8 Slot: 0
	public override bool Equals(object o) { }

	// RVA: 0x8E5A960 Offset: 0x8E5A960 VA: 0x8E5A960
	private static void .cctor() { }
}
