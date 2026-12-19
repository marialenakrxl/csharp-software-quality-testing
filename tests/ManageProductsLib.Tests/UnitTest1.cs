using ManageProductsLib;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace ManageProductsLib.Tests
{
    [TestClass]
    public class CheckBarcodeTests
    {
        // Μηνύματα για την κατανόηση των test cases
        private const string msgNullEmpty = "Barcode null/κενό/whitespace.";
        private const string msgLen = "Μήκος διαφορετικό από 13.";
        private const string msgNonDigits = "Περιέχει μη-ψηφία.";
        private const string msgValid = "13 ψηφία και σωστό ψηφίο ελέγχου.";
        private const string msgWrongCheck = "13 ψηφία αλλά λάθος ψηφίο ελέγχου.";
        private const string msgSpaces = "Κενά στην αρχή/τέλος → απορρίπτεται (length πριν Trim).";

        [TestMethod]
        public void TestCheckBarcode()
        {
            object[,] testcases =
            {
                { 1,  null,                  false, msgNullEmpty },
                { 2,  "",                    false, msgNullEmpty },
                { 3,  " ",                   false, msgNullEmpty },
                { 4,  "123",                 false, msgLen },
                { 5,  "12345678987654321",   false, msgLen },   // > 13
                { 6,  "123456ABG789!",        false, msgNonDigits },
                { 7, "4006381333931", true,  msgValid },
                { 8, "4006381333932", false, msgWrongCheck },
                { 9,  "0000000000000",        true,  msgValid },
                {10,  " 1234567898765",       false, msgSpaces },   // ξεκινάει με space
                {11,  "1234567898765 ",       false, msgSpaces }    // τελειώνει με space
            };

            bool failed = false;

            for (int i = 0; i < testcases.GetLength(0); i++)
            {
                try
                {
                    int id = (int)testcases[i, 0];
                    string barcode = (string)testcases[i, 1];
                    bool expected = (bool)testcases[i, 2];

                    bool actual = ManageProducts.CheckBarcode(barcode);

                    Assert.AreEqual(expected, actual);
                }
                catch (Exception e)
                {
                    failed = true;
                    Console.WriteLine(
                        "Failed Test Case: {0}. Barcode: {1}\n\tHint: {2}\n\tReason: {3}",
                        (int)testcases[i, 0],
                        testcases[i, 1] == null ? "null" : $"\"{(string)testcases[i, 1]}\"",
                        (string)testcases[i, 3],
                        e.Message
                    );
                }
            }

            if (failed) Assert.Fail();
        }
    }

    [TestClass]
    public class FindCountryTests
    {
        // Μηνύματα για την κατανόηση των test cases
        private const string msgNullEmpty = "Barcode null/κενό/whitespace.";
        private const string msgLen = "Μήκος < 3 (Invalid Barcode).";
        private const string msgNonDigits3 = "Τα 3 πρώτα δεν είναι ψηφία (Invalid Barcode).";
        private const string msgExact3 = "Ακριβές prefix 3-ψηφίων.";
        private const string msgRange3 = "Prefix σε εύρος 3-ψηφίων.";
        private const string msgPrefix2 = "Prefix 2-ψηφίων.";
        private const string msgUnknown = "Μη αντιστοιχίσιμο prefix (Άγνωστη Χώρα).";

        [TestMethod]
        public void TestFindCountry()
        {
            object[,] testcases =
            {
                { 1, null, "Invalid Barcode", msgNullEmpty },
                { 2, "", "Invalid Barcode", msgNullEmpty },
                { 3, " ", "Invalid Barcode", msgNullEmpty },
                { 4, "1", "Invalid Barcode", msgLen },
                { 5, "12", "Invalid Barcode", msgLen },
                { 6, "A2034567898765", "Invalid Barcode", msgNonDigits3 },
                { 7, "12!", "Invalid Barcode", msgNonDigits3 },

                // Ακριβές prefix 3-ψηφίων (380 → Βουλγαρία)
                { 8, "3804567898765","Βουλγαρία", msgExact3 },

                // Prefix σε εύρος 3-ψηφίων (001–019 → Ηνωμένες Πολιτείες)
                { 9, "0024567898766","Ηνωμένες Πολιτείες", msgRange3 },

                // Prefix 2-ψηφίων (64 → Φινλανδία)
                {10, "6401234567890","Φινλανδία", msgPrefix2 },

                // Μη αντιστοιχίσιμο prefix
                {11, "9991234567890","Κουπόνια", "Έλεγχος range 990–999 (επιστρέφει Κουπόνια)." },

                // “Άγνωστη Χώρα”
                {12, "1431234567890","Άγνωστη Χώρα", msgUnknown },

                // Prefix 3-ψηφίων (789 → Εκουαδόρ)
                { 13, "7891234567890", "Εκουαδόρ", "Έλεγχος 789 (αναμενόμενo Εκουαδόρ)." },

            };

            bool failed = false;

            for (int i = 0; i < testcases.GetLength(0); i++)
            {
                try
                {
                    int id = (int)testcases[i, 0];
                    string barcode = (string)testcases[i, 1];
                    string expected = (string)testcases[i, 2];

                    string actual = ManageProducts.FindCountry(barcode);

                    Assert.AreEqual(expected, actual);
                }
                catch (Exception e)
                {
                    failed = true;
                    Console.WriteLine(
                        "Failed Test Case: {0}. Barcode: {1}\n\tHint: {2}\n\tReason: {3}",
                        (int)testcases[i, 0],
                        testcases[i, 1] == null ? "null" : $"\"{(string)testcases[i, 1]}\"",
                        (string)testcases[i, 3],
                        e.Message
                    );
                }
            }

            if (failed) Assert.Fail();
        }
    }

    [TestClass]
    public class CheckZipCodeTests
    {
        private const string msgNullEmpty = "ZipCode null/κενό/whitespace.";
        private const string msgLen = "Μήκος != 4.";
        private const string msgNonDigits = "Περιέχει μη-ψηφία.";
        private const string msgRange = "Έγκυρο ZipCode εντός range, επιστρέφει σωστή περιοχή.";
        private const string msgOutOfRange = "4 ψηφία αλλά εκτός ranges (π.χ. 0000).";

        [TestMethod]
        public void TestCheckZipCode()
        {
            object[,] testcases =
            {
                { 1, null, false,"", msgNullEmpty },
                { 2, "", false,"", msgNullEmpty },
                { 3, " ", false,"", msgNullEmpty },

                { 4, "123", false,"", msgLen }, // <4
                { 5, "12345",false,"", msgLen }, // >4

                { 6, "A201",false,"", msgNonDigits }, // μη-ψηφία

                { 7, "1100", true,"Λευκωσία", msgRange },
                { 8, "4500", true,"Λεμεσός", msgRange },
                { 9, "5300", true,"Αμμόχωστος", msgRange },
                {10, "6700", true,"Λάρνακα", msgRange },
                {11, "8001", true,"Πάφος", msgRange },
                {12, "9500", true,"Κερύνεια",msgRange },

                {13, "0000",false, "", msgOutOfRange },
                {14, " 1100", true, "Λευκωσία", "ZipCode με leading space πρέπει να γίνει trim." },

            };

            bool failed = false;

            for (int i = 0; i < testcases.GetLength(0); i++)
            {
                try
                {
                    int id = (int)testcases[i, 0];
                    string zipcode = (string)testcases[i, 1];
                    bool expectedReturn = (bool)testcases[i, 2];
                    string expectedRegion = (string)testcases[i, 3];

                    string region = "";

                    bool actualReturn = ManageProducts.CheckZipCode(zipcode, ref region);

                    Assert.AreEqual(expectedReturn, actualReturn);
                    Assert.AreEqual(expectedRegion, region);
                }
                catch (Exception e)
                {
                    failed = true;
                    Console.WriteLine(
                        "Failed Test Case: {0}. ZipCode: {1}\n\tHint: {2}\n\tReason: {3}",
                        (int)testcases[i, 0],
                        testcases[i, 1] == null ? "null" : $"\"{(string)testcases[i, 1]}\"",
                        (string)testcases[i, 4],
                        e.Message
                    );
                }
            }

            if (failed) Assert.Fail();
        }
    }

    [TestClass]
    public class CalculateCostTests
    {
        private const double delta = 0.01;

        [TestMethod]
        public void TestCalculateCost()
        {
            
            object[,] testcases =
            {
                { 1, "Ηλεκτρονικά", 100.00, 10, 124.00, 12.40, 111.60 },
                { 2, "Καλλυντικά", 30.00, 0, 37.20, 0.00, 37.20 },
                { 3, "Αλκοόλ", 25.00, 25, 31.00, 7.75, 23.25 },
                { 4, "Τρόφιμα", 80.00, 10, 90.40, 9.04, 81.36 },
                { 5, "Αναψυκτικά χωρίς αλκοόλ", 20.00, 5, 22.60, 1.13, 21.47 },
                { 6, "Βιβλία", 30.00, 10, 31.80, 3.18, 28.62 },
                { 7, "Τσάντες", 100.00, 10, 100.00, 10.00, 90.00 }, // άγνωστη κατηγορία → ΦΠΑ 0%
                { 8, "Βιβλία", 0.00, 10, 0.00, 0.00, 0.00 },
                { 9, "Τρόφιμα", 19.99, 7, 22.5887, 1.581209, 21.007491 }

            };

            bool failed = false;

            for (int i = 0; i < testcases.GetLength(0); i++)
            {
                try
                {
                    int id = (int)testcases[i, 0];
                    string category = (string)testcases[i, 1];
                    double price = (double)testcases[i, 2];
                    int discountPercent = (int)testcases[i, 3];

                    double expectedPriceWithTaxes = (double)testcases[i, 4];
                    double expectedDiscountAmount = (double)testcases[i, 5];
                    double expectedFinalPrice = (double)testcases[i, 6];

                    Product prd = new Product(
                        barcode: "0000000000000",
                        country: "",
                        stock: 0,
                        category: category,
                        price: price,
                        discount: discountPercent
                    );

                    double priceWithTaxes = 0.0;
                    double discountAmount = 0.0;
                    double finalPrice = 0.0;

                    ManageProducts.CalculateCost(prd, ref priceWithTaxes, ref discountAmount, ref finalPrice);

                    Assert.AreEqual(expectedPriceWithTaxes, priceWithTaxes, delta);
                    Assert.AreEqual(expectedDiscountAmount, discountAmount, delta);
                    Assert.AreEqual(expectedFinalPrice, finalPrice, delta);
                }
                catch (Exception e)
                {
                    failed = true;
                    Console.WriteLine(
                        "Failed Test Case: {0}\n\tReason: {1}",
                        (int)testcases[i, 0],
                        e.Message
                    );
                }
            }

            if (failed) Assert.Fail();
        }
    }

    [TestClass]
    public class CalculateTotalCostTests
    {
        private const double delta = 0.01;

        [TestMethod]
        public void TestCalculateTotalCost()
        {
            object[,] testcases =
            {
                { 1, null, 0.00, "prds = null → 0.00" },
                { 2, new Product[0], 0.00, "prds = [], 0.00" },

                // 1 προϊόν "Ηλεκτρονικά" Price=100 → 124.00
                { 3, new Product[]
                    {
                        new Product("0000000000000","",0,"Ηλεκτρονικά",100.0,0)
                    },
                    124.00, "1 προϊόν με ΦΠΑ 24%" },

                // 1 προϊόν "Τρόφιμα" Price=100 → 113.00
                { 4, new Product[]
                    {
                        new Product("0000000000000","",0,"Τρόφιμα",100.0,0)
                    },
                    113.00, "1 προϊόν με ΦΠΑ 13%" },

                // 1 προϊόν "Βιβλία" Price=50 → 53.00
                { 5, new Product[]
                    {
                        new Product("0000000000000","",0,"Βιβλία",50.0,0)
                    },
                    53.00, "1 προϊόν με ΦΠΑ 6%" },

                // 2 προϊόντα: "Ηλεκτρονικά"(100) + "Τρόφιμα"(100) → 124 + 113 = 237
                { 6, new Product[]
                    {
                        new Product("0000000000000","",0,"Ηλεκτρονικά",100.0,0),
                        new Product("0000000000000","",0,"Τρόφιμα",100.0,0)
                    },
                    237.00, "Μίξη 24% + 13%" },

                // 3 προϊόντα: "Ηλεκτρονικά"(100) + "Τρόφιμα"(100) + "Βιβλία"(50) → 124 + 113 + 53 = 290
                { 7, new Product[]
                    {
                        new Product("0000000000000","",0,"Ηλεκτρονικά",100.0,0),
                        new Product("0000000000000","",0,"Τρόφιμα",100.0,0),
                        new Product("0000000000000","",0,"Βιβλία",50.0,0)
                    },
                    290.00, "Μίξη 24% + 13% + 6%" },

                // Άγνωστη κατηγορία "Τσάντες"(100) → ΦΠΑ 0% → 100
                { 8, new Product[]
                    {
                        new Product("0000000000000","",0,"Τσάντες",100.0,0)
                    },
                    100.00, "Άγνωστη κατηγορία → ΦΠΑ 0%" },

                // Οριακό: "Βιβλία"(0) → 0
                { 9, new Product[]
                    {
                        new Product("0000000000000","",0,"Βιβλία",0.0,0)
                    },
                    0.00, "Price = 0 → 0.00" },

                { 10, new Product[]
                    {
                        new Product("0000000000000","",0,"Ηλεκτρονικά",-50.0,0)
                    },
                    0.00, "Αρνητική τιμή προϊόντος, δεν πρέπει να αφαιρεί από total" }
            };

            bool failed = false;

            for (int i = 0; i < testcases.GetLength(0); i++)
            {
                try
                {
                    int id = (int)testcases[i, 0];
                    Product[] prds = (Product[])testcases[i, 1];
                    double expected = (double)testcases[i, 2];

                    double actual = ManageProducts.CalculateTotalCost(prds);

                    Assert.AreEqual(expected, actual, delta);
                }
                catch (Exception e)
                {
                    failed = true;
                    Console.WriteLine(
                        "Failed Test Case: {0}\n\tHint: {1}\n\tReason: {2}",
                        (int)testcases[i, 0],
                        (string)testcases[i, 3],
                        e.Message
                    );
                }
            }

            if (failed) Assert.Fail();
        }

        [TestClass]
        public class AmountOfProductsTests
        {
            [TestMethod]
            public void TestAmountOfProducts()
            {
                object[,] testcases =
                {
                { 1, null, "Ελλάδα", 0, "prds = null" },

                { 2, new Product[0], "Ελλάδα", 0, "Κενός πίνακας" },

                { 3, new Product[]
                    {
                        new Product("","Ελλάδα",0,"",0,0),
                        new Product("","Κύπρος",0,"",0,0)
                    },
                    null, 0, "Country = null" },

                { 4, new Product[]
                    {
                        new Product("","Κύπρος",0,"",0,0),
                        new Product("","Ιταλία",0,"",0,0)
                    },
                    "Ελλάδα", 0, "Καμία αντιστοίχιση" },

                { 5, new Product[]
                    {
                        new Product("","Ελλάδα",0,"",0,0)
                    },
                    "Ελλάδα", 1, "1 προϊόν από Ελλάδα" },

                { 6, new Product[]
                    {
                        new Product("","Ελλάδα",0,"",0,0),
                        new Product("","Ελλάδα",0,"",0,0),
                        new Product("","Κύπρος",0,"",0,0)
                    },
                    "Ελλάδα", 2, "Πολλαπλές ίδιες χώρες" },

                { 7, new Product[]
                    {
                        new Product("","Ελλάδα",0,"",0,0),
                        new Product("","Κύπρος",0,"",0,0),
                        new Product("","Ελλάδα",0,"",0,0)
                    },
                    "ελλάδα", 2, "Case insensitive match" },

                { 8, new Product[]
                    {
                        new Product("",null,0,"",0,0),
                        new Product("","Ελλάδα",0,"",0,0)
                    },
                    "Ελλάδα", 1, "Αγνόηση null country προϊόντος" },
                { 9, new Product[]
                    {
                        new Product(""," Ελλάδα ",0,"",0,0)
                    },
                       "Ελλάδα", 1, "Product.Country έχει κενά, πρέπει να μετρηθεί" },

            };

                bool failed = false;

                for (int i = 0; i < testcases.GetLength(0); i++)
                {
                    try
                    {
                        int id = (int)testcases[i, 0];
                        Product[] prds = (Product[])testcases[i, 1];
                        string country = (string)testcases[i, 2];
                        int expected = (int)testcases[i, 3];

                        int actual = ManageProducts.AmountofProducts(prds, country);

                        Assert.AreEqual(expected, actual);
                    }
                    catch (Exception e)
                    {
                        failed = true;
                        Console.WriteLine(
                            "Failed Test Case: {0}\n\tHint: {1}\n\tReason: {2}",
                            (int)testcases[i, 0],
                            (string)testcases[i, 4],
                            e.Message
                        );
                    }
                }

                if (failed) Assert.Fail();
            }
        }
    }

    [TestClass]
    public class ProductsToOrderTests
    {
        [TestMethod]
        public void TestProductsToOrder()
        {
            object[,] testcases =
            {
                { 1, null, 5, false, new int[] { }, "Prds = null, false, []" },
                { 2, new Product[0], 5, false, new int[] { }, "Prds = [], false, []" },

                { 3, new Product[]
                    {
                        new Product("p1","",10,"",0,0),
                        new Product("p2","",7,"",0,0),
                        new Product("p3","",5,"",0,0)
                    },
                    5, false, new int[] { }, "Κανένα stock < 5, false, []" },

                { 4, new Product[]
                    {
                        new Product("p1","",10,"",0,0),
                        new Product("p2","",7,"",0,0),
                        new Product("p3","",4,"",0,0)
                    },
                    5, true, new int[] { 4 }, "Ένα stock < 5, [4]" },

                { 5, new Product[]
                    {
                        new Product("p1","",1,"",0,0),
                        new Product("p2","",2,"",0,0),
                        new Product("p3","",3,"",0,0)
                    },
                    5, true, new int[] { 1, 2, 3 }, "Όλα stock < 5, [1,2,3]" },

                { 6, new Product[]
                    {
                        new Product("p1","",4,"",0,0),
                        new Product("p2","",5,"",0,0),
                        new Product("p3","",6,"",0,0),
                        new Product("p4","",1,"",0,0)
                    },
                    5, true, new int[] { 4, 1 }, "Μίξη, επιστρέφει [4,1] (μόνο < 5)" },

                { 7, new Product[]
                    {
                        new Product("p1","",0,"",0,0),
                        new Product("p2","",1,"",0,0)
                    },
                    0, false, new int[] { }, "StockLimit=0, κανένα stock<0, false, []" },
                { 8, new Product[]
                    {
                        new Product("p1","",2,"",0,0),
                        new Product("p2","",0,"",0,0)
                    },
                    -1, false, new int[] { }, "StockLimit αρνητικό, θα έπρεπε να θεωρείται invalid (ή να επιστρέφει όλα/throw)." },
            };

            bool failed = false;

            for (int i = 0; i < testcases.GetLength(0); i++)
            {
                try
                {
                    int id = (int)testcases[i, 0];
                    Product[] prds = (Product[])testcases[i, 1];
                    int stockLimit = (int)testcases[i, 2];
                    bool expectedReturn = (bool)testcases[i, 3];
                    int[] expectedStocks = (int[])testcases[i, 4];

                    Product[] prdsToOrder = null;

                    bool actualReturn = ManageProducts.ProductsToOrder(prds, stockLimit, ref prdsToOrder);

                    Assert.AreEqual(expectedReturn, actualReturn);
                    Assert.IsNotNull(prdsToOrder);
                    Assert.AreEqual(expectedStocks.Length, prdsToOrder.Length);

                    for (int j = 0; j < expectedStocks.Length; j++)
                    {
                        Assert.AreEqual(expectedStocks[j], prdsToOrder[j].Stock);
                    }
                }
                catch (Exception e)
                {
                    failed = true;
                    Console.WriteLine(
                        "Failed Test Case: {0}\n\tHint: {1}\n\tReason: {2}",
                        (int)testcases[i, 0],
                        (string)testcases[i, 5],
                        e.Message
                    );
                }
            }

            if (failed) Assert.Fail();
        }
    }
}
