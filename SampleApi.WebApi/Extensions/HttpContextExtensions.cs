using SampleApi.WebApi.Models;

namespace SampleApi.WebApi.Extensions;

public static class HttpContextExtensions
{
    public static Organization? Organization(this HttpContext context) =>
        context.Items[Constants.HttpContextItems.Organization] as Organization;
}
