// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudWereWolvesInteractController : UIBaseController // TypeDefIndex: 22291
{

	// Fields
	private UIHudWereWolvesInteractView m_View; // 0xB0
	private WereWolvesInteractType m_CurType; // 0xB8
	private bool m_IsInCD; // 0xBC
	private float m_CDEndTime; // 0xC0
	private bool m_InNotask; // 0xC4
	private bool m_CanTaskDoInForbid; // 0xC5
	private bool m_IsShow; // 0xC6
	protected BitArrayBoolean m_IsVisibleBit; // 0xC8
	protected const uint ISVISIBLE_TabVote = 1;
	protected const uint ISVISIBLE_Task = 2;
	protected const uint ISVISIBLE_Bunker = 4;

	// Methods

	// RVA: 0x3A1B6A4 Offset: 0x3A1B6A4 VA: 0x3A1B6A4
	public static ResourceID GetResourceID() { }

	// RVA: 0x3A1B750 Offset: 0x3A1B750 VA: 0x3A1B750 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3A1BB48 Offset: 0x3A1BB48 VA: 0x3A1BB48 Slot: 38
	protected override void OnDestroy() { }

	// RVA: 0x3A1BD0C Offset: 0x3A1BD0C VA: 0x3A1BD0C
	public void HideVote() { }

	// RVA: 0x3A1BEAC Offset: 0x3A1BEAC VA: 0x3A1BEAC
	private void OnShowInteract(UiShowWerewolvesInteractContext ctx) { }

	// RVA: 0x3A1C220 Offset: 0x3A1C220 VA: 0x3A1C220
	private void SetTableVoteCD() { }

	// RVA: 0x3A1C41C Offset: 0x3A1C41C VA: 0x3A1C41C
	private void StartCD() { }

	// RVA: 0x3A1C39C Offset: 0x3A1C39C VA: 0x3A1C39C
	private void StopCD() { }

	// RVA: 0x3A1C49C Offset: 0x3A1C49C VA: 0x3A1C49C
	private void SetCDShowContent() { }

	// RVA: 0x3A1C5A0 Offset: 0x3A1C5A0 VA: 0x3A1C5A0
	private void OnActClick() { }

	// RVA: 0x3A1C7A4 Offset: 0x3A1C7A4 VA: 0x3A1C7A4
	private void OnTableVote() { }

	// RVA: 0x3A1C898 Offset: 0x3A1C898 VA: 0x3A1C898
	private void OnTask() { }

	// RVA: 0x3A1C308 Offset: 0x3A1C308 VA: 0x3A1C308
	private void RefreshTaskBtnVisible() { }

	// RVA: 0x3A1CB48 Offset: 0x3A1CB48 VA: 0x3A1CB48
	private void OnNoTask(bool flag) { }

	// RVA: 0x3A1C958 Offset: 0x3A1C958 VA: 0x3A1C958
	private void OnBunker() { }

	// RVA: 0x3A1CBCC Offset: 0x3A1CBCC VA: 0x3A1CBCC
	private void LateUpdate() { }

	// RVA: 0x3A1CC2C Offset: 0x3A1CC2C VA: 0x3A1CC2C
	private void UpdateCd() { }

	// RVA: 0x3A1BD74 Offset: 0x3A1BD74 VA: 0x3A1BD74
	private void SetVisible(uint flag, bool bVisible) { }

	// RVA: 0x3A1CD04 Offset: 0x3A1CD04 VA: 0x3A1CD04
	public void .ctor() { }

	// RVA: 0x3A1CDC0 Offset: 0x3A1CDC0 VA: 0x3A1CDC0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3A1CDC8 Offset: 0x3A1CDC8 VA: 0x3A1CDC8
	public void <>iFixBaseProxy_OnDestroy() { }
}
