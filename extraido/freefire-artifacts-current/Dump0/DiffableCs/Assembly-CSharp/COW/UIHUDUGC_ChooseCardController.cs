// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHUDUGC_ChooseCardController : UIHUDUGC_InternalHudController // TypeDefIndex: 19563
{

	// Fields
	private UIHUDUGC_ChooseCardView m_View; // 0xC8
	private UGCChooseCardHudRepItem m_Component; // 0xD0
	private UIHUDUGC_ChooseCardItemController m_SelectedItem; // 0xD8
	private float m_CountDownTimeS; // 0xE0
	private int m_LastCountDownTimeS; // 0xE4
	private const int MAX_FIXS_COUNT = 3;
	private List<UIHUDUGC_ChooseCardItemController.ItemData> m_ItemDataList; // 0xE8

	// Methods

	// RVA: 0x2C39EA8 Offset: 0x2C39EA8 VA: 0x2C39EA8
	public static ResourceID GetResourceID() { }

	// RVA: 0x2C39F54 Offset: 0x2C39F54 VA: 0x2C39F54 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2C3A29C Offset: 0x2C3A29C VA: 0x2C3A29C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2C3A31C Offset: 0x2C3A31C VA: 0x2C3A31C Slot: 58
	public override void SetEntityID(string entityID) { }

	// RVA: 0x2C3A838 Offset: 0x2C3A838 VA: 0x2C3A838 Slot: 59
	public override void DestroyEntity() { }

	// RVA: 0x2C3A8C8 Offset: 0x2C3A8C8 VA: 0x2C3A8C8
	private void Update() { }

	// RVA: 0x2C3AB44 Offset: 0x2C3AB44 VA: 0x2C3AB44
	private string GetText(string key, object[] param) { }

	// RVA: 0x2C3AD70 Offset: 0x2C3AD70 VA: 0x2C3AD70
	private void OnClickSpaceBtn() { }

	// RVA: 0x2C3AF94 Offset: 0x2C3AF94 VA: 0x2C3AF94
	private void OnClickButton(string buttonName) { }

	// RVA: 0x2C3B1AC Offset: 0x2C3B1AC VA: 0x2C3B1AC
	private void OnClickItem(string itemName) { }

	// RVA: 0x2C3B3C4 Offset: 0x2C3B3C4 VA: 0x2C3B3C4
	private void RefreshItemList() { }

	// RVA: 0x2C3BA90 Offset: 0x2C3BA90 VA: 0x2C3BA90
	private void CheckSelectedItem() { }

	// RVA: 0x2C3BC18 Offset: 0x2C3BC18 VA: 0x2C3BC18
	private void OnSelectedItem(UIHUDUGC_ChooseCardItemController item) { }

	// RVA: 0x2C3BE08 Offset: 0x2C3BE08 VA: 0x2C3BE08
	private void OnOpenStateChanged(bool cur) { }

	// RVA: 0x2C3BE78 Offset: 0x2C3BE78 VA: 0x2C3BE78
	private void OnCountDownKeyChanged(string cur) { }

	// RVA: 0x2C3BFD8 Offset: 0x2C3BFD8 VA: 0x2C3BFD8
	private void OnCountDownChanged(int cur) { }

	// RVA: 0x2C3C14C Offset: 0x2C3C14C VA: 0x2C3C14C
	private void OnDescriptionKeyChanged(string cur) { }

	// RVA: 0x2C3C23C Offset: 0x2C3C23C VA: 0x2C3C23C
	private void OnDescriptionParamsChanged(List<object> cur) { }

	// RVA: 0x2C3C330 Offset: 0x2C3C330 VA: 0x2C3C330
	private void OnItemBGSpritesChanged(List<object> cur) { }

	// RVA: 0x2C3C5A8 Offset: 0x2C3C5A8 VA: 0x2C3C5A8
	private void OnItemBGColorChanged(List<object> cur) { }

	// RVA: 0x2C3C800 Offset: 0x2C3C800 VA: 0x2C3C800
	private void OnItemIconSpritesChanged(List<object> cur) { }

	// RVA: 0x2C3CA70 Offset: 0x2C3CA70 VA: 0x2C3CA70
	private void OnItemNamesChanged(List<object> cur) { }

	// RVA: 0x2C3CCF8 Offset: 0x2C3CCF8 VA: 0x2C3CCF8
	private void OnItemDescsChanged(List<object> cur) { }

	// RVA: 0x2C3BAFC Offset: 0x2C3BAFC VA: 0x2C3BAFC
	private void OnSelectItemIndexChanged(int cur) { }

	// RVA: 0x2C3CF80 Offset: 0x2C3CF80 VA: 0x2C3CF80
	private void OnButtonNamesChanged(List<object> cur) { }

	// RVA: 0x2C3D3C8 Offset: 0x2C3D3C8 VA: 0x2C3D3C8
	private void OnButtonColorsChanged(List<object> cur) { }

	// RVA: 0x2C3D854 Offset: 0x2C3D854 VA: 0x2C3D854
	private void OnLocSwitchChanged(bool switchOn) { }

	// RVA: 0x2C3DDA0 Offset: 0x2C3DDA0 VA: 0x2C3DDA0
	public void .ctor() { }

	// RVA: 0x2C3DE2C Offset: 0x2C3DE2C VA: 0x2C3DE2C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2C3DE34 Offset: 0x2C3DE34 VA: 0x2C3DE34
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x2C3DE3C Offset: 0x2C3DE3C VA: 0x2C3DE3C
	public void <>iFixBaseProxy_SetEntityID(string P0) { }

	// RVA: 0x2C3DE44 Offset: 0x2C3DE44 VA: 0x2C3DE44
	public void <>iFixBaseProxy_DestroyEntity() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class ButtonView : MonoBehaviour // TypeDefIndex: 19560
{

	// Fields
	public UIButton button; // 0x20
	public UILabel label; // 0x28

	// Methods

	// RVA: 0x2C3DE4C Offset: 0x2C3DE4C VA: 0x2C3DE4C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass32_0 // TypeDefIndex: 19561
{

	// Fields
	public Transform trans; // 0x10
	public UIHUDUGC_ChooseCardController <>4__this; // 0x18

	// Methods

	// RVA: 0x2C3D3C0 Offset: 0x2C3D3C0 VA: 0x2C3D3C0
	public void .ctor() { }

	// RVA: 0x2C3DE54 Offset: 0x2C3DE54 VA: 0x2C3DE54
	internal void <OnButtonNamesChanged>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass33_0 // TypeDefIndex: 19562
{

	// Fields
	public Transform trans; // 0x10
	public UIHUDUGC_ChooseCardController <>4__this; // 0x18

	// Methods

	// RVA: 0x2C3D84C Offset: 0x2C3D84C VA: 0x2C3D84C
	public void .ctor() { }

	// RVA: 0x2C3DE94 Offset: 0x2C3DE94 VA: 0x2C3DE94
	internal void <OnButtonColorsChanged>b__0() { }
}
