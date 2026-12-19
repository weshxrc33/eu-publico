// Dll : UnityEngine.UnityWebRequestAssetBundleModule.dll
// Namespace: UnityEngine.Networking
[NativeHeader("Modules/UnityWebRequestAssetBundle/Public/DownloadHandlerAssetBundle.h")]
public sealed class DownloadHandlerAssetBundle : DownloadHandler // TypeDefIndex: 44539
{

	// Properties
	public AssetBundle assetBundle { get; }

	// Methods

	// RVA: 0x8E36D38 Offset: 0x8E36D38 VA: 0x8E36D38
	private static IntPtr Create(DownloadHandlerAssetBundle obj, string url, uint crc) { }

	// RVA: 0x8E36DA4 Offset: 0x8E36DA4 VA: 0x8E36DA4
	private void InternalCreateAssetBundle(string url, uint crc) { }

	// RVA: 0x8E36CB4 Offset: 0x8E36CB4 VA: 0x8E36CB4
	public void .ctor(string url, uint crc) { }

	// RVA: 0x8E36E04 Offset: 0x8E36E04 VA: 0x8E36E04 Slot: 7
	protected override byte[] GetData() { }

	// RVA: 0x8E36E58 Offset: 0x8E36E58 VA: 0x8E36E58 Slot: 8
	protected override string GetText() { }

	// RVA: 0x8E36EAC Offset: 0x8E36EAC VA: 0x8E36EAC
	public AssetBundle get_assetBundle() { }

	// RVA: 0x8E36EFC Offset: 0x8E36EFC VA: 0x8E36EFC
	public static AssetBundle GetContent(UnityWebRequest www) { }
}
