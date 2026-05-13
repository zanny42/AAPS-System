using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using AAPS;

namespace AAPSTests
{
    [TestClass]
    public class AAPSTests
    {
        [TestMethod]
        public void Test_AdminLogin_FailsWithEmptyCredentials()
        {
            Admin admin = new Admin();
            bool result = admin.Login("", "");
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void Test_PassengerID_Format()
        {
            string id = Passenger.GenerateID();
            Assert.IsTrue(id.StartsWith("PAX"));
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