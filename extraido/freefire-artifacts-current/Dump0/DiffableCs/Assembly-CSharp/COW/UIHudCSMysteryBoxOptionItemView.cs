// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("UIHudCSMysteryBoxOptionItemView")]
public class UIHudCSMysteryBoxOptionItemView : MonoBehaviour // TypeDefIndex: 16268
{

	// Fields
	public UIToggleButton ItemBtn; // 0x20
	public UILabel ItemName; // 0x28
	public UISprite ItemSprite; // 0x30
	public UIButton HelpBtn; // 0x38
	public GameObject SelectedHL; // 0x40
	private UIHudCSMysteryBoxOptionItemView.MysterBoxData m_BoxData; // 0x48
	private UIHudCommonlTipsController m_CurrentTips; // 0x50

	// Methods

	// RVA: 0x1CC870C Offset: 0x1CC870C VA: 0x1CC870C
	private void Awake() { }

	// RVA: 0x1CC8934 Offset: 0x1CC8934 VA: 0x1CC8934
	private void OnDestroy() { }

	// RVA: 0x1CC8AE4 Offset: 0x1CC8AE4 VA: 0x1CC8AE4
	public void SetUIData(UIHudCSMysteryBoxOptionItemView.MysterBoxData data) { }

	// RVA: 0x1CC8CC4 Offset: 0x1CC8CC4 VA: 0x1CC8CC4
	private void OnItemBtnClick() { }

	// RVA: 0x1CC8DD0 Offset: 0x1CC8DD0 VA: 0x1CC8DD0
	private void OnHelpBtnClick() { }

	// RVA: 0x1CC9068 Offset: 0x1CC9068 VA: 0x1CC9068
	private void OnOptionSelected(UIHudCSMysteryBoxOptionItemView.MysterBoxData ctx) { }

	// RVA: 0x1CC90D0 Offset: 0x1CC90D0 VA: 0x1CC90D0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class MysterBoxData : IEventContext // TypeDefIndex: 16267
{

	// Fields
	public uint boxItemID; // 0x10
	public uint boxUniqueID; // 0x14
	public uint boxIndexID; // 0x18
	public uint itemID; // 0x1C

	// Methods

	// RVA: 0x1CC90D8 Offset: 0x1CC90D8 VA: 0x1CC90D8
	public void .ctor() { }
}
