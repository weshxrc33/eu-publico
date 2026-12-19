// Dll : zxing.unity.dll
// Namespace: ZXing.OneD
public sealed class UPCAReader : UPCEANReader // TypeDefIndex: 42986
{

	// Fields
	private readonly UPCEANReader ean13Reader; // 0x28

	// Properties
	internal override BarcodeFormat BarcodeFormat { get; }

	// Methods

	// RVA: 0x8EA8CC8 Offset: 0x8EA8CC8 VA: 0x8EA8CC8 Slot: 10
	public override Result decodeRow(int rowNumber, BitArray row, int[] startGuardRange, IDictionary<DecodeHintType, object> hints) { }

	// RVA: 0x8EA8E18 Offset: 0x8EA8E18 VA: 0x8EA8E18 Slot: 9
	public override Result decodeRow(int rowNumber, BitArray row, IDictionary<DecodeHintType, object> hints) { }

	// RVA: 0x8EA8E74 Offset: 0x8EA8E74 VA: 0x8EA8E74 Slot: 6
	public override Result decode(BinaryBitmap image, IDictionary<DecodeHintType, object> hints) { }

	// RVA: 0x8EA8EC8 Offset: 0x8EA8EC8 VA: 0x8EA8EC8 Slot: 13
	internal override BarcodeFormat get_BarcodeFormat() { }

	// RVA: 0x8EA8ED0 Offset: 0x8EA8ED0 VA: 0x8EA8ED0 Slot: 14
	protected internal override int decodeMiddle(BitArray row, int[] startRange, StringBuilder resultString) { }

	// RVA: 0x8EA8D34 Offset: 0x8EA8D34 VA: 0x8EA8D34
	private static Result maybeReturnResult(Result result) { }

	// RVA: 0x8EA4834 Offset: 0x8EA4834 VA: 0x8EA4834
	public void .ctor() { }
}
