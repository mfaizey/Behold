using System.Globalization;

namespace Behold.Services;

public class VerseService
{
    private readonly List<QuranVerse> _verses;
    private readonly Random _random;

    public VerseService()
    {
        _random = new Random();
        _verses = InitializeVerses();
    }

    public QuranVerse GetDailyVerse()
    {
        var dayOfYear = DateTime.Now.DayOfYear;
        var index = dayOfYear % _verses.Count;
        return _verses[index];
    }

    public QuranVerse GetRandomVerse()
    {
        var index = _random.Next(_verses.Count);
        return _verses[index];
    }

    public List<QuranVerse> GetAllVerses()
    {
        return _verses.ToList();
    }

    public List<QuranVerse> GetVersesByCategory(string category)
    {
        return _verses.Where(v => v.Category.Equals(category, StringComparison.OrdinalIgnoreCase)).ToList();
    }

    public List<string> GetCategories()
    {
        return _verses.Select(v => v.Category).Distinct().ToList();
    }

    private List<QuranVerse> InitializeVerses()
    {
        return new List<QuranVerse>
        {
            // Guidance and Direction
            new QuranVerse
            {
                ArabicText = "وَمَن يَتَّقِ اللَّهَ يَجْعَل لَّهُ مَخْرَجًا",
                Translation = "And whoever fears Allah - He will make for him a way out",
                Reference = "Quran 65:2",
                Category = "Guidance"
            },
            new QuranVerse
            {
                ArabicText = "وَمَن يَتَوَكَّلْ عَلَى اللَّهِ فَهُوَ حَسْبُهُ",
                Translation = "And whoever relies upon Allah - then He is sufficient for him",
                Reference = "Quran 65:3",
                Category = "Trust"
            },
            new QuranVerse
            {
                ArabicText = "وَمَن يَهْدِ اللَّهُ فَهُوَ الْمُهْتَدِ",
                Translation = "And whoever Allah guides - he is the [rightly] guided",
                Reference = "Quran 7:178",
                Category = "Guidance"
            },

            // Peace and Comfort
            new QuranVerse
            {
                ArabicText = "وَلَا تَحْزَنْ إِنَّ اللَّهَ مَعَنَا",
                Translation = "And do not grieve; indeed Allah is with us",
                Reference = "Quran 9:40",
                Category = "Comfort"
            },
            new QuranVerse
            {
                ArabicText = "وَمَن يَرْزُقُكُم مِّنَ السَّمَاءِ وَالْأَرْضِ",
                Translation = "And who provides for you from the heaven and earth",
                Reference = "Quran 27:64",
                Category = "Provision"
            },
            new QuranVerse
            {
                ArabicText = "وَبَشِّرِ الصَّابِرِينَ",
                Translation = "And give good tidings to the patient",
                Reference = "Quran 2:155",
                Category = "Patience"
            },

            // Hope and Strength
            new QuranVerse
            {
                ArabicText = "وَمَن يَرْجُ رَحْمَةَ رَبِّهِ",
                Translation = "And whoever hopes for the mercy of his Lord",
                Reference = "Quran 17:57",
                Category = "Hope"
            },
            new QuranVerse
            {
                ArabicText = "وَلَا تَهِنُوا وَلَا تَحْزَنُوا وَأَنتُمُ الْأَعْلَوْنَ إِن كُنتُم مُّؤْمِنِينَ",
                Translation = "And do not weaken and do not grieve, and you will be superior if you are [true] believers",
                Reference = "Quran 3:139",
                Category = "Strength"
            },
            new QuranVerse
            {
                ArabicText = "وَمَن يَتَوَكَّلْ عَلَى اللَّهِ فَهُوَ حَسْبُهُ",
                Translation = "And whoever relies upon Allah - then He is sufficient for him",
                Reference = "Quran 65:3",
                Category = "Trust"
            },

            // Forgiveness and Mercy
            new QuranVerse
            {
                ArabicText = "وَرَحْمَتِي وَسِعَتْ كُلَّ شَيْءٍ",
                Translation = "And My mercy encompasses all things",
                Reference = "Quran 7:156",
                Category = "Mercy"
            },
            new QuranVerse
            {
                ArabicText = "وَهُوَ الْغَفُورُ الرَّحِيمُ",
                Translation = "And He is the Forgiving, the Merciful",
                Reference = "Quran 10:107",
                Category = "Forgiveness"
            },

            // Purpose and Meaning
            new QuranVerse
            {
                ArabicText = "وَمَا خَلَقْتُ الْجِنَّ وَالْإِنسَ إِلَّا لِيَعْبُدُونِ",
                Translation = "And I did not create the jinn and mankind except to worship Me",
                Reference = "Quran 51:56",
                Category = "Purpose"
            },
            new QuranVerse
            {
                ArabicText = "وَمَن يَبْتَغِ غَيْرَ الْإِسْلَامِ دِينًا فَلَن يُقْبَلَ مِنْهُ",
                Translation = "And whoever desires other than Islam as religion - never will it be accepted from him",
                Reference = "Quran 3:85",
                Category = "Purpose"
            },

            // Additional verses for more variety
            new QuranVerse
            {
                ArabicText = "وَمَن يَعْمَلْ سُوءًا أَوْ يَظْلِمْ نَفْسَهُ ثُمَّ يَسْتَغْفِرِ اللَّهَ يَجِدِ اللَّهَ غَفُورًا رَّحِيمًا",
                Translation = "And whoever does evil or wrongs himself then asks forgiveness of Allah will find Allah Forgiving and Merciful",
                Reference = "Quran 4:110",
                Category = "Forgiveness"
            },
            new QuranVerse
            {
                ArabicText = "وَمَن يَخْشَ اللَّهَ يَجْعَل لَّهُ مَخْرَجًا",
                Translation = "And whoever fears Allah - He will make for him a way out",
                Reference = "Quran 65:2",
                Category = "Guidance"
            },
            new QuranVerse
            {
                ArabicText = "وَمَن يَتَّقِ اللَّهَ يَجْعَل لَّهُ مِنْ أَمْرِهِ يُسْرًا",
                Translation = "And whoever fears Allah - He will make for him ease in his matter",
                Reference = "Quran 65:4",
                Category = "Guidance"
            },
            new QuranVerse
            {
                ArabicText = "وَمَن يَتَوَكَّلْ عَلَى اللَّهِ فَهُوَ حَسْبُهُ",
                Translation = "And whoever relies upon Allah - then He is sufficient for him",
                Reference = "Quran 65:3",
                Category = "Trust"
            }
        };
    }
}

public class QuranVerse
{
    public string ArabicText { get; set; } = string.Empty;
    public string Translation { get; set; } = string.Empty;
    public string Reference { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public DateTime? DateAdded { get; set; }
    public bool IsBookmarked { get; set; }
}
