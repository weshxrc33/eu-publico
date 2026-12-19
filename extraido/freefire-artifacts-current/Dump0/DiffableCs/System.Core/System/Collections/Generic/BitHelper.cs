// Dll : System.Core.dll
// Namespace: System.Collections.Generic
internal sealed class BitHelper // TypeDefIndex: 43897
{

	// Fields
	private readonly int _length; // 0x10
	private readonly int* _arrayPtr; // 0x18
	private readonly int[] _array; // 0x20
	private readonly bool _useStackAlloc; // 0x28

	// Methods

	// RVA: 0x8C6EEA0 Offset: 0x8C6EEA0 VA: 0x8C6EEA0
	internal void .ctor(int* bitArrayPtr, int length) { }

	// RVA: 0x8C6EEE4 Offset: 0x8C6EEE4 VA: 0x8C6EEE4
	internal void .ctor(int[] bitArray, int length) { }

	// RVA: 0x8C6EF2C Offset: 0x8C6EF2C VA: 0x8C6EF2C
	internal void MarkBit(int bitPosition) { }

	// RVA: 0x8C6EFB0 Offset: 0x8C6EFB0 VA: 0x8C6EFB0
	internal bool IsMarked(int bitPosition) { }

	// RVA: 0x8C6F03C Offset: 0x8C6F03C VA: 0x8C6F03C
	internal static int ToIntArrayLength(int n) { }
}
