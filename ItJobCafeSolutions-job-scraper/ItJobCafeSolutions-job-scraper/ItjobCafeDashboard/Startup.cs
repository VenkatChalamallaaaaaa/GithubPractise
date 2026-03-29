using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(ItjobCafeDashboard.Startup))]
namespace ItjobCafeDashboard
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
