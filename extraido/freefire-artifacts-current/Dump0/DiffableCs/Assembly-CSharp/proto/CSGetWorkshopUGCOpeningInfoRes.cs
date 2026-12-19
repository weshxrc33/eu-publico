// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetWorkshopUGCOpeningInfoRes // TypeDefIndex: 8898
{

	// Fields
	[ProtoMember(1)]
	public List<WorkshopUGCOpeningInfoDesc> ugc_opening_infos; // 0x10
	[ProtoMember(2)]
	public List<ResourceDownloadInfo> resource_download_infos; // 0x18
	[ProtoMember(3)]
	public List<WorkshopBasicInfoWithExtra> workshop_infos; // 0x20

	// Methods

	// RVA: 0x3CA47DC Offset: 0x3CA47DC VA: 0x3CA47DC
	public void .ctor() { }
}
