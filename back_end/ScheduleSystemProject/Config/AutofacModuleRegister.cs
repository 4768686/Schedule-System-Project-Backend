//不要动这个文件  此文件目的是批量注册

using Autofac;
using System.Reflection;
namespace WebAPI.Config
{
    //重写Autofac管道的Load方法，进行注册注入
    public class AutofacModuleRegister:Autofac.Module
    {
        protected override void Load(ContainerBuilder builder)
        {
            Assembly interfaceAssembly = Assembly.Load("Interface");
            Assembly serviceAssembly = Assembly.Load("Service");
            builder.RegisterAssemblyTypes(interfaceAssembly, serviceAssembly).AsImplementedInterfaces();
        }
    }
}
