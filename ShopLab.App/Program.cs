using System.Reflection;
using log4net;
using log4net.Config;
using ShopLab.App.Services;

var logRepository = LogManager.GetRepository(Assembly.GetEntryAssembly()!);
var configPath = Path.Combine(AppContext.BaseDirectory, "log4net.config");
XmlConfigurator.Configure(logRepository, new FileInfo(configPath));

var logger = LogManager.GetLogger(typeof(Program));
var service = new ShopService(logger);

service.InitializeSampleData();
service.RunInteractiveConsole();
