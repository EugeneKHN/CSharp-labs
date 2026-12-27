using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lab1.Tests
{
    [TestClass]
    public class NumericRangeTests
    {
        // Допустима похибка при порівнянні дійсних чисел.
        private const double Delta = 1e-9;

        // ===== Equals =====

        // Межі двох діапазонів збігаються: [2; 7] і [2; 7].
        // Очікується: true.
        [TestMethod]
        public void Equals_SameBounds_ReturnsTrue()
        {
            // Arrange
            NumericRange a = new NumericRange(2, 7);
            NumericRange b = new NumericRange(2, 7);

            // Act
            bool result = a.Equals(b);

            // Assert
            Assert.IsTrue(result);
        }

        // Відрізняється лише ліва межа: [1; 7] і [2; 7].
        // Очікується: false.
        [TestMethod]
        public void Equals_DifferentLeftBound_ReturnsFalse()
        {
            // Arrange
            NumericRange a = new NumericRange(1, 7);
            NumericRange b = new NumericRange(2, 7);

            // Act
            bool result = a.Equals(b);

            // Assert
            Assert.IsFalse(result);
        }

        // Відрізняється лише права межа: [2; 7] і [2; 9].
        // Очікується: false.
        [TestMethod]
        public void Equals_DifferentRightBound_ReturnsFalse()
        {
            // Arrange
            NumericRange a = new NumericRange(2, 7);
            NumericRange b = new NumericRange(2, 9);

            // Act
            bool result = a.Equals(b);

            // Assert
            Assert.IsFalse(result);
        }

        // Порівняння діапазону [2; 7] з null.
        // Очікується: false (без винятку).
        [TestMethod]
        public void Equals_Null_ReturnsFalse()
        {
            // Arrange
            NumericRange a = new NumericRange(2, 7);

            // Act
            bool result = a.Equals(null);

            // Assert
            Assert.IsFalse(result);
        }

        // Порівняння діапазону [2; 7] з об'єктом іншого типу (рядком).
        // Очікується: false.
        [TestMethod]
        public void Equals_ObjectOfOtherType_ReturnsFalse()
        {
            // Arrange
            NumericRange a = new NumericRange(2, 7);
            object other = "[2; 7]";

            // Act
            bool result = a.Equals(other);

            // Assert
            Assert.IsFalse(result);
        }

        // ===== GetHashCode =====

        // Рівні діапазони [2; 7] і [2; 7] повинні мати однаковий хеш-код.
        // Очікується: значення збігаються.
        [TestMethod]
        public void GetHashCode_EqualRanges_ReturnsSameValue()
        {
            // Arrange
            NumericRange a = new NumericRange(2, 7);
            NumericRange b = new NumericRange(2, 7);

            // Act
            int hashA = a.GetHashCode();
            int hashB = b.GetHashCode();

            // Assert
            Assert.AreEqual(hashA, hashB);
        }

        // ===== GetLength =====

        // Обидві межі додатні: [2; 7].
        // Очікується: 5.
        [TestMethod]
        public void GetLength_PositiveBounds_ReturnsDifference()
        {
            // Arrange
            NumericRange range = new NumericRange(2, 7);

            // Act
            double length = range.GetLength();

            // Assert
            Assert.AreEqual(5, length, Delta);
        }

        // Межі мають різні знаки: [-3; 4.5].
        // Очікується: 7.5.
        [TestMethod]
        public void GetLength_BoundsOfDifferentSigns_ReturnsDifference()
        {
            // Arrange
            NumericRange range = new NumericRange(-3, 4.5);

            // Act
            double length = range.GetLength();

            // Assert
            Assert.AreEqual(7.5, length, Delta);
        }

        // Діапазон вироджений у точку: [4; 4].
        // Очікується: 0.
        [TestMethod]
        public void GetLength_SinglePointRange_ReturnsZero()
        {
            // Arrange
            NumericRange range = new NumericRange(4);

            // Act
            double length = range.GetLength();

            // Assert
            Assert.AreEqual(0, length, Delta);
        }

        // ===== Contains =====

        // Число 5 лежить усередині діапазону [2; 7].
        // Очікується: true.
        [TestMethod]
        public void Contains_NumberInside_ReturnsTrue()
        {
            // Arrange
            NumericRange range = new NumericRange(2, 7);

            // Act
            bool result = range.Contains(5);

            // Assert
            Assert.IsTrue(result);
        }

        // Число збігається з лівою межею: [2; 7] і 2.
        // Очікується: true, бо межі належать діапазону.
        [TestMethod]
        public void Contains_LeftBound_ReturnsTrue()
        {
            // Arrange
            NumericRange range = new NumericRange(2, 7);

            // Act
            bool result = range.Contains(2);

            // Assert
            Assert.IsTrue(result);
        }

        // Число збігається з правою межею: [2; 7] і 7.
        // Очікується: true, бо межі належать діапазону.
        [TestMethod]
        public void Contains_RightBound_ReturnsTrue()
        {
            // Arrange
            NumericRange range = new NumericRange(2, 7);

            // Act
            bool result = range.Contains(7);

            // Assert
            Assert.IsTrue(result);
        }

        // Число 1.9 менше за ліву межу діапазону [2; 7].
        // Очікується: false.
        [TestMethod]
        public void Contains_NumberLessThanLeft_ReturnsFalse()
        {
            // Arrange
            NumericRange range = new NumericRange(2, 7);

            // Act
            bool result = range.Contains(1.9);

            // Assert
            Assert.IsFalse(result);
        }

        // Число 7.1 більше за праву межу діапазону [2; 7].
        // Очікується: false.
        [TestMethod]
        public void Contains_NumberGreaterThanRight_ReturnsFalse()
        {
            // Arrange
            NumericRange range = new NumericRange(2, 7);

            // Act
            bool result = range.Contains(7.1);

            // Assert
            Assert.IsFalse(result);
        }

        // Аргумент не є числом: double.NaN.
        // Очікується: виняток ArgumentException.
        [TestMethod]
        public void Contains_NaN_ThrowsArgumentException()
        {
            // Arrange
            NumericRange range = new NumericRange(2, 7);

            // Act
            Action action = () => range.Contains(double.NaN);

            // Assert
            Assert.ThrowsException<ArgumentException>(action);
        }

        // ===== Intersects =====

        // Діапазони перекриваються частково: [1; 5] і [3; 8].
        // Очікується: true.
        [TestMethod]
        public void Intersects_PartialOverlap_ReturnsTrue()
        {
            // Arrange
            NumericRange a = new NumericRange(1, 5);
            NumericRange b = new NumericRange(3, 8);

            // Act
            bool result = a.Intersects(b);

            // Assert
            Assert.IsTrue(result);
        }

        // Другий діапазон повністю лежить у першому: [1; 10] і [3; 5].
        // Очікується: true.
        [TestMethod]
        public void Intersects_OneInsideOther_ReturnsTrue()
        {
            // Arrange
            NumericRange a = new NumericRange(1, 10);
            NumericRange b = new NumericRange(3, 5);

            // Act
            bool result = a.Intersects(b);

            // Assert
            Assert.IsTrue(result);
        }

        // Діапазони мають лише одну спільну точку: [1; 3] і [3; 6].
        // Очікується: true.
        [TestMethod]
        public void Intersects_CommonBoundOnly_ReturnsTrue()
        {
            // Arrange
            NumericRange a = new NumericRange(1, 3);
            NumericRange b = new NumericRange(3, 6);

            // Act
            bool result = a.Intersects(b);

            // Assert
            Assert.IsTrue(result);
        }

        // Перший діапазон лежить лівіше другого: [1; 2] і [4; 6].
        // Очікується: false.
        [TestMethod]
        public void Intersects_FirstIsLeftOfSecond_ReturnsFalse()
        {
            // Arrange
            NumericRange a = new NumericRange(1, 2);
            NumericRange b = new NumericRange(4, 6);

            // Act
            bool result = a.Intersects(b);

            // Assert
            Assert.IsFalse(result);
        }

        // Перший діапазон лежить правіше другого: [4; 6] і [1; 2].
        // Очікується: false.
        [TestMethod]
        public void Intersects_FirstIsRightOfSecond_ReturnsFalse()
        {
            // Arrange
            NumericRange a = new NumericRange(4, 6);
            NumericRange b = new NumericRange(1, 2);

            // Act
            bool result = a.Intersects(b);

            // Assert
            Assert.IsFalse(result);
        }

        // Замість другого діапазону передано null.
        // Очікується: виняток ArgumentNullException.
        [TestMethod]
        public void Intersects_Null_ThrowsArgumentNullException()
        {
            // Arrange
            NumericRange a = new NumericRange(1, 5);

            // Act
            Action action = () => a.Intersects(null);

            // Assert
            Assert.ThrowsException<ArgumentNullException>(action);
        }

        // ===== ToString =====

        // Рядкове подання діапазону від -1.5 до 4.
        // Очікується: "[-1.5; 4]".
        [TestMethod]
        public void ToString_FractionalBounds_ReturnsFormattedText()
        {
            // Arrange
            NumericRange range = new NumericRange(-1.5, 4);

            // Act
            string text = range.ToString();

            // Assert
            Assert.AreEqual("[-1.5; 4]", text);
        }
    }
}
