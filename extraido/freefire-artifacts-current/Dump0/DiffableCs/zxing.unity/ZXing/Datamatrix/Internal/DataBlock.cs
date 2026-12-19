// Dll : zxing.unity.dll
// Namespace: ZXing.Datamatrix.Internal
internal sealed class DataBlock // TypeDefIndex: 43053
{

	// Fields
	private readonly int numDataCodewords; // 0x10
	private readonly byte[] codewords; // 0x18

	// Properties
	internal int NumDataCodewords { get; }
	internal byte[] Codewords { get; }

	// Methods

	// RVA: 0x8ED592C Offset: 0x8ED592C VA: 0x8ED592C
	private void .ctor(int numDataCodewords, byte[] codewords) { }

	// RVA: 0x8ED5970 Offset: 0x8ED5970 VA: 0x8ED5970
	internal static DataBlock[] getDataBlocks(byte[] rawCodewords, Version version) { }

	// RVA: 0x8ED5EB0 Offset: 0x8ED5EB0 VA: 0x8ED5EB0
	internal int get_NumDataCodewords() { }

	// RVA: 0x8ED5EB8 Offset: 0x8ED5EB8 VA: 0x8ED5EB8
	internal byte[] get_Codewords() { }
}
