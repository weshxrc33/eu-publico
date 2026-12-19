// Dll : zxing.unity.dll
// Namespace: ZXing.QrCode.Internal
internal sealed class BitMatrixParser // TypeDefIndex: 42894
{

	// Fields
	private readonly BitMatrix bitMatrix; // 0x10
	private Version parsedVersion; // 0x18
	private FormatInformation parsedFormatInfo; // 0x20
	private bool mirrored; // 0x28

	// Methods

	// RVA: 0x8E55CCC Offset: 0x8E55CCC VA: 0x8E55CCC
	internal static BitMatrixParser createBitMatrixParser(BitMatrix bitMatrix) { }

	// RVA: 0x8E55D64 Offset: 0x8E55D64 VA: 0x8E55D64
	private void .ctor(BitMatrix bitMatrix) { }

	// RVA: 0x8E55D98 Offset: 0x8E55D98 VA: 0x8E55D98
	internal FormatInformation readFormatInformation() { }

	// RVA: 0x8E566E0 Offset: 0x8E566E0 VA: 0x8E566E0
	internal Version readVersion() { }

	// RVA: 0x8E565C4 Offset: 0x8E565C4 VA: 0x8E565C4
	private int copyBit(int i, int j, int versionBits) { }

	// RVA: 0x8E56E50 Offset: 0x8E56E50 VA: 0x8E56E50
	internal byte[] readCodewords() { }

	// RVA: 0x8E575C8 Offset: 0x8E575C8 VA: 0x8E575C8
	internal void remask() { }

	// RVA: 0x8E5765C Offset: 0x8E5765C VA: 0x8E5765C
	internal void setMirror(bool mirror) { }

	// RVA: 0x8E5769C Offset: 0x8E5769C VA: 0x8E5769C
	internal void mirror() { }
}
