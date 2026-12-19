// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Lean.Touch
public class LeanSelectable : MonoBehaviour // TypeDefIndex: 42097
{

	// Fields
	[Tooltip("Is this GameObject currently selected? NOTE: Don't modify this from the inspector")]
	public bool IsSelected; // 0x20
	[HideInInspector]
	public LeanFinger SelectingFinger; // 0x28
	public LeanSelectable.LeanFingerEvent OnSelect; // 0x30
	public LeanSelectable.LeanFingerEvent OnSelectUp; // 0x38
	public UnityEvent OnDeselect; // 0x40

	// Methods

	[ContextMenu("Select")]
	// RVA: 0x14735F0 Offset: 0x14735F0 VA: 0x14735F0
	public void Select() { }

	// RVA: 0x1473660 Offset: 0x1473660 VA: 0x1473660
	public void Select(LeanFinger finger) { }

	[ContextMenu("Deselect")]
	// RVA: 0x14736DC Offset: 0x14736DC VA: 0x14736DC
	public void Deselect() { }

	// RVA: 0x1473760 Offset: 0x1473760 VA: 0x1473760 Slot: 4
	protected virtual void OnEnable() { }

	// RVA: 0x14738A4 Offset: 0x14738A4 VA: 0x14738A4 Slot: 5
	protected virtual void OnDisable() { }

	// RVA: 0x14739E8 Offset: 0x14739E8 VA: 0x14739E8
	private void OnFingerUp(LeanFinger finger) { }

	// RVA: 0x1473A78 Offset: 0x1473A78 VA: 0x1473A78
	public void .ctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[Serializable]
public class LeanFingerEvent : UnityEvent<LeanFinger> // TypeDefIndex: 42096
{

	// Methods

	// RVA: 0x1473A80 Offset: 0x1473A80 VA: 0x1473A80
	public void .ctor() { }
}
