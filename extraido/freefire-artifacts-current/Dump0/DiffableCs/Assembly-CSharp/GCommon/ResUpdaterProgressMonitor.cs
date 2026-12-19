// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class ResUpdaterProgressMonitor // TypeDefIndex: 39213
{

	// Fields
	private long m_TotalSizeInByte; // 0x10
	private long m_TotalLoadedSizeInByte; // 0x18
	private long m_TotalLoadingSizeInByte; // 0x20

	// Properties
	public long TotalSizeInByte { get; }
	public long TotalLoadedSizeInByte { get; }

	// Methods

	// RVA: 0x7288158 Offset: 0x7288158 VA: 0x7288158
	public long get_TotalSizeInByte() { }

	// RVA: 0x7288160 Offset: 0x7288160 VA: 0x7288160
	public long get_TotalLoadedSizeInByte() { }

	// RVA: 0x728816C Offset: 0x728816C VA: 0x728816C
	public void Clear() { }

	// RVA: 0x7288178 Offset: 0x7288178 VA: 0x7288178
	public void AddLoaderInfo(long fileSize) { }

	// RVA: 0x7288188 Offset: 0x7288188 VA: 0x7288188
	public void OnLoadInProgress(long loadedSize) { }

	// RVA: 0x7288190 Offset: 0x7288190 VA: 0x7288190
	public void OnLoadFinished(long loadedSize) { }

	// RVA: 0x72881A0 Offset: 0x72881A0 VA: 0x72881A0
	public void .ctor() { }
}
