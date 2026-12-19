// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine.Unity
public class SpineAttachment : SpineAttributeBase // TypeDefIndex: 42015
{

	// Fields
	public bool returnAttachmentPath; // 0x22
	public bool currentSkinOnly; // 0x23
	public bool placeholdersOnly; // 0x24
	public string skinField; // 0x28
	public string slotField; // 0x30

	// Methods

	// RVA: 0x145A870 Offset: 0x145A870 VA: 0x145A870
	public void .ctor(bool currentSkinOnly = true, bool returnAttachmentPath = false, bool placeholdersOnly = false, string slotField = "", string dataField = "", string skinField = "", bool includeNone = true, bool fallbackToTextField = false) { }

	// RVA: 0x145A9CC Offset: 0x145A9CC VA: 0x145A9CC
	public static SpineAttachment.Hierarchy GetHierarchy(string fullPath) { }

	// RVA: 0x145ABD0 Offset: 0x145ABD0 VA: 0x145ABD0
	public static Attachment GetAttachment(string attachmentPath, SkeletonData skeletonData) { }

	// RVA: 0x145AC74 Offset: 0x145AC74 VA: 0x145AC74
	public static Attachment GetAttachment(string attachmentPath, SkeletonDataAsset skeletonDataAsset) { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public struct Hierarchy // TypeDefIndex: 42014
{

	// Fields
	public string skin; // 0x0
	public string slot; // 0x8
	public string name; // 0x10

	// Methods

	// RVA: 0x145A9E0 Offset: 0x145A9E0 VA: 0x145A9E0
	public void .ctor(string fullPath) { }
}
