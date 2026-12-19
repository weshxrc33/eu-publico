// Dll : Assembly-CSharp.dll
// Namespace: COW
public class StickerTabView : MonoBehaviour // TypeDefIndex: 24372
{

	// Fields
	public UIToggleButton m_Button; // 0x20
	public UILabel m_NameLabel; // 0x28
	public UILabel m_UnselectLabel; // 0x30
	public UISprite m_Icon; // 0x38
	[CompilerGenerated]
	private uint <itemID>k__BackingField; // 0x40

	// Properties
	public uint itemID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x4383AD0 Offset: 0x4383AD0 VA: 0x4383AD0
	public uint get_itemID() { }

	[CompilerGenerated]
	// RVA: 0x4383AD8 Offset: 0x4383AD8 VA: 0x4383AD8
	private void set_itemID(uint value) { }

	// RVA: 0x4383AE0 Offset: 0x4383AE0 VA: 0x4383AE0
	private void Awake() { }

	[IDTag(1)]
	// RVA: 0x4383BDC Offset: 0x4383BDC VA: 0x4383BDC
	public void SetStickerTabInfo(ChatStickerPrice chatSticker) { }

	[IDTag(0)]
	// RVA: 0x4383C44 Offset: 0x4383C44 VA: 0x4383C44
	public void SetStickerTabInfo(ChatStickerPrice chatSticker, Action<UISprite, ResourceID> bindIcon) { }

	// RVA: 0x4383E80 Offset: 0x4383E80 VA: 0x4383E80
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x4383E88 Offset: 0x4383E88 VA: 0x4383E88
	private void <Awake>b__8_0() { }
}
