// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class ResultTextureInfo : CDNDownloadBaseInfo // TypeDefIndex: 39291
{

	// Fields
	public Texture2D TextureImage; // 0x38
	public string BeforeModifyUrl; // 0x40
	public int TextureHeight; // 0x48
	public int TextureWidth; // 0x4C
	public TextureSizeOtherInfo TextureOtherInfo; // 0x50
	public bool IsGif; // 0x58
	public bool isDownload; // 0x59
	public bool isCDNIcon; // 0x5A
	private uint Count; // 0x5C

	// Methods

	// RVA: 0x72A7F0C Offset: 0x72A7F0C VA: 0x72A7F0C
	public void .ctor(Texture2D texture2d, string textureUrl) { }

	// RVA: 0x72A7F40 Offset: 0x72A7F40 VA: 0x72A7F40
	public void .ctor(Texture2D texture2d, string textureUrl, int textureFFWidth, int textureFFHeight, string beforeModifyUrl, bool isIconCDN) { }

	// RVA: 0x72A8130 Offset: 0x72A8130 VA: 0x72A8130
	public void UnRegisterTexture() { }

	// RVA: 0x72A8144 Offset: 0x72A8144 VA: 0x72A8144
	public void RegisterOtherTexture() { }

	// RVA: 0x72A8154 Offset: 0x72A8154 VA: 0x72A8154
	public void SetRefCount(uint refCount) { }

	// RVA: 0x72A815C Offset: 0x72A815C VA: 0x72A815C
	public void AddRefCount(uint count) { }

	// RVA: 0x72A816C Offset: 0x72A816C VA: 0x72A816C
	public bool TextureIsUnUse() { }
}
