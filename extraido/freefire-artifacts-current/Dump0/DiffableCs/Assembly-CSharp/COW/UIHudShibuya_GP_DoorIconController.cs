// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudShibuya_GP_DoorIconController : UIBaseController // TypeDefIndex: 17168
{

	// Fields
	private UIHudShibuya_GP_DoorIconView m_View; // 0xB0
	public int EndTime; // 0xB8
	public uint DoorConfigId; // 0xBC
	public uint TargetDoorConfigId; // 0xC0
	public OEHLIDJOLCA Action; // 0xC4
	private MutableString m_CountStr; // 0xC8
	private byte m_CurPlayerTeamId; // 0xD0
	private Dictionary<HMGPJFPFGNN, uint> m_TeammateTag; // 0xD8

	// Methods

	// RVA: 0x2112C5C Offset: 0x2112C5C VA: 0x2112C5C
	public static ResourceID GetResourceID() { }

	// RVA: 0x2112D08 Offset: 0x2112D08 VA: 0x2112D08 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2112F90 Offset: 0x2112F90 VA: 0x2112F90
	public void SetData(uint doorConfigId, int endTime, uint targetDoorConfigId, OEHLIDJOLCA action) { }

	// RVA: 0x2113100 Offset: 0x2113100 VA: 0x2113100 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2113324 Offset: 0x2113324 VA: 0x2113324
	private void RefreshTeammateTag(LeaveIIVFloatingLandDoorChangeContext ctx) { }

	// RVA: 0x2113920 Offset: 0x2113920 VA: 0x2113920
	private void RefreshTagPos() { }

	// RVA: 0x2113BD4 Offset: 0x2113BD4 VA: 0x2113BD4
	private void Update() { }

	// RVA: 0x2113EBC Offset: 0x2113EBC VA: 0x2113EBC
	public void .ctor() { }

	// RVA: 0x2113F74 Offset: 0x2113F74 VA: 0x2113F74
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2113F7C Offset: 0x2113F7C VA: 0x2113F7C
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 17166
{

	// Fields
	public static readonly UIHudShibuya_GP_DoorIconController.<>c <>9; // 0x0
	public static Comparison<UIHudIIVTeleportDoorIconTeammateTag> <>9__13_0; // 0x8

	// Methods

	// RVA: 0x2113F84 Offset: 0x2113F84 VA: 0x2113F84
	private static void .cctor() { }

	// RVA: 0x2113FE8 Offset: 0x2113FE8 VA: 0x2113FE8
	public void .ctor() { }

	// RVA: 0x2113FF0 Offset: 0x2113FF0 VA: 0x2113FF0
	internal int <RefreshTagPos>b__13_0(UIHudIIVTeleportDoorIconTeammateTag a, UIHudIIVTeleportDoorIconTeammateTag b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass12_0 // TypeDefIndex: 17167
{

	// Fields
	public HMGPJFPFGNN playerID; // 0x10
	public UIHudShibuya_GP_DoorIconController <>4__this; // 0x28

	// Methods

	// RVA: 0x2113918 Offset: 0x2113918 VA: 0x2113918
	public void .ctor() { }

	// RVA: 0x211401C Offset: 0x211401C VA: 0x211401C
	internal void <RefreshTeammateTag>b__0(uint uniqueID, ResourceID vfxResID, GameObject instance) { }
}
