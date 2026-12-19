// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIMysteryShopButtonController : UIBaseController // TypeDefIndex: 18068
{

	// Fields
	private const string EnabledBackgroundSprite = "UI_MysteryShop_bt01";
	private const string DisabledBackgroundSprite = "UI_MysteryShop_bt02";
	private const float HiddenShareLabelOffsetX = -11;
	private UIMysteryShopButtonView m_View; // 0xB0
	private Action m_OnClick; // 0xB8
	private Action m_OnReGoShopClick; // 0xC0
	private Vector3 m_OriginalLabelPosition; // 0xC8

	// Methods

	// RVA: 0x261130C Offset: 0x261130C VA: 0x261130C
	public static ResourceID GetResourceID() { }

	// RVA: 0x26113C0 Offset: 0x26113C0 VA: 0x26113C0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2611A18 Offset: 0x2611A18 VA: 0x2611A18
	public void SetClickCallback(Action onClick) { }

	// RVA: 0x2611A88 Offset: 0x2611A88 VA: 0x2611A88
	public void SetReGoShopClickCallback(Action onClick) { }

	// RVA: 0x26116FC Offset: 0x26116FC VA: 0x26116FC
	public void SetRedrawMode(bool showRedraw) { }

	// RVA: 0x2611AF8 Offset: 0x2611AF8 VA: 0x2611AF8
	public void SetTextKey(string textKey) { }

	// RVA: 0x2611BC4 Offset: 0x2611BC4 VA: 0x2611BC4
	public void SetText(string text) { }

	// RVA: 0x2611C40 Offset: 0x2611C40 VA: 0x2611C40
	public void SetShowShareSprite(bool show) { }

	// RVA: 0x26117E8 Offset: 0x26117E8 VA: 0x26117E8
	public void SetEnabled(bool enabled) { }

	// RVA: 0x2611954 Offset: 0x2611954 VA: 0x2611954
	public void SetSaoguangVisible(bool visible) { }

	// RVA: 0x2611DB4 Offset: 0x2611DB4 VA: 0x2611DB4
	private void OnReGoShopClick() { }

	// RVA: 0x2611E30 Offset: 0x2611E30 VA: 0x2611E30
	private void OnClick() { }

	// RVA: 0x2611EAC Offset: 0x2611EAC VA: 0x2611EAC
	public void .ctor() { }

	// RVA: 0x2611F34 Offset: 0x2611F34 VA: 0x2611F34
	public void <>iFixBaseProxy_OnUIInit() { }
}
