// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class ActivityAwardDescription : UIActivityOperationController // TypeDefIndex: 14743
{

	// Fields
	public UIButton OperateButton; // 0xE0
	public UISprite OperateWhite; // 0xE8
	public UISprite OperateGray; // 0xF0
	public UISprite OperateYellow; // 0xF8
	public UILabel OperateTitle; // 0x100
	public UILabel Progress; // 0x108
	public UIScrollView AwardScrollView; // 0x110
	public UIGrid AwardGrid; // 0x118
	public GameObject OperateGained; // 0x120
	public UILabel OperateGainedLabel; // 0x128
	public Animation ButtonAnimation; // 0x130
	protected ClientActivityDesc m_Desc; // 0x138
	protected UIModelActivity m_ModelActivity; // 0x140
	private UIModelActivity.ActivityOperateStatus m_OperateStatus; // 0x148
	protected bool m_Init; // 0x14C
	private List<UIStandardItemMiniController> m_CacheAwardList; // 0x150

	// Methods

	// RVA: 0x1707240 Offset: 0x1707240 VA: 0x1707240
	public static ResourceID GetVFXResourceID() { }

	// RVA: 0x17072EC Offset: 0x17072EC VA: 0x17072EC Slot: 72
	protected virtual void BindOperate() { }

	// RVA: 0x17073F0 Offset: 0x17073F0 VA: 0x17073F0
	protected void Start() { }

	// RVA: 0x17074FC Offset: 0x17074FC VA: 0x17074FC
	public void SetData(ClientActivityDesc desc) { }

	// RVA: 0x1707BF8 Offset: 0x1707BF8 VA: 0x1707BF8 Slot: 73
	protected virtual void SetOperateButtonUI() { }

	// RVA: 0x170761C Offset: 0x170761C VA: 0x170761C
	private void CreateAwards(List<AwardDesc> awards, bool big_prize) { }

	// RVA: 0x1707D6C Offset: 0x1707D6C VA: 0x1707D6C Slot: 74
	protected virtual void OnOperate() { }

	// RVA: 0x1707E50 Offset: 0x1707E50 VA: 0x1707E50
	public void Reload() { }

	// RVA: 0x1707EBC Offset: 0x1707EBC VA: 0x1707EBC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 14742
{

	// Fields
	public static readonly ActivityAwardDescription.<>c <>9; // 0x0
	public static Predicate<AwardDesc> <>9__21_0; // 0x8

	// Methods

	// RVA: 0x1707F48 Offset: 0x1707F48 VA: 0x1707F48
	private static void .cctor() { }

	// RVA: 0x1707FAC Offset: 0x1707FAC VA: 0x1707FAC
	public void .ctor() { }

	// RVA: 0x1707FB4 Offset: 0x1707FB4 VA: 0x1707FB4
	internal bool <CreateAwards>b__21_0(AwardDesc e) { }
}
