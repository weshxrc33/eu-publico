// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILaunchTagIntroduceItemController : UIBaseController // TypeDefIndex: 17366
{

	// Fields
	private UILaunchTagIntroduceItemView m_View; // 0xB0
	private UILaunchTagIntroduceItemController.EIntroduceIndex m_Index; // 0xB8
	private static readonly Color Color_Select; // 0x0
	private static readonly Color Color_UnSelect; // 0x10

	// Methods

	// RVA: 0x2220548 Offset: 0x2220548 VA: 0x2220548
	public static ResourceID GetResourceID() { }

	// RVA: 0x22205F4 Offset: 0x22205F4 VA: 0x22205F4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2220828 Offset: 0x2220828 VA: 0x2220828
	private void OnBtnClick() { }

	// RVA: 0x2220954 Offset: 0x2220954 VA: 0x2220954
	public void SetViewData(UILaunchTagIntroduceItemController.EIntroduceIndex privilegeIndex) { }

	// RVA: 0x2220B60 Offset: 0x2220B60 VA: 0x2220B60
	public void RefreshLabelColor(UILaunchTagIntroduceItemController.EIntroduceIndex curSelect) { }

	// RVA: 0x2220C80 Offset: 0x2220C80 VA: 0x2220C80
	public void .ctor() { }

	// RVA: 0x2220D08 Offset: 0x2220D08 VA: 0x2220D08
	private static void .cctor() { }

	// RVA: 0x2220D88 Offset: 0x2220D88 VA: 0x2220D88
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EIntroduceIndex // TypeDefIndex: 17365
{

	// Fields
	public int value__; // 0x0
	public const UILaunchTagIntroduceItemController.EIntroduceIndex HowTo = 0;
	public const UILaunchTagIntroduceItemController.EIntroduceIndex Profile = 1;
	public const UILaunchTagIntroduceItemController.EIntroduceIndex Team = 2;
	public const UILaunchTagIntroduceItemController.EIntroduceIndex Leaderboard = 3;
	public const UILaunchTagIntroduceItemController.EIntroduceIndex UPLIMIT = 4;
}
