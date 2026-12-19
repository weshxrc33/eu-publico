// Dll : zxing.unity.dll
// Namespace: ZXing.QrCode.Internal
internal sealed class DataBlock // TypeDefIndex: 42895
{

	// Fields
	private readonly int numDataCodewords; // 0x10
	private readonly byte[] codewords; // 0x18

	// Properties
	internal int NumDataCodewords { get; }
	internal byte[] Codewords { get; }

	// Methods

	// RVA: 0x8E57784 Offset: 0x8E57784 VA: 0x8E57784
	private void .ctor(int numDataCodewords, byte[] codewords) { }

	// RVA: 0x8E577C8 Offset: 0x8E577C8 VA: 0x8E577C8
	internal static DataBlock[] getDataBlocks(byte[] rawCodewords, Version version, ErrorCorrectionLevel ecLevel) { }

	// RVA: 0x8E57D10 Offset: 0x8E57D10 VA: 0x8E57D10
	internal int get_NumDataCodewords() { }

	// RVA: 0x8E57D18 Offset: 0x8E57D18 VA: 0x8E57D18
	internal byte[] get_Codewords() { }
}
