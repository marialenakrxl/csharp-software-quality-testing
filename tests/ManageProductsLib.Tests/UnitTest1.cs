
using ManageProductsLib;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;

namespace ManageProductsLib.Tests
{
    [TestClass]
    public class CheckBarcodeTests
    {
        [TestMethod]
        [DataRow(null, false)]
        [DataRow("", false)]
        [DataRow(" ", false)]
        [DataRow("123", false)]
        [DataRow("12345678987654321", false)]
        [DataRow("123456ABG789!", false)]
        [DataRow("4006381333931", true)]
        [DataRow("4006381333932", false)]
        [DataRow("0000000000000", true)]
        [DataRow(" 1234567898765", false)]
        [DataRow("1234567898765 ", false)]
        [DataRow("000000000000 ", false)]
        [DataRow(" 000000000000", false)]
        [DataRow("\u0660000000000006", false)]
        public void CheckBarcode_ReturnsExpectedResult(
            string? barcode, bool expected)
        {
            bool actual = ManageProducts.CheckBarcode(barcode);

            Assert.AreEqual(expected, actual);
        }
    }

    [TestClass]
    public class FindCountryTests
    {
        [TestMethod]
        [DataRow(null, "Invalid Barcode")]
        [DataRow("", "Invalid Barcode")]
        [DataRow(" ", "Invalid Barcode")]
        [DataRow("1", "Invalid Barcode")]
        [DataRow("12", "Invalid Barcode")]
        [DataRow("A2034567898765", "Invalid Barcode")]
        [DataRow("12!", "Invalid Barcode")]
        [DataRow("3804567898765", "Βουλγαρία")]
        [DataRow("0024567898766", "Ηνωμένες Πολιτείες")]
        [DataRow("6401234567890", "Φινλανδία")]
        [DataRow("9991234567890", "Κουπόνια")]
        [DataRow("1431234567890", "Άγνωστη Χώρα")]
        [DataRow("7891234567890", "Εκουαδόρ")]
        [DataRow(" 12", "Invalid Barcode")]
        [DataRow("12 ", "Invalid Barcode")]
        [DataRow("\u0661\u0662\u0663", "Invalid Barcode")]
        [DataRow("001", "Ηνωμένες Πολιτείες")]
        [DataRow("019", "Ηνωμένες Πολιτείες")]
        [DataRow("020", "Περιορισμένη διανομή")]
        [DataRow("029", "Περιορισμένη διανομή")]
        [DataRow("030", "Ναρκωτικά των Ηνωμένων Πολιτειών")]
        [DataRow("099", "Ηνωμένες Πολιτείες και Καναδάς")]
        [DataRow("100", "Ηνωμένες Πολιτείες")]
        [DataRow("139", "Ηνωμένες Πολιτείες")]
        [DataRow("140", "Άγνωστη Χώρα")]
        [DataRow("400", "Γερμανία")]
        [DataRow("440", "Γερμανία")]
        [DataRow("441", "Άγνωστη Χώρα")]
        [DataRow("450", "Ιαπωνία")]
        [DataRow("499", "Ιαπωνία")]
        [DataRow("520", "Ελλάδα")]
        [DataRow("529", "Κύπρος")]
        [DataRow("790", "Βραζιλία")]
        [DataRow("791", "Άγνωστη Χώρα")]
        [DataRow("900", "Αυστρία")]
        [DataRow("919", "Αυστρία")]
        public void FindCountry_ReturnsExpectedCountry(
            string? barcode, string expected)
        {
            string actual = ManageProducts.FindCountry(barcode);

            Assert.AreEqual(expected, actual);
        }
    }

    [TestClass]
    public class CheckZipCodeTests
    {
        [TestMethod]
        [DataRow(null, false, "")]
        [DataRow("", false, "")]
        [DataRow(" ", false, "")]
        [DataRow("123", false, "")]
        [DataRow("12345", false, "")]
        [DataRow("A201", false, "")]
        [DataRow("1100", true, "Λευκωσία")]
        [DataRow("4500", true, "Λεμεσός")]
        [DataRow("5300", true, "Αμμόχωστος")]
        [DataRow("6700", true, "Λάρνακα")]
        [DataRow("8001", true, "Πάφος")]
        [DataRow("9500", true, "Κερύνεια")]
        [DataRow("0000", false, "")]
        [DataRow(" 1100", true, "Λευκωσία")]
        [DataRow("\u0661\u0661\u0660\u0660", false, "")]
        public void CheckZipCode_ReturnsExpectedRegion(
            string? zipCode,
            bool expectedValid,
            string expectedRegion)
        {
            string region = "";

            bool actualValid = ManageProducts.CheckZipCode(
                zipCode, ref region
            );

            Assert.AreEqual(expectedValid, actualValid);
            Assert.AreEqual(expectedRegion, region);
        }
    }

