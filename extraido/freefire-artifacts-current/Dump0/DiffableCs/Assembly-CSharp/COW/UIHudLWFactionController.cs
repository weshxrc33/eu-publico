// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudLWFactionController : UIBaseController // TypeDefIndex: 17597
{

	// Fields
	private UIHudLWFactionView m_View; // 0xB0
	private uint m_DelayCallIdAnimationStep; // 0xB8
	private uint m_DelayCallIdPlayShound; // 0xBC
	private bool mLocalPlayerJoined; // 0xC0
	private bool mLoadingMaskClosed; // 0xC1
	private bool m_NeedOpenMatchInfo; // 0xC2
	private float m_Time; // 0xC4

	// Methods

	// RVA: 0x2375B04 Offset: 0x2375B04 VA: 0x2375B04
	public static ResourceID GetResourceID() { }

	// RVA: 0x2375BB0 Offset: 0x2375BB0 VA: 0x2375BB0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2375F04 Offset: 0x2375F04 VA: 0x2375F04 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2376030 Offset: 0x2376030 VA: 0x2376030
	private void OnPlayerJoin(uint playerID) { }

	// RVA: 0x23766A4 Offset: 0x23766A4 VA: 0x23766A4
	private void OnLocalPlayerJoin() { }

	// RVA: 0x2376714 Offset: 0x2376714 VA: 0x2376714
	private void OnLoadingMaskClosed() { }

	// RVA: 0x23760BC Offset: 0x23760BC VA: 0x23760BC
	private void SetUIData() { }

	// RVA: 0x237677C Offset: 0x237677C VA: 0x237677C
	private void SetTeamView(UILabel teamName1, UISprite teamIcon, UISprite defaultTeamIcon1, int index) { }

	// RVA: 0x2376874 Offset: 0x2376874 VA: 0x2376874
	private void ShowSelfTeamInfo() { }

	// RVA: 0x2376A58 Offset: 0x2376A58 VA: 0x2376A58
	private void GoClose() { }

	// RVA: 0x2376538 Offset: 0x2376538 VA: 0x2376538
	private void CheckStartDelayShow() { }

	// RVA: 0x2376B64 Offset: 0x2376B64 VA: 0x2376B64
	private void ShowAndPlaySound() { }

	// RVA: 0x2376CCC Offset: 0x2376CCC VA: 0x2376CCC
	public void TryClose() { }

	// RVA: 0x2376D60 Offset: 0x2376D60 VA: 0x2376D60
	public void .ctor() { }

	// RVA: 0x2376DF8 Offset: 0x2376DF8 VA: 0x2376DF8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2376E00 Offset: 0x2376E00 VA: 0x2376E00
	public void <>iFixBaseProxy_OnUIDestory() { }
}
