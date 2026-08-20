using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.TwoDimension;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Mission.FlagMarker
{
	// Token: 0x02000100 RID: 256
	public class SiegeEngineVisualWidget : Widget
	{
		// Token: 0x06000DCC RID: 3532 RVA: 0x00025E5E File Offset: 0x0002405E
		public SiegeEngineVisualWidget(UIContext context) : base(context)
		{
			this._fallbackSprite = this.GetSprite("BlankWhiteCircle");
		}

		// Token: 0x06000DCD RID: 3533 RVA: 0x00025E84 File Offset: 0x00024084
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (!this._hasVisualSet && this.EngineID != string.Empty && this.OutlineWidget != null && this.IconWidget != null)
			{
				string text = string.Empty;
				string engineID = this.EngineID;
				uint num = <PrivateImplementationDetails>.ComputeStringHash(engineID);
				if (num <= 1241455715U)
				{
					if (num <= 712590611U)
					{
						if (num != 6339497U)
						{
							if (num != 695812992U)
							{
								if (num != 712590611U)
								{
									goto IL_1F8;
								}
								if (!(engineID == "siege_tower_level2"))
								{
									goto IL_1F8;
								}
							}
							else if (!(engineID == "siege_tower_level3"))
							{
								goto IL_1F8;
							}
						}
						else
						{
							if (!(engineID == "ladder"))
							{
								goto IL_1F8;
							}
							text = "ladder";
							goto IL_1F8;
						}
					}
					else if (num != 729368230U)
					{
						if (num != 808481256U)
						{
							if (num != 1241455715U)
							{
								goto IL_1F8;
							}
							if (!(engineID == "ram"))
							{
								goto IL_1F8;
							}
							text = "battering_ram";
							goto IL_1F8;
						}
						else
						{
							if (!(engineID == "fire_ballista"))
							{
								goto IL_1F8;
							}
							goto IL_1D2;
						}
					}
					else if (!(engineID == "siege_tower_level1"))
					{
						goto IL_1F8;
					}
					text = "siege_tower";
					goto IL_1F8;
				}
				if (num <= 1839032341U)
				{
					if (num != 1748194790U)
					{
						if (num != 1820818168U)
						{
							if (num != 1839032341U)
							{
								goto IL_1F8;
							}
							if (!(engineID == "trebuchet"))
							{
								goto IL_1F8;
							}
							text = "trebuchet";
							goto IL_1F8;
						}
						else if (!(engineID == "fire_onager"))
						{
							goto IL_1F8;
						}
					}
					else if (!(engineID == "fire_catapult"))
					{
						goto IL_1F8;
					}
				}
				else if (num != 1898442385U)
				{
					if (num != 2806198843U)
					{
						if (num != 4036530155U)
						{
							goto IL_1F8;
						}
						if (!(engineID == "ballista"))
						{
							goto IL_1F8;
						}
						goto IL_1D2;
					}
					else if (!(engineID == "onager"))
					{
						goto IL_1F8;
					}
				}
				else if (!(engineID == "catapult"))
				{
					goto IL_1F8;
				}
				text = "catapult";
				goto IL_1F8;
				IL_1D2:
				text = "ballista";
				IL_1F8:
				this.OutlineWidget.Sprite = ((text == string.Empty) ? this._fallbackSprite : this.GetSprite("MPHud\\SiegeMarkers\\" + text + "_outline"));
				this.IconWidget.Sprite = ((text == string.Empty) ? this._fallbackSprite : this.GetSprite("MPHud\\SiegeMarkers\\" + text));
				this._hasVisualSet = true;
			}
		}

		// Token: 0x06000DCE RID: 3534 RVA: 0x000260F7 File Offset: 0x000242F7
		private Sprite GetSprite(string path)
		{
			return base.Context.SpriteData.GetSprite(path);
		}

		// Token: 0x170004ED RID: 1261
		// (get) Token: 0x06000DCF RID: 3535 RVA: 0x0002610A File Offset: 0x0002430A
		// (set) Token: 0x06000DD0 RID: 3536 RVA: 0x00026112 File Offset: 0x00024312
		[Editor(false)]
		public string EngineID
		{
			get
			{
				return this._engineID;
			}
			set
			{
				if (value != this._engineID)
				{
					this._engineID = value;
					base.OnPropertyChanged<string>(value, "EngineID");
				}
			}
		}

		// Token: 0x170004EE RID: 1262
		// (get) Token: 0x06000DD1 RID: 3537 RVA: 0x00026135 File Offset: 0x00024335
		// (set) Token: 0x06000DD2 RID: 3538 RVA: 0x0002613D File Offset: 0x0002433D
		public Widget OutlineWidget
		{
			get
			{
				return this._outlineWidget;
			}
			set
			{
				if (this._outlineWidget != value)
				{
					this._outlineWidget = value;
					base.OnPropertyChanged<Widget>(value, "OutlineWidget");
				}
			}
		}

		// Token: 0x170004EF RID: 1263
		// (get) Token: 0x06000DD3 RID: 3539 RVA: 0x0002615B File Offset: 0x0002435B
		// (set) Token: 0x06000DD4 RID: 3540 RVA: 0x00026163 File Offset: 0x00024363
		public Widget IconWidget
		{
			get
			{
				return this._iconWidget;
			}
			set
			{
				if (this._iconWidget != value)
				{
					this._iconWidget = value;
					base.OnPropertyChanged<Widget>(value, "IconWidget");
				}
			}
		}

		// Token: 0x0400063E RID: 1598
		private bool _hasVisualSet;

		// Token: 0x0400063F RID: 1599
		private Sprite _fallbackSprite;

		// Token: 0x04000640 RID: 1600
		private const string SpritePathPrefix = "MPHud\\SiegeMarkers\\";

		// Token: 0x04000641 RID: 1601
		private string _engineID = string.Empty;

		// Token: 0x04000642 RID: 1602
		private Widget _outlineWidget;

		// Token: 0x04000643 RID: 1603
		private Widget _iconWidget;
	}
}
