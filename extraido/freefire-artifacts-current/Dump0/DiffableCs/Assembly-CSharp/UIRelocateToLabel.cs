// Dll : Assembly-CSharp.dll
// Namespace: 
[ExecuteInEditMode]
public class UIRelocateToLabel : MonoBehaviour // TypeDefIndex: 885
{

	// Fields
	[SerializeField]
	private UIRelocateToLabel.RelocateUpdate UpdateMode; // 0x20
	[SerializeField]
	private UIRelocateToLabel.RelocatePosition LocatePosition; // 0x24
	[SerializeField]
	private UILabel toLabel; // 0x28
	private UIWidget target; // 0x30
	private string lastText; // 0x38

	// Methods

	// RVA: 0x15800B8 Offset: 0x15800B8 VA: 0x15800B8
	private void Start() { }

	// RVA: 0x1580384 Offset: 0x1580384 VA: 0x1580384
	private void Update() { }

	// RVA: 0x1580140 Offset: 0x1580140 VA: 0x1580140
	private void UpdatePosition() { }

	// RVA: 0x1580440 Offset: 0x1580440 VA: 0x1580440
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum RelocateUpdate // TypeDefIndex: 883
{

	// Fields
	public int value__; // 0x0
	public const UIRelocateToLabel.RelocateUpdate AtStart = 0;
	public const UIRelocateToLabel.RelocateUpdate InUpdate = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum RelocatePosition // TypeDefIndex: 884
{

	// Fields
	public int value__; // 0x0
	public const UIRelocateToLabel.RelocatePosition ToLeft = 0;
	public const UIRelocateToLabel.RelocatePosition ToRight = 1;
}
