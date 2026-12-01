namespace ZadonEstates.Shared.Infrastructure.Persistence.Seed;

/// <summary>
/// Sikar district master data seed — Sprint 0.
/// Per GEN-ARC-10: limits, conversions, city data come from master data, never hard-coded constants.
/// Per GEN-VAL-04: bigha/biswa factors are district-specific and must be in DB, not code.
/// </summary>
public static class SikarMasterData
{
    // Sikar city approximate boundary (polygon in WGS84 / EPSG:4326)
    // Used for GEN-VAL-06: map pin must fall inside city boundary
    public static readonly (double Lat, double Lng)[] SikarCityBoundary =
    [
        (27.5500, 75.1000), (27.5500, 75.2000), (27.6500, 75.2000),
        (27.6500, 75.1000), (27.5500, 75.1000),
    ];

    // Sikar center point
    public static readonly (double Lat, double Lng) SikarCenter = (27.6094, 75.1399);

    /// <summary>
    /// Bigha/biswa conversion factors for Sikar district (Rajasthan).
    /// Per GEN-VAL-04: these must be stored in admin.unit_conversion_factors, not as constants.
    /// Values here are the SEED data for initial DB population only.
    /// 1 Bigha (Rajasthan, pakka) = 2529.28 sq m (varies — confirm with district records)
    /// 1 Biswa = 1/20th of Bigha
    /// </summary>
    public static readonly Dictionary<string, decimal> SikarUnitFactors = new()
    {
        ["BIGHA_TO_SQM"] = 2529.2853m,       // 1 Bigha Pucca (Rajasthan) in sq metres
        ["BISWA_TO_SQM"] = 126.4643m,         // 1 Biswa = 1/20 Bigha
        ["GAJ_TO_SQM"] = 0.83612736m,         // 1 Gaj = 1 sq yd (fixed, not district-specific)
        ["SQFT_TO_SQM"] = 0.09290304m,        // 1 sq ft (fixed)
        ["ACRE_TO_SQM"] = 4046.8564224m,      // 1 acre (fixed)
    };

    /// <summary>
    /// Sikar urban localities and colonies (name_en + name_hi + search synonyms).
    /// Source: municipal ward list + common usage. Seed data only — editable in admin.
    /// </summary>
    public static readonly LocalityRecord[] SikarLocalities =
    [
        new("piprali-road", "Piprali Road", "पिपराली रोड",
            ["piprali", "piparali", "पिपराली", "piparali road", "piprali rd"],
            27.6200, 75.1500),

        new("nawalgarh-road", "Nawalgarh Road", "नवलगढ़ रोड",
            ["nawalgarh", "नवलगढ़", "nawalgarh rd"],
            27.6150, 75.1450),

        new("jaipur-road", "Jaipur Road", "जयपुर रोड",
            ["jaipur road", "jaipur rd", "जयपुर रोड"],
            27.5950, 75.1300),

        new("fatehpur-road", "Fatehpur Road", "फतेहपुर रोड",
            ["fatehpur", "फतेहपुर", "fatehpur road"],
            27.6050, 75.1550),

        new("ajeetgarh-road", "Ajeetgarh Road", "अजीतगढ़ रोड",
            ["ajeetgarh", "ajitgarh", "अजीतगढ़"],
            27.6100, 75.1600),

        new("shyam-nagar", "Shyam Nagar", "श्याम नगर",
            ["shyam nagar", "श्याम नगर", "shyamnagar"],
            27.6080, 75.1420),

        new("nehru-colony", "Nehru Colony", "नेहरू कॉलोनी",
            ["nehru colony", "नेहरू कॉलोनी"],
            27.6120, 75.1380),

        new("pratap-nagar", "Pratap Nagar", "प्रताप नगर",
            ["pratap nagar", "प्रताप नगर", "pratapnagar"],
            27.6090, 75.1460),

        new("subhash-nagar", "Subhash Nagar", "सुभाष नगर",
            ["subhash nagar", "सुभाष नगर"],
            27.6050, 75.1390),

        new("indira-colony", "Indira Colony", "इंदिरा कॉलोनी",
            ["indira colony", "इंदिरा कॉलोनी"],
            27.6070, 75.1410),

        new("ward-1-purani-abadi", "Purani Abadi", "पुरानी आबादी",
            ["purani abadi", "पुरानी आबादी", "old city"],
            27.6094, 75.1399),

        new("milakpur-road", "Milakpur Road", "मिलकपुर रोड",
            ["milakpur", "milkpur", "मिलकपुर"],
            27.6180, 75.1520),

        new("court-road", "Court Road", "कोर्ट रोड",
            ["court road", "कोर्ट रोड", "court"],
            27.6100, 75.1399),

        new("station-road", "Station Road", "स्टेशन रोड",
            ["station road", "स्टेशन रोड", "railway station area"],
            27.6050, 75.1360),

        new("ganesh-colony", "Ganesh Colony", "गणेश कॉलोनी",
            ["ganesh colony", "गणेश कॉलोनी"],
            27.6130, 75.1440),

        new("ram-colony", "Ram Colony", "राम कॉलोनी",
            ["ram colony", "राम कॉलोनी"],
            27.6110, 75.1420),

        new("riico-industrial-area", "RIICO Industrial Area", "रीको औद्योगिक क्षेत्र",
            ["riico", "industrial area", "रीको"],
            27.6300, 75.1600),

        new("sector-6-7", "Sector 6-7", "सेक्टर 6-7",
            ["sector 6", "sector 7", "सेक्टर 6", "सेक्टर 7"],
            27.6200, 75.1480),
    ];

