// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGachaIchisNormalStickerController : UIBaseController // TypeDefIndex: 17128
{

	// Fields
	private UIGachaIchisNormalStickerView m_View; // 0xB0
	private UIWidget m_Root; // 0xB8
	private UIWidget[] m_Widgets; // 0xC0
	private int[] m_Depths; // 0xC8
	private UISprite m_Avatar; // 0xD0
	private UITexture m_AvatarTexture; // 0xD8
	private UINetworkTexture m_AvatarNetwork; // 0xE0
	private ulong m_AccountId; // 0xE8
	private uint m_PlayVersion; // 0xF0
	private Animation m_Anim; // 0xF8
	private bool m_Playing; // 0x100
	private Action m_Complete; // 0x108
	private string m_ClipName; // 0x110

	// Methods

	// RVA: 0x20C4C48 Offset: 0x20C4C48 VA: 0x20C4C48
	public static ResourceID GetResourceID() { }

	// RVA: 0x20C4CFC Offset: 0x20C4CFC VA: 0x20C4CFC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x20C5800 Offset: 0x20C5800 VA: 0x20C5800
	public void SetDepth(int depth) { }

	// RVA: 0x20C58CC Offset: 0x20C58CC VA: 0x20C58CC
	public void Play(ulong accountId, Action onComplete) { }

	// RVA: 0x20C61E8 Offset: 0x20C61E8 VA: 0x20C61E8
	private bool IsCurrent(ulong accountId, uint version) { }

	// RVA: 0x20C631C Offset: 0x20C631C VA: 0x20C631C
	private void ApplyAccount(AccountInfoBasic info, uint version) { }

	// RVA: 0x20C5FD0 Offset: 0x20C5FD0 VA: 0x20C5FD0
	private void ApplyAvatar(uint headPic, string externalIcon, EAccount.ExternalIconStatus status, EAccount.ExternalIconShowType showType, uint version) { }

	// RVA: 0x20C6424 Offset: 0x20C6424 VA: 0x20C6424
	private void MirrorAvatar() { }

	// RVA: 0x20C5EBC Offset: 0x20C5EBC VA: 0x20C5EBC
	private void PlayAnim() { }

	// RVA: 0x20C66C8 Offset: 0x20C66C8 VA: 0x20C66C8
	private void Update() { }

	// RVA: 0x20C5508 Offset: 0x20C5508 VA: 0x20C5508
	public void Cancel() { }

	// RVA: 0x20C67D4 Offset: 0x20C67D4 VA: 0x20C67D4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x20C6840 Offset: 0x20C6840 VA: 0x20C6840
	public void .ctor() { }

	// RVA: 0x20C68C8 Offset: 0x20C68C8 VA: 0x20C68C8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x20C68D0 Offset: 0x20C68D0 VA: 0x20C68D0
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass16_0 // TypeDefIndex: 17126
{

	// Fields
	public UIGachaIchisNormalStickerController <>4__this; // 0x10
	public ulong accountId; // 0x18
	public uint version; // 0x20

	// Methods

	// RVA: 0x20C5EB4 Offset: 0x20C5EB4 VA: 0x20C5EB4
	public void .ctor() { }

	// RVA: 0x20C68D8 Offset: 0x20C68D8 VA: 0x20C68D8
	internal void <Play>b__0(List<AccountInfoBasic> infos) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass19_0 // TypeDefIndex: 17127
{

	// Fields
	public UIGachaIchisNormalStickerController <>4__this; // 0x10
	public ulong accountId; // 0x18
	public uint version; // 0x20

	// Methods

	// RVA: 0x20C641C Offset: 0x20C641C VA: 0x20C641C
	public void .ctor() { }

	// RVA: 0x20C69F0 Offset: 0x20C69F0 VA: 0x20C69F0
	internal void <ApplyAvatar>b__0(bool success) { }
}
