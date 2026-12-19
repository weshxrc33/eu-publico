// Dll : Assembly-CSharp.dll
// Namespace: 
[ExecuteInEditMode]
[RequireComponent]
public class UIRelocateToLabelSprite : MonoBehaviour // TypeDefIndex: 887
{

	// Fields
	[SerializeField]
	private UIRelocateToLabelSprite.RelocateUpdate UpdateMode; // 0x20
	[SerializeField]
	private UILabel toLabel; // 0x28
	[SerializeField]
	private string spriteString; // 0x30
	[SerializeField]
	private int locateSpriteIndex; // 0x38
	[SerializeField]
	private GameObject visibleObj; // 0x40
	private UIWidget target; // 0x48
	private string lastText; // 0x50

	// Properties
	public UILabel ToLabel { get; set; }
	public int LocateSpriteIndex { get; set; }
	public GameObject Obj { get; }

	// Methods

	// RVA: 0x15804B4 Offset: 0x15804B4 VA: 0x15804B4
	public void set_ToLabel(UILabel value) { }

	// RVA: 0x1580898 Offset: 0x1580898 VA: 0x1580898
	public UILabel get_ToLabel() { }

	// RVA: 0x15808A0 Offset: 0x15808A0 VA: 0x15808A0
	public void set_LocateSpriteIndex(int value) { }

	// RVA: 0x15808A8 Offset: 0x15808A8 VA: 0x15808A8
	public int get_LocateSpriteIndex() { }

	// RVA: 0x15808B0 Offset: 0x15808B0 VA: 0x15808B0
	public GameObject get_Obj() { }

	// RVA: 0x15808B8 Offset: 0x15808B8 VA: 0x15808B8
	private void Start() { }

	// RVA: 0x1580940 Offset: 0x1580940 VA: 0x1580940
	private void Update() { }

	// RVA: 0x15805B4 Offset: 0x15805B4 VA: 0x15805B4
	private void UpdatePosition() { }

	// RVA: 0x15809FC Offset: 0x15809FC VA: 0x15809FC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum RelocateUpdate // TypeDefIndex: 886
{

	// Fields
	public int value__; // 0x0
	public const UIRelocateToLabelSprite.RelocateUpdate AtStart = 0;
	public const UIRelocateToLabelSprite.RelocateUpdate InUpdate = 1;
}
