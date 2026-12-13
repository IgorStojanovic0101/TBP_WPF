using Assignment.Helpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;


namespace Assignment.UnitTests.ToDoList
{
    [TestClass]
    public class PriorityColorMapperTests
    {
        [TestMethod]
        public void GetColor_WhenPriorityIsOne_ReturnsRed()
        {
            // Arrange
            int priority = 1;

            // Act
            Color result = PriorityColorMapper.GetColor(priority);

            // Assert
            Assert.AreEqual(Colors.Red, result);
        }

        [TestMethod]
        public void GetColor_WhenPriorityIsTwo_ReturnsYellow()
        {
            // Arrange
            int priority = 2;

            // Act
            Color result = PriorityColorMapper.GetColor(priority);

            // Assert
            Assert.AreEqual(Colors.Yellow, result);
        }

        [TestMethod]
        public void GetColor_WhenPriorityIsThree_ReturnsGreen()
        {
            // Arrange
            int priority = 3;

            // Act
            Color result = PriorityColorMapper.GetColor(priority);

            // Assert
            Assert.AreEqual(Colors.Green, result);
        }

        [TestMethod]
        public void GetColor_WhenPriorityIsInvalid_ThrowsException()
        {
            // Arrange
            int priority = 4;

            // Act and Assert
            try
            {
                PriorityColorMapper.GetColor(priority);
                Assert.Fail("Expected ArgumentOutOfRangeException was not thrown.");
            }
            catch (ArgumentOutOfRangeException)
            {
                // Expected exception
            }
        }
    }
}
