using System;
using TaleWorlds.Core;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.MountAndBlade.ViewModelCollection.EscapeMenu
{
	// Token: 0x02000081 RID: 129
	public class GameTipsVM : ViewModel
	{
		// Token: 0x06000AB8 RID: 2744 RVA: 0x000263A5 File Offset: 0x000245A5
		public GameTipsVM(bool isAutoChangeEnabled, bool navigationButtonsEnabled)
		{
			this._navigationButtonsEnabled = navigationButtonsEnabled;
			this._isAutoChangeEnabled = isAutoChangeEnabled;
			this.RefreshValues();
		}

		// Token: 0x06000AB9 RID: 2745 RVA: 0x000263CC File Offset: 0x000245CC
		public override void RefreshValues()
		{
			base.RefreshValues();
			this._allTips = new MBList<string>();
			this.GameTipTitle = GameTexts.FindText("str_game_tip_title", null).ToString();
			float overrideExtendScale = 0.8f;
			string keyHyperlinkText = HyperlinkTexts.GetKeyHyperlinkText(HotKeyManager.GetHotKeyId("Generic", 4), overrideExtendScale);
			GameTexts.SetVariable("LEAVE_AREA_KEY", keyHyperlinkText);
			string keyHyperlinkText2 = HyperlinkTexts.GetKeyHyperlinkText(HotKeyManager.GetHotKeyId("Generic", 5), overrideExtendScale);
			GameTexts.SetVariable("MISSION_INDICATORS_KEY", keyHyperlinkText2);
			GameTexts.SetVariable("EXTEND_KEY", HyperlinkTexts.GetKeyHyperlinkText(HotKeyManager.GetHotKeyId("MapHotKeyCategory", "MapFollowModifier"), overrideExtendScale));
			GameTexts.SetVariable("ENCYCLOPEDIA_SHORTCUT", HyperlinkTexts.GetKeyHyperlinkText("RightMouseButton", overrideExtendScale));
			if (Input.IsMouseActive)
			{
				foreach (TextObject textObject in GameTexts.FindAllTextVariations("str_game_tip_pc"))
				{
					this._allTips.Add(textObject.ToString());
				}
			}
			foreach (TextObject textObject2 in GameTexts.FindAllTextVariations("str_game_tip"))
			{
				this._allTips.Add(textObject2.ToString());
			}
			this.NavigationButtonsEnabled = (this._allTips.Count > 1);
			this.CurrentTip = ((this._allTips.Count == 0) ? string.Empty : this._allTips.GetRandomElement<string>());
		}

		// Token: 0x06000ABA RID: 2746 RVA: 0x00026550 File Offset: 0x00024750
		public void ExecutePreviousTip()
		{
			this._currentTipIndex--;
			if (this._currentTipIndex < 0)
			{
				this._currentTipIndex = this._allTips.Count - 1;
			}
			this.CurrentTip = this._allTips[this._currentTipIndex];
		}

		// Token: 0x06000ABB RID: 2747 RVA: 0x0002659E File Offset: 0x0002479E
		public void ExecuteNextTip()
		{
			this._currentTipIndex = (this._currentTipIndex + 1) % this._allTips.Count;
			this.CurrentTip = this._allTips[this._currentTipIndex];
		}

		// Token: 0x06000ABC RID: 2748 RVA: 0x000265D1 File Offset: 0x000247D1
		public void OnTick(float dt)
		{
			if (this._isAutoChangeEnabled)
			{
				this._totalDt += dt;
				if (this._totalDt > this._tipTimeInterval)
				{
					this.ExecuteNextTip();
					this._totalDt = 0f;
				}
			}
		}

		// Token: 0x1700033C RID: 828
		// (get) Token: 0x06000ABD RID: 2749 RVA: 0x00026608 File Offset: 0x00024808
		// (set) Token: 0x06000ABE RID: 2750 RVA: 0x00026610 File Offset: 0x00024810
		[DataSourceProperty]
		public string CurrentTip
		{
			get
			{
				return this._currentTip;
			}
			set
			{
				if (value != this._currentTip)
				{
					this._currentTip = value;
					base.OnPropertyChangedWithValue<string>(value, "CurrentTip");
				}
			}
		}

		// Token: 0x1700033D RID: 829
		// (get) Token: 0x06000ABF RID: 2751 RVA: 0x00026633 File Offset: 0x00024833
		// (set) Token: 0x06000AC0 RID: 2752 RVA: 0x0002663B File Offset: 0x0002483B
		[DataSourceProperty]
		public string GameTipTitle
		{
			get
			{
				return this._gameTipTitle;
			}
			set
			{
				if (value != this._gameTipTitle)
				{
					this._gameTipTitle = value;
					base.OnPropertyChangedWithValue<string>(value, "GameTipTitle");
				}
			}
		}

		// Token: 0x1700033E RID: 830
		// (get) Token: 0x06000AC1 RID: 2753 RVA: 0x0002665E File Offset: 0x0002485E
		// (set) Token: 0x06000AC2 RID: 2754 RVA: 0x00026666 File Offset: 0x00024866
		[DataSourceProperty]
		public bool NavigationButtonsEnabled
		{
			get
			{
				return this._navigationButtonsEnabled;
			}
			set
			{
				if (value != this._navigationButtonsEnabled)
				{
					this._navigationButtonsEnabled = value;
					base.OnPropertyChangedWithValue(value, "NavigationButtonsEnabled");
				}
			}
		}

		// Token: 0x040004EF RID: 1263
		private MBList<string> _allTips;

		// Token: 0x040004F0 RID: 1264
		private readonly float _tipTimeInterval = 5f;

		// Token: 0x040004F1 RID: 1265
		private readonly bool _isAutoChangeEnabled;

		// Token: 0x040004F2 RID: 1266
		private int _currentTipIndex;

		// Token: 0x040004F3 RID: 1267
		private float _totalDt;

		// Token: 0x040004F4 RID: 1268
		private string _currentTip;

		// Token: 0x040004F5 RID: 1269
		private string _gameTipTitle;

		// Token: 0x040004F6 RID: 1270
		private bool _navigationButtonsEnabled;
	}
}
