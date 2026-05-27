using System;
using System.ComponentModel;
using System.Data.SqlTypes;
using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Transactions;
using System.Xml;
using System.Collections.Generic; 
using System.Diagnostics.Contracts;
using Course.Entities;

namespace Course
{
    class Program
    {
        static void Main(string[] args)
        { 
            Account acc1 = new Account(1001 , "Alex" , 500.0);
            Account acc2 = new SavingsAccount(1002, "Anna", 500.0, 0.01);

            acc1.WithDrawn(10.0);
            acc2.WithDrawn(10.0);

            Console.WriteLine(acc1.Balance);
            Console.WriteLine(acc2.Balance);
        }
    }
}