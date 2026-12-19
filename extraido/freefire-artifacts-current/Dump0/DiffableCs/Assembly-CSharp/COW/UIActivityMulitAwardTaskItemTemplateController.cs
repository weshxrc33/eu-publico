// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIActivityMulitAwardTaskItemTemplateController : UIActivityOperationCdnController, IUIActivityTask // TypeDefIndex: 15368
{

	// Fields
	[CompilerGenerated]
	private uint <TemplateGroupId>k__BackingField; // 0xAC
	private List<ClientActivityDesc> m_DescList; // 0xB0
	private UIActivityMulitAwardTaskItemTemplateView m_View; // 0xB8
	private UIModelActivity m_Model; // 0xC0
	private List<UIStandardItemMiniController> m_ItemList; // 0xC8
	private List<GameObject> mSymbolList; // 0xD0
	private List<AwardDesc> m_Rewards; // 0xD8
	private EActivity.State m_State; // 0xE0
	private UIModelActivity.ActivityOperateStatus m_OperateStatus; // 0xE4
	private UIActivityOperationCdnController.OperationCdnGo m_Op; // 0xE8
	private uint m_CountdownTickId; // 0x160
	[CompilerGenerated]
	private bool <ShowModel>k__BackingField; // 0x164
	private uint DelayCallID; // 0x168

	// Properties
	public uint TemplateGroupId { get; set; }
	public GameObject RootObject { get; }
	public uint ItemType { get; }
	public bool ShowModel { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x1962678 Offset: 0x1962678 VA: 0x1962678
	public uint get_TemplateGroupId() { }

	[CompilerGenerated]
	// RVA: 0x1962680 Offset: 0x1962680 VA: 0x1962680
	public void set_TemplateGroupId(uint value) { }

	// RVA: 0x1962688 Offset: 0x1962688 VA: 0x1962688 Slot: 69
	public EActivity.State GetState() { }

	// RVA: 0x19626E0 Offset: 0x19626E0 VA: 0x19626E0 Slot: 60
	public uint GetRewardActivityId() { }

	// RVA: 0x19627A0 Offset: 0x19627A0 VA: 0x19627A0 Slot: 56
	public GameObject get_RootObject() { }

	// RVA: 0x19627FC Offset: 0x19627FC VA: 0x19627FC Slot: 59
	public uint get_ItemType() { }

	[CompilerGenerated]
	// RVA: 0x1962854 Offset: 0x1962854 VA: 0x1962854 Slot: 58
	public void set_ShowModel(bool value) { }

	[CompilerGenerated]
	// RVA: 0x196285C Offset: 0x196285C VA: 0x196285C Slot: 57
	public bool get_ShowModel() { }

	// RVA: 0x1962864 Offset: 0x1962864 VA: 0x1962864
	public static ResourceID GetResourceID() { }

	// RVA: 0x1962910 Offset: 0x1962910 VA: 0x1962910 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1962B90 Offset: 0x1962B90 VA: 0x1962B90 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1962DC8 Offset: 0x1962DC8 VA: 0x1962DC8 Slot: 64
	public void PlayShowAnimation(int index) { }

	// RVA: 0x1962F4C Offset: 0x1962F4C VA: 0x1962F4C Slot: 63
	public void SetData(List<ClientActivityDesc> list, int index) { }

	// RVA: 0x1963E98 Offset: 0x1963E98 VA: 0x1963E98
	private void ApplyMissionBgCdn() { }

	// RVA: 0x1963CD0 Offset: 0x1963CD0 VA: 0x1963CD0
	private void BuildOperationCdnGo() { }

	// RVA: 0x1964BA8 Offset: 0x1964BA8 VA: 0x1964BA8 Slot: 65
	public void Reload() { }

	// RVA: 0x19640D0 Offset: 0x19640D0 VA: 0x19640D0
	public void RefreshItemState() { }

	// RVA: 0x19637F0 Offset: 0x19637F0 VA: 0x19637F0
	private void CreateAwardItems(List<AwardDesc> awards) { }

	// RVA: 0x1965F04 Offset: 0x1965F04 VA: 0x1965F04 Slot: 61
	public void ResetUI() { }

	// RVA: 0x1966264 Offset: 0x1966264 VA: 0x1966264 Slot: 70
	protected virtual void OnOperate() { }

	// RVA: 0x1966854 Offset: 0x1966854 VA: 0x1966854 Slot: 68
	public void SetScrollView(UIScrollView scrollView) { }

	// RVA: 0x19651F8 Offset: 0x19651F8 VA: 0x19651F8
	private void StartCountdownTick(ulong startTime) { }

	// RVA: 0x1962D14 Offset: 0x1962D14 VA: 0x1962D14
	private void StopCountdownTick() { }

	// RVA: 0x19668D0 Offset: 0x19668D0 VA: 0x19668D0
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1966AC4 Offset: 0x1966AC4 VA: 0x1966AC4
	private void <PlayShowAnimation>b__28_0() { }

	// RVA: 0x1966AF0 Offset: 0x1966AF0 VA: 0x1966AF0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1966AF8 Offset: 0x1966AF8 VA: 0x1966AF8
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass34_0 // TypeDefIndex: 15366
{

	// Fields
	public AwardDesc award; // 0x10

	// Methods

	// RVA: 0x1965EFC Offset: 0x1965EFC VA: 0x1965EFC
	public void .ctor() { }

	// RVA: 0x1966B00 Offset: 0x1966B00 VA: 0x1966B00
	internal void <CreateAwardItems>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass38_0 // TypeDefIndex: 15367
{

	// Fields
	public ulong startTime; // 0x10
	public UIActivityMulitAwardTaskItemTemplateController <>4__this; // 0x18

	// Methods

	// RVA: 0x19668C8 Offset: 0x19668C8 VA: 0x19668C8
	public void .ctor() { }

	// RVA: 0x1966C10 Offset: 0x1966C10 VA: 0x1966C10
	internal void <StartCountdownTick>b__0() { }
}
