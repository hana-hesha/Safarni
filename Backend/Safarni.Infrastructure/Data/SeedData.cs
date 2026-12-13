using Safarni.Core.Entities;

namespace Safarni.Infrastructure.Data;

/// <summary>
/// SAMPLE DATA. Names, categories and approximate coordinates of well-known landmarks only.
/// Ratings, entry fees, opening hours and addresses are intentionally NULL until verified from an official source.
/// ImageUrl is a LOCAL path (assets/images/...). The photo files are added by the project owner; a branded placeholder shows until then.
/// Coordinates are approximate (verify before relying on them). AverageVisitDuration values are sample planning defaults.
/// </summary>
public static class SeedData
{
    public static readonly City[] Cities =
    {
        new() { Id = 1, NameAr = "القاهرة", NameEn = "Cairo", ImageUrl = "assets/images/cities/cairo.jpg", Country = "Egypt", Latitude = 30.0444, Longitude = 31.2357,
                DescriptionAr = "عاصمة مصر، مدينة تجمع بين الآثار الفرعونية والإسلامية والقبطية والحياة العصرية.",
                DescriptionEn = "Egypt's capital, where Pharaonic, Coptic and Islamic heritage meet modern city life." },
        new() { Id = 2, NameAr = "الإسكندرية", NameEn = "Alexandria", ImageUrl = "assets/images/cities/alexandria.jpg", Country = "Egypt", Latitude = 31.2001, Longitude = 29.9187,
                DescriptionAr = "مدينة ساحلية على البحر المتوسط بتاريخ يوناني وروماني وإسلامي.",
                DescriptionEn = "A Mediterranean port city with Greek, Roman and Islamic history." },
        new() { Id = 3, NameAr = "كفر الشيخ", NameEn = "Kafr El-Sheikh", ImageUrl = "assets/images/cities/kafr-el-sheikh.jpg", Country = "Egypt", Latitude = 31.1107, Longitude = 30.9388,
                DescriptionAr = "محافظة في شمال الدلتا تجمع بين الآثار القديمة وبحيرة البرلس وشواطئ البحر المتوسط.",
                DescriptionEn = "A northern Delta governorate combining ancient sites, Lake Burullus and Mediterranean beaches." },
        new() { Id = 4, NameAr = "الفيوم", NameEn = "Fayoum", ImageUrl = "assets/images/cities/fayoum.jpg", Country = "Egypt", Latitude = 29.3084, Longitude = 30.8428,
                DescriptionAr = "واحة قريبة من القاهرة بها بحيرات ومحميات طبيعية وأهرامات قديمة.",
                DescriptionEn = "An oasis region near Cairo with lakes, nature reserves and ancient pyramids." },
        new() { Id = 5, NameAr = "الإسماعيلية", NameEn = "Ismailia", ImageUrl = "assets/images/cities/ismailia.jpg", Country = "Egypt", Latitude = 30.5965, Longitude = 32.2715,
                DescriptionAr = "مدينة على قناة السويس بجوار بحيرة التمساح.",
                DescriptionEn = "A city on the Suez Canal beside Lake Timsah." },
        new() { Id = 6, NameAr = "بورسعيد", NameEn = "Port Said", ImageUrl = "assets/images/cities/port-said.jpg", Country = "Egypt", Latitude = 31.2653, Longitude = 32.3019,
                DescriptionAr = "مدينة ساحلية عند المدخل الشمالي لقناة السويس.",
                DescriptionEn = "A coastal city at the northern entrance of the Suez Canal." }
    };

    private static Place P(int id, int city, string slug, string ar, string en, string cat, double lat, double lon, int minutes, string dAr, string dEn) =>
        new() { Id = id, CityId = city, ImageUrl = $"assets/images/places/{slug}.jpg", NameAr = ar, NameEn = en, Category = cat, Latitude = lat, Longitude = lon,
                AverageVisitDuration = minutes, DescriptionAr = dAr, DescriptionEn = dEn };

