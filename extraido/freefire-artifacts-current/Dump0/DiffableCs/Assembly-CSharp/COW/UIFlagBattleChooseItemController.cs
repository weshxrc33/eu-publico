// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIFlagBattleChooseItemController : UIBaseController // TypeDefIndex: 20467
{

	// Fields
	public UISprite BgSprite; // 0xB0
	public UILabel Desc; // 0xB8
	public uint AttributeId; // 0xC0
	public UIButton Btn; // 0xC8
	public byte Lv; // 0xD0
	public Transform VFXPos; // 0xD8
	private ResourceID vfxResId; // 0xE0
	private GameObject vfxG0; // 0xE8
	private DIHEBENAMNP m_Config; // 0xF0

	// Methods

	// RVA: 0x30AE108 Offset: 0x30AE108 VA: 0x30AE108 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x30AE210 Offset: 0x30AE210 VA: 0x30AE210
	public void SetData(FlagBattleAttributesInfoData data, DIHEBENAMNP config, byte lv) { }

	// RVA: 0x30AE638 Offset: 0x30AE638 VA: 0x30AE638
	public void OnBtnClick() { }

	// RVA: 0x30AE8A0 Offset: 0x30AE8A0 VA: 0x30AE8A0
	public void .ctor() { }

	// RVA: 0x30AE97C Offset: 0x30AE97C VA: 0x30AE97C
	public void <>iFixBaseProxy_OnUIInit() { }
}
