using Microsoft.EntityFrameworkCore;
using TouristGuide.Models;

namespace TouristGuide.Data;

public static class DbSeeder
{
    private const string MoscowPhoto = "/images/moscow.jpg";
    private const string SpbPhoto = "/images/spb.jpg";
    private const string KazanPhoto = "/images/kazan.jpg";

    private const string CoatMoscow = "/images/coat-moscow.png";
    private const string CoatSpb = "/images/coat-spb.png";
    private const string CoatKazan = "/images/coat-kazan.png";

    private const string RedSquarePhoto = "/images/red-square.jpg";
    private const string MoscowKremlinPhoto = "/images/kremlin.webp";

    private const string HermitagePhoto = "/images/hermitage.jpg";
    private const string PpFortressPhoto = "/images/pp-fortress.jpg";

    private const string KazanKremlinPhoto = "/images/kazan-kremlin.jpg";

    public static void Seed(TouristDbContext db)
    {
        // If DB already exists, update it to reference local images in wwwroot/images.
        if (db.Cities.Any())
        {
            foreach (var city in db.Cities.Include(c => c.Attractions))
            {
                if (city.Name == "Москва")
                {
                    city.PhotoImageUrl = MoscowPhoto;
                    city.CoatOfArmsImageUrl = CoatMoscow;
                }
                else if (city.Name == "Санкт-Петербург")
                {
                    city.PhotoImageUrl = SpbPhoto;
                    city.CoatOfArmsImageUrl = CoatSpb;
                }
                else if (city.Name == "Казань")
                {
                    city.PhotoImageUrl = KazanPhoto;
                    city.CoatOfArmsImageUrl = CoatKazan;
                }

                foreach (var a in city.Attractions)
                {
                    if (a.Name == "Красная площадь")
                        a.PhotoImageUrl = RedSquarePhoto;
                    else if (a.Name == "Московский Кремль")
                        a.PhotoImageUrl = MoscowKremlinPhoto;
                    else if (a.Name == "Эрмитаж")
                        a.PhotoImageUrl = HermitagePhoto;
                    else if (a.Name == "Петропавловская крепость")
                        a.PhotoImageUrl = PpFortressPhoto;
                    else if (a.Name == "Казанский Кремль")
                        a.PhotoImageUrl = KazanKremlinPhoto;
                }
            }

            db.SaveChanges();
            return;
        }

        var moscow = new City
        {
            Name = "Москва",
            Region = "Центральный федеральный округ",
            Population = 13_010_112,
            History =
                "Столица России с XV века (с перерывами). Крупнейший по численности населения город страны, политический, экономический и культурный центр.",
            CoatOfArmsImageUrl = CoatMoscow,
            PhotoImageUrl = MoscowPhoto,
            Attractions =
            {
                new Attraction
                {
                    Name = "Красная площадь",
                    ShortDescription = "Главная площадь столицы, объект Всемирного наследия ЮНЕСКО.",
                    History =
                        "Исторический центр Москвы, место коронаций и парадов. Площадь окружена Кремлём, ГУМом, Историческим музеем и собором Василия Блаженного.",
                    PhotoImageUrl = RedSquarePhoto,
                    OpeningHours = "Круглосуточно (сам объект — в рамках экскурсий и мероприятий)",
                    AdmissionCost = null
                },
                new Attraction
                {
                    Name = "Московский Кремль",
                    ShortDescription = "Крепость и резиденция президента России, музейный комплекс.",
                    History =
                        "Древнейшая часть города с соборами, дворцами и башнями. На территории — Оружейная палата, Алмазный фонд, соборы Успения, Благовещения и Архангела Михаила.",
                    PhotoImageUrl = MoscowKremlinPhoto,
                    OpeningHours = "10:00–17:00 (выходной — четверг)",
                    AdmissionCost = 700m
                }
            }
        };

        var spb = new City
        {
            Name = "Санкт-Петербург",
            Region = "Северо-Западный федеральный округ",
            Population = 5_601_911,
            History =
                "Основан Петром I в 1703 году как «окно в Европу». Второй по величине город России, бывшая столица Российской империи.",
            CoatOfArmsImageUrl = CoatSpb,
            PhotoImageUrl = SpbPhoto,
            Attractions =
            {
                new Attraction
                {
                    Name = "Эрмитаж",
                    ShortDescription = "Один из крупнейших художественных музеев мира.",
                    History =
                        "Коллекция размещена в зданиях Зимнего дворца и ансамбля Дворцовой набережной. Экспозиция охватывает искусство от античности до XX века.",
                    PhotoImageUrl = HermitagePhoto,
                    OpeningHours = "11:00–18:00, среда и пятница до 20:45",
                    AdmissionCost = 500m
                },
                new Attraction
                {
                    Name = "Петропавловская крепость",
                    ShortDescription = "Первое сооружение Петербурга, остров Заячий.",
                    History =
                        "Заложена 27 мая 1703 года. На территории — собор Петра и Павла с императорской усыпальницей, музеи и исторические бастионы.",
                    PhotoImageUrl = PpFortressPhoto,
                    OpeningHours = "10:00–18:00",
                    AdmissionCost = 450m
                }
            }
        };

        var kazan = new City
        {
            Name = "Казань",
            Region = "Приволжский федеральный округ",
            Population = 1_308_660,
            History =
                "Столица Татарстана, тысячелетний город на Волге. Центр татарской культуры и важный промышленный узел Поволжья.",
            CoatOfArmsImageUrl = CoatKazan,
            PhotoImageUrl = KazanPhoto,
            Attractions =
            {
                new Attraction
                {
                    Name = "Казанский Кремль",
                    ShortDescription = "Объект ЮНЕСКО, резиденция президента Татарстана.",
                    History =
                        "Древняя крепость с мечетью Кул-Шариф, Благовещенским собором и башней Сююмбике. Символ сосуществования культур.",
                    PhotoImageUrl = KazanKremlinPhoto,
                    OpeningHours = "9:00–19:00",
                    AdmissionCost = null
                }
            }
        };

        db.Cities.AddRange(moscow, spb, kazan);
        db.SaveChanges();
    }
}
