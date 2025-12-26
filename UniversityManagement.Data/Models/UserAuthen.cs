using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityManagement.Data.Models.Base;

namespace UniversityManagement.Data.Models
{
	public class UserAuthen : BasePersistentTrackedEntity
	{
		public static readonly string DocumentName = nameof(UserAuthen);
		[BsonId]
		[BsonRepresentation(BsonType.ObjectId)]
		public ObjectId Id { get; set; }
		public string UserName { get; set; }
		public string Password { get; set; }
		public bool Active { get; set; }
	}
}
