using D_DWeb.Data.Entities;
using Microsoft.AspNetCore.Identity;
using System.Text.Json;
using Serilog;

namespace D_DWeb.Data
{
    public class DnDSeeder
    {
        private readonly ApplicationDbContext _db;
        private readonly IWebHostEnvironment _hosting;
        private readonly RoleManager<IdentityRole<int>> _roleManager;

        public DnDSeeder(ApplicationDbContext context,
            IWebHostEnvironment hosting,
            RoleManager<IdentityRole<int>> roleManager)
        {
            _db = context;
            _hosting = hosting;     //will be used to find the full path of the project 
            _roleManager = roleManager;
        }

        public async Task Seed()
        {
            //Verify that the database exists. Hover over the method and read the documentation. 
            _db.Database.EnsureCreated();

            //If there are no Monster then create the sample data from Monsters.json
            if (!_db.Monsters.Any())
            {
                //ContentRootPath is refering to the folders not related to wwwroot
                var file = Path.Combine(_hosting.ContentRootPath, "Data/JsonData/Monsters.json");
                var json = File.ReadAllText(file);

                //Deserialise the json file into the List of Monster class
                var monsters = JsonSerializer.Deserialize<IEnumerable<Monster>>(json);

                //Add all monsters to the database
                _db.Monsters.AddRange(monsters);

                _db.SaveChanges();  //commit changes to the database (make permanent) 
                
                Log.Information("Added Monsters to the Database");
            }

            if (!_db.Spells.Any())
            {
                var file = Path.Combine(_hosting.ContentRootPath, "Data/JsonData/Spells.json");
                var json = File.ReadAllText(file); 

                var spells = JsonSerializer.Deserialize<IEnumerable<Spells>>(json);

                _db.Spells.AddRange(spells); 
                _db.SaveChanges();
                Log.Information("Added Spells to the Database"); 
            }

            if (!_db.Classes.Any())
            {
                var file = Path.Combine(_hosting.ContentRootPath, "Data/JsonData/Classes.json");
                var json = File.ReadAllText(file);

                var classes = JsonSerializer.Deserialize<IEnumerable<Spells>>(json);

                _db.Spells.AddRange(classes);
                _db.SaveChanges();
                Log.Information("Added Classes to the Database");
            }

            if (!_roleManager.Roles.Any())
            {
                await _roleManager.CreateAsync(new IdentityRole<int>("Admin"));
                await _roleManager.CreateAsync(new IdentityRole<int>("Editor"));
                await _roleManager.CreateAsync(new IdentityRole<int>("User"));

                Log.Information("Added Roles to the Database");
            }
        }
    }
}