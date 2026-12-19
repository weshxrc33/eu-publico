// Dll : Assembly-CSharp.dll
// Namespace: COW
public class CustomCardTabData : ICustomCardTabData // TypeDefIndex: 14864
{

	// Fields
	protected int m_index; // 0x10
	protected bool m_red; // 0x14
	[CompilerGenerated]
	private Action<int> <onSelected>k__BackingField; // 0x18
	[CompilerGenerated]
	private Action<bool> <onRedState>k__BackingField; // 0x20

	// Properties
	public int Index { get; }
	public bool RedState { get; }
	public Action<int> onSelected { get; set; }
	public Action<bool> onRedState { get; set; }

	// Methods

	// RVA: 0x177443C Offset: 0x177443C VA: 0x177443C Slot: 4
	public int get_Index() { }

	// RVA: 0x1774494 Offset: 0x1774494 VA: 0x1774494 Slot: 5
	public bool get_RedState() { }

	[CompilerGenerated]
	// RVA: 0x17744EC Offset: 0x17744EC VA: 0x17744EC Slot: 6
	public Action<int> get_onSelected() { }

	[CompilerGenerated]
	// RVA: 0x17744F4 Offset: 0x17744F4 VA: 0x17744F4 Slot: 7
	public void set_onSelected(Action<int> value) { }

	[CompilerGenerated]
	// RVA: 0x17744FC Offset: 0x17744FC VA: 0x17744FC Slot: 8
	public Action<bool> get_onRedState() { }

	[CompilerGenerated]
	// RVA: 0x1774504 Offset: 0x1774504 VA: 0x1774504 Slot: 9
	public void set_onRedState(Action<bool> value) { }

	// RVA: 0x177450C Offset: 0x177450C VA: 0x177450C Slot: 13
	public virtual string GetTabName() { }

	// RVA: 0x177466C Offset: 0x177466C VA: 0x177466C Slot: 14
	public virtual void Init(int index) { }

	// RVA: 0x17746CC Offset: 0x17746CC VA: 0x17746CC Slot: 15
	public virtual void Clear() { }

	// RVA: 0x177473C Offset: 0x177473C VA: 0x177473C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class TabIndex // TypeDefIndex: 14863
{

	// Fields
	public const int RECEIVE = 0;
	public const int GIVE = 1;
	public const int SHOP = 2;

	// Methods

	// RVA: 0x1774744 Offset: 0x1774744 VA: 0x1774744
	public void .ctor() { }
}
