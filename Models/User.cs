using System.Collections.Generic;
using System.Linq;

namespace PaintManagementSystem.Models;

public class User
{
    public string Name { get; set; }

    public List<Order> Orders { get; private set; }

    public List<Payment> Payments { get; private set; }

    public User(string name)
    {
        Name = name;
        Orders = new List<Order>();
        Payments = new List<Payment>();
    }

    public void AddOrder(Order order)
    {
        Orders.Add(order);
    }

    public void AddPayment(Payment payment)
    {
        Payments.Add(payment);
    }

    public Order? GetMostExpensiveOrder()
    {
        return Orders.OrderByDescending(order => order.GetTotalPrice()).FirstOrDefault();
    }

    public Order? GetLatestOrder()
    {
        return Orders.OrderByDescending(order => order.CreatedAt).FirstOrDefault();
    }

    public Payment? GetLowestPayment()
    {
        return Payments.OrderBy(payment => payment.PaymentAmount).FirstOrDefault();
    }

    public Payment? GetLatestPayment()
    {
        return Payments.OrderByDescending(payment => payment.CreatedAt).FirstOrDefault();
    }

    public List<Payment> GetPaymentsGreaterThanTen()
    {
        return Payments.Where(payment => payment.PaymentAmount > 10m).ToList();
    }
}