using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200030A RID: 778
	public class MultiplayerClassDivisions
	{
		// Token: 0x17000851 RID: 2129
		// (get) Token: 0x06002CA2 RID: 11426 RVA: 0x000ABC07 File Offset: 0x000A9E07
		// (set) Token: 0x06002CA3 RID: 11427 RVA: 0x000ABC0E File Offset: 0x000A9E0E
		public static List<MultiplayerClassDivisions.MPHeroClassGroup> MultiplayerHeroClassGroups { get; private set; }

		// Token: 0x06002CA4 RID: 11428 RVA: 0x000ABC18 File Offset: 0x000A9E18
		public static IEnumerable<MultiplayerClassDivisions.MPHeroClass> GetMPHeroClasses(BasicCultureObject culture)
		{
			return from x in MBObjectManager.Instance.GetObjectTypeList<MultiplayerClassDivisions.MPHeroClass>()
			where x.Culture == culture
			select x;
		}

		// Token: 0x06002CA5 RID: 11429 RVA: 0x000ABC4D File Offset: 0x000A9E4D
		public static MBReadOnlyList<MultiplayerClassDivisions.MPHeroClass> GetMPHeroClasses()
		{
			return MBObjectManager.Instance.GetObjectTypeList<MultiplayerClassDivisions.MPHeroClass>();
		}

		// Token: 0x06002CA6 RID: 11430 RVA: 0x000ABC5C File Offset: 0x000A9E5C
		public static MultiplayerClassDivisions.MPHeroClass GetMPHeroClassForCharacter(BasicCharacterObject character)
		{
			return MBObjectManager.Instance.GetObjectTypeList<MultiplayerClassDivisions.MPHeroClass>().FirstOrDefault((MultiplayerClassDivisions.MPHeroClass x) => x.HeroCharacter == character || x.TroopCharacter == character);
		}

		// Token: 0x06002CA7 RID: 11431 RVA: 0x000ABC94 File Offset: 0x000A9E94
		public static List<List<IReadOnlyPerkObject>> GetAllPerksForHeroClass(MultiplayerClassDivisions.MPHeroClass heroClass, string forcedForGameMode = null)
		{
			List<List<IReadOnlyPerkObject>> list = new List<List<IReadOnlyPerkObject>>();
			for (int i = 0; i < 3; i++)
			{
				list.Add(heroClass.GetAllAvailablePerksForListIndex(i, forcedForGameMode).ToList<IReadOnlyPerkObject>());
			}
			return list;
		}

		// Token: 0x06002CA8 RID: 11432 RVA: 0x000ABCC8 File Offset: 0x000A9EC8
		public static MultiplayerClassDivisions.MPHeroClass GetMPHeroClassForPeer(MissionPeer peer, bool skipTeamCheck = false)
		{
			Team team = peer.Team;
			if ((!skipTeamCheck && (team == null || team.Side == BattleSideEnum.None)) || (peer.SelectedTroopIndex < 0 && peer.ControlledAgent == null))
			{
				return null;
			}
			if (peer.ControlledAgent != null)
			{
				return MultiplayerClassDivisions.GetMPHeroClassForCharacter(peer.ControlledAgent.Character);
			}
			if (peer.SelectedTroopIndex >= 0)
			{
				return MultiplayerClassDivisions.GetMPHeroClasses(peer.Culture).ToList<MultiplayerClassDivisions.MPHeroClass>()[peer.SelectedTroopIndex];
			}
			Debug.FailedAssert("This should not be seen.", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\Network\\Gameplay\\MultiplayerClassDivisions.cs", "GetMPHeroClassForPeer", 255);
			return null;
		}

		// Token: 0x06002CA9 RID: 11433 RVA: 0x000ABD58 File Offset: 0x000A9F58
		public static TargetIconType GetMPHeroClassForFormation(Formation formation)
		{
			switch (formation.PhysicalClass)
			{
			case FormationClass.Infantry:
				return TargetIconType.Infantry_Light;
			case FormationClass.Ranged:
				return TargetIconType.Archer_Light;
			case FormationClass.Cavalry:
				return TargetIconType.Cavalry_Light;
			default:
				return TargetIconType.HorseArcher_Light;
			}
		}

		// Token: 0x06002CAA RID: 11434 RVA: 0x000ABD88 File Offset: 0x000A9F88
		public static List<List<IReadOnlyPerkObject>> GetAvailablePerksForPeer(MissionPeer missionPeer)
		{
			if (((missionPeer != null) ? missionPeer.Team : null) != null)
			{
				return MultiplayerClassDivisions.GetAllPerksForHeroClass(MultiplayerClassDivisions.GetMPHeroClassForPeer(missionPeer, false), null);
			}
			return new List<List<IReadOnlyPerkObject>>();
		}

		// Token: 0x06002CAB RID: 11435 RVA: 0x000ABDAC File Offset: 0x000A9FAC
		public static void Initialize()
		{
			MultiplayerClassDivisions.MultiplayerHeroClassGroups = new List<MultiplayerClassDivisions.MPHeroClassGroup>
			{
				new MultiplayerClassDivisions.MPHeroClassGroup("Infantry"),
				new MultiplayerClassDivisions.MPHeroClassGroup("Ranged"),
				new MultiplayerClassDivisions.MPHeroClassGroup("Cavalry"),
				new MultiplayerClassDivisions.MPHeroClassGroup("HorseArcher")
			};
			MultiplayerClassDivisions.AvailableCultures = from x in MBObjectManager.Instance.GetObjectTypeList<BasicCultureObject>().ToArray()
			where x.IsMainCulture
			select x;
		}

		// Token: 0x06002CAC RID: 11436 RVA: 0x000ABE3B File Offset: 0x000AA03B
		public static void Release()
		{
			MultiplayerClassDivisions.MultiplayerHeroClassGroups.Clear();
			MultiplayerClassDivisions.AvailableCultures = null;
		}

		// Token: 0x06002CAD RID: 11437 RVA: 0x000ABE4D File Offset: 0x000AA04D
		private static BasicCharacterObject GetMPCharacter(string stringId)
		{
			return MBObjectManager.Instance.GetObject<BasicCharacterObject>(stringId);
		}

		// Token: 0x06002CAE RID: 11438 RVA: 0x000ABE5C File Offset: 0x000AA05C
		public static int GetMinimumTroopCost(BasicCultureObject culture = null)
		{
			MBReadOnlyList<MultiplayerClassDivisions.MPHeroClass> mpheroClasses = MultiplayerClassDivisions.GetMPHeroClasses();
			if (culture != null)
			{
				return (from c in mpheroClasses
				where c.Culture == culture
				select c).Min((MultiplayerClassDivisions.MPHeroClass troop) => troop.TroopCost);
			}
			return mpheroClasses.Min((MultiplayerClassDivisions.MPHeroClass troop) => troop.TroopCost);
		}

		// Token: 0x040011A9 RID: 4521
		public static IEnumerable<BasicCultureObject> AvailableCultures;

		// Token: 0x020005EA RID: 1514
		public class MPHeroClass : MBObjectBase
		{
			// Token: 0x17000A9F RID: 2719
			// (get) Token: 0x06003F4C RID: 16204 RVA: 0x000F86AB File Offset: 0x000F68AB
			// (set) Token: 0x06003F4D RID: 16205 RVA: 0x000F86B3 File Offset: 0x000F68B3
			public BasicCharacterObject HeroCharacter { get; private set; }

			// Token: 0x17000AA0 RID: 2720
			// (get) Token: 0x06003F4E RID: 16206 RVA: 0x000F86BC File Offset: 0x000F68BC
			// (set) Token: 0x06003F4F RID: 16207 RVA: 0x000F86C4 File Offset: 0x000F68C4
			public BasicCharacterObject TroopCharacter { get; private set; }

			// Token: 0x17000AA1 RID: 2721
			// (get) Token: 0x06003F50 RID: 16208 RVA: 0x000F86CD File Offset: 0x000F68CD
			// (set) Token: 0x06003F51 RID: 16209 RVA: 0x000F86D5 File Offset: 0x000F68D5
			public BasicCharacterObject BannerBearerCharacter { get; private set; }

			// Token: 0x17000AA2 RID: 2722
			// (get) Token: 0x06003F52 RID: 16210 RVA: 0x000F86DE File Offset: 0x000F68DE
			// (set) Token: 0x06003F53 RID: 16211 RVA: 0x000F86E6 File Offset: 0x000F68E6
			public BasicCultureObject Culture { get; private set; }

			// Token: 0x17000AA3 RID: 2723
			// (get) Token: 0x06003F54 RID: 16212 RVA: 0x000F86EF File Offset: 0x000F68EF
			// (set) Token: 0x06003F55 RID: 16213 RVA: 0x000F86F7 File Offset: 0x000F68F7
			public MultiplayerClassDivisions.MPHeroClassGroup ClassGroup { get; private set; }

			// Token: 0x17000AA4 RID: 2724
			// (get) Token: 0x06003F56 RID: 16214 RVA: 0x000F8700 File Offset: 0x000F6900
			// (set) Token: 0x06003F57 RID: 16215 RVA: 0x000F8708 File Offset: 0x000F6908
			public string HeroIdleAnim { get; private set; }

			// Token: 0x17000AA5 RID: 2725
			// (get) Token: 0x06003F58 RID: 16216 RVA: 0x000F8711 File Offset: 0x000F6911
			// (set) Token: 0x06003F59 RID: 16217 RVA: 0x000F8719 File Offset: 0x000F6919
			public string HeroMountIdleAnim { get; private set; }

			// Token: 0x17000AA6 RID: 2726
			// (get) Token: 0x06003F5A RID: 16218 RVA: 0x000F8722 File Offset: 0x000F6922
			// (set) Token: 0x06003F5B RID: 16219 RVA: 0x000F872A File Offset: 0x000F692A
			public string TroopIdleAnim { get; private set; }

			// Token: 0x17000AA7 RID: 2727
			// (get) Token: 0x06003F5C RID: 16220 RVA: 0x000F8733 File Offset: 0x000F6933
			// (set) Token: 0x06003F5D RID: 16221 RVA: 0x000F873B File Offset: 0x000F693B
			public string TroopMountIdleAnim { get; private set; }

			// Token: 0x17000AA8 RID: 2728
			// (get) Token: 0x06003F5E RID: 16222 RVA: 0x000F8744 File Offset: 0x000F6944
			// (set) Token: 0x06003F5F RID: 16223 RVA: 0x000F874C File Offset: 0x000F694C
			public int ArmorValue { get; private set; }

			// Token: 0x17000AA9 RID: 2729
			// (get) Token: 0x06003F60 RID: 16224 RVA: 0x000F8755 File Offset: 0x000F6955
			// (set) Token: 0x06003F61 RID: 16225 RVA: 0x000F875D File Offset: 0x000F695D
			public int Health { get; private set; }

			// Token: 0x17000AAA RID: 2730
			// (get) Token: 0x06003F62 RID: 16226 RVA: 0x000F8766 File Offset: 0x000F6966
			// (set) Token: 0x06003F63 RID: 16227 RVA: 0x000F876E File Offset: 0x000F696E
			public float HeroMovementSpeedMultiplier { get; private set; }

			// Token: 0x17000AAB RID: 2731
			// (get) Token: 0x06003F64 RID: 16228 RVA: 0x000F8777 File Offset: 0x000F6977
			// (set) Token: 0x06003F65 RID: 16229 RVA: 0x000F877F File Offset: 0x000F697F
			public float HeroCombatMovementSpeedMultiplier { get; private set; }

			// Token: 0x17000AAC RID: 2732
			// (get) Token: 0x06003F66 RID: 16230 RVA: 0x000F8788 File Offset: 0x000F6988
			// (set) Token: 0x06003F67 RID: 16231 RVA: 0x000F8790 File Offset: 0x000F6990
			public float HeroTopSpeedReachDuration { get; private set; }

			// Token: 0x17000AAD RID: 2733
			// (get) Token: 0x06003F68 RID: 16232 RVA: 0x000F8799 File Offset: 0x000F6999
			// (set) Token: 0x06003F69 RID: 16233 RVA: 0x000F87A1 File Offset: 0x000F69A1
			public float TroopMovementSpeedMultiplier { get; private set; }

			// Token: 0x17000AAE RID: 2734
			// (get) Token: 0x06003F6A RID: 16234 RVA: 0x000F87AA File Offset: 0x000F69AA
			// (set) Token: 0x06003F6B RID: 16235 RVA: 0x000F87B2 File Offset: 0x000F69B2
			public float TroopCombatMovementSpeedMultiplier { get; private set; }

			// Token: 0x17000AAF RID: 2735
			// (get) Token: 0x06003F6C RID: 16236 RVA: 0x000F87BB File Offset: 0x000F69BB
			// (set) Token: 0x06003F6D RID: 16237 RVA: 0x000F87C3 File Offset: 0x000F69C3
			public float TroopTopSpeedReachDuration { get; private set; }

			// Token: 0x17000AB0 RID: 2736
			// (get) Token: 0x06003F6E RID: 16238 RVA: 0x000F87CC File Offset: 0x000F69CC
			// (set) Token: 0x06003F6F RID: 16239 RVA: 0x000F87D4 File Offset: 0x000F69D4
			public float TroopMultiplier { get; private set; }

			// Token: 0x17000AB1 RID: 2737
			// (get) Token: 0x06003F70 RID: 16240 RVA: 0x000F87DD File Offset: 0x000F69DD
			// (set) Token: 0x06003F71 RID: 16241 RVA: 0x000F87E5 File Offset: 0x000F69E5
			public int TroopCost { get; private set; }

			// Token: 0x17000AB2 RID: 2738
			// (get) Token: 0x06003F72 RID: 16242 RVA: 0x000F87EE File Offset: 0x000F69EE
			// (set) Token: 0x06003F73 RID: 16243 RVA: 0x000F87F6 File Offset: 0x000F69F6
			public int TroopCasualCost { get; private set; }

			// Token: 0x17000AB3 RID: 2739
			// (get) Token: 0x06003F74 RID: 16244 RVA: 0x000F87FF File Offset: 0x000F69FF
			// (set) Token: 0x06003F75 RID: 16245 RVA: 0x000F8807 File Offset: 0x000F6A07
			public int TroopBattleCost { get; private set; }

			// Token: 0x17000AB4 RID: 2740
			// (get) Token: 0x06003F76 RID: 16246 RVA: 0x000F8810 File Offset: 0x000F6A10
			// (set) Token: 0x06003F77 RID: 16247 RVA: 0x000F8818 File Offset: 0x000F6A18
			public int MeleeAI { get; private set; }

			// Token: 0x17000AB5 RID: 2741
			// (get) Token: 0x06003F78 RID: 16248 RVA: 0x000F8821 File Offset: 0x000F6A21
			// (set) Token: 0x06003F79 RID: 16249 RVA: 0x000F8829 File Offset: 0x000F6A29
			public int RangedAI { get; private set; }

			// Token: 0x17000AB6 RID: 2742
			// (get) Token: 0x06003F7A RID: 16250 RVA: 0x000F8832 File Offset: 0x000F6A32
			// (set) Token: 0x06003F7B RID: 16251 RVA: 0x000F883A File Offset: 0x000F6A3A
			public TextObject HeroInformation { get; private set; }

			// Token: 0x17000AB7 RID: 2743
			// (get) Token: 0x06003F7C RID: 16252 RVA: 0x000F8843 File Offset: 0x000F6A43
			// (set) Token: 0x06003F7D RID: 16253 RVA: 0x000F884B File Offset: 0x000F6A4B
			public TextObject TroopInformation { get; private set; }

			// Token: 0x17000AB8 RID: 2744
			// (get) Token: 0x06003F7E RID: 16254 RVA: 0x000F8854 File Offset: 0x000F6A54
			// (set) Token: 0x06003F7F RID: 16255 RVA: 0x000F885C File Offset: 0x000F6A5C
			public TargetIconType IconType { get; private set; }

			// Token: 0x17000AB9 RID: 2745
			// (get) Token: 0x06003F80 RID: 16256 RVA: 0x000F8865 File Offset: 0x000F6A65
			public TextObject HeroName
			{
				get
				{
					return this.HeroCharacter.Name;
				}
			}

			// Token: 0x17000ABA RID: 2746
			// (get) Token: 0x06003F81 RID: 16257 RVA: 0x000F8872 File Offset: 0x000F6A72
			public TextObject TroopName
			{
				get
				{
					return this.TroopCharacter.Name;
				}
			}

			// Token: 0x06003F82 RID: 16258 RVA: 0x000F887F File Offset: 0x000F6A7F
			public override bool Equals(object obj)
			{
				return obj is MultiplayerClassDivisions.MPHeroClass && ((MultiplayerClassDivisions.MPHeroClass)obj).StringId.Equals(base.StringId);
			}

			// Token: 0x06003F83 RID: 16259 RVA: 0x000F88A1 File Offset: 0x000F6AA1
			public override int GetHashCode()
			{
				return base.GetHashCode();
			}

			// Token: 0x06003F84 RID: 16260 RVA: 0x000F88AC File Offset: 0x000F6AAC
			public List<IReadOnlyPerkObject> GetAllAvailablePerksForListIndex(int index, string forcedForGameMode = null)
			{
				string value = forcedForGameMode ?? MultiplayerOptions.OptionType.GameType.GetStrValue(MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions);
				List<IReadOnlyPerkObject> list = new List<IReadOnlyPerkObject>();
				foreach (IReadOnlyPerkObject readOnlyPerkObject in this._perks)
				{
					foreach (string text in readOnlyPerkObject.GameModes)
					{
						if ((text.Equals(value, StringComparison.InvariantCultureIgnoreCase) || text.Equals("all", StringComparison.InvariantCultureIgnoreCase)) && readOnlyPerkObject.PerkListIndex == index)
						{
							list.Add(readOnlyPerkObject);
							break;
						}
					}
				}
				return list;
			}

			// Token: 0x06003F85 RID: 16261 RVA: 0x000F8978 File Offset: 0x000F6B78
			public override void Deserialize(MBObjectManager objectManager, XmlNode node)
			{
				base.Deserialize(objectManager, node);
				this.HeroCharacter = MultiplayerClassDivisions.GetMPCharacter(node.Attributes["hero"].Value);
				this.TroopCharacter = MultiplayerClassDivisions.GetMPCharacter(node.Attributes["troop"].Value);
				XmlAttribute xmlAttribute = node.Attributes["banner_bearer"];
				string text = (xmlAttribute != null) ? xmlAttribute.Value : null;
				if (text != null)
				{
					this.BannerBearerCharacter = MultiplayerClassDivisions.GetMPCharacter(text);
				}
				XmlAttribute xmlAttribute2 = node.Attributes["hero_idle_anim"];
				this.HeroIdleAnim = ((xmlAttribute2 != null) ? xmlAttribute2.Value : null);
				XmlAttribute xmlAttribute3 = node.Attributes["hero_mount_idle_anim"];
				this.HeroMountIdleAnim = ((xmlAttribute3 != null) ? xmlAttribute3.Value : null);
				XmlAttribute xmlAttribute4 = node.Attributes["troop_idle_anim"];
				this.TroopIdleAnim = ((xmlAttribute4 != null) ? xmlAttribute4.Value : null);
				XmlAttribute xmlAttribute5 = node.Attributes["troop_mount_idle_anim"];
				this.TroopMountIdleAnim = ((xmlAttribute5 != null) ? xmlAttribute5.Value : null);
				this.Culture = this.HeroCharacter.Culture;
				this.ClassGroup = new MultiplayerClassDivisions.MPHeroClassGroup(this.HeroCharacter.DefaultFormationClass.GetName());
				this.TroopMultiplier = (float)Convert.ToDouble(node.Attributes["multiplier"].Value);
				this.TroopCost = Convert.ToInt32(node.Attributes["cost"].Value);
				this.ArmorValue = Convert.ToInt32(node.Attributes["armor"].Value);
				XmlAttribute xmlAttribute6 = node.Attributes["casual_cost"];
				XmlAttribute xmlAttribute7 = node.Attributes["battle_cost"];
				this.TroopCasualCost = ((xmlAttribute6 != null) ? Convert.ToInt32(node.Attributes["casual_cost"].Value) : this.TroopCost);
				this.TroopBattleCost = ((xmlAttribute7 != null) ? Convert.ToInt32(node.Attributes["battle_cost"].Value) : this.TroopCost);
				this.Health = 100;
				this.MeleeAI = 50;
				this.RangedAI = 50;
				XmlNode xmlNode = node.Attributes["hitpoints"];
				if (xmlNode != null)
				{
					this.Health = Convert.ToInt32(xmlNode.Value);
				}
				this.HeroMovementSpeedMultiplier = (float)Convert.ToDouble(node.Attributes["movement_speed"].Value);
				this.HeroCombatMovementSpeedMultiplier = (float)Convert.ToDouble(node.Attributes["combat_movement_speed"].Value);
				this.HeroTopSpeedReachDuration = (float)Convert.ToDouble(node.Attributes["acceleration"].Value);
				XmlAttribute xmlAttribute8 = node.Attributes["troop_movement_speed"];
				XmlAttribute xmlAttribute9 = node.Attributes["troop_combat_movement_speed"];
				XmlAttribute xmlAttribute10 = node.Attributes["troop_acceleration"];
				this.TroopMovementSpeedMultiplier = ((xmlAttribute8 != null) ? ((float)Convert.ToDouble(xmlAttribute8.Value)) : this.HeroMovementSpeedMultiplier);
				this.TroopCombatMovementSpeedMultiplier = ((xmlAttribute9 != null) ? ((float)Convert.ToDouble(xmlAttribute9.Value)) : this.HeroCombatMovementSpeedMultiplier);
				this.TroopTopSpeedReachDuration = ((xmlAttribute10 != null) ? ((float)Convert.ToDouble(xmlAttribute10.Value)) : this.HeroTopSpeedReachDuration);
				this.MeleeAI = Convert.ToInt32(node.Attributes["melee_ai"].Value);
				this.RangedAI = Convert.ToInt32(node.Attributes["ranged_ai"].Value);
				TargetIconType iconType;
				if (Enum.TryParse<TargetIconType>(node.Attributes["icon"].Value, true, out iconType))
				{
					this.IconType = iconType;
				}
				foreach (object obj in node.ChildNodes)
				{
					XmlNode xmlNode2 = (XmlNode)obj;
					if (xmlNode2.NodeType != XmlNodeType.Comment && xmlNode2.Name == "Perks")
					{
						this._perks = new List<IReadOnlyPerkObject>();
						foreach (object obj2 in xmlNode2.ChildNodes)
						{
							XmlNode xmlNode3 = (XmlNode)obj2;
							if (xmlNode3.NodeType != XmlNodeType.Comment)
							{
								this._perks.Add(MPPerkObject.Deserialize(xmlNode3));
							}
						}
					}
				}
			}

			// Token: 0x06003F86 RID: 16262 RVA: 0x000F8E04 File Offset: 0x000F7004
			public bool IsTroopCharacter(BasicCharacterObject character)
			{
				return this.TroopCharacter == character;
			}

			// Token: 0x04001FF6 RID: 8182
			private List<IReadOnlyPerkObject> _perks = new List<IReadOnlyPerkObject>();
		}

		// Token: 0x020005EB RID: 1515
		public class MPHeroClassGroup
		{
			// Token: 0x06003F88 RID: 16264 RVA: 0x000F8E22 File Offset: 0x000F7022
			public MPHeroClassGroup(string stringId)
			{
				this.StringId = stringId;
				this.Name = GameTexts.FindText("str_troop_type_name", this.StringId);
			}

			// Token: 0x06003F89 RID: 16265 RVA: 0x000F8E47 File Offset: 0x000F7047
			public override bool Equals(object obj)
			{
				return obj is MultiplayerClassDivisions.MPHeroClassGroup && ((MultiplayerClassDivisions.MPHeroClassGroup)obj).StringId.Equals(this.StringId);
			}

			// Token: 0x06003F8A RID: 16266 RVA: 0x000F8E69 File Offset: 0x000F7069
			public override int GetHashCode()
			{
				return base.GetHashCode();
			}

			// Token: 0x04001FF7 RID: 8183
			public readonly string StringId;

			// Token: 0x04001FF8 RID: 8184
			public readonly TextObject Name;
		}
	}
}
