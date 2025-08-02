using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Reflection;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using log4net;
using log4net.Appender;
using log4net.Repository.Hierarchy;
using Strxr.Trader.Common.Authentication;

namespace Strxr.Trader.Common
{
    public static class ExpandoHelper
    {
        public static void AddProperty(dynamic expando, string propertyName, object value)
        {
            var expandoDict = expando as IDictionary<string, object?>;
            expandoDict.Add(propertyName, value);
        }

        public static void SetProperty(dynamic expando, string propertyName, object value)
        {
            var expandoDict = expando as IDictionary<string, object?>;
            if (expandoDict.ContainsKey(propertyName))
            {
                expandoDict[propertyName] = value;
            }
            else
            {
                expandoDict.Add(propertyName, value);
            }
        }

        public static IDictionary<string, object?> GetKvp(dynamic expando)
        {
            return expando as IDictionary<string, object?>;
        }

        public static List<string> GetProperties(dynamic expando)
        {
            var expandoDict = expando as IDictionary<string, object?>;
            return [.. expandoDict.Keys];
        }

        public static object? GetPropertyValue(dynamic expando, string propertyName)
        {
            var expandoDict = expando as IDictionary<string, object?>;
            return expandoDict.TryGetValue(propertyName, out var value) ? value : null;
        }
    }
    public static class Utils
    {
        public static readonly string AppDateFormat = "dd MMM yyyy hh:mm:ss tt";
        private static readonly JsonSerializerOptions WriteIndentedOption = new ()
        {
            WriteIndented = true
        };

        public static string? GetCurrentLogFileName()
        {
            var logRepository = LogManager.GetRepository() as Hierarchy;
            if (logRepository != null)
            {
                foreach (var appender in logRepository.Root.Appenders)
                {
                    if (appender is FileAppender fileAppender)
                    {
                        return fileAppender.File;
                    }
                }
            }
            return null;
        }

        public static object? ConvertToType(string? value, Type targetType)
        {
            if (targetType.IsGenericType && targetType.GetGenericTypeDefinition() == typeof(Nullable<>))
            {
                if (string.IsNullOrEmpty(value))
                {
                    return null;
                }

                var underlyingType = Nullable.GetUnderlyingType(targetType);
                return Convert.ChangeType(value, underlyingType);
            }

            return Convert.ChangeType(value, targetType);
        }

        public static string ToJsonString(this object? instance)
        {
            return instance == null ? string.Empty : JsonSerializer.Serialize(instance);
        }

        public static DateTime UnixTimeStampToDateTime(double unixTimeStamp)
        {
            // Unix timestamp is seconds past epoch
            DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
            dateTime = dateTime.AddSeconds(unixTimeStamp).ToLocalTime();
            return dateTime;
        }

        public static DateTime ToDateTimeFromTicker(this string str)
        {
            return !string.IsNullOrEmpty(str) && double.TryParse(str, out var doubleVal)
                ? UnixTimeStampToDateTime(doubleVal)
                : new DateTime();
        }

        public static string ToAppFormatString(this DateTime datetime)
        {
            return datetime.ToString(AppDateFormat, CultureInfo.InvariantCulture);
        }

        public static DateTime ParseAppFormatDateTimeString(this string str)
        {
            return string.IsNullOrEmpty(str)
                ? new DateTime()
                : DateTime.ParseExact(str, AppDateFormat, CultureInfo.InvariantCulture);
        }

        public static string GetProductVersion()
        {
            var assemblyFilePath = Assembly.GetEntryAssembly()?.Location;
            if (assemblyFilePath != null)
            {
                var fileVersionInfo = FileVersionInfo.GetVersionInfo(assemblyFilePath);
                return fileVersionInfo.FileVersion ?? "version";
            }
            return "version";
        }

        public static TokenClaims ToTokenClaims(this JwtSecurityToken? jwtToken)
        {
            return (jwtToken == null)
                ? new TokenClaims
                {
                    Subject = string.Empty,
                    IsEmailVerified = string.Empty,
                    Iss = string.Empty,
                    CognitoUser = string.Empty,
                    OriginalJwtId = string.Empty,
                    Aud = string.Empty,
                    EventId = string.Empty,
                    TokenUse = string.Empty,
                    Name = string.Empty,
                    JwtId = string.Empty,
                    Email = string.Empty
                }
                : new TokenClaims
                {
                    Subject = jwtToken.Subject,
                    IsEmailVerified = Enumerable.FirstOrDefault<Claim>(jwtToken.Claims, c => c.Type == AppClaimTypes.IsEmailVerified)
                                          ?.Value ??
                                      string.Empty,
                    Iss = Enumerable.FirstOrDefault<Claim>(jwtToken.Claims, c => c.Type == AppClaimTypes.Iss)?.Value ?? string.Empty,
                    CognitoUser = Enumerable.FirstOrDefault<Claim>(jwtToken.Claims, c => c.Type == AppClaimTypes.CognitoUser)?.Value ??
                                  string.Empty,
                    OriginalJwtId = Enumerable.FirstOrDefault<Claim>(jwtToken.Claims, c => c.Type == AppClaimTypes.OriginalJwtId)?.Value ??
                                    string.Empty,
                    Aud = Enumerable.FirstOrDefault<Claim>(jwtToken.Claims, c => c.Type == AppClaimTypes.Aud)?.Value ?? string.Empty,
                    EventId = Enumerable.FirstOrDefault<Claim>(jwtToken.Claims, c => c.Type == AppClaimTypes.EventId)?.Value ??
                              string.Empty,
                    TokenUse = Enumerable.FirstOrDefault<Claim>(jwtToken.Claims, c => c.Type == AppClaimTypes.TokenUse)?.Value ??
                               string.Empty,
                    AuthTime = Enumerable.FirstOrDefault<Claim>(jwtToken.Claims, c => c.Type == AppClaimTypes.AuthTime)?.Value
                        .ToDateTimeFromTicker() ?? new DateTime(),
                    Name = Enumerable.FirstOrDefault<Claim>(jwtToken.Claims, c => c.Type == AppClaimTypes.Name)?.Value ?? string.Empty,
                    Expiry = Enumerable.FirstOrDefault<Claim>(jwtToken.Claims, c => c.Type == AppClaimTypes.Expiry)?.Value
                        .ToDateTimeFromTicker() ?? new DateTime(),
                    IssuedAat = Enumerable.FirstOrDefault<Claim>(jwtToken.Claims, c => c.Type == AppClaimTypes.IssuedAat)?.Value
                        .ToDateTimeFromTicker() ?? new DateTime(),
                    JwtId = Enumerable.FirstOrDefault<Claim>(jwtToken.Claims, c => c.Type == AppClaimTypes.JwtId)?.Value ?? string.Empty,
                    Email = Enumerable.FirstOrDefault<Claim>(jwtToken.Claims, c => c.Type == AppClaimTypes.Email)?.Value ?? string.Empty
                };
        }

        public static TokenClaims ToTokenClaims(this string token)
        {
            var handler = new JwtSecurityTokenHandler();
            JwtSecurityToken? jwtToken = handler.ReadJwtToken(token);
            return ToTokenClaims(jwtToken);
        }
    }
}
