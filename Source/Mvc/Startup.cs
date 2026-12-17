namespace Mvc
{
  using System;
  using System.Linq;
  using System.Reflection;

  using Microsoft.AspNetCore;
  using Microsoft.AspNetCore.Builder;
  using Microsoft.AspNetCore.Hosting;
  using Microsoft.AspNetCore.Http;
  using Microsoft.AspNetCore.Mvc;
  using Microsoft.AspNetCore.Rewrite;
  using Microsoft.Extensions.Configuration;
  using Microsoft.Extensions.DependencyInjection;
  using Microsoft.Net.Http.Headers;

  using AutoMapper;

  using Strata.Utility.AutoMapper;

  public class Startup
  {
    private const int DaysInYear = 365;

    public Startup(IConfiguration configuration)
    {
      Configuration = configuration;
    }

    public IConfiguration Configuration { get; }

    public static IWebHost BuildWebHost(string[] args) => WebHost.CreateDefaultBuilder(args).UseStartup<Startup>().Build();

    public static void Main(string[] args)
    {
      BuildWebHost(args).Run();
    }

    public void Configure(IApplicationBuilder app, IHostingEnvironment env)
    {
      if (env.IsDevelopment())
      {
        app.UseDeveloperExceptionPage();
      }
      else
      {
        app.UseResponseCaching();
      }

      app.UseRewriter(new RewriteOptions().AddRedirectToHttps());

      app.UseStaticFiles(new StaticFileOptions
      {
        OnPrepareResponse = context => context.Context.Response.GetTypedHeaders().CacheControl = new CacheControlHeaderValue { MaxAge = TimeSpan.FromDays(DaysInYear) }
      });

      app.UseMvc(routes => routes.MapRoute("default", "{controller=Demo}/{action=Index}/{id?}"));
    }

    public void ConfigureServices(IServiceCollection services)
    {
      services.AddResponseCaching();

      ConfigureAutoMapperService(services);

      services.Configure<MvcOptions>(options => options.Filters.Add(new RequireHttpsAttribute()));

      services.AddMvc();
    }

    private static void ConfigureAutoMapperService(IServiceCollection services)
    {
      var target = Assembly.GetEntryAssembly();

      var rootNamespace = target.ManifestModule.ScopeName.Split('.').First();

      var typesToMap = Configurator.GetTypesToMap(target, rootNamespace);

      services.AddAutoMapper(config => Configurator.Load(config, typesToMap), typesToMap);
    }
  }
}
