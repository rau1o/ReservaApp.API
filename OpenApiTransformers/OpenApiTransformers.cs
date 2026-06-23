// ─────────────────────────────────────────────────────────────────────────────
// OpenApiTransformers/BearerSecuritySchemeTransformer.cs
//
// Agrega el esquema de seguridad "Bearer" (JWT) al documento OpenAPI nativo
// de .NET 10 y lo aplica como requirement a cada operación cuyo endpoint
// tenga autenticación configurada.
//
// Este es el patrón oficial recomendado por Microsoft para .NET 10:
// https://learn.microsoft.com/aspnet/core/fundamentals/openapi/customize-openapi
//
// IMPORTANTE: NO se usa `OpenApiSecurityScheme.Reference` ni el namespace
// `Microsoft.OpenApi.Models` (eso es Microsoft.OpenApi 1.x / Swashbuckle clásico).
// El namespace correcto en Microsoft.OpenApi 2.x es `Microsoft.OpenApi` y el
// modelo usa `IOpenApiSecurityScheme` (interfaz) en los diccionarios de
// SecuritySchemes, con `OpenApiSecuritySchemeReference` para referenciarlo
// desde cada operación.
// ─────────────────────────────────────────────────────────────────────────────
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace ReservaApp.API.OpenApiTransformers;

internal sealed class BearerSecuritySchemeTransformer(
    IAuthenticationSchemeProvider authenticationSchemeProvider) : IOpenApiDocumentTransformer
{
    public async Task TransformAsync(
        OpenApiDocument document,
        OpenApiDocumentTransformerContext context,
        CancellationToken cancellationToken)
    {
        var authenticationSchemes = await authenticationSchemeProvider.GetAllSchemesAsync();

        if (!authenticationSchemes.Any(scheme => scheme.Name == "Bearer"))
            return;

        document.Components ??= new OpenApiComponents();
        document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();

        document.Components.SecuritySchemes["Bearer"] = new OpenApiSecurityScheme
        {
            Type         = SecuritySchemeType.Http,
            Scheme       = "bearer",
            BearerFormat = "JWT",
            In           = ParameterLocation.Header,
            Description  = "Ingresa el token JWT obtenido en /api/auth/login (sin el prefijo 'Bearer ')."
        };

        // Aplicamos el requirement a TODAS las operaciones del documento.
        // (Los endpoints sin [Authorize] simplemente ignorarán el header si no se envía.)
        foreach (var pathItem in document.Paths.Values)
        {
            foreach (var operation in pathItem.Operations.Values)
            {
                operation.Security ??= new List<OpenApiSecurityRequirement>();
                operation.Security.Add(new OpenApiSecurityRequirement
                {
                    [new OpenApiSecuritySchemeReference("Bearer", document)] = new List<string>()
                });
            }
        }
    }
}
