using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Order
{
	// Token: 0x02000070 RID: 112
	public class OrderCircleActionSelectorParentWidget : Widget
	{
		// Token: 0x06000611 RID: 1553 RVA: 0x00011F40 File Offset: 0x00010140
		public OrderCircleActionSelectorParentWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000612 RID: 1554 RVA: 0x00011F49 File Offset: 0x00010149
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
		}

		// Token: 0x06000613 RID: 1555 RVA: 0x00011F52 File Offset: 0x00010152
		private void UpdateInputRestrictions()
		{
		}

		// Token: 0x17000226 RID: 550
		// (get) Token: 0x06000614 RID: 1556 RVA: 0x00011F54 File Offset: 0x00010154
		// (set) Token: 0x06000615 RID: 1557 RVA: 0x00011F5C File Offset: 0x0001015C
		[Editor(false)]
		public bool IsInFreeCameraMode
		{
			get
			{
				return this._isInFreeCameraMode;
			}
			set
			{
				if (value != this._isInFreeCameraMode)
				{
					this._isInFreeCameraMode = value;
					base.OnPropertyChanged(value, "IsInFreeCameraMode");
					this.UpdateInputRestrictions();
				}
			}
		}

		// Token: 0x17000227 RID: 551
		// (get) Token: 0x06000616 RID: 1558 RVA: 0x00011F80 File Offset: 0x00010180
		// (set) Token: 0x06000617 RID: 1559 RVA: 0x00011F88 File Offset: 0x00010188
		public CircleActionSelectorWidget CircleActionSelectorWidget
		{
			get
			{
				return this._circleActionSelectorWidget;
			}
			set
			{
				if (value != this._circleActionSelectorWidget)
				{
					this._circleActionSelectorWidget = value;
					base.OnPropertyChanged<CircleActionSelectorWidget>(value, "CircleActionSelectorWidget");
					this.UpdateInputRestrictions();
				}
			}
		}

		// Token: 0x0400029A RID: 666
		private bool _isInFreeCameraMode;

		// Token: 0x0400029B RID: 667
		private CircleActionSelectorWidget _circleActionSelectorWidget;
	}
}
