// Dll : Assembly-CSharp.dll
// Namespace: COW
public class HudUploadItem // TypeDefIndex: 22231
{

	// Fields
	public int ToggleIdx; // 0x10
	public HudUploadInfoItem HudUploadInfoItem; // 0x18
	public HudUploadItem.EHudUploadStatus PublishState; // 0x20

	// Methods

	// RVA: 0x39C908C Offset: 0x39C908C VA: 0x39C908C
	public void .ctor() { }

	// RVA: 0x39C9108 Offset: 0x39C9108 VA: 0x39C9108
	public void .ctor(int toggleIdx) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EHudUploadStatus // TypeDefIndex: 22230
{

	// Fields
	public int value__; // 0x0
	public const HudUploadItem.EHudUploadStatus NoContent = 0;
	public const HudUploadItem.EHudUploadStatus Unpublished = 1;
	public const HudUploadItem.EHudUploadStatus Published = 2;
}
