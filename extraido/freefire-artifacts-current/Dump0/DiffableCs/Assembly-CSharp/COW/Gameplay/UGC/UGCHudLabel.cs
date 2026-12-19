// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
[RequireComponent]
public class UGCHudLabel : UGCHudWidget // TypeDefIndex: 33581
{

	// Fields
	protected UILabel m_Label; // 0x118
	private bool m_IsItalic; // 0x120
	private bool m_IsBold; // 0x121
	private BoxCollider m_BoxCollider; // 0x128

	// Properties
	public BoxCollider BoxCollider { get; }
	public UILabel Label { get; }
	public bool IsItalic { get; set; }
	public bool IsBold { get; set; }
	public bool IsUnderline { get; set; }

	// Methods

	// RVA: 0x59DB798 Offset: 0x59DB798 VA: 0x59DB798
	public BoxCollider get_BoxCollider() { }

	// RVA: 0x59DB8A8 Offset: 0x59DB8A8 VA: 0x59DB8A8 Slot: 30
	public override UGCHudWidgetType GetHudWidgetType() { }

	// RVA: 0x59DB908 Offset: 0x59DB908 VA: 0x59DB908
	public UILabel get_Label() { }

	// RVA: 0x59DBA18 Offset: 0x59DBA18 VA: 0x59DBA18
	public bool get_IsItalic() { }

	// RVA: 0x59DBA78 Offset: 0x59DBA78 VA: 0x59DBA78
	public void set_IsItalic(bool value) { }

	// RVA: 0x59DBC5C Offset: 0x59DBC5C VA: 0x59DBC5C
	public bool get_IsBold() { }

	// RVA: 0x59DBCBC Offset: 0x59DBCBC VA: 0x59DBCBC
	public void set_IsBold(bool value) { }

	// RVA: 0x59DBD40 Offset: 0x59DBD40 VA: 0x59DBD40
	public bool get_IsUnderline() { }

	// RVA: 0x59DBDAC Offset: 0x59DBDAC VA: 0x59DBDAC
	public void set_IsUnderline(bool value) { }

	// RVA: 0x59DBAFC Offset: 0x59DBAFC VA: 0x59DBAFC
	private void SetBoldAndItalic() { }

	// RVA: 0x59DBE48 Offset: 0x59DBE48 VA: 0x59DBE48 Slot: 7
	public override void OnInternalInit() { }

	// RVA: 0x59DBF20 Offset: 0x59DBF20 VA: 0x59DBF20 Slot: 8
	protected override void OnInternalDestroy() { }

	// RVA: 0x59DC004 Offset: 0x59DC004 VA: 0x59DC004 Slot: 32
	public override void RefreshSprite() { }

	// RVA: 0x59DC080 Offset: 0x59DC080 VA: 0x59DC080
	public int GetUGCOverflowData() { }

	// RVA: 0x59DC124 Offset: 0x59DC124 VA: 0x59DC124
	public void SetUGCOverflowData(int overflow) { }

	// RVA: 0x59DC20C Offset: 0x59DC20C VA: 0x59DC20C
	public void .ctor() { }

	// RVA: 0x59DC298 Offset: 0x59DC298 VA: 0x59DC298
	public UGCHudWidgetType <>iFixBaseProxy_GetHudWidgetType() { }

	// RVA: 0x59DC2A0 Offset: 0x59DC2A0 VA: 0x59DC2A0
	public void <>iFixBaseProxy_OnInternalInit() { }

	// RVA: 0x59DC2A8 Offset: 0x59DC2A8 VA: 0x59DC2A8
	public void <>iFixBaseProxy_OnInternalDestroy() { }

	// RVA: 0x59DC2AC Offset: 0x59DC2AC VA: 0x59DC2AC
	public void <>iFixBaseProxy_RefreshSprite() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum LabelVerticalAlignmentEnum // TypeDefIndex: 33579
{

	// Fields
	public int value__; // 0x0
	public const UGCHudLabel.LabelVerticalAlignmentEnum Automatic = 0;
	public const UGCHudLabel.LabelVerticalAlignmentEnum Top = 1;
	public const UGCHudLabel.LabelVerticalAlignmentEnum Middle = 2;
	public const UGCHudLabel.LabelVerticalAlignmentEnum Bottom = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum LabelOverflowEnum // TypeDefIndex: 33580
{

	// Fields
	public int value__; // 0x0
	public const UGCHudLabel.LabelOverflowEnum Shrink = 0;
	public const UGCHudLabel.LabelOverflowEnum Clamp = 1;
	public const UGCHudLabel.LabelOverflowEnum ResizeFreely = 2;
	public const UGCHudLabel.LabelOverflowEnum Ellipsis = 99;
}
