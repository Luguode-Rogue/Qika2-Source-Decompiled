using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Map.MapBar
{
	// Token: 0x0200012D RID: 301
	public class MapInfoBarWidget : Widget
	{
		// Token: 0x14000005 RID: 5
		// (add) Token: 0x06000FC0 RID: 4032 RVA: 0x0002B8D8 File Offset: 0x00029AD8
		// (remove) Token: 0x06000FC1 RID: 4033 RVA: 0x0002B910 File Offset: 0x00029B10
		public event MapInfoBarWidget.MapBarExtendStateChangeEvent OnMapInfoBarExtendStateChange;

		// Token: 0x06000FC2 RID: 4034 RVA: 0x0002B945 File Offset: 0x00029B45
		public MapInfoBarWidget(UIContext context) : base(context)
		{
			base.AddState("Disabled");
		}

		// Token: 0x06000FC3 RID: 4035 RVA: 0x0002B959 File Offset: 0x00029B59
		protected override void OnUpdate(float dt)
		{
			base.OnUpdate(dt);
			this.RefreshBarExtendState();
		}

		// Token: 0x06000FC4 RID: 4036 RVA: 0x0002B968 File Offset: 0x00029B68
		private void OnExtendButtonClick(Widget widget)
		{
			this.IsInfoBarExtended = !this.IsInfoBarExtended;
			this.RefreshBarExtendState();
		}

		// Token: 0x06000FC5 RID: 4037 RVA: 0x0002B980 File Offset: 0x00029B80
		private void RefreshBarExtendState()
		{
			if (this.IsInfoBarExtended && base.CurrentState != "Extended")
			{
				this.SetState("Extended");
				this.RefreshVerticalVisual();
				return;
			}
			if (!this.IsInfoBarExtended && base.CurrentState != "Default")
			{
				this.SetState("Default");
				this.RefreshVerticalVisual();
			}
		}

		// Token: 0x06000FC6 RID: 4038 RVA: 0x0002B9E4 File Offset: 0x00029BE4
		private void RefreshVerticalVisual()
		{
			foreach (Style style in this.ExtendButtonWidget.Brush.Styles)
			{
				for (int i = 0; i < style.LayerCount; i++)
				{
					style.GetLayer(i).VerticalFlip = this.IsInfoBarExtended;
				}
			}
		}

		// Token: 0x17000595 RID: 1429
		// (get) Token: 0x06000FC7 RID: 4039 RVA: 0x0002BA60 File Offset: 0x00029C60
		// (set) Token: 0x06000FC8 RID: 4040 RVA: 0x0002BA68 File Offset: 0x00029C68
		[Editor(false)]
		public ButtonWidget ExtendButtonWidget
		{
			get
			{
				return this._extendButtonWidget;
			}
			set
			{
				if (this._extendButtonWidget != value)
				{
					this._extendButtonWidget = value;
					base.OnPropertyChanged<ButtonWidget>(value, "ExtendButtonWidget");
					if (!this._extendButtonWidget.ClickEventHandlers.Contains(new Action<Widget>(this.OnExtendButtonClick)))
					{
						this._extendButtonWidget.ClickEventHandlers.Add(new Action<Widget>(this.OnExtendButtonClick));
					}
				}
			}
		}

		// Token: 0x17000596 RID: 1430
		// (get) Token: 0x06000FC9 RID: 4041 RVA: 0x0002BACB File Offset: 0x00029CCB
		// (set) Token: 0x06000FCA RID: 4042 RVA: 0x0002BAD3 File Offset: 0x00029CD3
		[Editor(false)]
		public bool IsInfoBarExtended
		{
			get
			{
				return this._isInfoBarExtended;
			}
			set
			{
				if (this._isInfoBarExtended != value)
				{
					this._isInfoBarExtended = value;
					base.OnPropertyChanged(value, "IsInfoBarExtended");
					MapInfoBarWidget.MapBarExtendStateChangeEvent onMapInfoBarExtendStateChange = this.OnMapInfoBarExtendStateChange;
					if (onMapInfoBarExtendStateChange == null)
					{
						return;
					}
					onMapInfoBarExtendStateChange(this.IsInfoBarExtended);
				}
			}
		}

		// Token: 0x04000727 RID: 1831
		private ButtonWidget _extendButtonWidget;

		// Token: 0x04000728 RID: 1832
		private bool _isInfoBarExtended;

		// Token: 0x020001CA RID: 458
		// (Invoke) Token: 0x06001563 RID: 5475
		public delegate void MapBarExtendStateChangeEvent(bool newState);
	}
}
