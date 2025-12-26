using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;
using System;

public class UserTokenModel
{
	[BsonId]
	[BsonRepresentation(BsonType.ObjectId)]
	public string Id { get; set; }
	public string Token { get; set; }
	public string RefrestToken { get; set; }
	public DateTime Expires { get; set; }
	public string UserId { get; set; }
}
