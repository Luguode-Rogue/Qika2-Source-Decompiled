using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Engine;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade.Diamond;

namespace TaleWorlds.MountAndBlade.ViewModelCollection.Multiplayer
{
	// Token: 0x0200003B RID: 59
	public class MPChatVM : ViewModel, IChatHandler
	{
		// Token: 0x1700016D RID: 365
		// (get) Token: 0x060004D9 RID: 1241 RVA: 0x0001319A File Offset: 0x0001139A
		// (set) Token: 0x060004DA RID: 1242 RVA: 0x000131A4 File Offset: 0x000113A4
		public ChatChannelType ActiveChannelType
		{
			get
			{
				return this._activeChannelType;
			}
			set
			{
				if ((value == ChatChannelType.All || value == ChatChannelType.Team) && !GameNetwork.IsClient && NetworkMain.GameClient == null && NetworkMain.CommunityClient == null)
				{
					this._activeChannelType = ChatChannelType.None;
				}
				else if (value != this._activeChannelType)
				{
					this._activeChannelType = value;
					this.RefreshActiveChannelNameData();
				}
				this.IsChatDisabled = (value == ChatChannelType.None);
			}
		}

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x060004DB RID: 1243 RVA: 0x000131F8 File Offset: 0x000113F8
		private string _playerName
		{
			get
			{
				string text = (NetworkMain.GameClient.PlayerData != null) ? NetworkMain.GameClient.Name : new TextObject("{=!}ERROR: MISSING PLAYERDATA", null).ToString();
				NetworkCommunicator myPeer = GameNetwork.MyPeer;
				MissionPeer missionPeer = (myPeer != null) ? myPeer.GetComponent<MissionPeer>() : null;
				if (missionPeer != null && !missionPeer.IsAgentAliveForChatting)
				{
					GameTexts.SetVariable("PLAYER_NAME", "{=!}" + text);
					text = GameTexts.FindText("str_chat_message_dead_player", null).ToString();
				}
				return text;
			}
		}

		// Token: 0x060004DC RID: 1244 RVA: 0x00013278 File Offset: 0x00011478
		public MPChatVM()
		{
			this._allMessages = new List<MPChatLineVM>();
			this._requestedMessages = new Queue<MPChatLineVM>();
			this.MessageHistory = new MBBindingList<MPChatLineVM>();
			this.CombatLogHint = new HintViewModel();
			this.IncludeCombatLog = BannerlordConfig.ReportDamage;
			this.IncludeBark = BannerlordConfig.ReportBark;
			InformationManager.DisplayMessageInternal += this.OnDisplayMessageReceived;
			InformationManager.ClearAllMessagesInternal += this.ClearAllMessages;
			InformationManager.HideAllMessagesInternal += this.HideAllMessages;
			ManagedOptions.OnManagedOptionChanged = (ManagedOptions.OnManagedOptionChangedDelegate)Delegate.Combine(ManagedOptions.OnManagedOptionChanged, new ManagedOptions.OnManagedOptionChangedDelegate(this.OnOptionChange));
			this.MaxMessageLength = 100;
			this._recentlySentMessagesTimes = new List<float>();
			this.RefreshValues();
		}

		// Token: 0x060004DD RID: 1245 RVA: 0x00013398 File Offset: 0x00011598
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.CombatLogHint.HintText = new TextObject("{=FRSGOfUJ}Toggle include Combat Log", null);
			this.ToggleCombatLogText = new TextObject("{=rx18kyZb}Combat Log", null).ToString();
			this.ToggleBarkText = new TextObject("{=NuMQvQxg}Shouts", null).ToString();
			this.UpdateHideShowText(this._isInspectingMessages);
			this.UpdateShortcutTexts();
			this.RefreshActiveChannelNameData();
		}

		// Token: 0x060004DE RID: 1246 RVA: 0x00013408 File Offset: 0x00011608
		private void RefreshActiveChannelNameData()
		{
			if (this.ActiveChannelType == ChatChannelType.None)
			{
				this.ActiveChannelNameText = string.Empty;
				this.ActiveChannelColor = Color.White;
				return;
			}
			string content = GameTexts.FindText("str_multiplayer_chat_channel", this.ActiveChannelType.ToString()).ToString();
			GameTexts.SetVariable("STR", content);
			this.ActiveChannelNameText = GameTexts.FindText("str_STR_in_parentheses", null).ToString();
			this.ActiveChannelColor = this.GetChannelColor(this.ActiveChannelType);
		}

		// Token: 0x060004DF RID: 1247 RVA: 0x0001348C File Offset: 0x0001168C
		private void OnOptionChange(ManagedOptions.ManagedOptionsType changedManagedOptionsType)
		{
			if (changedManagedOptionsType == ManagedOptions.ManagedOptionsType.ReportDamage)
			{
				this.IncludeCombatLog = BannerlordConfig.ReportDamage;
				return;
			}
			if (changedManagedOptionsType == ManagedOptions.ManagedOptionsType.ReportBark)
			{
				this.IncludeBark = BannerlordConfig.ReportBark;
			}
		}

		// Token: 0x060004E0 RID: 1248 RVA: 0x000134AF File Offset: 0x000116AF
		public void ToggleIncludeCombatLog()
		{
			this.IncludeCombatLog = !this.IncludeCombatLog;
		}

		// Token: 0x060004E1 RID: 1249 RVA: 0x000134C0 File Offset: 0x000116C0
		public void ExecuteToggleIncludeShouts()
		{
			this.IncludeBark = !this.IncludeBark;
		}

		// Token: 0x060004E2 RID: 1250 RVA: 0x000134D4 File Offset: 0x000116D4
		private void UpdateHideShowText(bool isInspecting)
		{
			TextObject textObject;
			if (this._game != null && isInspecting)
			{
				textObject = this._hideText;
				textObject.SetTextVariable("KEY", this._getToggleChatKeyText() ?? TextObject.GetEmpty());
			}
			else
			{
				textObject = TextObject.GetEmpty();
			}
			this.HideShowText = textObject.ToString();
		}

