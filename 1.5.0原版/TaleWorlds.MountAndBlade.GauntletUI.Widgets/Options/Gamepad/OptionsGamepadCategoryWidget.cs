using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Options.Gamepad
{
	// Token: 0x0200007A RID: 122
	public class OptionsGamepadCategoryWidget : Widget
	{
		// Token: 0x17000257 RID: 599
		// (get) Token: 0x060006B2 RID: 1714 RVA: 0x00013A40 File Offset: 0x00011C40
		// (set) Token: 0x060006B3 RID: 1715 RVA: 0x00013A48 File Offset: 0x00011C48
		public Widget Playstation4LayoutParentWidget { get; set; }

		// Token: 0x17000258 RID: 600
		// (get) Token: 0x060006B4 RID: 1716 RVA: 0x00013A51 File Offset: 0x00011C51
		// (set) Token: 0x060006B5 RID: 1717 RVA: 0x00013A59 File Offset: 0x00011C59
		public Widget Playstation5LayoutParentWidget { get; set; }

		// Token: 0x17000259 RID: 601
		// (get) Token: 0x060006B6 RID: 1718 RVA: 0x00013A62 File Offset: 0x00011C62
		// (set) Token: 0x060006B7 RID: 1719 RVA: 0x00013A6A File Offset: 0x00011C6A
		public Widget XboxLayoutParentWidget { get; set; }

		// Token: 0x060006B8 RID: 1720 RVA: 0x00013A73 File Offset: 0x00011C73
		public OptionsGamepadCategoryWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x060006B9 RID: 1721 RVA: 0x00013A83 File Offset: 0x00011C83
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (!this._initalized)
			{
				this.SetGamepadLayoutVisibility(this.CurrentGamepadType);
				this._initalized = true;
			}
		}

		// Token: 0x060006BA RID: 1722 RVA: 0x00013AA8 File Offset: 0x00011CA8
		private void SetGamepadLayoutVisibility(int gamepadType)
		{
			this.XboxLayoutParentWidget.IsVisible = false;
			this.Playstation4LayoutParentWidget.IsVisible = false;
			this.Playstation5LayoutParentWidget.IsVisible = false;
			if (gamepadType == 0)
			{
				this.XboxLayoutParentWidget.IsVisible = true;
				return;
			}
			if (gamepadType == 1)
			{
				this.Playstation4LayoutParentWidget.IsVisible = true;
				return;
			}
			if (gamepadType == 2)
			{
				this.Playstation5LayoutParentWidget.IsVisible = true;
				return;
			}
			this.XboxLayoutParentWidget.IsVisible = true;
			Debug.FailedAssert("This kind of gamepad is not visually supported", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade.GauntletUI.Widgets\\Options\\Gamepad\\OptionsGamepadCategoryWidget.cs", "SetGamepadLayoutVisibility", 47);
		}

		// Token: 0x1700025A RID: 602
		// (get) Token: 0x060006BB RID: 1723 RVA: 0x00013B2D File Offset: 0x00011D2D
		// (set) Token: 0x060006BC RID: 1724 RVA: 0x00013B35 File Offset: 0x00011D35
		public int CurrentGamepadType
		{
			get
			{
				return this._currentGamepadType;
			}
			set
			{
				if (this._currentGamepadType != value)
				{
					this._currentGamepadType = value;
				}
			}
		}

		// Token: 0x040002DF RID: 735
		private bool _initalized;

		// Token: 0x040002E0 RID: 736
		private int _currentGamepadType = -1;
	}
}
