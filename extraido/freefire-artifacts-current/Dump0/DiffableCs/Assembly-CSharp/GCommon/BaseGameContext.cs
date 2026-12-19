// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public abstract class BaseGameContext // TypeDefIndex: 38757
{

	// Fields
	private bool m_HasInit; // 0x10
	[CompilerGenerated]
	private BaseGame <CurrentGame>k__BackingField; // 0x18

	// Properties
	public BaseGame CurrentGame { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x7141820 Offset: 0x7141820 VA: 0x7141820
	public BaseGame get_CurrentGame() { }

	[CompilerGenerated]
	// RVA: 0x7141828 Offset: 0x7141828 VA: 0x7141828
	internal void set_CurrentGame(BaseGame value) { }

	// RVA: 0x713F988 Offset: 0x713F988 VA: 0x713F988
	public void Init() { }

	// RVA: 0x7141830 Offset: 0x7141830 VA: 0x7141830
	public void Destory() { }

	// RVA: 0x7141878 Offset: 0x7141878 VA: 0x7141878 Slot: 4
	protected virtual void OnInit() { }

	// RVA: 0x714187C Offset: 0x714187C VA: 0x714187C Slot: 5
	protected virtual void OnDestroy() { }

	// RVA: 0x7141880 Offset: 0x7141880 VA: 0x7141880 Slot: 6
	protected virtual void OnReInit() { }

	// RVA: 0x7141884 Offset: 0x7141884 VA: 0x7141884
	protected void .ctor() { }
}
