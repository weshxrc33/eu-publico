// Dll : Assembly-CSharp.dll
// Namespace: COW
public class BaseIconCDNResource : ObjectPoolCallbackBase // TypeDefIndex: 24581
{

	// Fields
	public string TextureUrl; // 0x18
	public string AlphaTextureUrl; // 0x20
	public int TextureOriginalX; // 0x28
	public int TextureOriginalY; // 0x2C
	public int TextureSizeX; // 0x30
	public int TextureSizeY; // 0x34
	public int TexturePosX; // 0x38
	public int TexturePosY; // 0x3C
	public bool HasPending; // 0x40
	public int TexturePaddingLeft; // 0x44
	public int TexturePaddingRight; // 0x48
	public int TexturePaddingTop; // 0x4C
	public int TexturePaddingBottom; // 0x50
	public Texture2D AlphaTextureResult; // 0x58
	public Texture2D NormalTextureResult; // 0x60
	public ResourceID CDNICONResID; // 0x68
	public bool DownloadSuccess; // 0x6C
	protected Action<bool> OnTextureDownloadFinished; // 0x70
	protected NetworkDownloadEngine.OnDowloadFinished m_NormalDownloaded; // 0x78
	protected NetworkDownloadEngine.OnDowloadFinished m_AlphaDownloaded; // 0x80
	protected NetworkDownloadEngine.OnDownloadFailed m_NormalFailed; // 0x88
	protected NetworkDownloadEngine.OnDownloadFailed m_AlphaFailed; // 0x90
	protected bool alpahDownloadSuccess; // 0x98
	protected bool normalDownloadSuccess; // 0x99
	public bool AlphaCache; // 0x9A
	public bool NormalCache; // 0x9B
	private bool m_HasAlpha; // 0x9C

	// Properties
	public bool HasAlpha { get; set; }

	// Methods

	// RVA: 0x4458FCC Offset: 0x4458FCC VA: 0x4458FCC Slot: 10
	public virtual void ReturnToPool() { }

	// RVA: 0x445A1CC Offset: 0x445A1CC VA: 0x445A1CC
	public void set_HasAlpha(bool value) { }

	// RVA: 0x44597A0 Offset: 0x44597A0 VA: 0x44597A0
	public bool get_HasAlpha() { }

	// RVA: 0x4458A0C Offset: 0x4458A0C VA: 0x4458A0C Slot: 7
	public override void OnAllocated() { }

	// RVA: 0x445ADF0 Offset: 0x445ADF0 VA: 0x445ADF0 Slot: 11
	public virtual void OnAlphaStateSet(bool value) { }

	// RVA: 0x445B718 Offset: 0x445B718 VA: 0x445B718 Slot: 12
	public virtual void CollectRes() { }

	// RVA: 0x445B7CC Offset: 0x445B7CC VA: 0x445B7CC
	public void CollectNormalTexture() { }

	// RVA: 0x445B970 Offset: 0x445B970 VA: 0x445B970
	public void CollectAlphaTexture() { }

	// RVA: 0x445BAE4 Offset: 0x445BAE4 VA: 0x445BAE4 Slot: 13
	protected virtual void OnNormalTextureInfoDownloaded(ResultTextureInfo info) { }

	// RVA: 0x445BCA8 Offset: 0x445BCA8 VA: 0x445BCA8 Slot: 14
	protected virtual void OnAlphaTextureInfoDownloaded(ResultTextureInfo info) { }

	// RVA: 0x445A93C Offset: 0x445A93C VA: 0x445A93C Slot: 15
	protected virtual void OnNormalTextureInfoDownloadFailed(CDNDownloadFailedInfo info) { }

	// RVA: 0x445ABF8 Offset: 0x445ABF8 VA: 0x445ABF8 Slot: 16
	protected virtual void OnAlphaTextureInfoDownloadFailed(CDNDownloadFailedInfo info) { }

	// RVA: 0x445A30C Offset: 0x445A30C VA: 0x445A30C
	protected NetworkDownloadEngine.OnDowloadFinished GetNormalTextureInfoDownloaded() { }

	// RVA: 0x445A3C8 Offset: 0x445A3C8 VA: 0x445A3C8
	protected NetworkDownloadEngine.OnDownloadFailed GetNormalDownloadFailedCallBack() { }

	// RVA: 0x445BDD0 Offset: 0x445BDD0 VA: 0x445BDD0 Slot: 17
	public virtual NetworkDownloadEngine.OnDownloadFailed GetAlphaDownloadFailedCallBack() { }

	// RVA: 0x445AEAC Offset: 0x445AEAC VA: 0x445AEAC Slot: 18
	protected virtual void OnTextureDownloadFailed() { }

	// RVA: 0x445A6CC Offset: 0x445A6CC VA: 0x445A6CC
	public NetworkDownloadEngine.OnDowloadFinished GetAlphaTextureInfoDownloaded() { }

	// RVA: 0x445AF54 Offset: 0x445AF54 VA: 0x445AF54 Slot: 19
	protected virtual void OnTextureLoaded() { }

	// RVA: 0x445AD18 Offset: 0x445AD18 VA: 0x445AD18
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x445BE8C Offset: 0x445BE8C VA: 0x445BE8C
	private void <GetNormalTextureInfoDownloaded>b__40_0(ResultTextureInfo result) { }

	[CompilerGenerated]
	// RVA: 0x445BEC8 Offset: 0x445BEC8 VA: 0x445BEC8
	private void <GetNormalDownloadFailedCallBack>b__41_0(CDNDownloadFailedInfo info) { }

	[CompilerGenerated]
	// RVA: 0x445BF04 Offset: 0x445BF04 VA: 0x445BF04
	private void <GetAlphaDownloadFailedCallBack>b__42_0(CDNDownloadFailedInfo info) { }

	[CompilerGenerated]
	// RVA: 0x445BF40 Offset: 0x445BF40 VA: 0x445BF40
	private void <GetAlphaTextureInfoDownloaded>b__44_0(ResultTextureInfo result) { }

	// RVA: 0x445BF7C Offset: 0x445BF7C VA: 0x445BF7C
	public void <>iFixBaseProxy_OnAllocated() { }
}
