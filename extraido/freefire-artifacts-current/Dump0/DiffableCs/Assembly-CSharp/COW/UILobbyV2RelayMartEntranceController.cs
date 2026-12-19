// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UILobbyV2RelayMartEntranceController : UIBaseController // TypeDefIndex: 18399
{

	// Fields
	private UILobbyV2RelayMartEntranceView m_View; // 0xB0
	private UICountDownController m_CountDownCtrl; // 0xB8
	private UIModelRelayMart m_ModelRelayMart; // 0xC0
	private UITipsNormalController m_TipsCtrl; // 0xC8
	private ResourceID m_VFXResId; // 0xD0
	private GameObject m_VFXObj; // 0xD8
	private bool m_IsShowCDNIcon; // 0xE0
	private bool m_HasShowEntranceAnim; // 0xE1

	// Properties
	public bool HasShowEntranceAnim { get; set; }

	// Methods

	// RVA: 0x27527D8 Offset: 0x27527D8 VA: 0x27527D8
	public bool get_HasShowEntranceAnim() { }

	// RVA: 0x2752838 Offset: 0x2752838 VA: 0x2752838
	public void set_HasShowEntranceAnim(bool value) { }

	// RVA: 0x27528A0 Offset: 0x27528A0 VA: 0x27528A0 Slot: 53
	protected override ResourceID GetResID() { }

	// RVA: 0x27528FC Offset: 0x27528FC VA: 0x27528FC
	public static ResourceID GetResourceID() { }

	// RVA: 0x27529B0 Offset: 0x27529B0 VA: 0x27529B0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x27531F0 Offset: 0x27531F0 VA: 0x27531F0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2753388 Offset: 0x2753388 VA: 0x2753388
	private void OnRelayMartEntranceClick() { }

	// RVA: 0x2752CB4 Offset: 0x2752CB4 VA: 0x2752CB4
	private void SetCDNIcon() { }

	// RVA: 0x27534D4 Offset: 0x27534D4 VA: 0x27534D4
	public void RefreshRelayMartEntrance() { }

	// RVA: 0x2753980 Offset: 0x2753980 VA: 0x2753980
	public void ResetTipsContainer(bool isShow) { }

	// RVA: 0x2753058 Offset: 0x2753058 VA: 0x2753058
	private void InitTipsView() { }

	// RVA: 0x27537EC Offset: 0x27537EC VA: 0x27537EC
	private void RefreshVFX() { }

	// RVA: 0x27539FC Offset: 0x27539FC VA: 0x27539FC
	private void InstantVFXObj() { }

	// RVA: 0x275325C Offset: 0x275325C VA: 0x275325C
	private void DestroyVFXObj() { }

	// RVA: 0x2753CB8 Offset: 0x2753CB8 VA: 0x2753CB8
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2753D94 Offset: 0x2753D94 VA: 0x2753D94
	private void <SetCDNIcon>b__16_0() { }

	// RVA: 0x2753DC0 Offset: 0x2753DC0 VA: 0x2753DC0
	public ResourceID <>iFixBaseProxy_GetResID() { }

	// RVA: 0x2753E3C Offset: 0x2753E3C VA: 0x2753E3C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2753E44 Offset: 0x2753E44 VA: 0x2753E44
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 18398
{

	// Fields
	public static readonly UILobbyV2RelayMartEntranceController.<>c <>9; // 0x0
	public static OnFinished <>9__17_0; // 0x8

	// Methods

	// RVA: 0x2753E4C Offset: 0x2753E4C VA: 0x2753E4C
	private static void .cctor() { }

	// RVA: 0x2753EB0 Offset: 0x2753EB0 VA: 0x2753EB0
	public void .ctor() { }

	// RVA: 0x2753EB8 Offset: 0x2753EB8 VA: 0x2753EB8
	internal void <RefreshRelayMartEntrance>b__17_0() { }
}
