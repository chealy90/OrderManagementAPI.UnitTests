using OrderManagementAPI.Models;
namespace OrderManagementAPI.UnitTests
{
    public class Tests
    {
        [SetUp]
        public void Setup()
        {
        }

        //covers soft package decorator
        [Test]
        public void TestTotalCost1Item()
        {
            Order order = new Order
            {
                OrderId = 1,
                userId = 1,
                DeliveryAddress = "123 Main St",
                IsDelivered = false,
                OrderItems = new List<OrderItem>
                {
                    new OrderItem { ItemId = 1, Quantity = 1 }
                }
            };

            IDeliverableFactory deliverableFactory = new IDeliverableFactory();
            IDeliverable deliverable = deliverableFactory.CreateDeliverable(order);

            double expectedCost = 7; // Base cost 5 + SoftPackage cost 2
            double actualCost = deliverable.CalculateDeliveryCost();
            Assert.That(expectedCost, Is.EqualTo(actualCost));
        }

        //covers upper limit of soft package decorator with 5 of the same item
        [Test]
        public void TestTotalCost5Items()
        {
            Order order = new Order
            {
                OrderId = 1,
                userId = 1,
                DeliveryAddress = "123 Main St",
                IsDelivered = false,
                OrderItems = new List<OrderItem>
                {
                    new OrderItem { ItemId = 1, Quantity = 5 }
                }
            };
            IDeliverableFactory deliverableFactory = new IDeliverableFactory();
            IDeliverable deliverable = deliverableFactory.CreateDeliverable(order);
            double expectedCost = 7; // Base cost 5 + SoftPackage cost 2
            double actualCost = deliverable.CalculateDeliveryCost();
            Assert.That(expectedCost, Is.EqualTo(actualCost));
        }


        //covers lower limit of small parcel decorator with 6 of the same item
        [Test]
        public void TestTotalCost6Items()
        {
            Order order = new Order
            {
                OrderId = 2,
                userId = 2,
                DeliveryAddress = "456 Elm St",
                IsDelivered = false,
                OrderItems = new List<OrderItem>
                {
                    new OrderItem { ItemId = 1, Quantity = 6 }
                }
            };
            IDeliverableFactory deliverableFactory = new IDeliverableFactory();
            IDeliverable deliverable = deliverableFactory.CreateDeliverable(order);
            double expectedCost = 9; // Base cost 5 + SmallParcel cost 4
            double actualCost = deliverable.CalculateDeliveryCost();
            Assert.That(expectedCost, Is.EqualTo(actualCost));
        }

        //covers lower limit of small parcel decorator with 6 different items
        [Test]
        public void TestTotalCost6DifferentItems()

        {
            Order order = new Order
            {
                OrderId = 3,
                userId = 3,
                DeliveryAddress = "789 Oak St",
                IsDelivered = false,
                OrderItems = new List<OrderItem>
                {
                    new OrderItem { ItemId = 1, Quantity = 1 },
                    new OrderItem { ItemId = 2, Quantity = 1 },
                    new OrderItem { ItemId = 3, Quantity = 1 },
                    new OrderItem { ItemId = 4, Quantity = 1 },
                    new OrderItem { ItemId = 5, Quantity = 1 },
                    new OrderItem { ItemId = 6, Quantity = 1 }
                }
            };
            IDeliverableFactory deliverableFactory = new IDeliverableFactory();
            IDeliverable deliverable = deliverableFactory.CreateDeliverable(order);
            double expectedCost = 9; // Base cost 5 + SmallParcel cost 4
            double actualCost = deliverable.CalculateDeliveryCost();
            Assert.That(expectedCost, Is.EqualTo(actualCost));
        }

        //covers upper limit of small parcel decorator with 10 of the same item
        [Test]
        public void TestTotalCost10Items()
        {
            Order order = new Order
            {
                OrderId = 4,
                userId = 4,
                DeliveryAddress = "101 Pine St",
                IsDelivered = false,
                OrderItems = new List<OrderItem>
                {
                    new OrderItem { ItemId = 1, Quantity = 10 }
                }
            };
            IDeliverableFactory deliverableFactory = new IDeliverableFactory();
            IDeliverable deliverable = deliverableFactory.CreateDeliverable(order);
            double expectedCost = 9; // Base cost 5 + SmallParcel cost 4
            double actualCost = deliverable.CalculateDeliveryCost();
            Assert.That(expectedCost, Is.EqualTo(actualCost));
        }


        //covers lower limit of large parcel decorator with 11 of the same item
        [Test]
        public void TestTotalCost11Items()
        {
            Order order = new Order
            {
                OrderId = 4,
                userId = 4,
                DeliveryAddress = "101 Pine St",
                IsDelivered = false,
                OrderItems = new List<OrderItem>
                {
                    new OrderItem { ItemId = 1, Quantity = 11 }
                }
            };
            IDeliverableFactory deliverableFactory = new IDeliverableFactory();
            IDeliverable deliverable = deliverableFactory.CreateDeliverable(order);
            double expectedCost = 11; // Base cost 5 + LargeParcel cost 6
            double actualCost = deliverable.CalculateDeliveryCost();
            Assert.That(expectedCost, Is.EqualTo(actualCost));
        }

        [Test]
        public void TestTotalCost0Items()
        {
            Order order = new Order
            {
                OrderId = 5,
                userId = 5,
                DeliveryAddress = "202 Maple St",
                IsDelivered = false,
                OrderItems = new List<OrderItem>() // No items in the order
            };
            IDeliverableFactory deliverableFactory = new IDeliverableFactory();
            // Expect an exception to be thrown when trying to create a deliverable for an order with no items
            Assert.Throws<ArgumentException>(() => deliverableFactory.CreateDeliverable(order));
        }


    }
}
