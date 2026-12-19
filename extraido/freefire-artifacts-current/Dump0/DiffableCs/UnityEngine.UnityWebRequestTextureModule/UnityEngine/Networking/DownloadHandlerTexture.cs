// Dll : UnityEngine.UnityWebRequestTextureModule.dll
// Namespace: UnityEngine.Networking
[NativeHeader("Modules/UnityWebRequestTexture/Public/DownloadHandlerTexture.h")]
public sealed class DownloadHandlerTexture : DownloadHandler // TypeDefIndex: 44544
{

	// Fields
	private NativeArray<byte> m_NativeData; // 0x18
	private bool mNonReadable; // 0x28

	// Properties
	public Texture2D texture { get; }

	// Methods

	// RVA: 0x8E3CA74 Offset: 0x8E3CA74 VA: 0x8E3CA74
	private static IntPtr Create(DownloadHandlerTexture obj, bool readable) { }

	// RVA: 0x8E3CAD8 Offset: 0x8E3CAD8 VA: 0x8E3CAD8
	private void InternalCreateTexture(bool readable) { }

	// RVA: 0x8E3CB30 Offset: 0x8E3CB30 VA: 0x8E3CB30
	public void .ctor(bool readable) { }

	// RVA: 0x8E3CB98 Offset: 0x8E3CB98 VA: 0x8E3CB98 Slot: 6
	protected override NativeArray<byte> GetNativeData() { }

	// RVA: 0x8E3CBA4 Offset: 0x8E3CBA4 VA: 0x8E3CBA4 Slot: 5
	public override void Dispose() { }

	// RVA: 0x8E3CBD4 Offset: 0x8E3CBD4 VA: 0x8E3CBD4
	public Texture2D get_texture() { }

	[NativeThrows]
	// RVA: 0x8E3CC24 Offset: 0x8E3CC24 VA: 0x8E3CC24
	private Texture2D InternalGetTextureNative() { }

	// RVA: 0x8E3CC74 Offset: 0x8E3CC74 VA: 0x8E3CC74
	public static Texture2D GetContent(UnityWebRequest www) { }
}
