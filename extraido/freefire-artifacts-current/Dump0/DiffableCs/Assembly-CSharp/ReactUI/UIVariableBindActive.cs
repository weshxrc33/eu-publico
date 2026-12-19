// Dll : Assembly-CSharp.dll
// Namespace: ReactUI
[AddComponentMenu("ReactUI/UI/Bind/Variable Bind Active")]
public sealed class UIVariableBindActive : UIVariableBindBool // TypeDefIndex: 2493
{

	// Fields
	[SerializeField]
	private UIVariableBindActive.TransitionModeEnum transitionMode; // 0x54
	[SerializeField]
	private float transitionTime; // 0x58

	// Methods

	// RVA: 0x231C8C4 Offset: 0x231C8C4 VA: 0x231C8C4 Slot: 10
	protected override void OnValueChanged() { }

	// RVA: 0x231CAEC Offset: 0x231CAEC VA: 0x231CAEC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum TransitionModeEnum // TypeDefIndex: 2492
{

	// Fields
	public int value__; // 0x0
	public const UIVariableBindActive.TransitionModeEnum Instant = 0;
	public const UIVariableBindActive.TransitionModeEnum Fade = 1;
}
