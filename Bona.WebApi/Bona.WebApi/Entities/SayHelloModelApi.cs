namespace Bona.WebApi.Entities
{
    public record SayHelloModelApi(string SayName, string SayToName, string Text);

    public record GetHelloModelResponseApi(string Text);
}
