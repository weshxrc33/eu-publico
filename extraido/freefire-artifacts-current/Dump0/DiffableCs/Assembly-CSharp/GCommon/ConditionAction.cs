// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class ConditionAction : IObjectPoolCallback // TypeDefIndex: 38860
{

	// Fields
	private static int GUID_INDEX; // 0x0
	private ConditionAction.ActionHandler m_actionHandler; // 0x10
	private List<ConditionAction.ConditionHandler> m_actionConditionHandlers; // 0x18
	private List<ConditionAction.ConditionHandler> m_cancelConditionHandlers; // 0x20
	[CompilerGenerated]
	private ConditionAction.State <state>k__BackingField; // 0x28
	[CompilerGenerated]
	private int <GUID>k__BackingField; // 0x2C
	private bool m_IsInPool; // 0x30
	private float m_lastCheckConditionTime; // 0x34
	private float m_checkConditionInterval; // 0x38

	// Properties
	public ConditionAction.State state { get; set; }
	public int GUID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x7174098 Offset: 0x7174098 VA: 0x7174098
	public ConditionAction.State get_state() { }

	[CompilerGenerated]
	// RVA: 0x71740A0 Offset: 0x71740A0 VA: 0x71740A0
	private void set_state(ConditionAction.State value) { }

	[CompilerGenerated]
	// RVA: 0x71740A8 Offset: 0x71740A8 VA: 0x71740A8
	public int get_GUID() { }

	[CompilerGenerated]
	// RVA: 0x71740B0 Offset: 0x71740B0 VA: 0x71740B0
	private void set_GUID(int value) { }

	// RVA: 0x71740B8 Offset: 0x71740B8 VA: 0x71740B8
	public void .ctor() { }

	// RVA: 0x7174180 Offset: 0x7174180 VA: 0x7174180 Slot: 4
	public void OnAllocated() { }

	// RVA: 0x7174208 Offset: 0x7174208 VA: 0x7174208 Slot: 5
	public void OnCollected() { }

	// RVA: 0x71742D0 Offset: 0x71742D0 VA: 0x71742D0 Slot: 6
	public bool IsInPool() { }

	// RVA: 0x71742D8 Offset: 0x71742D8 VA: 0x71742D8
	public void RunOneFrame() { }

	// RVA: 0x717445C Offset: 0x717445C VA: 0x717445C
	public ConditionAction SetAction(ConditionAction.ActionHandler callbackActionHandler) { }

	// RVA: 0x7174484 Offset: 0x7174484 VA: 0x7174484
	public ConditionAction When(ConditionAction.ConditionHandler conditionHandler) { }

	// RVA: 0x7174564 Offset: 0x7174564 VA: 0x7174564
	public ConditionAction WhenAfterTime(float durationSecond) { }

	// RVA: 0x717472C Offset: 0x717472C VA: 0x717472C
	public ConditionAction WhenIntervalTime(float intervalSecond) { }

	// RVA: 0x7174854 Offset: 0x7174854 VA: 0x7174854
	public ConditionAction CancelWhen(ConditionAction.ConditionHandler conditionHandler) { }

	// RVA: 0x7174934 Offset: 0x7174934 VA: 0x7174934
	public ConditionAction CancelWhenAfterTime(float durationSecond) { }

	// RVA: 0x7174A5C Offset: 0x7174A5C VA: 0x7174A5C
	public ConditionAction CheckConditionInterval(float intervalSecond) { }

	// RVA: 0x7174450 Offset: 0x7174450 VA: 0x7174450
	public void Cancel() { }

	// RVA: 0x7174A64 Offset: 0x7174A64 VA: 0x7174A64
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class ActionHandler : MulticastDelegate // TypeDefIndex: 38854
{

	// Methods

	// RVA: 0x7174B34 Offset: 0x7174B34 VA: 0x7174B34
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x7174BD4 Offset: 0x7174BD4 VA: 0x7174BD4 Slot: 13
	public virtual bool Invoke();

	// RVA: 0x7174BE8 Offset: 0x7174BE8 VA: 0x7174BE8 Slot: 14
	public virtual IAsyncResult BeginInvoke(AsyncCallback callback, object object);

	// RVA: 0x7174C40 Offset: 0x7174C40 VA: 0x7174C40 Slot: 15
	public virtual bool EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class ConditionHandler : MulticastDelegate // TypeDefIndex: 38855
{

	// Methods

	// RVA: 0x717468C Offset: 0x717468C VA: 0x717468C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x7174CEC Offset: 0x7174CEC VA: 0x7174CEC Slot: 13
	public virtual bool Invoke();

	// RVA: 0x7174D00 Offset: 0x7174D00 VA: 0x7174D00 Slot: 14
	public virtual IAsyncResult BeginInvoke(AsyncCallback callback, object object);

	// RVA: 0x7174D58 Offset: 0x7174D58 VA: 0x7174D58 Slot: 15
	public virtual bool EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum State // TypeDefIndex: 38856
{

	// Fields
	public int value__; // 0x0
	public const ConditionAction.State Active = 0;
	public const ConditionAction.State DeActive = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass25_0 // TypeDefIndex: 38857
{

	// Fields
	public float startTime; // 0x10
	public float durationSecond; // 0x14

	// Methods

	// RVA: 0x7174684 Offset: 0x7174684 VA: 0x7174684
	public void .ctor() { }

	// RVA: 0x7174D84 Offset: 0x7174D84 VA: 0x7174D84
	internal bool <WhenAfterTime>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass26_0 // TypeDefIndex: 38858
{

	// Fields
	public float startTime; // 0x10
	public float intervalSecond; // 0x14

	// Methods

	// RVA: 0x717484C Offset: 0x717484C VA: 0x717484C
	public void .ctor() { }

	// RVA: 0x7174DB8 Offset: 0x7174DB8 VA: 0x7174DB8
	internal bool <WhenIntervalTime>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass28_0 // TypeDefIndex: 38859
{

	// Fields
	public float startTime; // 0x10
	public float durationSecond; // 0x14

	// Methods

	// RVA: 0x7174A54 Offset: 0x7174A54 VA: 0x7174A54
	public void .ctor() { }

	// RVA: 0x7174E08 Offset: 0x7174E08 VA: 0x7174E08
	internal bool <CancelWhenAfterTime>b__0() { }
}
