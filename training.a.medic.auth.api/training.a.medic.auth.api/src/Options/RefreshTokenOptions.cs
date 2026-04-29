namespace Training.A.Medic.Auth.Api.Options;

public class RefreshTokenOptions
{
    public const string SectionName = "RefreshToken";

    public int LifetimeDays { get; set; } = 7;
}
