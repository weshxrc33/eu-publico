// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
internal class ShowPreview : IUIModelDataChangeObserver // TypeDefIndex: 33534
{

	// Fields
	private UGCSimpleDownloadTask m_DownloadTask; // 0x10
	private UINewDownloadInfoController mDownloadCtrl; // 0x18
	private UGCPreview m_Preview; // 0x20
	private UINetworkTexture m_NetworkTexture; // 0x28
	private UISprite m_Sprite; // 0x30
	private UITexture m_Texture; // 0x38
	private UISprite m_cornerMark; // 0x40
	private MFABJLNMPLP m_ResourceType; // 0x48
	public Vector2Int DownloadIconSize; // 0x4C
	private Vector2Int m_PreviewTextureSize; // 0x54

	// Methods

	// RVA: 0x59AF93C Offset: 0x59AF93C VA: 0x59AF93C
	public void .ctor(UINewDownloadInfoController downloadCtrl, UINetworkTexture NetworkTexture, UISprite Sprite, UITexture Texture, UISprite cornerMark, Vector2Int downloadIconSize) { }

	// RVA: 0x59B4BC0 Offset: 0x59B4BC0 VA: 0x59B4BC0
	public bool Show(UGCPreview preview, MFABJLNMPLP resourceType) { }

	// RVA: 0x59B0A6C Offset: 0x59B0A6C VA: 0x59B0A6C
	public void Destroy() { }

	// RVA: 0x59B5CBC Offset: 0x59B5CBC VA: 0x59B5CBC
	public bool SetPreview() { }

	// RVA: 0x59B5ACC Offset: 0x59B5ACC VA: 0x59B5ACC
	private bool SetDefaultPreview() { }

	// RVA: 0x59B5748 Offset: 0x59B5748 VA: 0x59B5748
	private bool CheckResResDownloader(UGCPreview preview) { }

	// RVA: 0x59B6564 Offset: 0x59B6564 VA: 0x59B6564
	private void OnUGCResDownloaderClickForTexture() { }

	// RVA: 0x59B6794 Offset: 0x59B6794 VA: 0x59B6794 Slot: 4
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x59B687C Offset: 0x59B687C VA: 0x59B687C Slot: 5
	public uint GetInterestedPropID(UIBaseModel model) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 33533
{

	// Fields
	public static readonly ShowPreview.<>c <>9; // 0x0
	public static Action <>9__13_0; // 0x8

	// Methods

	// RVA: 0x59B6908 Offset: 0x59B6908 VA: 0x59B6908
	private static void .cctor() { }

	// RVA: 0x59B696C Offset: 0x59B696C VA: 0x59B696C
	public void .ctor() { }

	// RVA: 0x59B6974 Offset: 0x59B6974 VA: 0x59B6974
	internal void <SetPreview>b__13_0() { }
}