    [TestClass]
    public class CalculateCostTests
    {
        private const double Delta = 0.01;

        [TestMethod]
        [DataRow("Ηλεκτρονικά", 100.00, 10, 124.00, 12.40, 111.60)]
        [DataRow("Καλλυντικά", 30.00, 0, 37.20, 0.00, 37.20)]
        [DataRow("Αλκοόλ", 25.00, 25, 31.00, 7.75, 23.25)]
        [DataRow("Τρόφιμα", 80.00, 10, 90.40, 9.04, 81.36)]
        [DataRow("Αναψυκτικά χωρίς αλκοόλ", 20.00, 5, 22.60, 1.13, 21.47)]
        [DataRow("Βιβλία", 30.00, 10, 31.80, 3.18, 28.62)]
        [DataRow("Τσάντες", 100.00, 10, 100.00, 10.00, 90.00)]
        [DataRow("Βιβλία", 0.00, 10, 0.00, 0.00, 0.00)]
        [DataRow("Τρόφιμα", 19.99, 7, 22.5887, 1.581209, 21.007491)]
        public void CalculateCost_ReturnsExpectedAmounts(
            string category,
            double price,
            int discount,
            double expectedPriceWithTaxes,
            double expectedDiscount,
            double expectedFinalPrice)
        {
            Product product = new Product(
                "0000000000000",
                "",
                0,
                category,
                price,
                discount
            );

            double priceWithTaxes = 0;
            double discountAmount = 0;
            double finalPrice = 0;

            ManageProducts.CalculateCost(
                product,
                ref priceWithTaxes,
                ref discountAmount,
                ref finalPrice
            );

            Assert.AreEqual(
                expectedPriceWithTaxes, priceWithTaxes, Delta);

            Assert.AreEqual(
                expectedDiscount, discountAmount, Delta);

            Assert.AreEqual(
                expectedFinalPrice, finalPrice, Delta);
        }
    }

    [TestClass]
    public class CalculateTotalCostTests
    {
        private const double Delta = 0.01;

        private static Product CreateProduct(
            string category, double price)
        {
            return new Product(
                "0000000000000", "", 0, category, price, 0
            );
        }

        public static IEnumerable<(
            string, Product[]?, double)> TotalCostCases()
        {
            yield return ("Null array",
                null, 0.00);

            yield return ("Empty array",
                Array.Empty<Product>(), 0.00);

            yield return ("Standard VAT",
                new[] { CreateProduct("Ηλεκτρονικά", 100.0) },
                124.00);

            yield return ("Reduced VAT",
                new[] { CreateProduct("Τρόφιμα", 100.0) },
                113.00);

            yield return ("Super-reduced VAT",
                new[] { CreateProduct("Βιβλία", 50.0) },
                53.00);

            yield return ("Two VAT categories",
                new[] {
                    CreateProduct("Ηλεκτρονικά", 100.0),
                    CreateProduct("Τρόφιμα", 100.0)
                },
                237.00);

            yield return ("Three VAT categories",
                new[] {
                    CreateProduct("Ηλεκτρονικά", 100.0),
                    CreateProduct("Τρόφιμα", 100.0),
                    CreateProduct("Βιβλία", 50.0)
                },
                290.00);

            yield return ("Unknown category",
                new[] { CreateProduct("Τσάντες", 100.0) },
                100.00);

            yield return ("Zero price",
                new[] { CreateProduct("Βιβλία", 0.0) },
                0.00);

            yield return ("Negative price ignored",
                new[] { CreateProduct("Ηλεκτρονικά", -50.0) },
                0.00);
        }

        [TestMethod]
        [DynamicData(nameof(TotalCostCases))]
        public void CalculateTotalCost_ReturnsExpectedTotal(
            string scenario,
            Product[]? products,
            double expected)
        {
            double actual =
                ManageProducts.CalculateTotalCost(products);

            Assert.AreEqual(expected, actual, Delta, scenario);
        }
    }

    [TestClass]
    public class AmountOfProductsTests
    {
        private static Product CreateProduct(string? country)
        {
            return new Product("", country, 0, "", 0, 0);
        }

