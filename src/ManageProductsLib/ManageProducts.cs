using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManageProductsLib
{
    // Δομή που αναπαριστά ένα προϊόν
    public struct Product
    {
        public string Barcode;   // Barcode προϊόντος
        public string? Country;   // Χώρα έκδοσης barcode
        public int Stock;       // Απόθεμα
        public string Category;  // Κατηγορία προϊόντος
        public double Price;    // Tιμή χωρίς ΦΠΑ
        public int Discount;    // π.χ. Tιμή 10 για 10%


        public Product(string barcode, string? country, int stock, string category, double price, int discount)
        {
            this.Barcode = barcode;
            this.Country = country;
            this.Stock = stock;
            this.Category = category;
            this.Price = price;
            this.Discount = discount;
        }
    }


    // Μέθοδοι - Συναρτήσεις για διαχείριση προϊόντων
    public static class ManageProducts
    {
        // 1
        public static bool CheckBarcode(string? barcode)
        {
            // Έλεγχος μήκους
            if (string.IsNullOrWhiteSpace(barcode) || barcode.Length != 13)
                return false;

            // Έλεγχος ότι όλα τα ψηφία είναι αριθμοί
            foreach (char c in barcode)
            {
                if (c < '0' || c > '9')
                    return false;
            }

            int sum = 0;

            // Υπολογισμός αθροίσματος για τα πρώτα 12 ψηφία
            for (int i = 0; i < 12; i++)
            {
                int digit = barcode[i] - '0';

                // Θέσεις: i = 0 → θέση 1 (μονή)
                if ((i + 1) % 2 == 0)   // ζυγή θέση
                    sum += digit * 3;
                else                   // μονή θέση
                    sum += digit;
            }

            // Υπολογισμός ψηφίου ελέγχου
            int calculatedCheckDigit = (10 - sum % 10) % 10;

            // Πραγματικό ψηφίο ελέγχου (13ο ψηφίο)
            int actualCheckDigit = barcode[12] - '0';
            return calculatedCheckDigit == actualCheckDigit;
        }

        // 2  
        private static readonly Dictionary<int, string> CountryPrefixes =
            BuildCountryPrefixes();

        private static Dictionary<int, string> BuildCountryPrefixes()
        {
            // Exact three-digit prefixes take priority.
            var prefixes = new Dictionary<int, string>
            {
                [380] = "Βουλγαρία",
                [383] = "Σλοβενία",
                [385] = "Κροατία",
                [387] = "Βοσνία-Ερζεγοβίνη",
                [389] = "Μαυροβούνιο",

                [470] = "Κιργιζία",
                [471] = "Ταϊβάν",
                [474] = "Εσθονία",
                [475] = "Λετονία",
                [476] = "Αζερμπαϊτζάν",
                [477] = "Λιθουανία",
                [478] = "Ουζμπεκιστάν",
                [479] = "Σρι Λάνκα",
                [480] = "Φιλιππίνες",
                [481] = "Λευκορωσία",
                [482] = "Ουκρανία",
                [484] = "Μολδαβία",
                [485] = "Αρμενία",
                [486] = "Γεωργία",
                [487] = "Καζακστάν",
                [489] = "Χονγκ Κονγκ",

                [520] = "Ελλάδα",
                [528] = "Λίβανος",
                [529] = "Κύπρος",
                [531] = "Μακεδονία",
                [535] = "Μάλτα",
                [539] = "Ιρλανδία",
                [560] = "Πορτογαλία",
                [569] = "Ισλανδία",
                [590] = "Πολωνία",
                [594] = "Ρουμανία",
                [599] = "Ουγγαρία",

                [608] = "Μπαχρέιν",
                [609] = "Μαυρίκιος",
                [611] = "Μαρόκο",
                [613] = "Αλγερία",
                [616] = "Κένυα",
                [619] = "Τυνησία",
                [621] = "Συρία",
                [622] = "Αίγυπτος",
                [624] = "Λιβύη",
                [625] = "Ιορδανία",
                [626] = "Ιράν",
                [627] = "Κουβέιτ",
                [628] = "Σαουδική Αραβία",
                [629] = "Ηνωμένα Αραβικά Εμιράτα",

                [729] = "Ισραήλ",
                [740] = "Γουατεμάλα",
                [741] = "Ελ Σαλβαδόρ",
                [742] = "Ονδούρα",
                [743] = "Νικαράγουα",
                [744] = "Κόστα Ρίκα",
                [746] = "Δομινικανή Δημοκρατία",
                [750] = "Μεξικό",
                [754] = "Παναμάς",
                [759] = "Βενεζουέλα",
                [770] = "Κολομβία",
                [773] = "Ουρουγουάη",
                [775] = "Περού",
                [777] = "Βολιβία",
                [780] = "Χιλή",
                [784] = "Παραγουάη",
                [789] = "Εκουαδόρ",

                [850] = "Κούβα",
                [858] = "Σλοβακία",
                [859] = "Δημοκρατία της Τσεχίας",
                [860] = "Γιουγκοσλαβία",
                [867] = "Βόρεια Κορέα",
                [880] = "Νότια Κορέα",
                [885] = "Ταϊλάνδη",
                [888] = "Σιγκαπούρη",
                [890] = "Ινδία",
                [893] = "Βιετνάμ",
                [899] = "Ινδονησία",

                [955] = "Μαλαισία",
                [958] = "Μακάο",
                [977] = "ISSN (περιοδικά)",
                [978] = "ISBN (βιβλία)",
                [979] = "ISMN (μουσικές εκδόσεις)",
                [980] = "Αποδείξεις επιστροφής"
            };

            // Three-digit prefix ranges.
            var threeDigitRanges = new (int Start, int End, string Country)[]
            {
                (1, 19, "Ηνωμένες Πολιτείες"),
                (20, 29, "Περιορισμένη διανομή"),
                (30, 39, "Ναρκωτικά των Ηνωμένων Πολιτειών"),
                (40, 49, "Περιορισμένη διανομή"),
                (50, 59, "Κουπόνια"),
                (60, 99, "Ηνωμένες Πολιτείες και Καναδάς"),
                (100, 139, "Ηνωμένες Πολιτείες"),
                (200, 299, "Περιορισμένη διανομή"),
                (400, 440, "Γερμανία"),
                (460, 469, "Ρωσία"),
                (500, 509, "Ηνωμένο Βασίλειο"),
                (600, 601, "Νότια Αφρική"),
                (690, 695, "Κίνα"),
                (778, 779, "Αργεντινή"),
                (790, 790, "Βραζιλία"),
                (868, 869, "Τουρκία"),
                (981, 982, "Κοινός νομισματικός χώρος / κουπόνια"),
                (990, 999, "Κουπόνια")
            };

            foreach (var range in threeDigitRanges)
            {
                for (int prefix = range.Start; prefix <= range.End; prefix++)
                {
                    prefixes.TryAdd(prefix, range.Country);
                }
            }

            // Two-digit prefixes are used as fallback mappings.
            var twoDigitRanges = new (int Start, int End, string Country)[]
            {
                (30, 37, "Γαλλία και Μονακό"),
                (45, 45, "Ιαπωνία"),
                (49, 49, "Ιαπωνία"),
                (54, 54, "Βέλγιο και Λουξεμβούργο"),
                (57, 57, "Δανία"),
                (64, 64, "Φινλανδία"),
                (70, 70, "Νορβηγία"),
                (73, 73, "Σουηδία"),
                (76, 76, "Ελβετία"),
                (80, 83, "Ιταλία"),
                (84, 84, "Ισπανία"),
                (87, 87, "Ολλανδία"),
                (90, 91, "Αυστρία"),
                (93, 93, "Αυστραλία"),
                (94, 94, "Νέα Ζηλανδία")
            };

            foreach (var range in twoDigitRanges)
            {
                int start = range.Start * 10;
                int end = range.End * 10 + 9;

                for (int prefix = start; prefix <= end; prefix++)
                {
                    prefixes.TryAdd(prefix, range.Country);
                }
            }

            return prefixes;
        }

        public static string FindCountry(string? barcode)
        {
            if (string.IsNullOrWhiteSpace(barcode))
                return "Invalid Barcode";

            barcode = barcode.Trim();

            if (barcode.Length < 3)
                return "Invalid Barcode";

            for (int i = 0; i < 3; i++)
            {
                if (barcode[i] < '0' || barcode[i] > '9')
                    return "Invalid Barcode";
            }

            int prefix = int.Parse(barcode.Substring(0, 3));

            return CountryPrefixes.TryGetValue(prefix, out var country)
                ? country
                : "Άγνωστη Χώρα";
        }


        // 3
        public static bool CheckZipCode(string? ZipCode, ref string Region)
        {
            Region = ""; // default

            if (string.IsNullOrWhiteSpace(ZipCode))
                return false;

            ZipCode = ZipCode.Trim();

            if (ZipCode.Length != 4)
                return false;

            foreach (char ch in ZipCode)
                if (ch < '0' || ch > '9')
                    return false;

            int code = int.Parse(ZipCode);

            if (code >= 1000 && code <= 2999)
            {
                Region = "Λευκωσία";
                return true;
            }
            if (code >= 3000 && code <= 4999)
            {
                Region = "Λεμεσός";
                return true;
            }
            if (code >= 5000 && code <= 5999)
            {
                Region = "Αμμόχωστος";
                return true;
            }
            if (code >= 6000 && code <= 7999)
            {
                Region = "Λάρνακα";
                return true;
            }
            if (code >= 8000 && code <= 8999)
            {
                Region = "Πάφος";
                return true;
            }
            if (code >= 9000 && code <= 9999)
            {
                Region = "Κερύνεια";
                return true;
            }

            return false;
        }

        // 4
        public static void CalculateCost(Product Prd, ref double PriceWithTaxes, ref double Discount, ref double FinalPrice)
        {
            PriceWithTaxes = 0.0;   // Τιμή με ΦΠΑ
            Discount = 0.0; // Ποσό έκπτωσης
            FinalPrice = 0.0; // Τελική τιμή μετά από ΦΠΑ και έκπτωση

            double vatRate = 0.0;

            // Καθορισμός συντελεστή ΦΠΑ βάση κατηγορίας προϊόντος
            // 24% : Ηλεκτρονικά, καλλυντικά, αλκοόλ
            // 13%  : Τρόφιμα, αναψυκτικά χωρίς αλκοόλ
            // 6% : Βιβλία
            if (Prd.Category == "Ηλεκτρονικά" || Prd.Category == "Καλλυντικά" || Prd.Category == "Αλκοόλ")
                vatRate = 0.24;
            else if (Prd.Category == "Τρόφιμα" || Prd.Category == "Αναψυκτικά χωρίς αλκοόλ")
                vatRate = 0.13;
            else if (Prd.Category == "Βιβλία")
                vatRate = 0.06;
            else
                vatRate = 0.0; //  Άγνωστη Κατηγορία

            PriceWithTaxes = Prd.Price * (1.0 + vatRate);
            Discount = PriceWithTaxes * (Prd.Discount / 100.0);
            FinalPrice = PriceWithTaxes - Discount;
        }

        // 5
        public static double CalculateTotalCost(Product[]? prds)
        {
            if (prds == null || prds.Length == 0)
                return 0.0;

            double total = 0.0;

            foreach (Product p in prds)
            {
                if (p.Price < 0)
                    continue;

                double vatRate = 0.0;

                // Καθορισμός συντελεστή ΦΠΑ βάση κατηγορίας προϊόντος
                // 24% : Ηλεκτρονικά, καλλυντικά, αλκοόλ
                // 13%  : Τρόφιμα, αναψυκτικά χωρίς αλκοόλ
                // 6% : Βιβλία
                if (p.Category == "Ηλεκτρονικά" || p.Category == "Καλλυντικά" || p.Category == "Αλκοόλ")
                    vatRate = 0.24;
                else if (p.Category == "Τρόφιμα" || p.Category == "Αναψυκτικά χωρίς αλκοόλ")
                    vatRate = 0.13;
                else if (p.Category == "Βιβλία")
                    vatRate = 0.06;

                total += p.Price * (1.0 + vatRate);
            }

            return total;
        }

        // 6
        public static int AmountofProducts(Product[]? Prds, string? Country)
        {
            if (Prds == null || Prds.Length == 0 || string.IsNullOrWhiteSpace(Country))
                return 0;

            Country = Country.Trim();

            int count = 0;

            foreach (Product p in Prds)
            {
                if (!string.IsNullOrWhiteSpace(p.Country) && p.Country.Trim().Equals(Country, StringComparison.OrdinalIgnoreCase))
                    count++;
            }
            return count;
        }

        // 7
        public static bool ProductsToOrder(Product[]? Prds, int StockLimit, ref Product[]? PrdsToOrder)
        {

            PrdsToOrder = Array.Empty<Product>();

            if (Prds == null || Prds.Length == 0 || StockLimit < 0)
                return false;

            int count = 0;
            for (int i = 0; i < Prds.Length; i++)
            {
                if (Prds[i].Stock >= 0 && Prds[i].Stock < StockLimit)
                    count++;
            }

            if (count == 0)
                return false;

            Product[] result = new Product[count];
            int idx = 0;

            for (int i = 0; i < Prds.Length; i++)
            {
                if (Prds[i].Stock >= 0 && Prds[i].Stock < StockLimit)
                    result[idx++] = Prds[i];
            }

            PrdsToOrder = result;
            return true;
        }

    }
}