    public static readonly Place[] Places =
    {
        P(1, 1, "giza-pyramids", "أهرامات الجيزة", "Pyramids of Giza", "Historical", 29.9792, 31.1342, 180, "مجمع الأهرامات الشهير على هضبة الجيزة.", "The famous pyramid complex on the Giza plateau."),
        P(2, 1, "grand-egyptian-museum", "المتحف المصري الكبير", "Grand Egyptian Museum", "Museum", 29.9942, 31.1190, 180, "متحف كبير للآثار المصرية القديمة قرب أهرامات الجيزة.", "A large museum of ancient Egyptian antiquities near the Giza pyramids."),
        P(3, 1, "egyptian-museum-tahrir", "المتحف المصري بالتحرير", "Egyptian Museum in Tahrir", "Museum", 30.0478, 31.2336, 120, "متحف الآثار المصرية في ميدان التحرير.", "The museum of Egyptian antiquities in Tahrir Square."),
        P(4, 1, "khan-el-khalili", "خان الخليلي", "Khan el-Khalili", "Market", 30.0477, 31.2622, 120, "سوق تاريخي في قلب القاهرة الإسلامية.", "A historic bazaar in the heart of Islamic Cairo."),
        P(5, 1, "al-azhar-mosque", "الجامع الأزهر", "Al-Azhar Mosque", "Religious", 30.0457, 31.2627, 45, "من أشهر المساجد التاريخية في القاهرة.", "One of Cairo's best-known historic mosques."),
        P(6, 1, "saladin-citadel", "قلعة صلاح الدين", "Citadel of Saladin", "Historical", 30.0287, 31.2599, 120, "قلعة إسلامية مطلة على القاهرة.", "A medieval Islamic fortress overlooking Cairo."),
        P(7, 1, "cairo-tower", "برج القاهرة", "Cairo Tower", "Landmark", 30.0459, 31.2243, 60, "برج شهير على جزيرة الزمالك.", "A well-known tower on Zamalek island."),
        P(8, 1, "hanging-church", "الكنيسة المعلقة", "Hanging Church", "Religious", 30.0054, 31.2301, 45, "كنيسة تاريخية في مصر القديمة.", "A historic church in Coptic Cairo."),
        P(9, 1, "ibn-tulun-mosque", "جامع أحمد بن طولون", "Mosque of Ibn Tulun", "Religious", 30.0287, 31.2503, 60, "من أقدم المساجد في القاهرة.", "One of the oldest mosques in Cairo."),
        P(10, 1, "al-muizz-street", "شارع المعز", "Al-Muizz Street", "Historical", 30.0510, 31.2625, 90, "شارع تاريخي يضم آثارًا إسلامية متعددة.", "A historic street lined with Islamic-era monuments."),
        P(11, 2, "bibliotheca-alexandrina", "مكتبة الإسكندرية", "Bibliotheca Alexandrina", "Culture", 31.2089, 29.9092, 90, "مكتبة ومركز ثقافي على كورنيش الإسكندرية.", "A library and cultural centre on the Alexandria waterfront."),
        P(12, 2, "qaitbay-citadel", "قلعة قايتباي", "Citadel of Qaitbay", "Historical", 31.2139, 29.8855, 75, "حصن بحري من القرن الخامس عشر على البحر المتوسط.", "A 15th-century sea fortress on the Mediterranean."),
        P(13, 2, "pompeys-pillar", "عمود السواري", "Pompey's Pillar", "Historical", 31.1822, 29.8967, 45, "عمود روماني ضخم في منطقة كرموز.", "A large Roman-era column in the Karmouz area."),
        P(14, 2, "kom-el-shoqafa-catacombs", "كتاكومب كوم الشقافة", "Catacombs of Kom el-Shoqafa", "Historical", 31.1750, 29.8923, 60, "مقابر قديمة تحت الأرض.", "Ancient underground burial chambers."),
        P(15, 2, "roman-amphitheatre-kom-el-dikka", "المسرح الروماني (كوم الدكة)", "Roman Amphitheatre (Kom el-Dikka)", "Historical", 31.1952, 29.9054, 60, "موقع أثري يضم مسرحًا رومانيًا.", "An archaeological site with a Roman theatre."),
        P(16, 2, "montaza-gardens", "حدائق قصر المنتزه", "Montaza Palace Gardens", "Park", 31.2882, 30.0152, 120, "حدائق واسعة مطلة على البحر.", "Large seaside gardens around the Montaza Palace."),
        P(17, 2, "abu-al-abbas-mosque", "مسجد أبو العباس المرسي", "Abu al-Abbas al-Mursi Mosque", "Religious", 31.2077, 29.8847, 30, "مسجد شهير في منطقة بحري.", "A well-known mosque in the Bahary district."),
        P(18, 2, "stanley-bridge", "كوبري ستانلي", "Stanley Bridge", "Landmark", 31.2336, 29.9477, 30, "جسر شهير على كورنيش الإسكندرية.", "A well-known bridge on the Alexandria corniche."),
        P(19, 3, "desouki-mosque", "مسجد سيدي إبراهيم الدسوقي", "Sidi Ibrahim El-Desouki Mosque", "Religious", 31.1313, 30.6459, 45, "مسجد ومقام شهير في مدينة دسوق، ومن أبرز المقاصد الدينية في الدلتا.", "A well-known mosque and shrine in the city of Desouk, one of the Delta's main religious destinations."),
        P(20, 3, "tell-el-farain-buto", "تل الفراعين (بوتو)", "Tell el-Fara'in (Buto)", "Historical", 31.2, 30.74, 60, "موقع أثري لمدينة بوتو القديمة في شمال الدلتا.", "An archaeological site of the ancient city of Buto in the northern Delta."),
        P(21, 3, "lake-burullus", "بحيرة البرلس", "Lake Burullus", "Nature", 31.5, 30.85, 120, "بحيرة ساحلية ومحمية طبيعية على ساحل البحر المتوسط.", "A coastal lake and protected area on the Mediterranean coast."),
        P(22, 3, "baltim-beach", "شاطئ بلطيم", "Baltim Beach", "Beach", 31.5586, 31.0833, 150, "شاطئ ومصيف على البحر المتوسط.", "A Mediterranean beach and summer resort."),
        P(23, 3, "fuwwah-historic-city", "مدينة فوة التاريخية", "Fuwwah Historic City", "Historical", 31.2036, 30.55, 90, "مدينة قديمة معروفة بمساجدها التاريخية وصناعة الكليم.", "An old town known for its historic mosques and kilim weaving."),
        P(24, 4, "lake-qarun", "بحيرة قارون", "Lake Qarun", "Nature", 29.47, 30.65, 120, "بحيرة في محافظة الفيوم ومحمية طبيعية.", "A lake in Fayoum governorate and a protected area."),
        P(25, 4, "wadi-el-rayan", "وادي الريان", "Wadi El-Rayan", "Nature", 29.19, 30.39, 180, "محمية طبيعية بها بحيرات وشلالات في صحراء الفيوم.", "A protected area with lakes and waterfalls in the Fayoum desert."),
        P(26, 4, "wadi-el-hitan", "وادي الحيتان", "Wadi El-Hitan (Valley of the Whales)", "Nature", 29.2686, 30.0436, 180, "موقع تراث عالمي لليونسكو به حفريات حيتان قديمة.", "A UNESCO World Heritage site with fossils of ancient whales."),
        P(27, 4, "hawara-pyramid", "هرم هوارة", "Hawara Pyramid", "Historical", 29.2725, 30.9025, 60, "هرم من الأسرة الثانية عشرة قرب مدينة الفيوم.", "A 12th-dynasty pyramid near the city of Fayoum."),
        P(28, 4, "lahun-pyramid", "هرم اللاهون", "Lahun Pyramid", "Historical", 29.2358, 30.9744, 60, "هرم من الأسرة الثانية عشرة قرب مدخل واحة الفيوم.", "A 12th-dynasty pyramid near the entrance of the Fayoum oasis."),
        P(29, 4, "fayoum-waterwheels", "سواقي الفيوم", "Fayoum Waterwheels", "Landmark", 29.3086, 30.845, 45, "سواقي مائية مشهورة على بحر يوسف في مدينة الفيوم.", "Famous waterwheels on Bahr Yusuf in the city of Fayoum."),
        P(30, 5, "lake-timsah", "بحيرة التمساح", "Lake Timsah", "Nature", 30.57, 32.3, 90, "بحيرة على امتداد قناة السويس بجوار مدينة الإسماعيلية.", "A lake along the Suez Canal beside the city of Ismailia."),
        P(31, 5, "ismailia-museum", "متحف الإسماعيلية", "Ismailia Museum", "Museum", 30.5936, 32.272, 90, "متحف آثار في مدينة الإسماعيلية.", "An antiquities museum in the city of Ismailia."),
        P(32, 5, "de-lesseps-house", "بيت ديليسبس", "De Lesseps House", "Historical", 30.5949, 32.272, 45, "منزل تاريخي في الإسماعيلية مرتبط بفرديناند ديليسبس مؤسس شركة قناة السويس.", "A historic house in Ismailia linked to Ferdinand de Lesseps, founder of the Suez Canal Company."),
        P(33, 5, "suez-canal-authority-ismailia", "مبنى هيئة قناة السويس بالإسماعيلية", "Suez Canal Authority Building (Ismailia)", "Landmark", 30.5945, 32.2705, 30, "مبنى تاريخي لهيئة قناة السويس في الإسماعيلية.", "A historic Suez Canal Authority building in Ismailia."),
        P(34, 5, "great-bitter-lake", "البحيرات المرة الكبرى", "Great Bitter Lake", "Nature", 30.35, 32.4, 60, "بحيرة مالحة كبيرة تمر بها قناة السويس بين الإسماعيلية والسويس.", "A large salt lake crossed by the Suez Canal between Ismailia and Suez."),
        P(35, 6, "port-said-lighthouse", "فنار بورسعيد", "Port Said Lighthouse", "Landmark", 31.2585, 32.3053, 30, "فنار تاريخي عند مدخل قناة السويس.", "A historic lighthouse at the entrance of the Suez Canal."),
        P(36, 6, "port-said-national-museum", "المتحف القومي ببورسعيد", "Port Said National Museum", "Museum", 31.2578, 32.3075, 90, "متحف يعرض تاريخ بورسعيد ومنطقة القناة.", "A museum presenting the history of Port Said and the Canal region."),
        P(37, 6, "port-said-military-museum", "المتحف الحربي ببورسعيد", "Port Said Military Museum", "Museum", 31.259, 32.304, 75, "متحف حربي في مدينة بورسعيد.", "A military museum in the city of Port Said."),
        P(38, 6, "suez-canal-authority-port-said", "مبنى هيئة قناة السويس ببورسعيد", "Suez Canal Authority Building (Port Said)", "Landmark", 31.2605, 32.309, 30, "مبنى تاريخي ذو قباب مميزة عند مدخل قناة السويس.", "A historic building with distinctive domes at the entrance of the Suez Canal."),
        P(39, 6, "port-said-beach", "شاطئ بورسعيد", "Port Said Beach", "Beach", 31.28, 32.3, 120, "شاطئ على البحر المتوسط في مدينة بورسعيد.", "A Mediterranean beach in the city of Port Said."),
        P(40, 6, "al-abbasi-mosque", "مسجد العباسي", "Al-Abbasi Mosque", "Religious", 31.265, 32.301, 30, "مسجد كبير معروف في مدينة بورسعيد.", "A large, well-known mosque in the city of Port Said.")
    };
}
