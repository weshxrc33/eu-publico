// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCDownloadInfo // TypeDefIndex: 33037
{

	// Fields
	private static uint IdCounter; // 0x0
	[CompilerGenerated]
	private uint <Id>k__BackingField; // 0x10
	public Action<int> Callback; // 0x18
	public List<UGCDownloadResourceInfo> DownloadResourceInfos; // 0x20

	// Properties
	public uint Id { get; set; }

	// Methods

	// RVA: 0x58143A0 Offset: 0x58143A0 VA: 0x58143A0
	private static uint GetNewId() { }

	[CompilerGenerated]
	// RVA: 0x58144D4 Offset: 0x58144D4 VA: 0x58144D4
	public uint get_Id() { }

	[CompilerGenerated]
	// RVA: 0x58144DC Offset: 0x58144DC VA: 0x58144DC
	private void set_Id(uint value) { }

	// RVA: 0x58144E4 Offset: 0x58144E4 VA: 0x58144E4
	public void .ctor() { }

	// RVA: 0x58145A8 Offset: 0x58145A8 VA: 0x58145A8
	public void Clear() { }

	// RVA: 0x5814668 Offset: 0x5814668 VA: 0x5814668
	public List<UGCDownloadResourceInfo> CollectRepeatedResourceInfos(UGCDownloadResourceInfo downloadResourceInfo) { }

	// RVA: 0x581494C Offset: 0x581494C VA: 0x581494C
	public UGCDownloadResourceInfo CheckDownloadingByOther(UGCDownloadResourceInfo downloadResourceInfo) { }

	// RVA: 0x5814B6C Offset: 0x5814B6C VA: 0x5814B6C
	private static void .cctor() { }
}
