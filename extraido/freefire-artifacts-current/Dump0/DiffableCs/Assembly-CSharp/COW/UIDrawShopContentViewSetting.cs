// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIDrawShopContentViewSetting : MonoBehaviour // TypeDefIndex: 16507
{

	// Fields
	[Header("Preview")]
	public UIWidget PreviewBorder; // 0x20
	[Header("Buttons")]
	public UIButton AnimationPlayBtn; // 0x28
	public UISprite AnimationPlayBtnSprite; // 0x30
	public UIButton CDNChangeBtn; // 0x38
	[Header("Download")]
	public Transform DownloadButtonPos; // 0x40
	[Header("VFX")]
	public Transform TitleVFXContainer; // 0x48

	// Methods

	// RVA: 0x1DEF534 Offset: 0x1DEF534 VA: 0x1DEF534 Slot: 4
	public virtual void OnInit() { }

	// RVA: 0x1DEF768 Offset: 0x1DEF768 VA: 0x1DEF768
	private void OnAnimPlayBtnClick() { }

	// RVA: 0x1DEF820 Offset: 0x1DEF820 VA: 0x1DEF820
	private void OnCDNChangeBtnClick() { }

	// RVA: 0x1DEF8D8 Offset: 0x1DEF8D8 VA: 0x1DEF8D8
	public void .ctor() { }
}
