// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIInventoryTeammateItemGiven : MonoBehaviour // TypeDefIndex: 24427
{

	// Fields
	public UIInventoryItemDragDropContainer Container; // 0x20
	public GameObject NormalNode; // 0x28
	public UILabel NormalIndex; // 0x30
	public UILabel NormalName; // 0x38
	public UISprite NormalBg; // 0x40
	public GameObject EnableNode; // 0x48
	public UILabel EnableName; // 0x50
	public UISprite EnableBg; // 0x58
	public GameObject BagFullNode; // 0x60
	public UILabel BagFullName; // 0x68
	public UISprite BagFullBg; // 0x70
	public GameObject DisableNode; // 0x78
	public UILabel DisableIndex; // 0x80
	public UILabel DisableName; // 0x88
	public UISprite DisableBg; // 0x90
	private UIInventoryTeammateItemGiven.EState m_CurState; // 0x98
	[HideInInspector]
	public int TeamIndex; // 0x9C

	// Methods

	// RVA: 0x439D650 Offset: 0x439D650 VA: 0x439D650
	public void SetState(UIInventoryTeammateItemGiven.EState state) { }

	// RVA: 0x439D72C Offset: 0x439D72C VA: 0x439D72C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EState // TypeDefIndex: 24426
{

	// Fields
	public int value__; // 0x0
	public const UIInventoryTeammateItemGiven.EState EState_None = 0;
	public const UIInventoryTeammateItemGiven.EState EState_Normal = 1;
	public const UIInventoryTeammateItemGiven.EState EState_Enabled = 2;
	public const UIInventoryTeammateItemGiven.EState EState_BagFull = 3;
	public const UIInventoryTeammateItemGiven.EState EState_Disabled = 4;
}
