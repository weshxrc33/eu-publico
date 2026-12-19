// Dll : Assembly-CSharp.dll
// Namespace: COW
public class TaskDownloadInfo // TypeDefIndex: 26693
{

	// Fields
	public uint OptionalReDefId; // 0x10
	public uint TaskId; // 0x14
	public ETaskDownloadType TaskDownloadType; // 0x18
	public EDownloadContextState ShowState; // 0x1C
	private bool m_IsShow; // 0x20
	public List<uint> resTypeList; // 0x28
	protected List<ResVersionInfo.FileInfo> m_PackFileInfoList; // 0x30
	public bool CotainRecommend; // 0x38
	public bool isRecommend; // 0x39
	public float DownloadedSize; // 0x3C
	public long TotalSize; // 0x40
	public float TotalZipSize; // 0x48
	public uint CategoryType; // 0x4C
	public bool HideAfterDownload; // 0x50
	public bool HideInLogin; // 0x51
	public bool CanDownload; // 0x52
	public bool ForceDownload; // 0x53
	public EDownloadContextMode DownloadStateMode; // 0x54
	public bool NeedAddToPendingAfterDownloadSingle; // 0x58
	protected UIModelOptionalDownload m_Model; // 0x60
	public List<ResVersionInfo.FileInfo> Cur_DownloadingSingelFileInfos; // 0x68
	public bool IsAutoDownload; // 0x70
	public bool NotAutoDownloadOldResource; // 0x71
	public uint HotSort; // 0x74
	public int DownloadSort; // 0x78
	public float DeletedDownloadedSize; // 0x7C
	public List<string> RefWorkshopMaps; // 0x80
	protected HashSet<ResVersionInfo.FileInfo> m_WorkshopMapFileInfos; // 0x88
	protected HashSet<uint> m_WorkshopMapResTypes; // 0x90
	protected Dictionary<ResUpdateDownloadContext, bool> m_WorkshopMapDownloadContexts; // 0x98
	protected Dictionary<ResUpdateDownloadContext, HashSet<ResVersionInfo.FileInfo>> m_WorkshopMapDownloadContextTagFileMaps; // 0xA0
	public EDownloadContextMode LastDownloadStateMode; // 0xA8
	public List<ResVersionInfo.FileInfo> NeedPauseDownloadingFileInfos; // 0xB0
	public bool IsNeedRestartDownload; // 0xB8
	public DownloadInfoSourceForm DownloadFrom; // 0xC0

	// Properties
	public bool IsShow { get; set; }
	public List<ResVersionInfo.FileInfo> PackFileInfoList { get; }

	// Methods

	// RVA: 0x4B83308 Offset: 0x4B83308 VA: 0x4B83308
	public bool get_IsShow() { }

	// RVA: 0x4B83380 Offset: 0x4B83380 VA: 0x4B83380
	public void set_IsShow(bool value) { }

	// RVA: 0x4B833E0 Offset: 0x4B833E0 VA: 0x4B833E0
	public List<ResVersionInfo.FileInfo> get_PackFileInfoList() { }

	// RVA: 0x4B83438 Offset: 0x4B83438 VA: 0x4B83438 Slot: 4
	public virtual void InitData(bool excludeDeleting = false, uint taskDownloadType = 2) { }

	// RVA: 0x4B83A70 Offset: 0x4B83A70 VA: 0x4B83A70 Slot: 5
	public virtual float GetDownloadedSize() { }

	// RVA: 0x4B83B08 Offset: 0x4B83B08 VA: 0x4B83B08
	public bool DownloadSingleFileFinished() { }

	// RVA: 0x4B83CDC Offset: 0x4B83CDC VA: 0x4B83CDC
	public bool DownloadFileFinished() { }

	// RVA: 0x4B83EAC Offset: 0x4B83EAC VA: 0x4B83EAC Slot: 6
	public virtual bool IsDownloadAll() { }

	// RVA: 0x4B83F04 Offset: 0x4B83F04 VA: 0x4B83F04
	public void InitDownloadForm(bool isMannual, EoptionalTagDownloadTypeEntry downloadEntry) { }

	// RVA: 0x4B83FDC Offset: 0x4B83FDC VA: 0x4B83FDC Slot: 7
	public virtual float GetDownloadProcess() { }

	// RVA: 0x4B840B4 Offset: 0x4B840B4 VA: 0x4B840B4
	public float GetDownloadedDeleteProcress() { }

	[IDTag(1)]
	// RVA: 0x4B8412C Offset: 0x4B8412C VA: 0x4B8412C
	public void AddCurDownloadingFileInfos(ResVersionInfo.FileInfo[] fileinfos) { }

	[IDTag(0)]
	// RVA: 0x4B842C8 Offset: 0x4B842C8 VA: 0x4B842C8
	public void AddCurDownloadingFileInfos(List<ResVersionInfo.FileInfo> fileinfos) { }

	// RVA: 0x4B84584 Offset: 0x4B84584 VA: 0x4B84584
	public void ClearCurDownloadingFileInfos() { }

	// RVA: 0x4B8463C Offset: 0x4B8463C VA: 0x4B8463C
	public void AddFileInfoRange(List<ResVersionInfo.FileInfo> file_InfoList) { }

	// RVA: 0x4B8491C Offset: 0x4B8491C VA: 0x4B8491C
	public void AddDownloadType(ResDownloadType resDownloadType, bool isWorkshopMapFile) { }

	// RVA: 0x4B84AD8 Offset: 0x4B84AD8 VA: 0x4B84AD8
	public void SetPackFileInfoContent(List<ResVersionInfo.FileInfo> fileInfoList) { }

	// RVA: 0x4B84B88 Offset: 0x4B84B88 VA: 0x4B84B88
	public float GetStillNeedDownloadSize() { }

	// RVA: 0x4B84D78 Offset: 0x4B84D78 VA: 0x4B84D78
	public void RecordDownloadedSizeForDelete() { }

	// RVA: 0x4B84DE8 Offset: 0x4B84DE8 VA: 0x4B84DE8
	public float NewGetStillNeedDownloadSize() { }

	// RVA: 0x4B84E9C Offset: 0x4B84E9C VA: 0x4B84E9C
	public void .ctor() { }
}
