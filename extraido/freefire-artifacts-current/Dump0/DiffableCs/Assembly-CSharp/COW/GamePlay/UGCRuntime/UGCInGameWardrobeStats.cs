// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public sealed class UGCInGameWardrobeStats // TypeDefIndex: 38454
{

	// Fields
	private const string STATS_ENTITY_ID = "WST";
	private int m_OpenSuccessCount; // 0x10
	private int m_ResourceDownloadStartCount; // 0x14
	private int m_ResourceDownloadSuccessCount; // 0x18
	private int m_ResourceDownloadFailCount; // 0x1C
	private int m_OutfitEquipSuccessCount; // 0x20

	// Methods

	// RVA: 0x6FED808 Offset: 0x6FED808 VA: 0x6FED808
	public void RecordOpenSuccess() { }

	// RVA: 0x6FEDDAC Offset: 0x6FEDDAC VA: 0x6FEDDAC
	public void RecordResourceDownloadStart() { }

	// RVA: 0x6FEDE7C Offset: 0x6FEDE7C VA: 0x6FEDE7C
	public void RecordResourceDownloadSuccess(int count) { }

	// RVA: 0x6FEDF7C Offset: 0x6FEDF7C VA: 0x6FEDF7C
	public void RecordResourceDownloadFail(int count) { }

	// RVA: 0x6FEE07C Offset: 0x6FEE07C VA: 0x6FEE07C
	public void RecordOutfitEquipSuccess() { }

	// RVA: 0x6FEC78C Offset: 0x6FEC78C VA: 0x6FEC78C
	public void Reset() { }

	// RVA: 0x6FED8D8 Offset: 0x6FED8D8 VA: 0x6FED8D8
	private static bool Increase(ref int value, int count) { }

	// RVA: 0x6FED97C Offset: 0x6FED97C VA: 0x6FED97C
	private void SendSnapshot() { }

	// RVA: 0x6FEE14C Offset: 0x6FEE14C VA: 0x6FEE14C
	private static FGKOEGNKFBE CreateIntParam(int value) { }

	// RVA: 0x6FECFCC Offset: 0x6FECFCC VA: 0x6FECFCC
	public void .ctor() { }
}
