using System;
using System.Numerics;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Quest
{
	// Token: 0x02000060 RID: 96
	public class QuestStageItemWidget : Widget
	{
		// Token: 0x06000542 RID: 1346 RVA: 0x0000FF96 File Offset: 0x0000E196
		public QuestStageItemWidget(UIContext context) : base(context)
		{
			this._firstFrame = true;
		}

		// Token: 0x06000543 RID: 1347 RVA: 0x0000FFA8 File Offset: 0x0000E1A8
		protected override void OnParallelUpdate(float dt)
		{
			base.OnParallelUpdate(dt);
			this._previousHoverBegan = this._hoverBegan;
			if (!this._firstFrame && this.IsNew)
			{
				bool flag = this.IsMouseOverWidget();
				if (flag && !this._hoverBegan)
				{
					this._hoverBegan = true;
				}
				else if (!flag && this._hoverBegan)
				{
					this._hoverBegan = false;
				}
			}
			this._firstFrame = false;
			if (this._previousHoverBegan && !this._hoverBegan)
			{
				base.EventFired("ResetGlow", Array.Empty<object>());
			}
		}

		// Token: 0x06000544 RID: 1348 RVA: 0x0001002C File Offset: 0x0000E22C
		private bool IsMouseOverWidget()
		{
			Vector2 globalPosition = base.GlobalPosition;
			return this.IsBetween(base.EventManager.MousePosition.X, globalPosition.X, globalPosition.X + base.Size.X) && this.IsBetween(base.EventManager.MousePosition.Y, globalPosition.Y, globalPosition.Y + base.Size.Y);
		}

		// Token: 0x06000545 RID: 1349 RVA: 0x000100A0 File Offset: 0x0000E2A0
		private bool IsBetween(float number, float min, float max)
		{
			return number >= min && number <= max;
		}

		// Token: 0x170001DD RID: 477
		// (get) Token: 0x06000546 RID: 1350 RVA: 0x000100AF File Offset: 0x0000E2AF
		// (set) Token: 0x06000547 RID: 1351 RVA: 0x000100B7 File Offset: 0x0000E2B7
		[Editor(false)]
		public bool IsNew
		{
			get
			{
				return this._isNew;
			}
			set
			{
				if (this._isNew != value)
				{
					this._isNew = value;
					base.OnPropertyChanged(value, "IsNew");
				}
			}
		}

		// Token: 0x04000241 RID: 577
		private bool _firstFrame;

		// Token: 0x04000242 RID: 578
		private bool _previousHoverBegan;

		// Token: 0x04000243 RID: 579
		private bool _hoverBegan;

		// Token: 0x04000244 RID: 580
		private bool _isNew;
	}
}
