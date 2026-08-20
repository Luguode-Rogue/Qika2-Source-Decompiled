using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;
using TaleWorlds.TwoDimension;

namespace NavalDLC.GauntletUI.Widgets.Widgets
{
	// Token: 0x0200000B RID: 11
	public class ShipControlWindIndicatorParent : Widget
	{
		// Token: 0x06000055 RID: 85 RVA: 0x0000332D File Offset: 0x0000152D
		public ShipControlWindIndicatorParent(UIContext context) : base(context)
		{
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00003338 File Offset: 0x00001538
		protected override void OnUpdate(float dt)
		{
			base.OnUpdate(dt);
			if (this.WindHandle != null)
			{
				Vec2 vec = this.ProjectedWindDirection.Normalized();
				this.WindHandle.PivotX = 0.5f;
				this.WindHandle.PivotY = 0.5f;
				this.WindHandle.Rotation = Mathf.Atan2(vec.x, vec.y) * 57.295776f - 90f;
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000057 RID: 87 RVA: 0x000033AB File Offset: 0x000015AB
		// (set) Token: 0x06000058 RID: 88 RVA: 0x000033B3 File Offset: 0x000015B3
		[Editor(false)]
		public Widget WindHandle
		{
			get
			{
				return this._windHandle;
			}
			set
			{
				if (value != this._windHandle)
				{
					this._windHandle = value;
					base.OnPropertyChanged<Widget>(value, "WindHandle");
				}
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000059 RID: 89 RVA: 0x000033D1 File Offset: 0x000015D1
		// (set) Token: 0x0600005A RID: 90 RVA: 0x000033D9 File Offset: 0x000015D9
		[Editor(false)]
		public string SailState
		{
			get
			{
				return this._sailState;
			}
			set
			{
				if (value != this._sailState)
				{
					this._sailState = value;
					base.OnPropertyChanged<string>(value, "SailState");
					this.SetState(value);
				}
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x0600005B RID: 91 RVA: 0x00003403 File Offset: 0x00001603
		// (set) Token: 0x0600005C RID: 92 RVA: 0x0000340B File Offset: 0x0000160B
		[Editor(false)]
		public Vec2 ProjectedWindDirection
		{
			get
			{
				return this._projectedWindDirection;
			}
			set
			{
				if (value != this._projectedWindDirection)
				{
					this._projectedWindDirection = value;
					base.OnPropertyChanged(value, "ProjectedWindDirection");
				}
			}
		}

		// Token: 0x04000028 RID: 40
		private Widget _windHandle;

		// Token: 0x04000029 RID: 41
		private string _sailState;

		// Token: 0x0400002A RID: 42
		private Vec2 _projectedWindDirection;
	}
}
