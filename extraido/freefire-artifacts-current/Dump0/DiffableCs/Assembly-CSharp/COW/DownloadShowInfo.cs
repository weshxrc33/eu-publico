// Dll : Assembly-CSharp.dll
// Namespace: COW
public class DownloadShowInfo // TypeDefIndex: 22816
{

	// Fields
	public DownloadShowStyle style; // 0x10
	public Action onClickCommon; // 0x18
	public List<ResourceID> downloadlist; // 0x20
	public List<string> UGCCustomResDownloadList; // 0x28
	public UGCSimpleDownloadTask UGCDownloadTask; // 0x30
	public bool onlyShowIcon; // 0x38
	public bool NotShowDownloadTxt; // 0x39
	public bool DoNotCheck; // 0x3A
	public int DelayShow; // 0x3C
	public bool EnableDragScroll; // 0x40
	public bool BigEventTemplate; // 0x41
	public bool ChangeIcon; // 0x42
	public uint MapConfigID; // 0x44
	public string CustomStyle1PreDownloadTxt; // 0x48
	public string DownloadingTxt; // 0x50
	public ResDownloadType ResType; // 0x58
	public UIModelOptionalDownload.EOptionalLobbyResType LobbyResType; // 0x5C
	public uint ResAbId; // 0x60
	public bool IsInGame; // 0x64
	public uint OptionalDownloadResDefID; // 0x68

	// Methods

	// RVA: 0x3C7F43C Offset: 0x3C7F43C VA: 0x3C7F43C
	public void .ctor() { }

	// RVA: 0x3C7F4A8 Offset: 0x3C7F4A8 VA: 0x3C7F4A8
	public void .ctor(DownloadShowStyle style, Action onClickCommon, List<ResourceID> downloadlist, bool onlyShowIcon = false, bool changeIcon = false, string downloadingTxt = "", bool enableDragScroll = false, bool inGame = false) { }

	// RVA: 0x3C7F5A4 Offset: 0x3C7F5A4 VA: 0x3C7F5A4
	public void .ctor(DownloadShowStyle style, ResDownloadType resType, UIModelOptionalDownload.EOptionalLobbyResType lobbyResType = 0, uint resAbId = 0, bool onlyShowIcon = false, bool doNotCheck = false, int delayShow = 0, Action onClickCommon, bool enableDragScroll = false, bool isTemplateBigEvent = false, bool changeIcon = false, uint mapConfigId = 0) { }

	// RVA: 0x3C7F6BC Offset: 0x3C7F6BC VA: 0x3C7F6BC
	public void .ctor(DownloadShowStyle style, Action onClickCommon, UGCSimpleDownloadTask downloadTask, bool onlyShowIcon = false, bool changeIcon = false, string downloadingTxt = "", bool enableDragScroll = false, bool inGame = false) { }
}
