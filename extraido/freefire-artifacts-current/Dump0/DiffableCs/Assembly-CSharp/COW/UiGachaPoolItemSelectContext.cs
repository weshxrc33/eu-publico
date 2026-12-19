// Dll : Assembly-CSharp.dll
// Namespace: COW
public sealed class UiGachaPoolItemSelectContext : IEventContext // TypeDefIndex: 12205
{

	// Fields
	public static readonly UiGachaPoolItemSelectContext Empty; // 0x0
	public readonly BaseItemInfo ItemInfo; // 0x10
	public readonly uint ItemId; // 0x18
	public readonly bool HasItemId; // 0x1C
	public readonly bool NeedSkipAnim; // 0x1D
	public readonly bool HasNeedSkipAnim; // 0x1E
	public readonly bool NeedSkipKillNotify; // 0x1F
	public readonly bool HasNeedSkipKillNotify; // 0x20
	public readonly bool NotShowAvatar; // 0x21
	public readonly bool HasNotShowAvatar; // 0x22

	// Methods

	// RVA: 0x534AC28 Offset: 0x534AC28 VA: 0x534AC28
	public void .ctor() { }

	// RVA: 0x534ACFC Offset: 0x534ACFC VA: 0x534ACFC
	public void .ctor(BaseItemInfo itemInfo) { }

	// RVA: 0x534AD3C Offset: 0x534AD3C VA: 0x534AD3C
	public void .ctor(BaseItemInfo itemInfo, bool needSkipAnim) { }

	// RVA: 0x534AD98 Offset: 0x534AD98 VA: 0x534AD98
	public void .ctor(BaseItemInfo itemInfo, bool needSkipAnim, bool needSkipKillNotify) { }

	// RVA: 0x534AE00 Offset: 0x534AE00 VA: 0x534AE00
	public void .ctor(BaseItemInfo itemInfo, bool needSkipAnim, bool needSkipKillNotify, bool notShowAvatar) { }

	// RVA: 0x534AE78 Offset: 0x534AE78 VA: 0x534AE78
	public void .ctor(uint itemId, bool needSkipAnim) { }

	// RVA: 0x534AC64 Offset: 0x534AC64 VA: 0x534AC64
	private void .ctor(BaseItemInfo itemInfo, uint itemId, bool hasItemId, bool needSkipAnim, bool hasNeedSkipAnim, bool needSkipKillNotify, bool hasNeedSkipKillNotify, bool notShowAvatar, bool hasNotShowAvatar) { }

	// RVA: 0x534AED4 Offset: 0x534AED4 VA: 0x534AED4
	private static void .cctor() { }
}
