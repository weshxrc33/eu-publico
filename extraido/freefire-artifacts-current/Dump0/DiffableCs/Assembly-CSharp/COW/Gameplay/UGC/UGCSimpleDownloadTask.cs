// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCSimpleDownloadTask // TypeDefIndex: 33038
{

	// Fields
	public string Url; // 0x10
	public string ShareCode; // 0x18
	public long WorkshopUpdateTime; // 0x20
	public bool WorkshopVersionValid; // 0x28
	public UGCResInfo ResInfo; // 0x30
	public List<UGCResInfo> ResInfos; // 0x38
	public bool IsDownloadInGame; // 0x40
	public UGCOptionalResConfigData.EUGCOptionalResDownloadType DownloadNecessaryResType; // 0x44
	public HashSet<ResourceID> AdditionalOptionalResIds; // 0x48
	public List<ResourceID> OptionalResIds; // 0x50
	public List<string> CustomResNames; // 0x58
	public List<ResVersionInfo.FileInfo> ResFileInfos; // 0x60
	public List<ResVersionInfo.FileInfo> MainResFileInfos; // 0x68
	public List<ResVersionInfo.FileInfo> DLCResFileInfos; // 0x70
	public List<ResVersionInfo.FileInfo> CustomResFileInfos; // 0x78
	public uint MapConfigID; // 0x80
	public EUGCMatchMode MatchMode; // 0x84
	public bool IsCustomTag; // 0x88
	public uint TagTypeId; // 0x8C
	public string WorkshopCode; // 0x90
	public bool NeedLog; // 0x98
	public string Purpose; // 0xA0

	// Methods

	// RVA: 0x5814BBC Offset: 0x5814BBC VA: 0x5814BBC
	public void .ctor(bool isDownloadInGame, UGCOptionalResConfigData.EUGCOptionalResDownloadType downloadNecessaryResType, string purpose = "") { }

	// RVA: 0x5814C50 Offset: 0x5814C50 VA: 0x5814C50
	public bool IsEmpty() { }
}
