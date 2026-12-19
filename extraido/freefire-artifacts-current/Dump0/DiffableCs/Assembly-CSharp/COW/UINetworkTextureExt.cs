// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UINetworkTextureExt : UINetworkTexture // TypeDefIndex: 24598
{

	// Fields
	public UISprite LoadingMask; // 0x80
	public UISprite Loading; // 0x88
	public Action<ResultTextureInfo> Callback; // 0x90

	// Methods

	// RVA: 0x446594C Offset: 0x446594C VA: 0x446594C
	public void SetAsyncImageFromUrl(string url, bool isMakePerfect = false, bool showLoading = false, bool adjustLoadingDepth = false, uint endTime = 520093956) { }

	// RVA: 0x4465CA0 Offset: 0x4465CA0 VA: 0x4465CA0 Slot: 4
	public override void OnDowloadFinished(ResultTextureInfo info) { }

	// RVA: 0x4465E90 Offset: 0x4465E90 VA: 0x4465E90
	public void .ctor() { }

	// RVA: 0x4465E98 Offset: 0x4465E98 VA: 0x4465E98
	public void <>iFixBaseProxy_OnDowloadFinished(ResultTextureInfo P0) { }
}
