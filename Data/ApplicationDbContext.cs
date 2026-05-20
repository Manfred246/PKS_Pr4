using Microsoft.EntityFrameworkCore;
using TouristGuide.Models;

namespace TouristGuide.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<City> Cities => Set<City>();

    public DbSet<Attraction> Attractions => Set<Attraction>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<City>()
            .HasMany(city => city.Attractions)
            .WithOne(attraction => attraction.City)
            .HasForeignKey(attraction => attraction.CityId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<City>().HasData(
            new City
            {
                Id = 1,
                Name = "Москва",
                Region = "Центральная Россия",
                Population = 13104177,
                History = "Москва впервые упоминается в летописи в 1147 году. За столетия город прошел путь от крепости на Москве-реке до столицы государства, сохранив архитектурные памятники разных эпох и став крупнейшим культурным, деловым и транспортным центром страны.",
                CoatOfArmsUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/1/17/Coat_of_arms_of_Moscow.svg/500px-Coat_of_arms_of_Moscow.svg.png",
                PhotoUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/4/4d/Moscow_July_2011-16a.jpg/1200px-Moscow_July_2011-16a.jpg"
            },
            new City
            {
                Id = 2,
                Name = "Санкт-Петербург",
                Region = "Северо-Западная Россия",
                Population = 5597763,
                History = "Санкт-Петербург основан Петром I в 1703 году как новая столица и морские ворота России. Планировка города, дворцовые ансамбли, каналы и мосты сформировали один из самых узнаваемых исторических центров Европы.",
                CoatOfArmsUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/c/cd/Coat_of_Arms_of_Saint_Petersburg.svg/320px-Coat_of_Arms_of_Saint_Petersburg.svg.png",
                PhotoUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/6/65/Winter_Palace_Panorama_4.jpg/1200px-Winter_Palace_Panorama_4.jpg"
            },
            new City
            {
                Id = 3,
                Name = "Казань",
                Region = "Республика Татарстан",
                Population = 1310000,
                History = "Казань - один из старейших городов Поволжья, где переплелись русская и татарская культуры. Город был столицей Казанского ханства, а сегодня известен кремлем, университетскими традициями и современной городской средой.",
                CoatOfArmsUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/9/9d/Coat_of_Arms_of_Kazan.svg/320px-Coat_of_Arms_of_Kazan.svg.png",
                PhotoUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/e/e5/Kazan_Kremlin_Panorama.jpg/1200px-Kazan_Kremlin_Panorama.jpg"
            });

        modelBuilder.Entity<Attraction>().HasData(
            new Attraction
            {
                Id = 1,
                CityId = 1,
                Name = "Московский Кремль",
                ShortDescription = "Историческая крепость, официальная резиденция Президента России и ансамбль музеев в центре Москвы.",
                History = "Кремль развивался как политический и духовный центр Москвы с XII века. Современный кирпичный ансамбль был сформирован в конце XV века итальянскими мастерами и объединяет соборы, башни, дворцы и оружейные собрания.",
                PhotoUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/a/a8/Moscow_Kremlin_from_Bolshoy_Kamenny_bridge.jpg/1200px-Moscow_Kremlin_from_Bolshoy_Kamenny_bridge.jpg",
                OpeningHours = "Музеи обычно открыты с 10:00 до 17:00, четверг - выходной",
                TicketPrice = "От 700 руб., отдельные экспозиции оплачиваются отдельно"
            },
            new Attraction
            {
                Id = 2,
                CityId = 1,
                Name = "Третьяковская галерея",
                ShortDescription = "Главный музей русского изобразительного искусства с коллекцией от иконописи до искусства XX века.",
                History = "Галерея выросла из частного собрания Павла Третьякова, переданного Москве в 1892 году. Сегодня музей хранит ключевые произведения русских художников и остается обязательной точкой культурного маршрута.",
                PhotoUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/e/e2/Tretyakov_Gallery_in_Lavrushinsky_Lane.jpg/1200px-Tretyakov_Gallery_in_Lavrushinsky_Lane.jpg",
                OpeningHours = "Вт, Ср, Вс: 10:00-18:00; Чт-Сб: 10:00-21:00; Пн - выходной",
                TicketPrice = "От 500 руб."
            },
            new Attraction
            {
                Id = 3,
                CityId = 2,
                Name = "Эрмитаж",
                ShortDescription = "Один из крупнейших художественных музеев мира, расположенный в ансамбле Зимнего дворца.",
                History = "Основу музея заложила коллекция Екатерины II в 1764 году. За последующие века Эрмитаж стал мировым собранием живописи, скульптуры, археологии и декоративного искусства.",
                PhotoUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/7/7a/Hermitage_Museum_in_Saint_Petersburg.jpg/1200px-Hermitage_Museum_in_Saint_Petersburg.jpg",
                OpeningHours = "Вт, Чт-Вс: 11:00-18:00; Ср, Пт: 11:00-20:00; Пн - выходной",
                TicketPrice = "От 500 руб."
            },
            new Attraction
            {
                Id = 4,
                CityId = 2,
                Name = "Петропавловская крепость",
                ShortDescription = "Первое сооружение Санкт-Петербурга и исторический центр основания города.",
                History = "Крепость заложена в 1703 году на Заячьем острове. Она служила оборонительным объектом, государственной тюрьмой и местом погребения российских императоров в Петропавловском соборе.",
                PhotoUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/5/55/Peter_and_Paul_Fortress_SPB_03.jpg/1200px-Peter_and_Paul_Fortress_SPB_03.jpg",
                OpeningHours = "Территория: ежедневно 6:00-21:00; музеи работают по отдельному расписанию",
                TicketPrice = "Вход на территорию бесплатный, музеи - от 350 руб."
            },
            new Attraction
            {
                Id = 5,
                CityId = 3,
                Name = "Казанский кремль",
                ShortDescription = "Объект Всемирного наследия ЮНЕСКО с мечетью Кул-Шариф, Благовещенским собором и башней Сююмбике.",
                History = "Кремль сформировался на месте древней крепости Казанского ханства. После XVI века он стал административным и религиозным центром региона, где рядом существуют православные и мусульманские памятники.",
                PhotoUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/a/a9/Kazan_Kremlin_view_from_Kremlyovskaya_Street.jpg/1200px-Kazan_Kremlin_view_from_Kremlyovskaya_Street.jpg",
                OpeningHours = "Территория открыта ежедневно, музейные объекты - по расписанию",
                TicketPrice = "Вход на территорию бесплатный, музеи - от 200 руб."
            },
            new Attraction
            {
                Id = 6,
                CityId = 3,
                Name = "Улица Баумана",
                ShortDescription = "Главная пешеходная улица Казани с историческими зданиями, кафе, театрами и городскими скульптурами.",
                History = "Улица известна с периода Казанского ханства и много раз меняла название. Сегодня это прогулочный маршрут через центр города, связывающий культурные места, торговые ряды и городские легенды.",
                PhotoUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/d/da/Bauman_Street_Kazan.jpg/1200px-Bauman_Street_Kazan.jpg",
                OpeningHours = "Круглосуточно",
                TicketPrice = "Бесплатно"
            });
    }
}
