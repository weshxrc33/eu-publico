// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudMatchResultItemRewardState : UIHudMatchResultStateBase // TypeDefIndex: 17786
{

	// Fields
	private List<BaseItemInfo> m_DebrisList; // 0x28
	private List<BaseItemInfo> m_CommonList; // 0x30

	// Methods

	// RVA: 0x24443D0 Offset: 0x24443D0 VA: 0x24443D0
	public void .ctor(UIHudMatchResultStateMachine machine) { }

	// RVA: 0x24444A8 Offset: 0x24444A8 VA: 0x24444A8 Slot: 5
	protected override bool OnCheck() { }

	// RVA: 0x2444504 Offset: 0x2444504 VA: 0x2444504 Slot: 6
	protected override bool OnEnter() { }

	// RVA: 0x2444894 Offset: 0x2444894 VA: 0x2444894 Slot: 7
	protected override void OnFinish() { }

	// RVA: 0x2444934 Offset: 0x2444934 VA: 0x2444934 Slot: 8
	protected override void OnExit() { }

	// RVA: 0x2444A44 Offset: 0x2444A44 VA: 0x2444A44
	public bool <>iFixBaseProxy_OnCheck() { }

	// RVA: 0x2444AA0 Offset: 0x2444AA0 VA: 0x2444AA0
	public bool <>iFixBaseProxy_OnEnter() { }

	// RVA: 0x2444AFC Offset: 0x2444AFC VA: 0x2444AFC
	public void <>iFixBaseProxy_OnFinish() { }

	// RVA: 0x2444B58 Offset: 0x2444B58 VA: 0x2444B58
	public void <>iFixBaseProxy_OnExit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 17785
{

	// Fields
	public static readonly UIHudMatchResultItemRewardState.<>c <>9; // 0x0
	public static Converter<BaseItemInfo, CommonRewardItemInfo> <>9__4_0; // 0x8
	public static Converter<BaseItemInfo, CommonRewardItemInfo> <>9__4_1; // 0x10

	// Methods

	// RVA: 0x2444BB4 Offset: 0x2444BB4 VA: 0x2444BB4
	private static void .cctor() { }

	// RVA: 0x2444C18 Offset: 0x2444C18 VA: 0x2444C18
	public void .ctor() { }

	// RVA: 0x2444C20 Offset: 0x2444C20 VA: 0x2444C20
	internal CommonRewardItemInfo <OnEnter>b__4_0(BaseItemInfo item) { }

	// RVA: 0x2444C2C Offset: 0x2444C2C VA: 0x2444C2C
	internal CommonRewardItemInfo <OnEnter>b__4_1(BaseItemInfo item) { }
}