		// Token: 0x060004E3 RID: 1251 RVA: 0x0001352C File Offset: 0x0001172C
		private void UpdateShortcutTexts()
		{
			TextObject cycleChannelsText = this._cycleChannelsText;
			string tag = "KEY";
			Func<TextObject> getCycleChannelsKeyText = this._getCycleChannelsKeyText;
			cycleChannelsText.SetTextVariable(tag, ((getCycleChannelsKeyText != null) ? getCycleChannelsKeyText() : null) ?? TextObject.GetEmpty());
			this.CycleThroughChannelsText = this._cycleChannelsText.ToString();
			if (Input.IsGamepadActive)
			{
				TextObject sendMessageTextObject = this._sendMessageTextObject;
				string tag2 = "KEY";
				Func<TextObject> getSendMessageKeyText = this._getSendMessageKeyText;
				sendMessageTextObject.SetTextVariable(tag2, ((getSendMessageKeyText != null) ? getSendMessageKeyText() : null) ?? TextObject.GetEmpty());
				this.SendMessageText = this._sendMessageTextObject.ToString();
				TextObject cancelSendingTextObject = this._cancelSendingTextObject;
				string tag3 = "KEY";
				Func<TextObject> getCancelSendingKeyText = this._getCancelSendingKeyText;
				cancelSendingTextObject.SetTextVariable(tag3, ((getCancelSendingKeyText != null) ? getCancelSendingKeyText() : null) ?? TextObject.GetEmpty());
				this.CancelSendingText = this._cancelSendingTextObject.ToString();
				return;
			}
			this.SendMessageText = string.Empty;
			this.CancelSendingText = string.Empty;
		}

		// Token: 0x060004E4 RID: 1252 RVA: 0x00013610 File Offset: 0x00011810
		public void Tick(float dt)
		{
			while (this._requestedMessages.Count > 0)
			{
				this.AddChatLine(this._requestedMessages.Dequeue());
			}
			float applicationTime = Time.ApplicationTime;
			for (int i = 0; i < this._recentlySentMessagesTimes.Count; i++)
			{
				if (applicationTime - this._recentlySentMessagesTimes[i] >= 15f)
				{
					this._recentlySentMessagesTimes.RemoveAt(i);
				}
			}
			this.CheckChatFading(dt);
		}

		// Token: 0x060004E5 RID: 1253 RVA: 0x00013684 File Offset: 0x00011884
		public void Hide()
		{
			this._allMessages.ForEach(delegate(MPChatLineVM l)
			{
				l.ForceInvisible();
			});
			this.MessageHistory.ToList<MPChatLineVM>().ForEach(delegate(MPChatLineVM l)
			{
				l.ForceInvisible();
			});
		}

		// Token: 0x060004E6 RID: 1254 RVA: 0x000136EC File Offset: 0x000118EC
		public void Clear()
		{
			this._allMessages.ForEach(delegate(MPChatLineVM l)
			{
				l.ForceInvisible();
			});
			this.MessageHistory.ToList<MPChatLineVM>().ForEach(delegate(MPChatLineVM l)
			{
				l.ForceInvisible();
			});
			this._allMessages.Clear();
			this.MessageHistory.Clear();
		}

		// Token: 0x060004E7 RID: 1255 RVA: 0x00013768 File Offset: 0x00011968
		private void OnDisplayMessageReceived(InformationMessage informationMessage)
		{
			if (this.IsChatAllowedByOptions())
			{
				this.HandleAddChatLineRequest(informationMessage);
			}
		}

		// Token: 0x060004E8 RID: 1256 RVA: 0x00013779 File Offset: 0x00011979
		private void ClearAllMessages()
		{
			this.Clear();
		}

		// Token: 0x060004E9 RID: 1257 RVA: 0x00013781 File Offset: 0x00011981
		private void HideAllMessages()
		{
			this.Hide();
		}

		// Token: 0x060004EA RID: 1258 RVA: 0x0001378C File Offset: 0x0001198C
		public void UpdateObjects(Game game, Mission mission)
		{
			if (this._game != game)
			{
				if (this._game != null)
				{
					this.ClearGame();
				}
				this._game = game;
				if (this._game != null)
				{
					this.SetGame();
				}
			}
			if (this._mission != mission)
			{
				if (this._mission != null)
				{
					this.ClearMission();
				}
				this._mission = mission;
				if (this._mission != null)
				{
					this.SetMission();
				}
			}
			if (this._game != null)
			{
				ChatBox gameHandler = this._game.GetGameHandler<ChatBox>();
				if (this._chatBox != gameHandler)
				{
					if (this._chatBox != null)
					{
						this.ClearChatBox();
					}
					this._chatBox = gameHandler;
					if (this._chatBox != null)
					{
						this.SetChatBox();
					}
				}
			}
			this.IsOptionsAvailable = (this.IsInspectingMessages && this.IsTypingText);
		}

		// Token: 0x060004EB RID: 1259 RVA: 0x00013848 File Offset: 0x00011A48
		private void ClearGame()
		{
			this._game = null;
			this.ActiveChannelType = ChatChannelType.None;
		}

		// Token: 0x060004EC RID: 1260 RVA: 0x00013858 File Offset: 0x00011A58
		private void ClearChatBox()
		{
			if (this._chatBox != null)
			{
				this._chatBox.PlayerMessageReceived -= this.OnPlayerMessageReceived;
				this._chatBox.WhisperMessageSent -= this.OnWhisperMessageSent;
				this._chatBox.WhisperMessageReceived -= this.OnWhisperMessageReceived;
				this._chatBox.ErrorWhisperMessageReceived -= this.OnErrorWhisperMessageReceived;
				this._chatBox.ServerMessage -= this.OnServerMessage;
				this._chatBox.ServerAdminMessage -= this.OnServerAdminMessage;
				this._chatBox = null;
				this.ActiveChannelType = ChatChannelType.None;
			}
		}

