// Dll : Assembly-CSharp.dll
// Namespace: COW
public class RecordDownloadGameDataInfo // TypeDefIndex: 27006
{

	// Fields
	private readonly string[] m_WorkshopCodes; // 0x10
	[CompilerGenerated]
	private int <Result>k__BackingField; // 0x18
	[CompilerGenerated]
	private uint <DownloadTime>k__BackingField; // 0x1C
	private ulong[] m_StartDownloadTimes; // 0x20
	private int[] m_DownloadSizes; // 0x28
	private ulong[] m_FinishDownloadTimes; // 0x30

	// Properties
	public int Result { get; set; }
	public uint DownloadTime { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x4CD08F4 Offset: 0x4CD08F4 VA: 0x4CD08F4
	public int get_Result() { }

	[CompilerGenerated]
	// RVA: 0x4CD08FC Offset: 0x4CD08FC VA: 0x4CD08FC
	private void set_Result(int value) { }

	[CompilerGenerated]
	// RVA: 0x4CD0904 Offset: 0x4CD0904 VA: 0x4CD0904
	public uint get_DownloadTime() { }

	[CompilerGenerated]
	// RVA: 0x4CD090C Offset: 0x4CD090C VA: 0x4CD090C
	private void set_DownloadTime(uint value) { }

	// RVA: 0x4CD0914 Offset: 0x4CD0914 VA: 0x4CD0914
	public void .ctor(string[] workshopCodes) { }

	// RVA: 0x4CD0A70 Offset: 0x4CD0A70 VA: 0x4CD0A70
	public bool IsSame(string[] workshopCodes) { }

	// RVA: 0x4CD0BB4 Offset: 0x4CD0BB4 VA: 0x4CD0BB4
	public void Reset() { }

	// RVA: 0x4CD0CDC Offset: 0x4CD0CDC VA: 0x4CD0CDC
	public void StartDownload(string workshopCode) { }

	[IDTag(2)]
	// RVA: 0x4CD0E6C Offset: 0x4CD0E6C VA: 0x4CD0E6C
	public void FinishDownload(string workshopCode, byte[] dataBytes) { }

	[IDTag(1)]
	// RVA: 0x4CD131C Offset: 0x4CD131C VA: 0x4CD131C
	public void FinishDownload(string workshopCode, string localPath) { }

	[IDTag(0)]
	// RVA: 0x4CD0F08 Offset: 0x4CD0F08 VA: 0x4CD0F08
	public void FinishDownload(string workshopCode, bool downloadSucceed, int downloadSize) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass15_0 // TypeDefIndex: 27004
{

	// Fields
	public string workshopCode; // 0x10

	// Methods

	// RVA: 0x4CD0E64 Offset: 0x4CD0E64 VA: 0x4CD0E64
	public void .ctor() { }

	// RVA: 0x4CD15A0 Offset: 0x4CD15A0 VA: 0x4CD15A0
	internal bool <StartDownload>b__0(string x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass18_0 // TypeDefIndex: 27005
{

	// Fields
	public string workshopCode; // 0x10

	// Methods

	// RVA: 0x4CD1598 Offset: 0x4CD1598 VA: 0x4CD1598
	public void .ctor() { }

	// RVA: 0x4CD15B4 Offset: 0x4CD15B4 VA: 0x4CD15B4
	internal bool <FinishDownload>b__0(string x) { }
}
