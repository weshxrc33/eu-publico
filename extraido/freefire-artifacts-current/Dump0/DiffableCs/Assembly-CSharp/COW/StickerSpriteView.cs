// Dll : Assembly-CSharp.dll
// Namespace: COW
public class StickerSpriteView : MonoBehaviour // TypeDefIndex: 24371
{

	// Fields
	public UIButton m_Button; // 0x20
	public UISprite m_StickerSprite; // 0x28
	public EClickSticherFromType m_ClickSticherFromType; // 0x30
	[CompilerGenerated]
	private ChatStickerData <m_Data>k__BackingField; // 0x38

	// Properties
	public ChatStickerData m_Data { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x4383724 Offset: 0x4383724 VA: 0x4383724
	public ChatStickerData get_m_Data() { }

	[CompilerGenerated]
	// RVA: 0x438372C Offset: 0x438372C VA: 0x438372C
	private void set_m_Data(ChatStickerData value) { }

	// RVA: 0x4383734 Offset: 0x4383734 VA: 0x4383734
	private void Awake() { }

	[IDTag(1)]
	// RVA: 0x4383830 Offset: 0x4383830 VA: 0x4383830
	public void SetData(ChatStickerData data, EClickSticherFromType clickSticherFromType) { }

	[IDTag(0)]
	// RVA: 0x43838B0 Offset: 0x43838B0 VA: 0x43838B0
	public void SetData(ChatStickerData data, EClickSticherFromType clickSticherFromType, Action<UISprite, ResourceID> bindIcon) { }

	// RVA: 0x43839CC Offset: 0x43839CC VA: 0x43839CC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x43839D4 Offset: 0x43839D4 VA: 0x43839D4
	private void <Awake>b__7_0() { }
}
