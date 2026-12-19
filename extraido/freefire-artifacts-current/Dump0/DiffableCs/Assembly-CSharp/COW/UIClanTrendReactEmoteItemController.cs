// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIClanTrendReactEmoteItemController : UIBaseController // TypeDefIndex: 20101
{

	// Fields
	private UIClanTrendReactEmoteItemView m_View; // 0xB0
	private ChatStickerData m_ChatData; // 0xB8
	private int m_EmoteLimit; // 0xC0

	// Methods

	// RVA: 0x2F34EE0 Offset: 0x2F34EE0 VA: 0x2F34EE0
	public static ResourceID GetResourceID() { }

	// RVA: 0x2F34F8C Offset: 0x2F34F8C VA: 0x2F34F8C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2F35224 Offset: 0x2F35224 VA: 0x2F35224 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2F35288 Offset: 0x2F35288 VA: 0x2F35288 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2F352EC Offset: 0x2F352EC VA: 0x2F352EC Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2F34C0C Offset: 0x2F34C0C VA: 0x2F34C0C
	public void SetViewData(ChatStickerData chatStickerData) { }

	// RVA: 0x2F35350 Offset: 0x2F35350 VA: 0x2F35350
	private bool CheckEmoteCanReply() { }

	// RVA: 0x2F35568 Offset: 0x2F35568 VA: 0x2F35568
	private bool CheckPlayerHaveReactThisEmote() { }

	// RVA: 0x2F357C4 Offset: 0x2F357C4 VA: 0x2F357C4
	private void OnEmoteBtnClick() { }

	// RVA: 0x2F35BCC Offset: 0x2F35BCC VA: 0x2F35BCC
	public void .ctor() { }

	// RVA: 0x2F35C54 Offset: 0x2F35C54 VA: 0x2F35C54
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2F35C5C Offset: 0x2F35C5C VA: 0x2F35C5C
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2F35C64 Offset: 0x2F35C64 VA: 0x2F35C64
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x2F35C6C Offset: 0x2F35C6C VA: 0x2F35C6C
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
