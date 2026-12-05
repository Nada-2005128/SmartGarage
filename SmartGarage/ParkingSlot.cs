using System;
using System.Collections.Generic;
using System.Text;

namespace SmartGarage
{
    public class ParkingSlot
    {
        public enum SlotSize
        {
            Small,
            Medium,
            Large
        }
        public int Id { get; private set; }
        public bool IsAvailable { get; private set; } = true;
        public SlotSize Size { get; private set; }

        public ParkingSlot(int id, SlotSize size)
        {
            Id = id;
            Size = size;
        }
        public void Reserve()
        {
            if (!IsAvailable)
                throw new InvalidOperationException("This slot is already reserved!");

            IsAvailable = false;
        }
        public void Release()
        {
            if (IsAvailable)
                throw new InvalidOperationException("This slot is empty!");

            IsAvailable = true;
        }
    }
}
