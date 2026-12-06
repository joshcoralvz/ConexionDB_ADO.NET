using PastelcaseApp.Connection;
using PastelcaseApp.Repository;
using PastelcaseApp.Screens;
using PastelcaseApp.Services;

var db = new AppDbCon("Database/pastelcase.db");
var pastelRepository = new PastelRepository(db);
var pastelService = new PastelService(pastelRepository);

var screen = new MainScreen(pastelService);
screen.ShowUI();