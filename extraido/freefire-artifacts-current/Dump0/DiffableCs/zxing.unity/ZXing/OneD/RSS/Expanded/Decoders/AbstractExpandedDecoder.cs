// Dll : zxing.unity.dll
// Namespace: ZXing.OneD.RSS.Expanded.Decoders
public abstract class AbstractExpandedDecoder // TypeDefIndex: 43005
{

	// Fields
	private readonly BitArray information; // 0x10
	private readonly GeneralAppIdDecoder generalDecoder; // 0x18

	// Methods

	// RVA: 0x8EB55E0 Offset: 0x8EB55E0 VA: 0x8EB55E0
	internal void .ctor(BitArray information) { }

	// RVA: 0x8EB573C Offset: 0x8EB573C VA: 0x8EB573C
	protected BitArray getInformation() { }

	// RVA: 0x8EB5744 Offset: 0x8EB5744 VA: 0x8EB5744
	internal GeneralAppIdDecoder getGeneralDecoder() { }

	//  Slot: 4
	public abstract string parseInformation();

	// RVA: 0x8EB574C Offset: 0x8EB574C VA: 0x8EB574C
	public static AbstractExpandedDecoder createDecoder(BitArray information) { }
}
