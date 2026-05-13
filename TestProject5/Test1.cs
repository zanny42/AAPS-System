using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using AAPS;

namespace testproject5
{
    [TestClass]
    public class Test1
    {
        [TestMethod]
        public void Test_Admin_Properties()
        {
            Admin admin = new Admin();

            admin.AdminID = "admin123";
            admin.Password = "password123";

            Assert.AreEqual("admin123", admin.AdminID);
            Assert.AreEqual("password123", admin.Password);
        }

        [TestMethod]
        public void Test_PassengerID_Prefix()
        {
            string prefix = "PAX";
            int fakeCount = 5;
            string testId = prefix + (fakeCount + 1).ToString("D4");

            Assert.AreEqual("PAX0006", testId);
        }

        [TestMethod]
        public void Test_FlightObject_Storage()
        {
            Flight f = new Flight();
            f.Origin = "Dubai";
            f.Destination = "London";

            Assert.AreEqual("Dubai", f.Origin);
            Assert.AreEqual("London", f.Destination);
        }

        [TestMethod]
        public void Test_BoardingTime_Calculation()
        {
            DateTime departure = new DateTime(2026, 10, 10, 17, 0, 0);
            DateTime boarding = departure.AddHours(-2);

            Assert.AreEqual(15, boarding.Hour);
        }

        [TestMethod]
        public void Test_NewPassenger_DefaultStatus()
        {
            Passenger p = new Passenger();
            Assert.IsFalse(p.CheckedIn);
        }
    }
}