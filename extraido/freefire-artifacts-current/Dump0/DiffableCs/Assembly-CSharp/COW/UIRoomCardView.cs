// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIRoomCardView : MonoBehaviour // TypeDefIndex: 24515
{

	// Fields
	public UIButton Button; // 0x20
	public UILabel Label; // 0x28
	public UISprite Sprite; // 0x30
	public UIWidget Widget; // 0x38
	public BoxCollider ButtonCollider; // 0x40
	public Transform Container; // 0x48
	public UISprite Tag; // 0x50
	private UICountDownLabel m_CountDownLabel; // 0x58
	private UIModelInventory m_ModelInventory; // 0x60
	private BaseItemInfo m_CardItemInfo; // 0x68
	private EInventory.ItemSubType m_ItemSubType; // 0x70

	// Methods

	// RVA: 0x4429864 Offset: 0x4429864 VA: 0x4429864
	public void SetActive(bool active) { }

	// RVA: 0x44298D8 Offset: 0x44298D8 VA: 0x44298D8
	public void Init(EInventory.ItemSubType type, bool showTime) { }

	// RVA: 0x4429AA4 Offset: 0x4429AA4 VA: 0x4429AA4
	private void OnBtnClick() { }

	// RVA: 0x442A0D4 Offset: 0x442A0D4 VA: 0x442A0D4
	public void RefreshLabel(EInventory.ItemSubType type, bool showTime) { }

	// RVA: 0x442A844 Offset: 0x442A844 VA: 0x442A844
	public void RefreshCount(EInventory.ItemSubType type, bool unlimited) { }

	// RVA: 0x442ABC8 Offset: 0x442ABC8 VA: 0x442ABC8
	public void UpdateWidget(uint padding = 0) { }

	// RVA: 0x442A5A8 Offset: 0x442A5A8 VA: 0x442A5A8
	private void UpdateItemData(EInventory.ItemSubType type, bool showTime) { }

	// RVA: 0x442ADCC Offset: 0x442ADCC VA: 0x442ADCC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass14_0 // TypeDefIndex: 24514
{

	// Fields
	public UIRoomCardView <>4__this; // 0x10
	public EInventory.ItemSubType type; // 0x18

	// Methods

	// RVA: 0x442A5A0 Offset: 0x442A5A0 VA: 0x442A5A0
	public void .ctor() { }

	// RVA: 0x442ADD4 Offset: 0x442ADD4 VA: 0x442ADD4
	internal void <RefreshLabel>b__0() { }
}