        public static IEnumerable<(
            string, Product[]?, string?, int)> CountryCases()
        {
            yield return ("Null product array",
                null, "Ελλάδα", 0);

            yield return ("Empty product array",
                Array.Empty<Product>(), "Ελλάδα", 0);

            yield return ("Null target country",
                new[] {
                    CreateProduct("Ελλάδα"),
                    CreateProduct("Κύπρος")
                },
                null, 0);

            yield return ("No matching countries",
                new[] {
                    CreateProduct("Κύπρος"),
                    CreateProduct("Ιταλία")
                },
                "Ελλάδα", 0);

            yield return ("Single match",
                new[] { CreateProduct("Ελλάδα") },
                "Ελλάδα", 1);

            yield return ("Multiple matches",
                new[] {
                    CreateProduct("Ελλάδα"),
                    CreateProduct("Ελλάδα"),
                    CreateProduct("Κύπρος")
                },
                "Ελλάδα", 2);

            yield return ("Case-insensitive match",
                new[] {
                    CreateProduct("Ελλάδα"),
                    CreateProduct("Κύπρος"),
                    CreateProduct("Ελλάδα")
                },
                "ελλάδα", 2);

            yield return ("Null product country",
                new[] {
                    CreateProduct(null),
                    CreateProduct("Ελλάδα")
                },
                "Ελλάδα", 1);

            yield return ("Country with whitespace",
                new[] { CreateProduct(" Ελλάδα ") },
                "Ελλάδα", 1);
        }

        [TestMethod]
        [DynamicData(nameof(CountryCases))]
        public void AmountOfProducts_ReturnsExpectedCount(
            string scenario,
            Product[]? products,
            string? country,
            int expected)
        {
            int actual = ManageProducts.AmountofProducts(
                products, country
            );

            Assert.AreEqual(expected, actual, scenario);
        }
    }

    [TestClass]
    public class ProductsToOrderTests
    {
        private static Product CreateProduct(
            string barcode, int stock)
        {
            return new Product(
                barcode, "", stock, "", 0, 0
            );
        }

        public static IEnumerable<(
            string, Product[]?, int, bool, int[])> OrderCases()
        {
            yield return ("Null product array",
                null, 5, false, Array.Empty<int>());

            yield return ("Empty product array",
                Array.Empty<Product>(),
                5, false, Array.Empty<int>());

            yield return ("No products below threshold",
                new[] {
                    CreateProduct("p1", 10),
                    CreateProduct("p2", 7),
                    CreateProduct("p3", 5)
                },
                5, false, Array.Empty<int>());

            yield return ("One product below threshold",
                new[] {
                    CreateProduct("p1", 10),
                    CreateProduct("p2", 7),
                    CreateProduct("p3", 4)
                },
                5, true, new[] { 4 });

            yield return ("All products below threshold",
                new[] {
                    CreateProduct("p1", 1),
                    CreateProduct("p2", 2),
                    CreateProduct("p3", 3)
                },
                5, true, new[] { 1, 2, 3 });

            yield return ("Mixed stock levels",
                new[] {
                    CreateProduct("p1", 4),
                    CreateProduct("p2", 5),
                    CreateProduct("p3", 6),
                    CreateProduct("p4", 1)
                },
                5, true, new[] { 4, 1 });

            yield return ("Zero stock threshold",
                new[] {
                    CreateProduct("p1", 0),
                    CreateProduct("p2", 1)
                },
                0, false, Array.Empty<int>());

            yield return ("Negative stock threshold",
                new[] {
                    CreateProduct("p1", 2),
                    CreateProduct("p2", 0)
                },
                -1, false, Array.Empty<int>());
        }

        [TestMethod]
        [DynamicData(nameof(OrderCases))]
        public void ProductsToOrder_ReturnsExpectedProducts(
            string scenario,
            Product[]? products,
            int stockLimit,
            bool expectedResult,
            int[] expectedStocks)
        {
            Product[]? productsToOrder = null;

            bool actualResult = ManageProducts.ProductsToOrder(
                products,
                stockLimit,
                ref productsToOrder
            );

            Assert.AreEqual(expectedResult, actualResult, scenario);
            Assert.IsNotNull(productsToOrder);

            int[] actualStocks = Array.ConvertAll(
                productsToOrder!,
                product => product.Stock
            );

            CollectionAssert.AreEqual(
                expectedStocks, actualStocks, scenario
            );
        }
    }
}