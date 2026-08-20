using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.CampaignStartingOptions
{
	// Token: 0x0200018B RID: 395
	public class CampaignStartingOptionItemWidget : Widget
	{
		// Token: 0x17000743 RID: 1859
		// (get) Token: 0x06001484 RID: 5252 RVA: 0x00037EA4 File Offset: 0x000360A4
		// (set) Token: 0x06001485 RID: 5253 RVA: 0x00037EAC File Offset: 0x000360AC
		public Widget BooleanOption { get; set; }

		// Token: 0x17000744 RID: 1860
		// (get) Token: 0x06001486 RID: 5254 RVA: 0x00037EB5 File Offset: 0x000360B5
		// (set) Token: 0x06001487 RID: 5255 RVA: 0x00037EBD File Offset: 0x000360BD
		public Widget SliderOption { get; set; }

		// Token: 0x17000745 RID: 1861
		// (get) Token: 0x06001488 RID: 5256 RVA: 0x00037EC6 File Offset: 0x000360C6
		// (set) Token: 0x06001489 RID: 5257 RVA: 0x00037ECE File Offset: 0x000360CE
		public Widget SelectionOption { get; set; }

		// Token: 0x17000746 RID: 1862
		// (get) Token: 0x0600148A RID: 5258 RVA: 0x00037ED7 File Offset: 0x000360D7
		// (set) Token: 0x0600148B RID: 5259 RVA: 0x00037EDF File Offset: 0x000360DF
		public Widget InputOption { get; set; }

		// Token: 0x0600148C RID: 5260 RVA: 0x00037EE8 File Offset: 0x000360E8
		public CampaignStartingOptionItemWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x0600148D RID: 5261 RVA: 0x00037EF4 File Offset: 0x000360F4
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			bool flag = base.EventManager.HoveredWidget != null && (base.EventManager.HoveredWidget == this || base.CheckIsMyChildRecursive(base.EventManager.HoveredWidget));
			if (flag && !this._isFocused)
			{
				base.EventFired("FocusBegin", Array.Empty<object>());
			}
			else if (!flag && this._isFocused)
			{
				base.EventFired("FocusEnd", Array.Empty<object>());
			}
			this._isFocused = flag;
		}

		// Token: 0x0600148E RID: 5262 RVA: 0x00037F7C File Offset: 0x0003617C
		private void ResetNavigationIndices()
		{
			if (base.GamepadNavigationIndex == -1)
			{
				return;
			}
			Widget booleanOption = this.BooleanOption;
			if (booleanOption != null && booleanOption.IsVisible)
			{
				this.BooleanOption.GamepadNavigationIndex = base.GamepadNavigationIndex;
			}
			else
			{
				Widget sliderOption = this.SliderOption;
				if (sliderOption != null && sliderOption.IsVisible)
				{
					this.SliderOption.GamepadNavigationIndex = base.GamepadNavigationIndex;
				}
				else
				{
					Widget selectionOption = this.SelectionOption;
					if (selectionOption != null && selectionOption.IsVisible)
					{
						this.SelectionOption.GamepadNavigationIndex = base.GamepadNavigationIndex;
					}
					else
					{
						Widget inputOption = this.InputOption;
						if (inputOption != null && inputOption.IsVisible)
						{
							this.InputOption.GamepadNavigationIndex = base.GamepadNavigationIndex;
						}
					}
				}
			}
			base.GamepadNavigationIndex = -1;
		}

		// Token: 0x0600148F RID: 5263 RVA: 0x00038034 File Offset: 0x00036234
		protected override void OnGamepadNavigationIndexUpdated(int newIndex)
		{
			this.ResetNavigationIndices();
		}

		// Token: 0x04000953 RID: 2387
		private bool _isFocused;
	}
}
