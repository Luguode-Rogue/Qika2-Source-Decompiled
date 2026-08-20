using System;
using System.Linq;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.GauntletUI.GamepadNavigation;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Multiplayer.Lobby.Armory
{
	// Token: 0x020000BD RID: 189
	public class TauntCircleActionSelectorWidget : CircleActionSelectorWidget
	{
		// Token: 0x060009EB RID: 2539 RVA: 0x0001BDA2 File Offset: 0x00019FA2
		public TauntCircleActionSelectorWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x060009EC RID: 2540 RVA: 0x0001BDBC File Offset: 0x00019FBC
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (this._currentSelectedIndex != -1)
			{
				Widget child = base.GetChild(this._currentSelectedIndex);
				object obj;
				if (child == null)
				{
					obj = null;
				}
				else
				{
					obj = child.Children.FirstOrDefault((Widget c) => c is ButtonWidget);
				}
				ButtonWidget buttonWidget = obj as ButtonWidget;
				Widget widget = (buttonWidget != null) ? buttonWidget.FindChild("InputKeyContainer", true) : null;
				if (widget != null && !widget.IsVisible)
				{
					base.EventManager.HoveredWidget = buttonWidget;
				}
			}
		}

		// Token: 0x060009ED RID: 2541 RVA: 0x0001BE48 File Offset: 0x0001A048
		protected override void OnSelectedIndexChanged(int selectedIndex)
		{
			if (this._currentSelectedIndex == selectedIndex)
			{
				return;
			}
			this._currentSelectedIndex = selectedIndex;
			bool flag = false;
			for (int i = 0; i < base.ChildCount; i++)
			{
				Widget child = base.GetChild(i);
				ButtonWidget buttonWidget = child.Children.FirstOrDefault((Widget c) => c is ButtonWidget) as ButtonWidget;
				if (child.GamepadNavigationIndex != -1 && buttonWidget != null)
				{
					bool flag2 = buttonWidget.IsEnabled && this._currentSelectedIndex == i;
					child.DoNotAcceptNavigation = !flag2;
					if (flag2)
					{
						this.SetCurrentNavigationTarget(child);
						flag = true;
					}
				}
			}
			if (!flag)
			{
				this.SetCurrentNavigationTarget(this.FallbackNavigationWidget);
			}
		}

		// Token: 0x060009EE RID: 2542 RVA: 0x0001BEFA File Offset: 0x0001A0FA
		private void SetCurrentNavigationTarget(Widget target)
		{
			if (this._tauntSlotNavigationTrialCount == -1)
			{
				this._currentNavigationTarget = target;
				this._tauntSlotNavigationTrialCount = 0;
				base.EventManager.AddLateUpdateAction(this, new Action<float>(this.NavigationUpdate), 1);
			}
		}

		// Token: 0x060009EF RID: 2543 RVA: 0x0001BF2C File Offset: 0x0001A12C
		private void NavigationUpdate(float dt)
		{
			if (this._currentNavigationTarget != null)
			{
				if (GauntletGamepadNavigationManager.Instance.TryNavigateTo(this._currentNavigationTarget))
				{
					this._currentNavigationTarget = null;
					this._tauntSlotNavigationTrialCount = -1;
					return;
				}
				if (this._tauntSlotNavigationTrialCount < 5)
				{
					this._tauntSlotNavigationTrialCount++;
					base.EventManager.AddLateUpdateAction(this, new Action<float>(this.NavigationUpdate), 1);
					return;
				}
				this._tauntSlotNavigationTrialCount = -1;
			}
		}

		// Token: 0x1700037A RID: 890
		// (get) Token: 0x060009F0 RID: 2544 RVA: 0x0001BF9A File Offset: 0x0001A19A
		// (set) Token: 0x060009F1 RID: 2545 RVA: 0x0001BFA2 File Offset: 0x0001A1A2
		public Widget FallbackNavigationWidget
		{
			get
			{
				return this._fallbackNavigationWidget;
			}
			set
			{
				if (value != this._fallbackNavigationWidget)
				{
					this._fallbackNavigationWidget = value;
					base.OnPropertyChanged<Widget>(value, "FallbackNavigationWidget");
				}
			}
		}

		// Token: 0x04000477 RID: 1143
		private Widget _currentNavigationTarget;

		// Token: 0x04000478 RID: 1144
		private int _currentSelectedIndex = -1;

		// Token: 0x04000479 RID: 1145
		private int _tauntSlotNavigationTrialCount = -1;

		// Token: 0x0400047A RID: 1146
		private Widget _fallbackNavigationWidget;
	}
}