    /// <summary>
    /// Key landmarks in Sikar for search and "nearby" feature.
    /// </summary>
    public static readonly LandmarkRecord[] SikarLandmarks =
    [
        new("sikar-bus-stand", "Sikar Bus Stand", "सीकर बस स्टैंड", "Transport", 27.6085, 75.1400),
        new("sikar-railway-station", "Sikar Railway Station", "सीकर रेलवे स्टेशन", "Transport", 27.6050, 75.1360),
        new("sikar-collector-office", "District Collector Office", "जिला कलेक्टर कार्यालय", "Government", 27.6100, 75.1399),
        new("sikar-court", "District Court Sikar", "जिला न्यायालय सीकर", "Government", 27.6098, 75.1395),
        new("sikar-hospital", "Government Hospital Sikar", "सरकारी अस्पताल सीकर", "Healthcare", 27.6090, 75.1370),
        new("allen-coaching", "Allen Career Institute", "एलन कॉचिंग इंस्टीट्यूट", "Education", 27.6150, 75.1450),
        new("resonance-coaching", "Resonance Coaching", "रेसोनेंस कॉचिंग", "Education", 27.6155, 75.1455),
        new("sikar-airport", "Sikar Airport (Upcoming)", "सीकर हवाई अड्डा", "Transport", 27.6500, 75.1300),
        new("piprali-chowk", "Piprali Chowk", "पिपराली चौक", "Landmark", 27.6200, 75.1480),
        new("nehru-park", "Nehru Park", "नेहरू पार्क", "Recreation", 27.6120, 75.1380),
    ];

    /// <summary>
    /// Sikar tehsils (for agricultural land listings — LST-R05).
    /// </summary>
    public static readonly string[] SikarTehsils =
    [
        "Sikar", "Fatehpur", "Laxmangarh", "Ramgarh Shekhawati",
        "Neem Ka Thana", "Danta Ramgarh", "Shrimadhopur", "Piprali",
    ];

    /// <summary>
    /// Approval authorities for plot listings (LST-R03).
    /// These are master data values — not to be hard-coded in business logic.
    /// </summary>
    public static readonly string[] PlotApprovalAuthorities =
    [
        "Nagar Parishad Sikar",
        "UIT Sikar",
        "JDA (Jaipur Development Authority)",
        "Gram Panchayat",
        "RIICO",
        "Not Approved / Kachha",
    ];

    /// <summary>
    /// Title document types accepted for Sikar listings (LST-R05, VER module).
    /// </summary>
    public static readonly string[] TitleDocumentTypes =
    [
        "Registry (Sale Deed)",
        "Nagar Parishad Patta",
        "UIT Patta",
        "Gram Panchayat Patta",
        "Jamabandi Nakal",
        "90A Conversion Order",
        "Approved Layout Plan",
        "NOC",
        "Mutation Order (Namantaran)",
        "Khasra Nakal",
    ];
}

public record LocalityRecord(
    string Slug,
    string NameEn,
    string NameHi,
    string[] Synonyms,
    double Lat,
    double Lng);

public record LandmarkRecord(
    string Slug,
    string NameEn,
    string NameHi,
    string Category,
    double Lat,
    double Lng);
