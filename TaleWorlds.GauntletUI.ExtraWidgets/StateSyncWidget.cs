using System;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.GauntletUI.ExtraWidgets
{
	// Token: 0x02000013 RID: 19
	public class StateSyncWidget : BrushWidget
	{
		// Token: 0x0600011E RID: 286 RVA: 0x00006A58 File Offset: 0x00004C58
		public StateSyncWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x0600011F RID: 287 RVA: 0x00006A61 File Offset: 0x00004C61
		protected override void OnUpdate(float dt)
		{
			base.OnUpdate(dt);
			Widget widget = this.TargetWidget ?? this;
			Widget sourceWidget = this.SourceWidget;
			widget.SetState(((sourceWidget != null) ? sourceWidget.CurrentState : null) ?? "Default");
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x06000120 RID: 288 RVA: 0x00006A95 File Offset: 0x00004C95
		// (set) Token: 0x06000121 RID: 289 RVA: 0x00006A9D File Offset: 0x00004C9D
		[Editor(false)]
		public Widget SourceWidget
		{
			get
			{
				return this._sourceWidget;
			}
			set
			{
				if (this._sourceWidget != value)
				{
					this._sourceWidget = value;
					base.OnPropertyChanged<Widget>(value, "SourceWidget");
				}
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x06000122 RID: 290 RVA: 0x00006ABB File Offset: 0x00004CBB
		// (set) Token: 0x06000123 RID: 291 RVA: 0x00006AC3 File Offset: 0x00004CC3
		[Editor(false)]
		public Widget TargetWidget
		{
			get
			{
				return this._targetWidget;
			}
			set
			{
				if (this._targetWidget != value)
				{
					this._targetWidget = value;
					base.OnPropertyChanged<Widget>(value, "TargetWidget");
				}
			}
		}

		// Token: 0x04000087 RID: 135
		private Widget _sourceWidget;

		// Token: 0x04000088 RID: 136
		private Widget _targetWidget;
	}
}
