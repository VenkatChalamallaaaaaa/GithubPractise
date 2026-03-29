using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(ItjobCafeApp.Startup))]
namespace ItjobCafeApp
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
