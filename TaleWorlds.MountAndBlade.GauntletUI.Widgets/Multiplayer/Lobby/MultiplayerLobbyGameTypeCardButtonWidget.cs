using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.TwoDimension;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Multiplayer.Lobby
{
	// Token: 0x020000A4 RID: 164
	public class MultiplayerLobbyGameTypeCardButtonWidget : ButtonWidget
	{
		// Token: 0x060008CE RID: 2254 RVA: 0x000195F9 File Offset: 0x000177F9
		public MultiplayerLobbyGameTypeCardButtonWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x060008CF RID: 2255 RVA: 0x00019604 File Offset: 0x00017804
		protected override void RefreshState()
		{
			base.RefreshState();
			if (!base.OverrideDefaultStateSwitchingEnabled)
			{
				if (base.IsDisabled)
				{
					this.SetState(base.IsSelected ? "SelectedDisabled" : "Disabled");
				}
				else if (base.IsSelected)
				{
					this.SetState("Selected");
				}
				else if (base.IsPressed)
				{
					this.SetState("Pressed");
				}
				else if (base.IsHovered)
				{
					this.SetState("Hovered");
				}
				else
				{
					this.SetState("Default");
				}
			}
			if (base.UpdateChildrenStates)
			{
				for (int i = 0; i < base.ChildCount; i++)
				{
					base.GetChild(i).SetState(base.CurrentState);
				}
			}
		}

		// Token: 0x060008D0 RID: 2256 RVA: 0x000196B8 File Offset: 0x000178B8
		private void UpdateGameTypeImage()
		{
			if (this.GameTypeImageWidget == null || string.IsNullOrEmpty(this.GameTypeId))
			{
				return;
			}
			Sprite sprite = base.Context.SpriteData.GetSprite("MPLobby\\Matchmaking\\GameTypeCards\\" + this.GameTypeId);
			foreach (Style style in this.GameTypeImageWidget.Brush.Styles)
			{
				StyleLayer[] layers = style.GetLayers();
				for (int i = 0; i < layers.Length; i++)
				{
					layers[i].Sprite = sprite;
				}
			}
		}

		// Token: 0x17000315 RID: 789
		// (get) Token: 0x060008D1 RID: 2257 RVA: 0x00019764 File Offset: 0x00017964
		// (set) Token: 0x060008D2 RID: 2258 RVA: 0x0001976C File Offset: 0x0001796C
		[Editor(false)]
		public string GameTypeId
		{
			get
			{
				return this._gameTypeId;
			}
			set
			{
				if (this._gameTypeId != value)
				{
					this._gameTypeId = value;
					base.OnPropertyChanged<string>(value, "GameTypeId");
					this.UpdateGameTypeImage();
				}
			}
		}

		// Token: 0x17000316 RID: 790
		// (get) Token: 0x060008D3 RID: 2259 RVA: 0x00019795 File Offset: 0x00017995
		// (set) Token: 0x060008D4 RID: 2260 RVA: 0x0001979D File Offset: 0x0001799D
		[Editor(false)]
		public BrushWidget GameTypeImageWidget
		{
			get
			{
				return this._gameTypeImageWidget;
			}
			set
			{
				if (this._gameTypeImageWidget != value)
				{
					this._gameTypeImageWidget = value;
					base.OnPropertyChanged<BrushWidget>(value, "GameTypeImageWidget");
					this.UpdateGameTypeImage();
				}
			}
		}

		// Token: 0x17000317 RID: 791
		// (get) Token: 0x060008D5 RID: 2261 RVA: 0x000197C1 File Offset: 0x000179C1
		// (set) Token: 0x060008D6 RID: 2262 RVA: 0x000197C9 File Offset: 0x000179C9
		[Editor(false)]
		public Widget CheckboxWidget
		{
			get
			{
				return this._checkboxWidget;
			}
			set
			{
				if (this._checkboxWidget != value)
				{
					this._checkboxWidget = value;
					base.OnPropertyChanged<Widget>(value, "CheckboxWidget");
				}
			}
		}

		// Token: 0x040003FD RID: 1021
		private string _gameTypeId;

		// Token: 0x040003FE RID: 1022
		private BrushWidget _gameTypeImageWidget;

		// Token: 0x040003FF RID: 1023
		private Widget _checkboxWidget;
	}
}
