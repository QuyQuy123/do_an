using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

public class AuthenticationResponse
{
    public string Id { get; set; }
    public string UserName { get; set; }
    public string FullName { get; set; }
    public string PhoneNumber { get; set; }
    public string IdNumber { get; set; }
    public string Address { get; set; }
    public List<string> Roles { get; set; }
    public bool IsVerified { get; set; }
    public string JWToken { get; set; }
    public string ExpiredAt { get; set; }
    public string RefreshToken { get; set; }
    public bool FirstLogin { get; set; }

    public string DOB { get; set; }
    public string Gender { get; set; }
    public int RequestCount { get; set; }
    public string ImageAvatarUrl { get; set; }
    public string CurrentAcademicYear { get; set; }
    public int ClassId { get; set; }
    public bool Succeeded { get; set; }
    public bool IsCaptcha { get; set; } = false;


}

public class AuthenticationCPLResponse
{
    public string FullName { get; set; }
    public string PhoneNumber { get; set; }
    public string IdNumber { get; set; }
    public string Address { get; set; }
    public string MBCif { get; set; }
    public string MBSession { get; set; }
}

public class AuthenKeyCPL
{
    public string Id { get; set; }
    public string UserId { get; set; }
    public DateTimeOffset Expired { get; set; }
}

