using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using TaleWorlds.Library;
using TaleWorlds.SaveSystem.Definition;

namespace TaleWorlds.SaveSystem.Load
{
	// Token: 0x0200003F RID: 63
	public class ObjectLoadData
	{
		// Token: 0x17000067 RID: 103
		// (get) Token: 0x0600027D RID: 637 RVA: 0x0000C58A File Offset: 0x0000A78A
		// (set) Token: 0x0600027E RID: 638 RVA: 0x0000C592 File Offset: 0x0000A792
		public int Id { get; private set; }

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x0600027F RID: 639 RVA: 0x0000C59B File Offset: 0x0000A79B
		// (set) Token: 0x06000280 RID: 640 RVA: 0x0000C5A3 File Offset: 0x0000A7A3
		public object Target { get; private set; }

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x06000281 RID: 641 RVA: 0x0000C5AC File Offset: 0x0000A7AC
		// (set) Token: 0x06000282 RID: 642 RVA: 0x0000C5B4 File Offset: 0x0000A7B4
		public LoadContext Context { get; private set; }

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x06000283 RID: 643 RVA: 0x0000C5BD File Offset: 0x0000A7BD
		// (set) Token: 0x06000284 RID: 644 RVA: 0x0000C5C5 File Offset: 0x0000A7C5
		public TypeDefinition TypeDefinition { get; private set; }

		// Token: 0x06000285 RID: 645 RVA: 0x0000C5D0 File Offset: 0x0000A7D0
		public object GetDataBySaveId(int localSaveId)
		{
			MemberLoadData memberLoadData = this._memberValues.SingleOrDefault((MemberLoadData value) => (int)value.MemberSaveId.LocalSaveId == localSaveId);
			if (memberLoadData != null)
			{
				return memberLoadData.GetDataToUse();
			}
			return null;
		}

		// Token: 0x06000286 RID: 646 RVA: 0x0000C610 File Offset: 0x0000A810
		public object GetMemberValueBySaveId(int localSaveId, int typeLevel)
		{
			MemberLoadData memberLoadData = this._memberValues.SingleOrDefault((MemberLoadData value) => (int)value.MemberSaveId.LocalSaveId == localSaveId && (int)value.MemberSaveId.TypeLevel == typeLevel);
			if (memberLoadData == null)
			{
				return null;
			}
			return memberLoadData.GetDataToUse();
		}

		// Token: 0x06000287 RID: 647 RVA: 0x0000C654 File Offset: 0x0000A854
		public object GetMemberValueBySaveId(int localSaveId)
		{
			MemberLoadData memberLoadData = this._memberValues.SingleOrDefault((MemberLoadData value) => (int)value.MemberSaveId.LocalSaveId == localSaveId);
			if (memberLoadData == null)
			{
				return null;
			}
			return memberLoadData.GetDataToUse();
		}

		// Token: 0x06000288 RID: 648 RVA: 0x0000C690 File Offset: 0x0000A890
		public object GetFieldValueBySaveId(int localSaveId)
		{
			FieldLoadData fieldLoadData = this._fieldValues.SingleOrDefault((FieldLoadData value) => (int)value.MemberSaveId.LocalSaveId == localSaveId);
			if (fieldLoadData == null)
			{
				return null;
			}
			return fieldLoadData.GetDataToUse();
		}

		// Token: 0x06000289 RID: 649 RVA: 0x0000C6CC File Offset: 0x0000A8CC
		public object GetPropertyValueBySaveId(int localSaveId)
		{
			PropertyLoadData propertyLoadData = this._propertyValues.SingleOrDefault((PropertyLoadData value) => (int)value.MemberSaveId.LocalSaveId == localSaveId);
			if (propertyLoadData == null)
			{
				return null;
			}
			return propertyLoadData.GetDataToUse();
		}

		// Token: 0x0600028A RID: 650 RVA: 0x0000C708 File Offset: 0x0000A908
		public bool HasMember(int localSaveId)
		{
			return this._memberValues.Any((MemberLoadData x) => (int)x.MemberSaveId.LocalSaveId == localSaveId);
		}

		// Token: 0x0600028B RID: 651 RVA: 0x0000C73C File Offset: 0x0000A93C
		public bool HasMember(int localSaveId, int typeLevel)
		{
			return this._memberValues.Any((MemberLoadData x) => (int)x.MemberSaveId.LocalSaveId == localSaveId && (int)x.MemberSaveId.TypeLevel == typeLevel);
		}

		// Token: 0x0600028C RID: 652 RVA: 0x0000C774 File Offset: 0x0000A974
		public ObjectLoadData(LoadContext context, int id)
		{
			this.Context = context;
			this.Id = id;
			this._propertyValues = new List<PropertyLoadData>();
			this._fieldValues = new List<FieldLoadData>();
			this._memberValues = new List<MemberLoadData>();
			this._childStructs = new List<ObjectLoadData>();
		}

