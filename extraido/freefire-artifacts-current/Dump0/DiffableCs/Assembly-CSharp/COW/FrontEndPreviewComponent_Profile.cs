// Dll : Assembly-CSharp.dll
// Namespace: COW
public class FrontEndPreviewComponent_Profile : FrontEndPreviewComponent // TypeDefIndex: 24172
{

	// Fields
	private uint m_GroupAnimId; // 0x280
	private uint m_WeaponId; // 0x284
	private int m_DownloadClothNum; // 0x288
	private bool m_DownloadAvatar; // 0x28C
	private bool m_HasClothEffectItemIDUpdated; // 0x28D
	private bool m_HasWeaponUpdated; // 0x28E
	private bool m_HasGroupAnimUpdated; // 0x28F
	private List<uint> m_CurrentDownloadList; // 0x290
	private uint m_CurrentSelectClothItemId; // 0x298

	// Methods

	// RVA: 0x42B6E9C Offset: 0x42B6E9C VA: 0x42B6E9C
	public void InitAbReadyState(uint weaponId, uint groupAnimID, uint avatarID) { }

	// RVA: 0x42B70C8 Offset: 0x42B70C8 VA: 0x42B70C8 Slot: 14
	protected override void CheckRefreshPreview() { }

	// RVA: 0x42B7208 Offset: 0x42B7208 VA: 0x42B7208
	private bool IsCurrentPreviewAbReadyStateChanged() { }

	// RVA: 0x42B7714 Offset: 0x42B7714 VA: 0x42B7714
	public void AddCurrentDownloadList(uint itemId) { }

	// RVA: 0x42B7998 Offset: 0x42B7998 VA: 0x42B7998
	public void .ctor() { }

	// RVA: 0x42B7A58 Offset: 0x42B7A58 VA: 0x42B7A58
	public void <>iFixBaseProxy_CheckRefreshPreview() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass12_0 // TypeDefIndex: 24171
{

	// Fields
	public uint itemId; // 0x10

	// Methods

	// RVA: 0x42B7990 Offset: 0x42B7990 VA: 0x42B7990
	public void .ctor() { }

	// RVA: 0x42B7A60 Offset: 0x42B7A60 VA: 0x42B7A60
	internal bool <AddCurrentDownloadList>b__0(uint id) { }
}