		// Token: 0x060004ED RID: 1261 RVA: 0x00013908 File Offset: 0x00011B08
		private void SetGame()
		{
			this.UpdateHideShowText(this.IsInspectingMessages);
		}

		// Token: 0x060004EE RID: 1262 RVA: 0x00013918 File Offset: 0x00011B18
		private void SetChatBox()
		{
			this._chatBox.PlayerMessageReceived += this.OnPlayerMessageReceived;
			this._chatBox.WhisperMessageSent += this.OnWhisperMessageSent;
			this._chatBox.WhisperMessageReceived += this.OnWhisperMessageReceived;
			this._chatBox.ErrorWhisperMessageReceived += this.OnErrorWhisperMessageReceived;
			this._chatBox.ServerMessage += this.OnServerMessage;
			this._chatBox.ServerAdminMessage += this.OnServerAdminMessage;
		}

		// Token: 0x060004EF RID: 1263 RVA: 0x000139B0 File Offset: 0x00011BB0
		private void SetMission()
		{
			this.ActiveChannelType = ChatChannelType.All;
			Game game = Game.Current;
			bool isChatDisabled;
			if (game == null)
			{
				isChatDisabled = false;
			}
			else
			{
				ChatBox gameHandler = game.GetGameHandler<ChatBox>();
				bool? flag = (gameHandler != null) ? new bool?(gameHandler.IsContentRestricted) : null;
				bool flag2 = true;
				isChatDisabled = (flag.GetValueOrDefault() == flag2 & flag != null);
			}
			this.IsChatDisabled = isChatDisabled;
		}

		// Token: 0x060004F0 RID: 1264 RVA: 0x00013A09 File Offset: 0x00011C09
		private void ClearMission()
		{
			this._mission = null;
			this.ActiveChannelType = ChatChannelType.None;
		}

		// Token: 0x060004F1 RID: 1265 RVA: 0x00013A19 File Offset: 0x00011C19
		public override void OnFinalize()
		{
			base.OnFinalize();
			if (this._game != null)
			{
				this.ClearGame();
			}
			if (this._mission != null)
			{
				this.ClearMission();
			}
		}

