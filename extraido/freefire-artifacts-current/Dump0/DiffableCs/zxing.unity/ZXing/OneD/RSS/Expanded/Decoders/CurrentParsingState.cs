// Dll : zxing.unity.dll
// Namespace: ZXing.OneD.RSS.Expanded.Decoders
internal sealed class CurrentParsingState // TypeDefIndex: 43018
{

	// Fields
	private int position; // 0x10
	private CurrentParsingState.State encoding; // 0x14

	// Methods

	// RVA: 0x8EB8340 Offset: 0x8EB8340 VA: 0x8EB8340
	internal void .ctor() { }

	// RVA: 0x8EB8368 Offset: 0x8EB8368 VA: 0x8EB8368
	internal int getPosition() { }

	// RVA: 0x8EB8370 Offset: 0x8EB8370 VA: 0x8EB8370
	internal void setPosition(int position) { }

	// RVA: 0x8EB8378 Offset: 0x8EB8378 VA: 0x8EB8378
	internal void incrementPosition(int delta) { }

	// RVA: 0x8EB8388 Offset: 0x8EB8388 VA: 0x8EB8388
	internal bool isAlpha() { }

	// RVA: 0x8EB8398 Offset: 0x8EB8398 VA: 0x8EB8398
	internal bool isIsoIec646() { }

	// RVA: 0x8EB83A8 Offset: 0x8EB83A8 VA: 0x8EB83A8
	internal void setNumeric() { }

	// RVA: 0x8EB83B0 Offset: 0x8EB83B0 VA: 0x8EB83B0
	internal void setAlpha() { }

	// RVA: 0x8EB83BC Offset: 0x8EB83BC VA: 0x8EB83BC
	internal void setIsoIec646() { }
}

// Dll : zxing.unity.dll
// Namespace: 
private enum State // TypeDefIndex: 43017
{

	// Fields
	public int value__; // 0x0
	public const CurrentParsingState.State NUMERIC = 0;
	public const CurrentParsingState.State ALPHA = 1;
	public const CurrentParsingState.State ISO_IEC_646 = 2;
}
