using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Multiplayer.Lobby
{
	// Token: 0x0200009F RID: 159
	public class MultiplayerLobbyBadgeProgressInformationWidget : Widget
	{
		// Token: 0x17000300 RID: 768
		// (get) Token: 0x06000889 RID: 2185 RVA: 0x00018A4E File Offset: 0x00016C4E
		// (set) Token: 0x0600088A RID: 2186 RVA: 0x00018A56 File Offset: 0x00016C56
		public float CenterBadgeSize { get; set; } = 200f;

		// Token: 0x17000301 RID: 769
		// (get) Token: 0x0600088B RID: 2187 RVA: 0x00018A5F File Offset: 0x00016C5F
		// (set) Token: 0x0600088C RID: 2188 RVA: 0x00018A67 File Offset: 0x00016C67
		public float OuterBadgeBaseSize { get; set; } = 175f;

		// Token: 0x17000302 RID: 770
		// (get) Token: 0x0600088D RID: 2189 RVA: 0x00018A70 File Offset: 0x00016C70
		// (set) Token: 0x0600088E RID: 2190 RVA: 0x00018A78 File Offset: 0x00016C78
		public float SizeDecayFromCenterPerElement { get; set; } = 25f;

		// Token: 0x0600088F RID: 2191 RVA: 0x00018A81 File Offset: 0x00016C81
		public MultiplayerLobbyBadgeProgressInformationWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000890 RID: 2192 RVA: 0x00018AAB File Offset: 0x00016CAB
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (this.ActiveBadgesList != null)
			{
				this.ArrangeChildrenSizes();
			}
		}

		// Token: 0x06000891 RID: 2193 RVA: 0x00018AC4 File Offset: 0x00016CC4
		private void ArrangeChildrenSizes()
		{
			this.ActiveBadgesList.IsVisible = (this.ShownBadgeCount > 0);
			int centerIndex = this.ShownBadgeCount / 2;
			int currentIndex = 0;
			this.ActiveBadgesList.ApplyActionToAllChildrenRecursive(delegate(Widget widget)
			{
				MultiplayerPlayerBadgeVisualWidget multiplayerPlayerBadgeVisualWidget;
				if ((multiplayerPlayerBadgeVisualWidget = (widget as MultiplayerPlayerBadgeVisualWidget)) != null)
				{
					float num = this.CenterBadgeSize;
					int currentIndex;
					if (currentIndex != centerIndex)
					{
						float num2 = (float)MathF.Abs(currentIndex - centerIndex);
						num = this.OuterBadgeBaseSize - this.SizeDecayFromCenterPerElement * num2;
					}
					multiplayerPlayerBadgeVisualWidget.SetForcedSize(num, num);
					currentIndex = currentIndex;
					currentIndex++;
				}
			});
		}

		// Token: 0x17000303 RID: 771
		// (get) Token: 0x06000892 RID: 2194 RVA: 0x00018B1E File Offset: 0x00016D1E
		// (set) Token: 0x06000893 RID: 2195 RVA: 0x00018B26 File Offset: 0x00016D26
		[Editor(false)]
		public int ShownBadgeCount
		{
			get
			{
				return this._shownBadgeCount;
			}
			set
			{
				if (value != this._shownBadgeCount)
				{
					this._shownBadgeCount = value;
					base.OnPropertyChanged(value, "ShownBadgeCount");
				}
			}
		}

		// Token: 0x17000304 RID: 772
		// (get) Token: 0x06000894 RID: 2196 RVA: 0x00018B44 File Offset: 0x00016D44
		// (set) Token: 0x06000895 RID: 2197 RVA: 0x00018B4C File Offset: 0x00016D4C
		[Editor(false)]
		public ListPanel ActiveBadgesList
		{
			get
			{
				return this._activeBadgesList;
			}
			set
			{
				if (value != this._activeBadgesList)
				{
					this._activeBadgesList = value;
					base.OnPropertyChanged<ListPanel>(value, "ActiveBadgesList");
				}
			}
		}

		// Token: 0x040003D1 RID: 977
		private int _shownBadgeCount;

		// Token: 0x040003D2 RID: 978
		private ListPanel _activeBadgesList;
	}
}
