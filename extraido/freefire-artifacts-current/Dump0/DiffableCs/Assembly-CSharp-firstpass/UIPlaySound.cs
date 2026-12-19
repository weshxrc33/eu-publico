// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[AddComponentMenu("NGUI/Interaction/Play Sound")]
public class UIPlaySound : MonoBehaviour // TypeDefIndex: 41559
{

	// Fields
	public AudioClip audioClip; // 0x20
	public UIPlaySound.Trigger trigger; // 0x28
	[Range(0, 1)]
	public float volume; // 0x2C
	[Range(0, 2)]
	public float pitch; // 0x30
	private bool mIsOver; // 0x34

	// Properties
	private bool canPlay { get; }

	// Methods

	// RVA: 0x147B5B0 Offset: 0x147B5B0 VA: 0x147B5B0
	private bool get_canPlay() { }

	// RVA: 0x147B68C Offset: 0x147B68C VA: 0x147B68C
	private void OnEnable() { }

	// RVA: 0x147B71C Offset: 0x147B71C VA: 0x147B71C
	private void OnDisable() { }

	// RVA: 0x147B7AC Offset: 0x147B7AC VA: 0x147B7AC
	private void OnHover(bool isOver) { }

	// RVA: 0x147B880 Offset: 0x147B880 VA: 0x147B880
	private void OnPress(bool isPressed) { }

	// RVA: 0x147B954 Offset: 0x147B954 VA: 0x147B954
	private void OnClick() { }

	// RVA: 0x147B9EC Offset: 0x147B9EC VA: 0x147B9EC
	private void OnSelect(bool isSelected) { }

	// RVA: 0x147BB2C Offset: 0x147BB2C VA: 0x147BB2C
	public void Play() { }

	// RVA: 0x147BBA8 Offset: 0x147BBA8 VA: 0x147BBA8
	public void .ctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public enum Trigger // TypeDefIndex: 41558
{

	// Fields
	public int value__; // 0x0
	public const UIPlaySound.Trigger OnClick = 0;
	public const UIPlaySound.Trigger OnMouseOver = 1;
	public const UIPlaySound.Trigger OnMouseOut = 2;
	public const UIPlaySound.Trigger OnPress = 3;
	public const UIPlaySound.Trigger OnRelease = 4;
	public const UIPlaySound.Trigger Custom = 5;
	public const UIPlaySound.Trigger OnEnable = 6;
	public const UIPlaySound.Trigger OnDisable = 7;
}
