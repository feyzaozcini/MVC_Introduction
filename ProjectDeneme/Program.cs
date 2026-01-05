//model view controller
//controller : istekleri ilk karşılayan mekanizma
//view : sayfaların ait oldugu alan
//model: model classların barındığı alan
using Microsoft.EntityFrameworkCore;
using ProjectDeneme.Contexts;

var builder = WebApplication.CreateBuilder(args);

//services
builder.Services.AddMvc();
builder.Services.AddDbContext<AppDbContext>(x => x.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConn")).UseLazyLoadingProxies());

var app = builder.Build(); //servisleri derledik web app dönüyor

// /contact => iletişim sayfasına 
//route oluşturmamız gerekiyor

//app.MapGet("/contact", () => "İletişim");
//app.MapGet("/about", () => "Hakkımızda");

//routing (rota)

app.UseRouting();
app.UseEndpoints(x =>
{
    //proje ayağa kaldırıldığında varsayılan olarak home adında controller ve bu controller içerisinde index adında metota istek yönlendirelcek

    x.MapDefaultControllerRoute();

    //home var mı ona bakıyor index var mı ona bakıyor home/index/id id tanımlama zorunluluğu yok 
});

//pipeline devreye giriyor işlem adımları
app.Run();