// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIHudSceneEditMessageReservationItemController : UIBaseController // TypeDefIndex: 18748
{

	// Fields
	private UIHudSceneEditMessageReservationItemView m_View; // 0xB0
	private UIModelTeamReserve m_Model; // 0xB8
	private FriendAccountInfo m_Friend; // 0xC0
	private UIModelLadderMatch m_ModelLadderMatch; // 0xC8
	private UIModelCSLadderMatch m_ModelCSLadderMatch; // 0xD0
	private string m_ReservationStr; // 0xD8
	private uint m_DelayCallExpired; // 0xE0
	private Vector3 m_DefaultRankScale; // 0xE4

	// Methods

	// RVA: 0x28C4ADC Offset: 0x28C4ADC VA: 0x28C4ADC
	public static ResourceID GetResourceID() { }

	// RVA: 0x28C4B90 Offset: 0x28C4B90 VA: 0x28C4B90 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x28C5064 Offset: 0x28C5064 VA: 0x28C5064 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x28C4F80 Offset: 0x28C4F80 VA: 0x28C4F80
	private void InitView() { }

	// RVA: 0x28C416C Offset: 0x28C416C VA: 0x28C416C
	public void SetData(ulong id, ReserveReplyStatus status) { }

	// RVA: 0x28C5134 Offset: 0x28C5134 VA: 0x28C5134
	private void OnAgreeBtnClick() { }

	// RVA: 0x28C5414 Offset: 0x28C5414 VA: 0x28C5414
	private void OnRejectBtnClick() { }

	// RVA: 0x28C51B8 Offset: 0x28C51B8 VA: 0x28C51B8
	private void AfterAgreen() { }

	// RVA: 0x28C5490 Offset: 0x28C5490 VA: 0x28C5490
	public void .ctor() { }

	// RVA: 0x28C554C Offset: 0x28C554C VA: 0x28C554C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x28C5554 Offset: 0x28C5554 VA: 0x28C5554
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 18746
{

	// Fields
	public static readonly UIHudSceneEditMessageReservationItemController.<>c <>9; // 0x0
	public static Action <>9__15_0; // 0x8

	// Methods

	// RVA: 0x28C555C Offset: 0x28C555C VA: 0x28C555C
	private static void .cctor() { }

	// RVA: 0x28C55C0 Offset: 0x28C55C0 VA: 0x28C55C0
	public void .ctor() { }

	// RVA: 0x28C55C8 Offset: 0x28C55C8 VA: 0x28C55C8
	internal void <AfterAgreen>b__15_0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass12_0 // TypeDefIndex: 18747
{

	// Fields
	public ReserveReplyStatus status; // 0x10
	public UIHudSceneEditMessageReservationItemController <>4__this; // 0x18

	// Methods

	// RVA: 0x28C512C Offset: 0x28C512C VA: 0x28C512C
	public void .ctor() { }

	// RVA: 0x28C565C Offset: 0x28C565C VA: 0x28C565C
	internal void <SetData>b__0() { }
}