		// Token: 0x0600028D RID: 653 RVA: 0x0000C7C4 File Offset: 0x0000A9C4
		public ObjectLoadData(ObjectHeaderLoadData headerLoadData)
		{
			this.Id = headerLoadData.Id;
			this.Target = headerLoadData.Target;
			this.Context = headerLoadData.Context;
			this.TypeDefinition = headerLoadData.TypeDefinition;
			this._propertyValues = new List<PropertyLoadData>();
			this._fieldValues = new List<FieldLoadData>();
			this._memberValues = new List<MemberLoadData>();
			this._childStructs = new List<ObjectLoadData>();
		}

		// Token: 0x0600028E RID: 654 RVA: 0x0000C834 File Offset: 0x0000AA34
		public void InitializeReaders(SaveEntryFolder saveEntryFolder)
		{
			BinaryReader binaryReader = saveEntryFolder.GetEntry(new EntryId(-1, SaveEntryExtension.Basics)).GetBinaryReader();
			this._saveId = SaveId.ReadSaveIdFrom(binaryReader);
			this._propertyCount = binaryReader.ReadShort();
			this._childStructCount = binaryReader.ReadShort();
			for (int i = 0; i < (int)this._childStructCount; i++)
			{
				ObjectLoadData item = new ObjectLoadData(this.Context, i);
				this._childStructs.Add(item);
			}
			foreach (SaveEntry saveEntry in saveEntryFolder.ChildEntries)
			{
				if (saveEntry.Id.Extension == SaveEntryExtension.Property)
				{
					BinaryReader binaryReader2 = saveEntry.GetBinaryReader();
					PropertyLoadData item2 = new PropertyLoadData(this, binaryReader2);
					this._propertyValues.Add(item2);
					this._memberValues.Add(item2);
				}
				else if (saveEntry.Id.Extension == SaveEntryExtension.Field)
				{
					BinaryReader binaryReader3 = saveEntry.GetBinaryReader();
					FieldLoadData item3 = new FieldLoadData(this, binaryReader3);
					this._fieldValues.Add(item3);
					this._memberValues.Add(item3);
				}
			}
			for (int j = 0; j < (int)this._childStructCount; j++)
			{
				ObjectLoadData objectLoadData = this._childStructs[j];
				SaveEntryFolder childFolder = saveEntryFolder.GetChildFolder(new FolderId(j, SaveFolderExtension.Struct));
				objectLoadData.InitializeReaders(childFolder);
			}
		}

		// Token: 0x0600028F RID: 655 RVA: 0x0000C9A4 File Offset: 0x0000ABA4
		public void CreateStruct()
		{
			this.TypeDefinition = (this.Context.DefinitionContext.TryGetTypeDefinition(this._saveId) as TypeDefinition);
			if (this.TypeDefinition != null)
			{
				Type type = this.TypeDefinition.Type;
				this.Target = FormatterServices.GetUninitializedObject(type);
			}
			foreach (ObjectLoadData objectLoadData in this._childStructs)
			{
				objectLoadData.CreateStruct();
			}
		}

		// Token: 0x06000290 RID: 656 RVA: 0x0000CA38 File Offset: 0x0000AC38
		public void FillCreatedObject()
		{
			foreach (ObjectLoadData objectLoadData in this._childStructs)
			{
				objectLoadData.CreateStruct();
			}
		}

		// Token: 0x06000291 RID: 657 RVA: 0x0000CA88 File Offset: 0x0000AC88
		public void Read()
		{
			foreach (ObjectLoadData objectLoadData in this._childStructs)
			{
				objectLoadData.Read();
			}
			foreach (MemberLoadData memberLoadData in this._memberValues)
			{
				memberLoadData.Read();
				if (memberLoadData.SavedMemberType == SavedMemberType.CustomStruct)
				{
					int index = (int)memberLoadData.Data;
					object target = this._childStructs[index].Target;
					memberLoadData.SetCustomStructData(target);
				}
			}
		}

		// Token: 0x06000292 RID: 658 RVA: 0x0000CB4C File Offset: 0x0000AD4C
		public void FillObject()
		{
			foreach (ObjectLoadData objectLoadData in this._childStructs)
			{
				objectLoadData.FillObject();
			}
			foreach (FieldLoadData fieldLoadData in this._fieldValues)
			{
				fieldLoadData.FillObject();
			}
			foreach (PropertyLoadData propertyLoadData in this._propertyValues)
			{
				propertyLoadData.FillObject();
			}
		}

		// Token: 0x040000C7 RID: 199
		private short _propertyCount;

		// Token: 0x040000C8 RID: 200
		private List<PropertyLoadData> _propertyValues;

		// Token: 0x040000C9 RID: 201
		private List<FieldLoadData> _fieldValues;

		// Token: 0x040000CA RID: 202
		private List<MemberLoadData> _memberValues;

		// Token: 0x040000CB RID: 203
		private SaveId _saveId;

		// Token: 0x040000CC RID: 204
		private List<ObjectLoadData> _childStructs;

		// Token: 0x040000CD RID: 205
		private short _childStructCount;
	}
}
