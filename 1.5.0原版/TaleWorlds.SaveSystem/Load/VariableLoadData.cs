using System;
using TaleWorlds.Library;
using TaleWorlds.SaveSystem.Definition;

namespace TaleWorlds.SaveSystem.Load
{
	// Token: 0x02000041 RID: 65
	internal abstract class VariableLoadData
	{
		// Token: 0x1700006B RID: 107
		// (get) Token: 0x06000296 RID: 662 RVA: 0x0000CCEF File Offset: 0x0000AEEF
		// (set) Token: 0x06000297 RID: 663 RVA: 0x0000CCF7 File Offset: 0x0000AEF7
		public LoadContext Context { get; private set; }

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x06000298 RID: 664 RVA: 0x0000CD00 File Offset: 0x0000AF00
		// (set) Token: 0x06000299 RID: 665 RVA: 0x0000CD08 File Offset: 0x0000AF08
		public MemberTypeId MemberSaveId { get; private set; }

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x0600029A RID: 666 RVA: 0x0000CD11 File Offset: 0x0000AF11
		// (set) Token: 0x0600029B RID: 667 RVA: 0x0000CD19 File Offset: 0x0000AF19
		public SavedMemberType SavedMemberType { get; private set; }

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x0600029C RID: 668 RVA: 0x0000CD22 File Offset: 0x0000AF22
		// (set) Token: 0x0600029D RID: 669 RVA: 0x0000CD2A File Offset: 0x0000AF2A
		public object Data { get; private set; }

		// Token: 0x0600029E RID: 670 RVA: 0x0000CD33 File Offset: 0x0000AF33
		protected VariableLoadData(LoadContext context, IReader reader)
		{
			this.Context = context;
			this._reader = reader;
		}

		// Token: 0x0600029F RID: 671 RVA: 0x0000CD4C File Offset: 0x0000AF4C
		public void Read()
		{
			this.SavedMemberType = (SavedMemberType)this._reader.ReadByte();
			this.MemberSaveId = new MemberTypeId
			{
				TypeLevel = this._reader.ReadByte(),
				LocalSaveId = this._reader.ReadShort()
			};
			if (this.SavedMemberType == SavedMemberType.Object)
			{
				this.Data = this._reader.ReadInt();
				return;
			}
			if (this.SavedMemberType == SavedMemberType.Container)
			{
				this.Data = this._reader.ReadInt();
				return;
			}
			if (this.SavedMemberType == SavedMemberType.String)
			{
				this.Data = this._reader.ReadInt();
				return;
			}
			if (this.SavedMemberType == SavedMemberType.Enum)
			{
				this._saveId = SaveId.ReadSaveIdFrom(this._reader);
				this._typeDefinition = this.Context.DefinitionContext.TryGetTypeDefinition(this._saveId);
				string text = this._reader.ReadString();
				EnumDefinition enumDefinition = (EnumDefinition)this._typeDefinition;
				if (((enumDefinition != null) ? enumDefinition.Resolver : null) != null)
				{
					this.Data = enumDefinition.Resolver.ResolveObject(text);
					return;
				}
				this.Data = text;
				return;
			}
			else
			{
				if (this.SavedMemberType == SavedMemberType.BasicType)
				{
					this._saveId = SaveId.ReadSaveIdFrom(this._reader);
					this._typeDefinition = this.Context.DefinitionContext.TryGetTypeDefinition(this._saveId);
					BasicTypeDefinition basicTypeDefinition = (BasicTypeDefinition)this._typeDefinition;
					this.Data = basicTypeDefinition.Serializer.Deserialize(this._reader);
					return;
				}
				if (this.SavedMemberType == SavedMemberType.CustomStruct)
				{
					this.Data = this._reader.ReadInt();
				}
				return;
			}
		}

		// Token: 0x060002A0 RID: 672 RVA: 0x0000CEEC File Offset: 0x0000B0EC
		public void SetCustomStructData(object customStructObject)
		{
			this._customStructObject = customStructObject;
		}

		// Token: 0x060002A1 RID: 673 RVA: 0x0000CEF8 File Offset: 0x0000B0F8
		public object GetDataToUse()
		{
			object result = null;
			if (this.SavedMemberType == SavedMemberType.Object)
			{
				ObjectHeaderLoadData objectWithId = this.Context.GetObjectWithId((int)this.Data);
				if (objectWithId != null)
				{
					result = objectWithId.Target;
				}
			}
			else if (this.SavedMemberType == SavedMemberType.Container)
			{
				ContainerHeaderLoadData containerWithId = this.Context.GetContainerWithId((int)this.Data);
				if (containerWithId != null)
				{
					result = containerWithId.Target;
				}
			}
			else if (this.SavedMemberType == SavedMemberType.String)
			{
				int id = (int)this.Data;
				result = this.Context.GetStringWithId(id);
			}
			else if (this.SavedMemberType == SavedMemberType.Enum)
			{
				if (this._typeDefinition == null)
				{
					result = (string)this.Data;
				}
				else
				{
					EnumDefinition enumDefinition = (EnumDefinition)this._typeDefinition;
					Type type = this._typeDefinition.Type;
					if (Enum.IsDefined(type, this.Data) || enumDefinition.HasFlags)
					{
						result = Enum.Parse(type, (string)this.Data);
					}
				}
			}
			else if (this.SavedMemberType == SavedMemberType.BasicType)
			{
				result = this.Data;
			}
			else if (this.SavedMemberType == SavedMemberType.CustomStruct)
			{
				result = this._customStructObject;
			}
			return result;
		}

		// Token: 0x040000CE RID: 206
		private IReader _reader;

		// Token: 0x040000D3 RID: 211
		private TypeDefinitionBase _typeDefinition;

		// Token: 0x040000D4 RID: 212
		private SaveId _saveId;

		// Token: 0x040000D5 RID: 213
		private object _customStructObject;
	}
}
