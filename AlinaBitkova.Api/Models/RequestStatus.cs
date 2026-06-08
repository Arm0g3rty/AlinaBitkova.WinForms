using System.Text.Json.Serialization;

namespace AlinaBitkova.Api.Models;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum RequestStatus
{
    New,
    InProgress,
    Resolved,
    Cancelled
}