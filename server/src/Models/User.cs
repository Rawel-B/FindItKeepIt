using System.ComponentModel.DataAnnotations;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace server.src.Models {
     public class User {
          [BsonId]
          [BsonRepresentation(BsonType.ObjectId)]
          public string? Id { get; set; }
          [Required]
          public required string Email { get; set; }
          [Required]
          public required string Username { get; set; }
          [Required]
          public string? Password { get; set; }
          public DateTime? DateOfBirth { get; set; }
     }
}