		// Token: 0x060004F2 RID: 1266 RVA: 0x00013A40 File Offset: 0x00011C40
		private void ExecuteSendMessage()
		{
			string text = this.WrittenText;
			if (string.IsNullOrEmpty(text))
			{
				this.WrittenText = string.Empty;
				return;
			}
			if (text.Length > this.MaxMessageLength)
			{
				text = this.WrittenText.Substring(0, this.MaxMessageLength);
			}
			text = Regex.Replace(text.Trim(), "\\s+", " ");
			if (text.StartsWith("/"))
			{
				string[] array = text.Split(new char[]
				{
					' '
				});
				ChatChannelType activeChannelType = ChatChannelType.None;
				LobbyClient gameClient = NetworkMain.GameClient;
				if (gameClient != null && gameClient.Connected)
				{
					string a = array[0].ToLower();
					if (!(a == "/all") && !(a == "/a"))
					{
						if (!(a == "/team") && !(a == "/t"))
						{
							if (!(a == "/ab"))
							{
								if (a == "/ac")
								{
									if (Mission.Current != null)
									{
										MissionLobbyComponent missionBehavior = Mission.Current.GetMissionBehavior<MissionLobbyComponent>();
										if (missionBehavior != null)
										{
											missionBehavior.RequestAdminMessage(string.Join(" ", array.Skip(1)), false);
										}
									}
								}
							}
							else if (Mission.Current != null)
							{
								MissionLobbyComponent missionBehavior2 = Mission.Current.GetMissionBehavior<MissionLobbyComponent>();
								if (missionBehavior2 != null)
								{
									missionBehavior2.RequestAdminMessage(string.Join(" ", array.Skip(1)), true);
								}
							}
						}
						else
						{
							activeChannelType = ChatChannelType.Team;
						}
					}
					else
					{
						activeChannelType = ChatChannelType.All;
					}
				}
				this.ActiveChannelType = activeChannelType;
			}
			else
			{
				ChatChannelType activeChannelType2 = this.ActiveChannelType;
				if (activeChannelType2 != ChatChannelType.Private)
				{
					if (activeChannelType2 - ChatChannelType.All <= 2)
					{
						this.CheckSpamAndSendMessage(this.ActiveChannelType, text);
					}
					else
					{
						Debug.FailedAssert("Player in invalid channel", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade.ViewModelCollection\\Multiplayer\\MPChatVM.cs", "ExecuteSendMessage", 496);
					}
				}
			}
			this.WrittenText = "";
		}

		// Token: 0x060004F3 RID: 1267 RVA: 0x00013BE8 File Offset: 0x00011DE8
		private void CheckSpamAndSendMessage(ChatChannelType channelType, string textToSend)
		{
			if (this._recentlySentMessagesTimes.Count >= 5)
			{
				GameTexts.SetVariable("SECONDS", (15f - (Time.ApplicationTime - this._recentlySentMessagesTimes[0])).ToString("0.0"));
				this.AddChatLine(new MPChatLineVM(new TextObject("{=76VR5o8h}You must wait {SECONDS} seconds before sending another message.", null).ToString(), this.GetChannelColor(ChatChannelType.System), "Default"));
				return;
			}
			this._recentlySentMessagesTimes.Add(Time.ApplicationTime);
			this.SendMessageToChannel(this.ActiveChannelType, textToSend);
		}

		// Token: 0x060004F4 RID: 1268 RVA: 0x00013C78 File Offset: 0x00011E78
		private void HandleAddChatLineRequest(InformationMessage informationMessage)
		{
			string information = informationMessage.Information;
			string category = string.IsNullOrEmpty(informationMessage.Category) ? "Default" : informationMessage.Category;
			Color color = informationMessage.Color;
			MPChatLineVM item = new MPChatLineVM(information, color, category);
			this._requestedMessages.Enqueue(item);
		}

		// Token: 0x060004F5 RID: 1269 RVA: 0x00013CC4 File Offset: 0x00011EC4
		public void SendMessageToChannel(ChatChannelType channel, string message)
		{
			LobbyClient gameClient = NetworkMain.GameClient;
			if (gameClient != null && gameClient.Connected)
			{
				switch (channel)
				{
				case ChatChannelType.All:
					this._chatBox.SendMessageToAll(message);
					return;
				case ChatChannelType.Team:
					this._chatBox.SendMessageToTeam(message);
					return;
				}
				throw new NotImplementedException();
			}
		}

		// Token: 0x060004F6 RID: 1270 RVA: 0x00013D18 File Offset: 0x00011F18
		void IChatHandler.ReceiveChatMessage(ChatChannelType channel, string sender, string message)
		{
			TextObject textObject;
			if (channel == ChatChannelType.Private)
			{
				textObject = new TextObject("{=6syoutpV}From {WHISPER_TARGET}", null);
				textObject.SetTextVariable("WHISPER_TARGET", sender);
			}
			else
			{
				textObject = TextObject.GetEmpty();
			}
			this.AddMessage(message, sender, channel, textObject);
		}

		// Token: 0x060004F7 RID: 1271 RVA: 0x00013D54 File Offset: 0x00011F54
		private void AddMessage(string msg, string author, ChatChannelType type, TextObject customChannelName = null)
		{
			Color channelColor = this.GetChannelColor(type);
			string text = (!TextObject.IsNullOrEmpty(customChannelName)) ? customChannelName.ToString() : type.ToString();
			MPChatLineVM chatLine = new MPChatLineVM(string.Concat(new string[]
			{
				"(",
				text,
				") ",
				author,
				": ",
				msg
			}), channelColor, "Social");
			this.AddChatLine(chatLine);
		}

		// Token: 0x060004F8 RID: 1272 RVA: 0x00013DCC File Offset: 0x00011FCC
		private void AddChatLine(MPChatLineVM chatLine)
		{
			if (NativeConfig.DisableGuiMessages || chatLine == null)
			{
				return;
			}
			this._allMessages.Add(chatLine);
			int num = this._maxHistoryCount * 5;
			if (this._allMessages.Count > num)
			{
				this._allMessages.RemoveAt(0);
			}
			if (this.IsMessageIncluded(chatLine))
			{
				this.MessageHistory.Add(chatLine);
				if (this.MessageHistory.Count > this._maxHistoryCount)
				{
					this.MessageHistory.RemoveAt(0);
				}
			}
			this.RefreshVisibility();
		}

		// Token: 0x060004F9 RID: 1273 RVA: 0x00013E50 File Offset: 0x00012050
		public void CheckChatFading(float dt)
		{
			foreach (MPChatLineVM mpchatLineVM in this._allMessages)
			{
				mpchatLineVM.HandleFading(dt);
			}
		}

		// Token: 0x060004FA RID: 1274 RVA: 0x00013EA4 File Offset: 0x000120A4
		private void ChatHistoryFilterToggled()
		{
			this.MessageHistory.Clear();
			int num = 0;
			while (num < this._allMessages.Count && this.MessageHistory.Count < this._maxHistoryCount)
			{
				MPChatLineVM mpchatLineVM = this._allMessages[num];
				if (this.IsMessageIncluded(mpchatLineVM))
				{
					this.MessageHistory.Add(mpchatLineVM);
				}
				num++;
			}
			this.RefreshVisibility();
		}

		// Token: 0x060004FB RID: 1275 RVA: 0x00013F0D File Offset: 0x0001210D
		private bool IsMessageIncluded(MPChatLineVM chatLine)
		{
			if (chatLine.Category == "Combat")
			{
				return this.IncludeCombatLog;
			}
			return !(chatLine.Category == "Bark") || this.IncludeBark;
		}

		// Token: 0x060004FC RID: 1276 RVA: 0x00013F42 File Offset: 0x00012142
		public void SetChatDisabledStateChangedCallback(Action<bool> onChatDisabledStateChanged)
		{
			this._onChatDisabledStateChanged = onChatDisabledStateChanged;
		}

		// Token: 0x060004FD RID: 1277 RVA: 0x00013F4B File Offset: 0x0001214B
		public void SetGetKeyTextFromKeyIDFunc(Func<TextObject> getToggleChatKeyText)
		{
			this._getToggleChatKeyText = getToggleChatKeyText;
		}

		// Token: 0x060004FE RID: 1278 RVA: 0x00013F54 File Offset: 0x00012154
		public void SetGetCycleChannelKeyTextFunc(Func<TextObject> getCycleChannelsKeyText)
		{
			this._getCycleChannelsKeyText = getCycleChannelsKeyText;
		}

		// Token: 0x060004FF RID: 1279 RVA: 0x00013F5D File Offset: 0x0001215D
		public void SetGetSendMessageKeyTextFunc(Func<TextObject> getSendMessageKeyText)
		{
			this._getSendMessageKeyText = getSendMessageKeyText;
		}

		// Token: 0x06000500 RID: 1280 RVA: 0x00013F66 File Offset: 0x00012166
		public void SetGetCancelSendingKeyTextFunc(Func<TextObject> getCancelSendingKeyText)
		{
			this._getCancelSendingKeyText = getCancelSendingKeyText;
		}

		// Token: 0x06000501 RID: 1281 RVA: 0x00013F70 File Offset: 0x00012170
		private void OnPlayerMessageReceived(NetworkCommunicator player, string message, bool toTeamOnly)
		{
			MissionPeer component = player.GetComponent<MissionPeer>();
			string text = ((component != null) ? component.DisplayedName : null) ?? player.UserName;
			if (component != null && !component.IsAgentAliveForChatting)
			{
				GameTexts.SetVariable("PLAYER_NAME", text);
				text = GameTexts.FindText("str_chat_message_dead_player", null).ToString();
			}
			this.AddMessage(message, text, toTeamOnly ? ChatChannelType.Team : ChatChannelType.All, null);
		}

		// Token: 0x06000502 RID: 1282 RVA: 0x00013FD8 File Offset: 0x000121D8
		private void OnWhisperMessageReceived(string fromUserName, string message)
		{
			this.AddMessage(message, fromUserName, ChatChannelType.Private, null);
		}

		// Token: 0x06000503 RID: 1283 RVA: 0x00013FE4 File Offset: 0x000121E4
		private void OnErrorWhisperMessageReceived(string toUserName)
		{
			TextObject textObject = new TextObject("{=61isYVW0}Player {USER_NAME} is not found", null);
			textObject.SetTextVariable("USER_NAME", toUserName);
			MPChatLineVM chatLine = new MPChatLineVM(textObject.ToString(), Color.White, "Social");
			this.AddChatLine(chatLine);
		}

		// Token: 0x06000504 RID: 1284 RVA: 0x00014025 File Offset: 0x00012225
		private void OnWhisperMessageSent(string message, string whisperTarget)
		{
			this.AddMessage(message, whisperTarget, ChatChannelType.Private, null);
		}

		// Token: 0x06000505 RID: 1285 RVA: 0x00014034 File Offset: 0x00012234
		private void OnServerMessage(string message)
		{
			MPChatLineVM chatLine = new MPChatLineVM(message, Color.White, "Social");
			this.AddChatLine(chatLine);
		}

		// Token: 0x06000506 RID: 1286 RVA: 0x0001405C File Offset: 0x0001225C
		private void OnServerAdminMessage(string message)
		{
			MPChatLineVM chatLine = new MPChatLineVM("[Admin]: " + message, Color.ConvertStringToColor("#CC0099FF"), "Social");
			this.AddChatLine(chatLine);
		}

		// Token: 0x06000507 RID: 1287 RVA: 0x00014090 File Offset: 0x00012290
		private Color GetChannelColor(ChatChannelType type)
		{
			string color;
			switch (type)
			{
			case ChatChannelType.Private:
				color = "#8C1ABDFF";
				break;
			case ChatChannelType.All:
				color = "#EC943EFF";
				break;
			case ChatChannelType.Team:
				color = "#05C5F7FF";
				break;
			case ChatChannelType.Party:
				color = "#05C587FF";
				break;
			case ChatChannelType.System:
				color = "#FF0000FF";
				break;
			case ChatChannelType.Custom:
				color = "#FF0000FF";
				break;
			default:
				color = "#FFFFFFFF";
				break;
			}
			return Color.ConvertStringToColor(color);
		}

		// Token: 0x06000508 RID: 1288 RVA: 0x000140F9 File Offset: 0x000122F9
		public bool IsChatAllowedByOptions()
		{
			if (GameNetwork.IsMultiplayer)
			{
				return BannerlordConfig.EnableMultiplayerChatBox;
			}
			return BannerlordConfig.EnableSingleplayerChatBox && (Mission.Current == null || !BannerlordConfig.HideBattleUI);
		}

		// Token: 0x06000509 RID: 1289 RVA: 0x00014122 File Offset: 0x00012322
		public void TypeToChannelAll(bool startTyping = false)
		{
			this.ActiveChannelType = ChatChannelType.All;
			if (startTyping)
			{
				this.StartTyping();
			}
		}

		// Token: 0x0600050A RID: 1290 RVA: 0x00014134 File Offset: 0x00012334
		public void TypeToChannelTeam(bool startTyping = false)
		{
			this.ActiveChannelType = ChatChannelType.Team;
			if (startTyping)
			{
				this.StartTyping();
			}
		}

		// Token: 0x0600050B RID: 1291 RVA: 0x00014146 File Offset: 0x00012346
		public void StartInspectingMessages()
		{
			this.IsInspectingMessages = true;
			this.IsTypingText = false;
			this.WrittenText = "";
		}

		// Token: 0x0600050C RID: 1292 RVA: 0x00014161 File Offset: 0x00012361
		public void StopInspectingMessages()
		{
			this.IsInspectingMessages = false;
			this.IsTypingText = false;
			this.WrittenText = "";
		}

		// Token: 0x0600050D RID: 1293 RVA: 0x0001417C File Offset: 0x0001237C
		public void StartTyping()
		{
			this.IsTypingText = true;
			this.IsInspectingMessages = true;
		}

		// Token: 0x0600050E RID: 1294 RVA: 0x0001418C File Offset: 0x0001238C
		public void StopTyping(bool resetWrittenText = false)
		{
			this.IsTypingText = false;
			this.IsInspectingMessages = false;
			if (resetWrittenText)
			{
				this.WrittenText = "";
			}
		}

		// Token: 0x0600050F RID: 1295 RVA: 0x000141AA File Offset: 0x000123AA
		public void SendCurrentlyTypedMessage()
		{
			this.ExecuteSendMessage();
		}

		// Token: 0x06000510 RID: 1296 RVA: 0x000141B4 File Offset: 0x000123B4
		private void RefreshVisibility()
		{
			foreach (MPChatLineVM mpchatLineVM in this._allMessages)
			{
				mpchatLineVM.ToggleForceVisible(this.IsTypingText || this.IsInspectingMessages);
			}
		}

		// Token: 0x06000511 RID: 1297 RVA: 0x00014218 File Offset: 0x00012418
		public void ExecuteSaveSizes()
		{
			BannerlordConfig.ChatBoxSizeX = this.ChatBoxSizeX;
			BannerlordConfig.ChatBoxSizeY = this.ChatBoxSizeY;
			BannerlordConfig.Save();
		}

		// Token: 0x06000512 RID: 1298 RVA: 0x00014236 File Offset: 0x00012436
		public void SetMessageHistoryCapacity(int capacity)
		{
			this._maxHistoryCount = capacity;
			MBBindingList<MPChatLineVM> messageHistory = this.MessageHistory;
			if (messageHistory == null)
			{
				return;
			}
			messageHistory.Clear();
		}

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x06000513 RID: 1299 RVA: 0x0001424F File Offset: 0x0001244F
		// (set) Token: 0x06000514 RID: 1300 RVA: 0x00014257 File Offset: 0x00012457
		[DataSourceProperty]
		public float ChatBoxSizeX
		{
			get
			{
				return this._chatBoxSizeX;
			}
			set
			{
				if (value != this._chatBoxSizeX)
				{
					this._chatBoxSizeX = value;
					base.OnPropertyChangedWithValue(value, "ChatBoxSizeX");
				}
			}
		}

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x06000515 RID: 1301 RVA: 0x00014275 File Offset: 0x00012475
		// (set) Token: 0x06000516 RID: 1302 RVA: 0x0001427D File Offset: 0x0001247D
		[DataSourceProperty]
		public float ChatBoxSizeY
		{
			get
			{
				return this._chatBoxSizeY;
			}
			set
			{
				if (value != this._chatBoxSizeY)
				{
					this._chatBoxSizeY = value;
					base.OnPropertyChangedWithValue(value, "ChatBoxSizeY");
				}
			}
		}

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x06000517 RID: 1303 RVA: 0x0001429B File Offset: 0x0001249B
		// (set) Token: 0x06000518 RID: 1304 RVA: 0x000142A3 File Offset: 0x000124A3
		[DataSourceProperty]
		public int MaxMessageLength
		{
			get
			{
				return this._maxMessageLength;
			}
			set
			{
				if (value != this._maxMessageLength)
				{
					this._maxMessageLength = value;
					base.OnPropertyChangedWithValue(value, "MaxMessageLength");
				}
			}
		}

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x06000519 RID: 1305 RVA: 0x000142C1 File Offset: 0x000124C1
		// (set) Token: 0x0600051A RID: 1306 RVA: 0x000142C9 File Offset: 0x000124C9
		[DataSourceProperty]
		public bool IsTypingText
		{
			get
			{
				return this._isTypingText;
			}
			set
			{
				if (value != this._isTypingText)
				{
					this._isTypingText = value;
					base.OnPropertyChangedWithValue(value, "IsTypingText");
					this.RefreshVisibility();
				}
			}
		}

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x0600051B RID: 1307 RVA: 0x000142ED File Offset: 0x000124ED
		// (set) Token: 0x0600051C RID: 1308 RVA: 0x000142F5 File Offset: 0x000124F5
		[DataSourceProperty]
		public bool IsInspectingMessages
		{
			get
			{
				return this._isInspectingMessages;
			}
			set
			{
				if (value != this._isInspectingMessages)
				{
					this._isInspectingMessages = value;
					this.UpdateHideShowText(this._isInspectingMessages);
					this.UpdateShortcutTexts();
					base.OnPropertyChangedWithValue(value, "IsInspectingMessages");
					this.RefreshVisibility();
				}
			}
		}

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x0600051D RID: 1309 RVA: 0x0001432B File Offset: 0x0001252B
		// (set) Token: 0x0600051E RID: 1310 RVA: 0x00014333 File Offset: 0x00012533
		[DataSourceProperty]
		public bool IsChatDisabled
		{
			get
			{
				return this._isChatDisabled;
			}
			set
			{
				if (value != this._isChatDisabled)
				{
					this._isChatDisabled = value;
					if (value)
					{
						this.StopTyping(true);
					}
					Action<bool> onChatDisabledStateChanged = this._onChatDisabledStateChanged;
					if (onChatDisabledStateChanged != null)
					{
						onChatDisabledStateChanged(value);
					}
					base.OnPropertyChangedWithValue(value, "IsChatDisabled");
				}
			}
		}

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x0600051F RID: 1311 RVA: 0x0001436D File Offset: 0x0001256D
		// (set) Token: 0x06000520 RID: 1312 RVA: 0x00014375 File Offset: 0x00012575
		[DataSourceProperty]
		public bool ShowHideShowHint
		{
			get
			{
				return this._showHideShowHint;
			}
			set
			{
				if (value != this._showHideShowHint)
				{
					this._showHideShowHint = value;
					base.OnPropertyChangedWithValue(value, "ShowHideShowHint");
				}
			}
		}

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x06000521 RID: 1313 RVA: 0x00014393 File Offset: 0x00012593
		// (set) Token: 0x06000522 RID: 1314 RVA: 0x0001439B File Offset: 0x0001259B
		[DataSourceProperty]
		public bool IsOptionsAvailable
		{
			get
			{
				return this._isOptionsAvailable;
			}
			set
			{
				if (value != this._isOptionsAvailable)
				{
					this._isOptionsAvailable = value;
					base.OnPropertyChangedWithValue(value, "IsOptionsAvailable");
				}
			}
		}

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x06000523 RID: 1315 RVA: 0x000143B9 File Offset: 0x000125B9
		// (set) Token: 0x06000524 RID: 1316 RVA: 0x000143C1 File Offset: 0x000125C1
		[DataSourceProperty]
		public bool ShouldHaveOffset
		{
			get
			{
				return this._shouldHaveOffset;
			}
			set
			{
				if (value != this._shouldHaveOffset)
				{
					this._shouldHaveOffset = value;
					base.OnPropertyChangedWithValue(value, "ShouldHaveOffset");
				}
			}
		}

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x06000525 RID: 1317 RVA: 0x000143DF File Offset: 0x000125DF
		// (set) Token: 0x06000526 RID: 1318 RVA: 0x000143E7 File Offset: 0x000125E7
		[DataSourceProperty]
		public string WrittenText
		{
			get
			{
				return this._writtenText;
			}
			set
			{
				if (value != this._writtenText)
				{
					this._writtenText = value;
					base.OnPropertyChangedWithValue<string>(value, "WrittenText");
				}
			}
		}

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x06000527 RID: 1319 RVA: 0x0001440A File Offset: 0x0001260A
		// (set) Token: 0x06000528 RID: 1320 RVA: 0x00014412 File Offset: 0x00012612
		[DataSourceProperty]
		public Color ActiveChannelColor
		{
			get
			{
				return this._activeChannelColor;
			}
			set
			{
				if (value != this._activeChannelColor)
				{
					this._activeChannelColor = value;
					base.OnPropertyChangedWithValue(value, "ActiveChannelColor");
				}
			}
		}

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x06000529 RID: 1321 RVA: 0x00014435 File Offset: 0x00012635
		// (set) Token: 0x0600052A RID: 1322 RVA: 0x0001443D File Offset: 0x0001263D
		[DataSourceProperty]
		public string ActiveChannelNameText
		{
			get
			{
				return this._activeChannelNameText;
			}
			set
			{
				if (value != this._activeChannelNameText)
				{
					this._activeChannelNameText = value;
					base.OnPropertyChangedWithValue<string>(value, "ActiveChannelNameText");
				}
			}
		}

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x0600052B RID: 1323 RVA: 0x00014460 File Offset: 0x00012660
		// (set) Token: 0x0600052C RID: 1324 RVA: 0x00014468 File Offset: 0x00012668
		[DataSourceProperty]
		public string HideShowText
		{
			get
			{
				return this._hideShowText;
			}
			set
			{
				if (value != this._hideShowText)
				{
					this._hideShowText = value;
					base.OnPropertyChangedWithValue<string>(value, "HideShowText");
				}
			}
		}

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x0600052D RID: 1325 RVA: 0x0001448B File Offset: 0x0001268B
		// (set) Token: 0x0600052E RID: 1326 RVA: 0x00014493 File Offset: 0x00012693
		[DataSourceProperty]
		public string ToggleCombatLogText
		{
			get
			{
				return this._toggleCombatLogText;
			}
			set
			{
				if (value != this._toggleCombatLogText)
				{
					this._toggleCombatLogText = value;
					base.OnPropertyChangedWithValue<string>(value, "ToggleCombatLogText");
				}
			}
		}

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x0600052F RID: 1327 RVA: 0x000144B6 File Offset: 0x000126B6
		// (set) Token: 0x06000530 RID: 1328 RVA: 0x000144BE File Offset: 0x000126BE
		[DataSourceProperty]
		public string ToggleBarkText
		{
			get
			{
				return this._toggleBarkText;
			}
			set
			{
				if (value != this._toggleBarkText)
				{
					this._toggleBarkText = value;
					base.OnPropertyChangedWithValue<string>(value, "ToggleBarkText");
				}
			}
		}

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x06000531 RID: 1329 RVA: 0x000144E1 File Offset: 0x000126E1
		// (set) Token: 0x06000532 RID: 1330 RVA: 0x000144E9 File Offset: 0x000126E9
		[DataSourceProperty]
		public string CycleThroughChannelsText
		{
			get
			{
				return this._cycleThroughChannelsText;
			}
			set
			{
				if (value != this._cycleThroughChannelsText)
				{
					this._cycleThroughChannelsText = value;
					base.OnPropertyChangedWithValue<string>(value, "CycleThroughChannelsText");
				}
			}
		}

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x06000533 RID: 1331 RVA: 0x0001450C File Offset: 0x0001270C
		// (set) Token: 0x06000534 RID: 1332 RVA: 0x00014514 File Offset: 0x00012714
		[DataSourceProperty]
		public string SendMessageText
		{
			get
			{
				return this._sendMessageText;
			}
			set
			{
				if (value != this._sendMessageText)
				{
					this._sendMessageText = value;
					base.OnPropertyChangedWithValue<string>(value, "SendMessageText");
				}
			}
		}

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x06000535 RID: 1333 RVA: 0x00014537 File Offset: 0x00012737
		// (set) Token: 0x06000536 RID: 1334 RVA: 0x0001453F File Offset: 0x0001273F
		[DataSourceProperty]
		public string CancelSendingText
		{
			get
			{
				return this._cancelSendingText;
			}
			set
			{
				if (value != this._cancelSendingText)
				{
					this._cancelSendingText = value;
					base.OnPropertyChangedWithValue<string>(value, "CancelSendingText");
				}
			}
		}

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x06000537 RID: 1335 RVA: 0x00014562 File Offset: 0x00012762
		// (set) Token: 0x06000538 RID: 1336 RVA: 0x0001456A File Offset: 0x0001276A
		[DataSourceProperty]
		public MBBindingList<MPChatLineVM> MessageHistory
		{
			get
			{
				return this._messageHistory;
			}
			set
			{
				if (value != this._messageHistory)
				{
					this._messageHistory = value;
					base.OnPropertyChangedWithValue<MBBindingList<MPChatLineVM>>(value, "MessageHistory");
				}
			}
		}

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x06000539 RID: 1337 RVA: 0x00014588 File Offset: 0x00012788
		// (set) Token: 0x0600053A RID: 1338 RVA: 0x00014590 File Offset: 0x00012790
		[DataSourceProperty]
		public HintViewModel CombatLogHint
		{
			get
			{
				return this._combatLogHint;
			}
			set
			{
				if (value != this._combatLogHint)
				{
					this._combatLogHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "CombatLogHint");
				}
			}
		}

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x0600053B RID: 1339 RVA: 0x000145AE File Offset: 0x000127AE
		// (set) Token: 0x0600053C RID: 1340 RVA: 0x000145B6 File Offset: 0x000127B6
		[DataSourceProperty]
		public bool IncludeCombatLog
		{
			get
			{
				return this._includeCombatLog;
			}
			set
			{
				if (value != this._includeCombatLog)
				{
					this._includeCombatLog = value;
					base.OnPropertyChangedWithValue(value, "IncludeCombatLog");
					this.ChatHistoryFilterToggled();
					BannerlordConfig.ReportDamage = value;
				}
			}
		}

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x0600053D RID: 1341 RVA: 0x000145E0 File Offset: 0x000127E0
		// (set) Token: 0x0600053E RID: 1342 RVA: 0x000145E8 File Offset: 0x000127E8
		[DataSourceProperty]
		public bool IncludeBark
		{
			get
			{
				return this._includeBark;
			}
			set
			{
				if (value != this._includeBark)
				{
					this._includeBark = value;
					base.OnPropertyChangedWithValue(value, "IncludeBark");
					this.ChatHistoryFilterToggled();
					BannerlordConfig.ReportBark = value;
				}
			}
		}

