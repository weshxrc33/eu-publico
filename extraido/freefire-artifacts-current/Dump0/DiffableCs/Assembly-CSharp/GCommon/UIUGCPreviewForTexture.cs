// Dll : Assembly-CSharp.dll
// Namespace: GCommon
[RequireComponent]
public class UIUGCPreviewForTexture : UINetworkTexture // TypeDefIndex: 38624
{

	// Fields
	public bool m_UGCShowLoadingState; // 0x7F
	private GameObject m_UGCCommonLoadingGO; // 0x80
	private UGCPreviewForTexture m_CurrentPreview; // 0x88
	private Action m_OnLoaded; // 0x90

	// Methods

	// RVA: 0x70EB648 Offset: 0x70EB648 VA: 0x70EB648
	public void SetPreviewTexture(UGCPreviewForTexture preview, bool useDefaultTexture, Action onLoaded) { }

	// RVA: 0x70EBEE8 Offset: 0x70EBEE8 VA: 0x70EBEE8
	public void SetPreviewTexture(UGCPreviewForTexture preview) { }

	// RVA: 0x70EBEF4 Offset: 0x70EBEF4 VA: 0x70EBEF4
	public void ClearPreview(bool resetToDefaultTexture) { }

	// RVA: 0x70EC04C Offset: 0x70EC04C VA: 0x70EC04C
	private void OnPreviewLoadedInternal(Object obj) { }

	// RVA: 0x70EB894 Offset: 0x70EB894 VA: 0x70EB894
	private void ShowUGCCommonLoading(bool isActive) { }

	// RVA: 0x70EC26C Offset: 0x70EC26C VA: 0x70EC26C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass4_0 // TypeDefIndex: 38623
{

	// Fields
	public UGCPreviewForTexture requestedPreview; // 0x10
	public UIUGCPreviewForTexture <>4__this; // 0x18

	// Methods

	// RVA: 0x70EB88C Offset: 0x70EB88C VA: 0x70EB88C
	public void .ctor() { }

	// RVA: 0x70EC27C Offset: 0x70EC27C VA: 0x70EC27C
	internal void <SetPreviewTexture>b__0(Object obj) { }
}
