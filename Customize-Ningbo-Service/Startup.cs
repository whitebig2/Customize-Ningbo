using Customize_Ningbo_Service.Models.DataModels;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.OpenApi.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Serialization;
using Microsoft.Extensions.FileProviders;
using NLog;

namespace Customize_Ningbo_Service
{

    //日期格式化
    public class DateTimeConverterUsingDateTimeParse : JsonConverter<DateTime>
    {
        public override DateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            return DateTime.Parse(reader.GetString());
        }
        public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.ToString("yyyy-MM-ddTHH:mm:ss"));
        }
    }


    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            //use nlog
            LogManager.LoadConfiguration(Path.Combine(Directory.GetCurrentDirectory(),"nlog.config"));
            Configuration = configuration;
        }

        public static IConfiguration Configuration { get; private set; }

        string _defaultCorsPolicyName = "AllowAnyOrigin";
        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddEntityFrameworkSqlServer().AddDbContext<NingBoServeContext>(options =>
            {
                options.UseSqlServer(Configuration.GetConnectionString("NingBoServeContext")); //读取配置文件中的链接字符串        
            });
            services.Configure<FormOptions>(options =>
            {
                // Set the limit 
                options.MultipartBodyLengthLimit = long.MaxValue;
            });
            services.AddControllers().AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.Converters.Add(new DateTimeConverterUsingDateTimeParse());
            });
            //services.AddControllersWithViews(options => {
            //    options.AllowEmptyInputInBodyModelBinding = true;
            //});
            services.AddControllers().AddNewtonsoftJson(opt =>
            {
                 opt.SerializerSettings.ContractResolver = new DefaultContractResolver();//json返回原样的大小写
            });
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "Customize_Ningbo_Service", Version = "v1" });
                var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
                c.IncludeXmlComments(xmlPath);
            });

            var frameworkAddress = Configuration.GetSection("FWIntranet")?.Value;
            var outerFrameworkAddress = Configuration.GetSection("FWExtranet")?.Value;
            Console.WriteLine("frameworkAddress：" + frameworkAddress);
            services.AddCors(
                options => options.AddPolicy(_defaultCorsPolicyName,
                    builder => builder.WithOrigins(new string[] { outerFrameworkAddress, frameworkAddress, "localhost" })
                        .AllowCredentials()
                        .AllowAnyHeader()
                        .AllowAnyMethod()
                )
            );
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            app.UseDeveloperExceptionPage();
            app.UseSwagger();
            app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "Customize_Ningbo_Service v1"));

            app.UseHttpsRedirection();

            app.UseRouting();

            // app.UseHttpsRedirection();
            //默认wwwroot文件夹
            //app.UseStaticFiles();
            //从新定义静态文件夹
            app.UseStaticFiles(new StaticFileOptions
            {
                FileProvider = new PhysicalFileProvider(Path.Combine(env.ContentRootPath, "UpFiles")),
                RequestPath = "/UpFiles"
            });
            app.UseCors(_defaultCorsPolicyName); // Enable CORS!

            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }
    }
}
