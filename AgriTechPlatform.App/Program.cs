using AgriTechPlatform.App.Dao;
using AgriTechPlatform.App.Main;
using AgriTechPlatform.App.Services;

IAgriTechDao dao = new AgriTechDaoImpl();
IAgriTechService service = new AgriTechServiceImpl(dao);

MainModule.Run(service);