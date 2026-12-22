using SupplyChain.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SupplyChain.Application.Services
{
    public class HealthServices:IHealthService
    {
        public string GetStatus()
        {
            return "supply chain is api is running";
        }
    }
}
