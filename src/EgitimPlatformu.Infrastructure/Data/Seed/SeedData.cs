using EgitimPlatformu.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Threading.Tasks;

namespace EgitimPlatformu.Infrastructure.Data.Seed
{
    public static class SeedData
    {
        public static async Task Initialize(IServiceProvider serviceProvider)
        {
            //servisleri alıcaz
            var roleManager = serviceProvider.GetRequiredService <RoleManager<IdentityRole<Guid>>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<User>>();

            //oluşturmak istediğimiz roller aşağıda
            string[] roleNames = { "Egitmen", "Ogrenci" };

            foreach(var roleName in roleNames)
            {
                //rol veritabanında var mı diye kontrol edicez
                var roleExist = await roleManager.RoleExistsAsync(roleName);
                if(!roleExist)
                {
                    await roleManager.CreateAsync(new IdentityRole<Guid>(roleName));
                }
            }

            //test için varsayılan bir eğitmen kullanıcısı oluşturcaz
            var instructorUser = await userManager.FindByEmailAsync("egitmen@example.com");
            if(instructorUser == null)
            {
                var newInstructorUser = new User()
                {
                    FirstName = "Varsayılan",
                    LastName = "Egitmen",
                    UserName = "egitmen",
                    Email = "egitmen@example.com",
                    EmailConfirmed = true
                };

                //kullancıya "Egitmen123!" şifresiyle oluşturcaz
                var createInstructorResult = await userManager.CreateAsync(newInstructorUser, "Egitmen123!");
                if(createInstructorResult.Succeeded)
                {
                    //oluşturulan kullancıya "Eğitmen" rolünü atıcaz
                    await userManager.AddToRoleAsync(newInstructorUser, "Egitmen");
                }
             }
        }
    }
}
