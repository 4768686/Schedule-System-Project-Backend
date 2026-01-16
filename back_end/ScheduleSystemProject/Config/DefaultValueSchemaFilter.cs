using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.ComponentModel;
using System.Reflection;

namespace WebAPI.Config
{
    public class DefaultValueSchemaFilter : ISchemaFilter
    {
        public void Apply(OpenApiSchema schema,SchemaFilterContext context)
        {
            if(schema == null) { return; }
            var objectSchema = schema;
            foreach (var property in objectSchema.Properties)
            {
                //指定对应类型默认值
                if (property.Value.Type == "string" && property.Value.Default == null)
                {
                    property.Value.Default = new OpenApiString("");
                }

                //指定对应字段名的默认值
                else if (property.Key == "pageIndex")
                {
                    property.Value.Example = new OpenApiInteger(1);
                }
                else if (property.Key == "pageSize")
                {
                    property.Value.Example = new OpenApiInteger(10);
                }

                //特性
                DefaultValueAttribute defaultValueAttribute =
                    context.ParameterInfo?.GetCustomAttribute<DefaultValueAttribute>();
                if (defaultValueAttribute != null)
                {
                    property.Value.Example = (IOpenApiAny)defaultValueAttribute.Value;
                }
            }
        }
    }
}
