
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

var secKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("fdshgsjkdfgsdjkfgsdjkfgsdjkfgqsdkjgfsdhkgflsqjgDFYIUVHBJLKJGFD"));

JwtSecurityTokenHandler handler = new();

string token = handler.WriteToken(new JwtSecurityToken(
    "tf", // issuer
    "tf", // audience
    [
        new Claim(ClaimTypes.Email, "lykhun@gmail.com"),
        new Claim(ClaimTypes.Role, "Admin"),
        new Claim(ClaimTypes.NameIdentifier, "42"),
    ], // claims
    DateTime.Now, // NBF
    DateTime.Now.AddDays(3), // EXP,
    new SigningCredentials(
        secKey,
        SecurityAlgorithms.HmacSha256
    ) 
));

Console.WriteLine(token);


try
{
    handler.ValidateToken("eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJodHRwOi8vc2NoZW1hcy54bWxzb2FwLm9yZy93cy8yMDA1LzA1L2lkZW50aXR5L2NsYWltcy9lbWFpbGFkZHJlc3MiOiJseWtodW5AZ21haWwuY29tIiwiaHR0cDovL3NjaGVtYXMubWljcm9zb2Z0LmNvbS93cy8yMDA4LzA2L2lkZW50aXR5L2NsYWltcy9yb2xlIjoiQWRtaW4iLCJodHRwOi8vc2NoZW1hcy54bWxzb2FwLm9yZy93cy8yMDA1LzA1L2lkZW50aXR5L2NsYWltcy9uYW1laWRlbnRpZmllciI6IjQyIiwibmJmIjoxNzgwOTI2MTQ1LCJleHAiOjE3ODExODUzNDUsImlzcyI6InRmIiwiYXVkIjoidGYifQ.Udv5KL_5jAmYMzD5NRaBfRNm3I2t1BJcaL2Jzmdyjzc", new TokenValidationParameters
    {
        ValidateAudience = true,
        ValidAudiences = ["tf"],
        ValidateIssuer = true,
        ValidIssuers = ["tf", "meta", "google"],
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = secKey
    }, out SecurityToken t);
}
catch(Exception e)     
{
    Console.WriteLine("Token Invalide");
}