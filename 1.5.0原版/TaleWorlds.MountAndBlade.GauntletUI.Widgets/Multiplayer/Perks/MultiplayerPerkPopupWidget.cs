using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.TwoDimension;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Multiplayer.Perks
{
	// Token: 0x0200009A RID: 154
	public class MultiplayerPerkPopupWidget : Widget
	{
		// Token: 0x170002ED RID: 749
		// (get) Token: 0x06000850 RID: 2128 RVA: 0x00018101 File Offset: 0x00016301
		// (set) Token: 0x06000851 RID: 2129 RVA: 0x00018109 File Offset: 0x00016309
		public bool ShowAboveContainer { get; set; }

		// Token: 0x06000852 RID: 2130 RVA: 0x00018112 File Offset: 0x00016312
		public MultiplayerPerkPopupWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000853 RID: 2131 RVA: 0x0001811B File Offset: 0x0001631B
		public void SetPopupPerksContainer(MultiplayerPerkContainerPanelWidget container)
		{
			this._latestContainer = container;
			base.ApplyActionToAllChildrenRecursive(new Action<Widget>(this.SetContainersOfChildren));
		}

		// Token: 0x06000854 RID: 2132 RVA: 0x00018138 File Offset: 0x00016338
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (base.IsVisible && this._latestContainer != null)
			{
				float value = this._latestContainer.GlobalPosition.X - (base.Size.X / 2f - this._latestContainer.Size.X / 2f);
				base.ScaledPositionXOffset = Mathf.Clamp(value, 0f, base.Context.EventManager.PageSize.X - base.Size.X);
				if (!this.ShowAboveContainer)
				{
					base.ScaledPositionYOffset = this._latestContainer.GlobalPosition.Y + this._latestContainer.Size.Y - base.EventManager.TopUsableAreaStart;
					return;
				}
				base.ScaledPositionYOffset = this._latestContainer.GlobalPosition.Y - base.Size.Y - base.EventManager.TopUsableAreaStart;
			}
		}

		// Token: 0x06000855 RID: 2133 RVA: 0x00018238 File Offset: 0x00016438
		private void SetContainersOfChildren(Widget obj)
		{
			MultiplayerPerkItemToggleWidget multiplayerPerkItemToggleWidget;
			if ((multiplayerPerkItemToggleWidget = (obj as MultiplayerPerkItemToggleWidget)) != null)
			{
				multiplayerPerkItemToggleWidget.ContainerPanel = this._latestContainer;
			}
		}

		// Token: 0x040003B3 RID: 947
		private MultiplayerPerkContainerPanelWidget _latestContainer;
	}
}
