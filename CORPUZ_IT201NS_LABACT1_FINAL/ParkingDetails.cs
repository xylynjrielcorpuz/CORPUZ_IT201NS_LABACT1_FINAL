using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CORPUZ_IT201NS_LABACT1_FINAL
{
    internal class ParkingDetails
    {
        public string PlateNumber;
        public string VehicleType;
        public int HoursParked;
        public string SlotNumber;

        private const int CarRate = 50;
        private const int MotorcycleRate = 30;
        private const int VanRate = 70;
        private const int ServiceCharge = 20;

        public ParkingDetails(string plate, string type, int hours, string slot)
        {
            PlateNumber = plate;
            VehicleType = type;
            HoursParked = hours;
            SlotNumber = slot;
        }

        public int GetRate()
        {
            if (VehicleType == "Car") return CarRate;
            if (VehicleType == "Motorcycle") return MotorcycleRate;
            if (VehicleType == "Van") return VanRate;
            return 0;
        }

        public double ComputeStandardfee()
        {
            int baseFee = HoursParked * GetRate();
            
            return baseFee ;
        }

        public double ComputeOvertimeFee()
        {
            double overtimeFee = 0;

            if (HoursParked > 8)
            {
                int overtimeHours = HoursParked - 8;
                overtimeFee = overtimeHours * 10;
            }
            return overtimeFee;
        }

        public double ComputeServiceCharge()
        {
            return ServiceCharge;
        }

        public double ComputeParkingFee()
        {
            double parkingFee = ComputeStandardfee();
            double overtimeFee = ComputeOvertimeFee();
            double serviceCharge = ComputeServiceCharge();
            return parkingFee + overtimeFee + serviceCharge;
        }



        public double ApplyDiscount(double total, string discountType)
        {
            if (discountType == "Senior Citizen") return total * 0.80;
            if (discountType == "Employee") return total * 0.90;
            return total;
        }
    }
}
