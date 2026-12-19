// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudLobbySocialAreaDanceItemController : UIBaseController // TypeDefIndex: 17445
{

	// Fields
	private UIHudLobbySocialAreaDanceItemView m_View; // 0xB0
	private UIHudLobbySocialAreaDancePanelController m_PanelController; // 0xB8
	[CompilerGenerated]
	private uint <DanceEmoteID>k__BackingField; // 0xC0
	[CompilerGenerated]
	private bool <IsPlaying>k__BackingField; // 0xC4

	// Properties
	public uint DanceEmoteID { get; set; }
	public bool IsPlaying { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x225DCB8 Offset: 0x225DCB8 VA: 0x225DCB8
	public uint get_DanceEmoteID() { }

	[CompilerGenerated]
	// RVA: 0x225DCC0 Offset: 0x225DCC0 VA: 0x225DCC0
	private void set_DanceEmoteID(uint value) { }

	[CompilerGenerated]
	// RVA: 0x225DCC8 Offset: 0x225DCC8 VA: 0x225DCC8
	public bool get_IsPlaying() { }

	[CompilerGenerated]
	// RVA: 0x225DCD0 Offset: 0x225DCD0 VA: 0x225DCD0
	private void set_IsPlaying(bool value) { }

	// RVA: 0x225DCD8 Offset: 0x225DCD8 VA: 0x225DCD8
	public static ResourceID GetResourceID() { }

	// RVA: 0x225DD8C Offset: 0x225DD8C VA: 0x225DD8C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x225E008 Offset: 0x225E008 VA: 0x225E008 Slot: 29
	protected override void OnUIOpenAsChild() { }

	// RVA: 0x225E13C Offset: 0x225E13C VA: 0x225E13C
	public void InitInfo(uint danceEmoteId, string cdnUrl) { }

	// RVA: 0x225E21C Offset: 0x225E21C VA: 0x225E21C
	public void SetPlayingState(bool isPlaying) { }

	// RVA: 0x225E2B0 Offset: 0x225E2B0 VA: 0x225E2B0
	private void OnBtnClick() { }

	// RVA: 0x225E608 Offset: 0x225E608 VA: 0x225E608
	public void .ctor() { }

	// RVA: 0x225E690 Offset: 0x225E690 VA: 0x225E690
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x225E698 Offset: 0x225E698 VA: 0x225E698
	public void <>iFixBaseProxy_OnUIOpenAsChild() { }
}
