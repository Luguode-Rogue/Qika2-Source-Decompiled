using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.BoardGame
{
	// Token: 0x0200018C RID: 396
	public class BoardGameInstructionVisualWidget : Widget
	{
		// Token: 0x06001490 RID: 5264 RVA: 0x0003803C File Offset: 0x0003623C
		public BoardGameInstructionVisualWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06001491 RID: 5265 RVA: 0x00038048 File Offset: 0x00036248
		protected override void OnUpdate(float dt)
		{
			base.OnUpdate(dt);
			if (base.Sprite == null)
			{
				int siblingIndex = base.ParentWidget.ParentWidget.GetSiblingIndex();
				if (!string.IsNullOrEmpty(this.GameType))
				{
					base.Sprite = base.Context.SpriteData.GetSprite(this.GameType + siblingIndex);
				}
			}
			if (base.Sprite != null)
			{
				base.SuggestedWidth = (float)base.Sprite.Width * 0.5f;
				base.SuggestedHeight = (float)base.Sprite.Height * 0.5f;
			}
		}

		// Token: 0x17000747 RID: 1863
		// (get) Token: 0x06001492 RID: 5266 RVA: 0x000380E1 File Offset: 0x000362E1
		// (set) Token: 0x06001493 RID: 5267 RVA: 0x000380E9 File Offset: 0x000362E9
		[Editor(false)]
		public string GameType
		{
			get
			{
				return this._gameType;
			}
			set
			{
				if (this._gameType != value)
				{
					this._gameType = value;
				}
			}
		}

		// Token: 0x04000954 RID: 2388
		private const float ScaleCoeff = 0.5f;

		// Token: 0x04000955 RID: 2389
		private string _gameType;
	}
}
