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
        public string Country;   // Χώρα έκδοσης barcode
        public int Stock;       // Απόθεμα
        public string Category;  // Κατηγορία προϊόντος
        public double Price;    // Tιμή χωρίς ΦΠΑ
        public int Discount;    // π.χ. Tιμή 10 για 10%


        public Product(string barcode, string country, int stock, string category, double price, int discount)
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
        public static bool CheckBarcode(string barcode)
        {
            // Έλεγχος μήκους
            if (string.IsNullOrWhiteSpace(barcode) || barcode.Length != 13)
                return false;

            barcode = barcode.Trim();

            // Έλεγχος ότι όλα τα ψηφία είναι αριθμοί
            foreach (char c in barcode)
            {
                if (!char.IsDigit(c))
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
        public static string FindCountry(string barcode)
        {
            if (string.IsNullOrWhiteSpace(barcode) || barcode.Length < 3) 
                return "Invalid Barcode";

            barcode = barcode.Trim();

            for (int i = 0; i < 3; i++)
            {
                if (!char.IsDigit(barcode[i]))
                    return "Invalid Barcode";
            }

            int prefix3 = int.Parse(barcode.Substring(0, 3));
            int prefix2 = int.Parse(barcode.Substring(0, 2));

            // Έλεγχος για ακριβείς αντιστοιχίσεις 3-ψήφιων κωδικών
            switch (prefix3)
            {
                case 380: return "Βουλγαρία";
                case 383: return "Σλοβενία";
                case 385: return "Κροατία";
                case 387: return "Βοσνία-Ερζεγοβίνη";
                case 389: return "Μαυροβούνιο";

                case 470: return "Κιργιζία";
                case 471: return "Ταϊβάν";
                case 474: return "Εσθονία";
                case 475: return "Λετονία";
                case 476: return "Αζερμπαϊτζάν";
                case 477: return "Λιθουανία";
                case 478: return "Ουζμπεκιστάν";
                case 479: return "Σρι Λάνκα";
                case 480: return "Φιλιππίνες";
                case 481: return "Λευκορωσία";
                case 482: return "Ουκρανία";
                case 484: return "Μολδαβία";
                case 485: return "Αρμενία";
                case 486: return "Γεωργία";
                case 487: return "Καζακστάν";
                case 489: return "Χονγκ Κονγκ";

                case 520: return "Ελλάδα";
                case 528: return "Λίβανος";
                case 529: return "Κύπρος";
                case 531: return "Μακεδονία";
                case 535: return "Μάλτα";
                case 539: return "Ιρλανδία";
                case 560: return "Πορτογαλία";
                case 569: return "Ισλανδία";
                case 590: return "Πολωνία";
                case 594: return "Ρουμανία";
                case 599: return "Ουγγαρία";

                case 608: return "Μπαχρέιν";
                case 609: return "Μαυρίκιος";
                case 611: return "Μαρόκο";
                case 613: return "Αλγερία";
                case 616: return "Κένυα";
                case 619: return "Τυνησία";
                case 621: return "Συρία";
                case 622: return "Αίγυπτος";
                case 624: return "Λιβύη";
                case 625: return "Ιορδανία";
                case 626: return "Ιράν";    
                case 627: return "Κουβέιτ";
                case 628: return "Σαουδική Αραβία";
                case 629: return "Ηνωμένα Αραβικά Εμιράτα";

                case 729: return "Ισραήλ"; 
                case 740: return "Γουατεμάλα";
                case 741: return "Ελ Σαλβαδόρ";
                case 742: return "Ονδούρα";
                case 743: return "Νικαράγουα";
                case 744: return "Κόστα Ρίκα";
                case 746: return "Δομινικανή Δημοκρατία";
                case 750: return "Μεξικό";
                case 754: return "Παναμάς";
                case 759: return "Βενεζουέλα";
                case 770: return "Κολομβία";
                case 773: return "Ουρουγουάη";
                case 775: return "Περού";
                case 777: return "Βολιβία";
                case 780: return "Χιλή";
                case 784: return "Παραγουάη";
                case 789: return "Εκουαδόρ";

                case 850: return "Κούβα";
                case 858: return "Σλοβακία";
                case 859: return "Δημοκρατία της Τσεχίας";
                case 860: return "Γιουγκοσλαβία";
                case 867: return "Βόρεια Κορέα";
                case 880: return "Νότια Κορέα";
                case 885: return "Ταϊλάνδη";
                case 888: return "Σιγκαπούρη";
                case 890: return "Ινδία";
                case 893: return "Βιετνάμ";
                case 899: return "Ινδονησία";

                case 955: return "Μαλαισία";
                case 958: return "Μακάο";
                case 977: return "ISSN (περιοδικά)";
                case 978: return "ISBN (βιβλία)";
                case 979: return "ISMN (μουσικές εκδόσεις)";
                case 980: return "Αποδείξεις επιστροφής";
            }

            // Έλεγχος εύρων προθεμάτων 3-ψήφιων κωδικών
            if (prefix3 >= 1 && prefix3 <= 19) return "Ηνωμένες Πολιτείες"; // 001-019
            if (prefix3 >= 20 && prefix3 <= 29) return "Περιορισμένη διανομή"; // 020 – 029
            if (prefix3 >= 30 && prefix3 <= 39) return "Ναρκωτικά των Ηνωμένων Πολιτειών"; // 030-039
            if (prefix3 >= 40 && prefix3 <= 49) return "Περιορισμένη διανομή"; // 040-049
            if (prefix3 >= 50 && prefix3 <= 59) return "Κουπόνια"; // 050-059
            if (prefix3 >= 60 && prefix3 <= 99) return "Ηνωμένες Πολιτείες και Καναδάς"; // 060-099

            if (prefix3 >= 100 && prefix3 <= 139) return "Ηνωμένες Πολιτείες"; // 100 – 139
            if (prefix3 >= 200 && prefix3 <= 299) return "Περιορισμένη διανομή"; // 200 – 299	

            if (prefix3 >= 400 && prefix3 <= 440) return "Γερμανία";  // 400–440
            if (prefix3 >= 460 && prefix3 <= 469) return "Ρωσία"; // 460–469
            if (prefix3 >= 500 && prefix3 <= 509) return "Ηνωμένο Βασίλειο";  // 500–509
            if (prefix3 >= 600 && prefix3 <= 601) return "Νότια Αφρική";  // 600–601
            if (prefix3 >= 690 && prefix3 <= 695) return "Κίνα";  // 690–695
            if (prefix3 >= 778 && prefix3 <= 779) return "Αργεντινή"; // 778–779
            if (prefix3 >= 790 && prefix3 <= 790) return "Βραζιλία";  // 789–790
            if (prefix3 >= 868 && prefix3 <= 869) return "Τουρκία";   // 868–869
            if (prefix3 >= 981 && prefix3 <= 982) return "Κοινός νομισματικός χώρος / κουπόνια";  // 981–982
            if (prefix3 >= 990 && prefix3 <= 999) return "Κουπόνια";

            // Έλεγχος 2-ψήφιων κωδικών
            if (prefix2 >= 30 && prefix2 <= 37) return "Γαλλία και Μονακό"; // 30 – 37	
            if (prefix2 == 45 || prefix2 == 49) return "Ιαπωνία"; // 45, 49
            if (prefix2 == 54) return "Βέλγιο και Λουξεμβούργο"; // 54
            if (prefix2 == 57) return "Δανία"; // 57
            if (prefix2 == 64) return "Φινλανδία"; // 64
            if (prefix2 == 70) return "Νορβηγία"; // 70
            if (prefix2 == 73) return "Σουηδία"; // 73
            if (prefix2 == 76) return "Ελβετία"; // 76
            if (prefix2 >= 80 && prefix2 <= 83) return "Ιταλία"; // 80 - 83
            if (prefix2 == 84) return "Ισπανία"; // 84
            if (prefix2 == 87) return "Ολλανδία"; // 87
            if (prefix2 == 90 || prefix2 == 91) return "Αυστρία";   // 90, 91
            if (prefix2 == 93) return "Αυστραλία"; // 93
            if (prefix2 == 94) return "Νέα Ζηλανδία"; // 94

            return "Άγνωστη Χώρα";
        }

        // 3
        public static bool CheckZipCode(string ZipCode, ref string Region)
        {
            Region = ""; // default

            if (string.IsNullOrWhiteSpace(ZipCode))
                return false;

            ZipCode = ZipCode.Trim();

            if (ZipCode.Length != 4)
                return false;

            foreach (char ch in ZipCode)
                if (!char.IsDigit(ch))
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
        public static double CalculateTotalCost(Product[] prds)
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
        public static int AmountofProducts(Product[] Prds, string Country)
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
        public static bool ProductsToOrder(Product[] Prds, int StockLimit, ref Product[] PrdsToOrder)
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
