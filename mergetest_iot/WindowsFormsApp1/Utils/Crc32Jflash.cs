using System;
using System.Collections.Generic;

namespace WindowsFormsApp1
{
    public static class Crc32normal
    {
        private static readonly uint[] Table = CreateTable();

        private static uint[] CreateTable()
        {
            const uint poly = 0xEDB88320u;
            var table = new uint[256];
            for (uint i = 0; i < 256; i++)
            {
                uint crc = i;
                for (int j = 0; j < 8; j++)
                {
                    if ((crc & 1) != 0) crc = (crc >> 1) ^ poly;
                    else crc >>= 1;
                }
                table[i] = crc;
            }
            return table;
        }
        // Jflash variant: initial=0x00000000, xorout=0x00000000
        public const uint Crc32Initial = 0xffffffffU;
        public const uint Crc32Xor = 0xffffffffU;
        public static uint Compute(Dictionary<uint, byte> mem)
        {
            var keys = new List<uint>(mem.Keys);
            keys.Sort();
            uint crc = Crc32Initial;
            foreach (var k in keys)
            {
                byte b = mem[k];
                crc = (crc >> 8) ^ Table[(crc ^ b) & 0xFF];
            }
            return crc ^ Crc32Xor;
        }
    }
    public static class Crc32Jflash
    {
        private static readonly uint[] Table = CreateTable();

        private static uint[] CreateTable()
        {
            const uint poly = 0xEDB88320u;
            var table = new uint[256];
            for (uint i = 0; i < 256; i++)
            {
                uint crc = i;
                for (int j = 0; j < 8; j++)
                {
                    if ((crc & 1) != 0) crc = (crc >> 1) ^ poly;
                    else crc >>= 1;
                }
                table[i] = crc;
            }
            return table;
        }
        // Jflash variant: initial=0x00000000, xorout=0x00000000
        public const uint Crc32Initial = 0x00000000;
        public const uint Crc32Xor = 0x00000000;
        public static uint Compute(Dictionary<uint, byte> mem)
        {
            var keys = new List<uint>(mem.Keys);
            keys.Sort();
            uint crc = Crc32Initial;
            foreach (var k in keys)
            {
                byte b = mem[k];
                crc = (crc >> 8) ^ Table[(crc ^ b) & 0xFF];
            }
            return crc ^ Crc32Xor;
        }
    }
}
