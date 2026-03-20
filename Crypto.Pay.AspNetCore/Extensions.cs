using Crypto.Pay.Requests.Abstractions;
using Crypto.Pay.Serialization;
using Crypto.Pay.Types;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.Extensions.DependencyInjection;
using System.Text;
using System.Text.Json;

namespace Crypto.Pay.AspNetCore;

public static class Extensions
{
    public static IServiceCollection ConfigureCryptoPayMvc(this IServiceCollection services)
        => services.Configure<MvcOptions>(options =>
        {
            options.InputFormatters.Insert(0, _inputFormatter);
            options.OutputFormatters.Insert(0, _outputFormatter);
        });

    private static readonly CryptoPayInputFormatter _inputFormatter = new();
    private static readonly CryptoPayOutputFormatter _outputFormatter = new();

    private sealed class CryptoPayInputFormatter : TextInputFormatter
    {
        public CryptoPayInputFormatter()
        {
            SupportedEncodings.Add(Encoding.UTF8);
            SupportedMediaTypes.Add("application/json");
        }

        protected override bool CanReadType(Type type) => type == typeof(WebhookUpdate);

        public sealed override async Task<InputFormatterResult> ReadRequestBodyAsync(InputFormatterContext context, Encoding encoding)
        {
            object? model = await JsonSerializer.DeserializeAsync(context.HttpContext.Request.Body, context.ModelType, JsonApi.Options, context.HttpContext.RequestAborted);
            return await InputFormatterResult.SuccessAsync(model);
        }
    }

    private sealed class CryptoPayOutputFormatter : TextOutputFormatter
    {
        public CryptoPayOutputFormatter()
        {
            SupportedEncodings.Add(Encoding.UTF8);
            SupportedMediaTypes.Add("application/json");
        }

        protected override bool CanWriteType(Type? type) => typeof(IRequest).IsAssignableFrom(type);

        public sealed override async Task WriteResponseBodyAsync(OutputFormatterWriteContext context, Encoding selectedEncoding)
        {
            Stream stream = context.HttpContext.Response.Body;
            await JsonSerializer.SerializeAsync(stream, context.Object, JsonApi.Options, context.HttpContext.RequestAborted);
        }
    }
}