		// Token: 0x0400023A RID: 570
		private readonly TextObject _hideText = new TextObject("{=ou5KJERr}Press '{KEY}' to hide", null);

		// Token: 0x0400023B RID: 571
		private readonly TextObject _cycleChannelsText = new TextObject("{=Dhb2N5JD}Press '{KEY}' to cycle through channels", null);

		// Token: 0x0400023C RID: 572
		private readonly TextObject _sendMessageTextObject = new TextObject("{=f64QfbTO}'{KEY}' to send", null);

		// Token: 0x0400023D RID: 573
		private readonly TextObject _cancelSendingTextObject = new TextObject("{=U1rHNqOk}'{KEY}' to cancel", null);

		// Token: 0x0400023E RID: 574
		public const string DefaultCategory = "Default";

		// Token: 0x0400023F RID: 575
		public const string CombatCategory = "Combat";

		// Token: 0x04000240 RID: 576
		public const string SocialCategory = "Social";

		// Token: 0x04000241 RID: 577
		public const string BarkCategory = "Bark";

		// Token: 0x04000242 RID: 578
		private int _maxHistoryCount = 100;

		// Token: 0x04000243 RID: 579
		private const int _spamDetectionInterval = 15;

		// Token: 0x04000244 RID: 580
		private const int _maxMessagesAllowedPerInterval = 5;

