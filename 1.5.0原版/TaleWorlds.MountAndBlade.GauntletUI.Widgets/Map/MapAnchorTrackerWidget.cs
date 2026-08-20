using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Map
{
	// Token: 0x02000117 RID: 279
	public class MapAnchorTrackerWidget : Widget
	{
		// Token: 0x06000ED6 RID: 3798 RVA: 0x00028EFE File Offset: 0x000270FE
		public MapAnchorTrackerWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000ED7 RID: 3799 RVA: 0x00028F08 File Offset: 0x00027108
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (base.IsRecursivelyVisible())
			{
				float num = this.PositionX - base.Size.X * 0.5f;
				float num2 = this.PositionY - base.Size.Y * 0.5f;
				if (num + base.Size.X >= 0f && num <= base.EventManager.PageSize.X && num2 + base.Size.Y >= 0f && num2 <= base.EventManager.PageSize.Y)
				{
					base.ScaledPositionXOffset = MathF.Clamp(num, 0f, base.EventManager.PageSize.X - base.Size.X);
					base.ScaledPositionYOffset = MathF.Clamp(num2, 0f, base.EventManager.PageSize.Y - base.Size.Y - 50f * base._scaleToUse);
					return;
				}
				base.ScaledPositionXOffset = -5000f;
				base.ScaledPositionYOffset = -5000f;
			}
		}

		// Token: 0x1700054C RID: 1356
		// (get) Token: 0x06000ED8 RID: 3800 RVA: 0x0002902B File Offset: 0x0002722B
		// (set) Token: 0x06000ED9 RID: 3801 RVA: 0x00029033 File Offset: 0x00027233
		[Editor(false)]
		public float PositionX
		{
			get
			{
				return this._positionX;
			}
			set
			{
				if (value != this._positionX)
				{
					this._positionX = value;
					base.OnPropertyChanged(value, "PositionX");
				}
			}
		}

		// Token: 0x1700054D RID: 1357
		// (get) Token: 0x06000EDA RID: 3802 RVA: 0x00029051 File Offset: 0x00027251
		// (set) Token: 0x06000EDB RID: 3803 RVA: 0x00029059 File Offset: 0x00027259
		[Editor(false)]
		public float PositionY
		{
			get
			{
				return this._positionY;
			}
			set
			{
				if (value != this._positionY)
				{
					this._positionY = value;
					base.OnPropertyChanged(value, "PositionY");
				}
			}
		}

		// Token: 0x1700054E RID: 1358
		// (get) Token: 0x06000EDC RID: 3804 RVA: 0x00029077 File Offset: 0x00027277
		// (set) Token: 0x06000EDD RID: 3805 RVA: 0x0002907F File Offset: 0x0002727F
		[Editor(false)]
		public float PositionW
		{
			get
			{
				return this._positionW;
			}
			set
			{
				if (value != this._positionW)
				{
					this._positionW = value;
					base.OnPropertyChanged(value, "PositionW");
				}
			}
		}

		// Token: 0x040006C0 RID: 1728
		private float _positionX;

		// Token: 0x040006C1 RID: 1729
		private float _positionY;

		// Token: 0x040006C2 RID: 1730
		private float _positionW;
	}
}
