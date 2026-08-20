using System;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.GauntletUI.ExtraWidgets.Graph
{
	// Token: 0x0200001A RID: 26
	public class GraphLineWidget : Widget
	{
		// Token: 0x1700007F RID: 127
		// (get) Token: 0x06000150 RID: 336 RVA: 0x000075A2 File Offset: 0x000057A2
		// (set) Token: 0x06000151 RID: 337 RVA: 0x000075AA File Offset: 0x000057AA
		public string LineBrushStateName { get; set; }

		// Token: 0x06000152 RID: 338 RVA: 0x000075B3 File Offset: 0x000057B3
		public GraphLineWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000153 RID: 339 RVA: 0x000075BC File Offset: 0x000057BC
		private void OnPointContainerEventFire(Widget widget, string eventName, object[] eventArgs)
		{
			GraphLinePointWidget arg;
			if (eventName == "ItemAdd" && eventArgs.Length != 0 && (arg = (eventArgs[0] as GraphLinePointWidget)) != null)
			{
				Action<GraphLineWidget, GraphLinePointWidget> onPointAdded = this.OnPointAdded;
				if (onPointAdded == null)
				{
					return;
				}
				onPointAdded(this, arg);
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x06000154 RID: 340 RVA: 0x000075F8 File Offset: 0x000057F8
		// (set) Token: 0x06000155 RID: 341 RVA: 0x00007600 File Offset: 0x00005800
		public Widget PointContainerWidget
		{
			get
			{
				return this._pointContainerWidget;
			}
			set
			{
				if (value != this._pointContainerWidget)
				{
					if (this._pointContainerWidget != null)
					{
						this._pointContainerWidget.EventFire -= this.OnPointContainerEventFire;
					}
					this._pointContainerWidget = value;
					if (this._pointContainerWidget != null)
					{
						this._pointContainerWidget.EventFire += this.OnPointContainerEventFire;
					}
					base.OnPropertyChanged<Widget>(value, "PointContainerWidget");
				}
			}
		}

		// Token: 0x040000A3 RID: 163
		public Action<GraphLineWidget, GraphLinePointWidget> OnPointAdded;

		// Token: 0x040000A4 RID: 164
		private Widget _pointContainerWidget;
	}
}
