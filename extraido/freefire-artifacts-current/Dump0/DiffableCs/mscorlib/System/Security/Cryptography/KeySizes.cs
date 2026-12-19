// Dll : mscorlib.dll
// Namespace: System.Security.Cryptography
[ComVisible(true)]
public sealed class KeySizes // TypeDefIndex: 40485
{

	// Fields
	private int m_minSize; // 0x10
	private int m_maxSize; // 0x14
	private int m_skipSize; // 0x18

	// Properties
	public int MinSize { get; }
	public int MaxSize { get; }
	public int SkipSize { get; }

	// Methods

	// RVA: 0x89D6CF8 Offset: 0x89D6CF8 VA: 0x89D6CF8
	public int get_MinSize() { }

	// RVA: 0x89D6D00 Offset: 0x89D6D00 VA: 0x89D6D00
	public int get_MaxSize() { }

	// RVA: 0x89D6D08 Offset: 0x89D6D08 VA: 0x89D6D08
	public int get_SkipSize() { }

	// RVA: 0x89D6A3C Offset: 0x89D6A3C VA: 0x89D6A3C
	public void .ctor(int minSize, int maxSize, int skipSize) { }

	// RVA: 0x89D6D10 Offset: 0x89D6D10 VA: 0x89D6D10
	internal bool IsLegal(int keySize) { }

	// RVA: 0x89D6D54 Offset: 0x89D6D54 VA: 0x89D6D54
	internal static bool IsLegalKeySize(KeySizes[] legalKeys, int size) { }
}
