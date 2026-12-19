// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class UGCChatStickerTabData // TypeDefIndex: 38473
{

	// Fields
	public uint ID; // 0x10
	public string Name; // 0x18
	public bool TabNameIsLocalizationKey; // 0x20
	public ResourceID Icon; // 0x24
	public string UGCIconResourceName; // 0x28
	public readonly List<ChatStickerData> StickerList; // 0x30

	// Methods

	// RVA: 0x6FF6D90 Offset: 0x6FF6D90 VA: 0x6FF6D90
	public void .ctor(uint id, string name, ResourceID icon, bool tabNameIsLocalizationKey = true) { }

	// RVA: 0x6FF50B4 Offset: 0x6FF50B4 VA: 0x6FF50B4
	public void .ctor(uint id, string name, string ugcIconResourceName, bool tabNameIsLocalizationKey = true) { }

	// RVA: 0x6FF6E5C Offset: 0x6FF6E5C VA: 0x6FF6E5C
	public void .ctor(uint id, string name, ResourceID icon, IEnumerable<ChatStickerData> stickerList, bool tabNameIsLocalizationKey = true) { }
}