		// Token: 0x04000245 RID: 581
		private List<float> _recentlySentMessagesTimes;

		// Token: 0x04000246 RID: 582
		private readonly List<MPChatLineVM> _allMessages;

		// Token: 0x04000247 RID: 583
		private readonly Queue<MPChatLineVM> _requestedMessages;

		// Token: 0x04000248 RID: 584
		private Action<bool> _onChatDisabledStateChanged;

		// Token: 0x04000249 RID: 585
		private Func<TextObject> _getToggleChatKeyText;

		// Token: 0x0400024A RID: 586
		private Func<TextObject> _getCycleChannelsKeyText;

		// Token: 0x0400024B RID: 587
		private Func<TextObject> _getSendMessageKeyText;

		// Token: 0x0400024C RID: 588
		private Func<TextObject> _getCancelSendingKeyText;

		// Token: 0x0400024D RID: 589
		private ChatBox _chatBox;

		// Token: 0x0400024E RID: 590
		private Game _game;

		// Token: 0x0400024F RID: 591
		private Mission _mission;

		// Token: 0x04000250 RID: 592
		private ChatChannelType _activeChannelType = ChatChannelType.None;

		// Token: 0x04000251 RID: 593
		private float _chatBoxSizeX;

		// Token: 0x04000252 RID: 594
		private float _chatBoxSizeY;

