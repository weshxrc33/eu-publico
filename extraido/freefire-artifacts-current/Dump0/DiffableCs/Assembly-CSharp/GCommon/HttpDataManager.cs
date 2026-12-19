// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class HttpDataManager : SingletonModule<HttpDataManager> // TypeDefIndex: 38591
{

	// Fields
	private CSVAsyncDataMap<uint, HttpChannelData> m_DictHttpChannelData; // 0x18
	private CSVAsyncDataMap<uint, HttpSequenceData> m_DictHttpSequenceData; // 0x20

	// Methods

	// RVA: 0x70E058C Offset: 0x70E058C VA: 0x70E058C Slot: 7
	protected override void OnInit() { }

	// RVA: 0x70E0590 Offset: 0x70E0590 VA: 0x70E0590 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x70E0610 Offset: 0x70E0610 VA: 0x70E0610
	public void LoadCSV(ResourceID httpChannel, ResourceID httpSequence) { }

	// RVA: 0x70E0704 Offset: 0x70E0704 VA: 0x70E0704
	public HttpChannelData GetChannelData(string cmd) { }

	// RVA: 0x70E08D4 Offset: 0x70E08D4 VA: 0x70E08D4
	public HttpSequenceData GetSequenceData(string controllerType) { }

	// RVA: 0x70E0AA4 Offset: 0x70E0AA4 VA: 0x70E0AA4
	public void .ctor() { }
}
