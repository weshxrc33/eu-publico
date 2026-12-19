// Dll : Assembly-CSharp.dll
// Namespace: COW
public sealed class UiShowDownloadPopupwindowContext : IEventContext // TypeDefIndex: 12308
{

	// Fields
	public static readonly UiShowDownloadPopupwindowContext Empty; // 0x0
	public readonly List<ResourceID> ResIds; // 0x10
	public readonly bool HasResIds; // 0x18
	public readonly string RefName; // 0x20
	public readonly bool HasRefName; // 0x28
	public readonly Vector3 Pos; // 0x2C
	public readonly bool HasPos; // 0x38
	public readonly string DownloadAllResString; // 0x40
	public readonly bool HasDownloadAllResString; // 0x48
	public readonly UGCSimpleDownloadTask DownloadTask; // 0x50
	public readonly bool HasDownloadTask; // 0x58
	public readonly bool Auto; // 0x59
	public readonly bool HasAuto; // 0x5A

	// Methods

	// RVA: 0x534EFB4 Offset: 0x534EFB4 VA: 0x534EFB4
	public void .ctor() { }

	// RVA: 0x534F138 Offset: 0x534F138 VA: 0x534F138
	public void .ctor(List<ResourceID> resIds) { }

	// RVA: 0x534F1C0 Offset: 0x534F1C0 VA: 0x534F1C0
	public void .ctor(List<ResourceID> resIds, string refName) { }

	// RVA: 0x534F254 Offset: 0x534F254 VA: 0x534F254
	public void .ctor(List<ResourceID> resIds, string refName, Vector3 pos) { }

	// RVA: 0x534F308 Offset: 0x534F308 VA: 0x534F308
	public void .ctor(List<ResourceID> resIds, string refName, Vector3 pos, string downloadAllResString) { }

	// RVA: 0x534F3C0 Offset: 0x534F3C0 VA: 0x534F3C0
	public void .ctor(List<ResourceID> resIds, string refName, Vector3 pos, string downloadAllResString, UGCSimpleDownloadTask downloadTask) { }

	// RVA: 0x534F484 Offset: 0x534F484 VA: 0x534F484
	public void .ctor(List<ResourceID> resIds, string refName, Vector3 pos, string downloadAllResString, UGCSimpleDownloadTask downloadTask, bool auto) { }

	// RVA: 0x534F034 Offset: 0x534F034 VA: 0x534F034
	private void .ctor(List<ResourceID> resIds, bool hasResIds, string refName, bool hasRefName, Vector3 pos, bool hasPos, string downloadAllResString, bool hasDownloadAllResString, UGCSimpleDownloadTask downloadTask, bool hasDownloadTask, bool auto, bool hasAuto) { }

	// RVA: 0x534F550 Offset: 0x534F550 VA: 0x534F550
	private static void .cctor() { }
}