		// Token: 0x04000253 RID: 595
		private int _maxMessageLength;

		// Token: 0x04000254 RID: 596
		private string _writtenText = "";

		// Token: 0x04000255 RID: 597
		private string _activeChannelNameText;

		// Token: 0x04000256 RID: 598
		private string _hideShowText;

		// Token: 0x04000257 RID: 599
		private string _toggleCombatLogText;

		// Token: 0x04000258 RID: 600
		private string _toggleBarkText;

		// Token: 0x04000259 RID: 601
		private string _cycleThroughChannelsText;

		// Token: 0x0400025A RID: 602
		private string _sendMessageText;

		// Token: 0x0400025B RID: 603
		private string _cancelSendingText;

		// Token: 0x0400025C RID: 604
		private MBBindingList<MPChatLineVM> _messageHistory;

		// Token: 0x0400025D RID: 605
		private bool _includeCombatLog;

		// Token: 0x0400025E RID: 606
		private bool _includeBark;

		// Token: 0x0400025F RID: 607
		private bool _isTypingText;

		// Token: 0x04000260 RID: 608
		private bool _isInspectingMessages;

		// Token: 0x04000261 RID: 609
		private bool _isChatDisabled;

		// Token: 0x04000262 RID: 610
		private bool _showHideShowHint;

		// Token: 0x04000263 RID: 611
		private bool _isOptionsAvailable;

		// Token: 0x04000264 RID: 612
		private bool _shouldHaveOffset;

		// Token: 0x04000265 RID: 613
		private HintViewModel _combatLogHint;

		// Token: 0x04000266 RID: 614
		private Color _activeChannelColor;
	}
}
