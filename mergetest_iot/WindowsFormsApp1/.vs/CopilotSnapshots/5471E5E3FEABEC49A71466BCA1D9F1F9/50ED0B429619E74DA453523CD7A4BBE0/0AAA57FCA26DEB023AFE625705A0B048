using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        private string leftPath;
        private string rightPath;

        public Form1()
        {
            InitializeComponent();
            if (txtLeftPath != null) txtLeftPath.Text = string.Empty;
            if (txtRightPath != null) txtRightPath.Text = string.Empty;
        }

        private void panelLeftDrop_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop)) e.Effect = DragDropEffects.Copy;
        }

        private void panelLeftDrop_DragDrop(object sender, DragEventArgs e)
        {
            var files = (string[])e.Data.GetData(DataFormats.FileDrop);
            if (files?.Length > 0) LoadLeftFile(files[0]);
        }

        private void panelRightDrop_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop)) e.Effect = DragDropEffects.Copy;
        }

        private void panelRightDrop_DragDrop(object sender, DragEventArgs e)
        {
            var files = (string[])e.Data.GetData(DataFormats.FileDrop);
            if (files?.Length > 0) LoadRightFile(files[0]);
        }

        private void btnLeftBrowse_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK) LoadLeftFile(openFileDialog1.FileName);
        }

        private void btnRightBrowse_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK) LoadRightFile(openFileDialog1.FileName);
        }

        private void checkBox_IOTen_CheckedChanged(object sender, EventArgs e)
        {
            // recompute right CRC/address display when toggling
            if (!string.IsNullOrEmpty(rightPath))
            {
                try
                {
                    Dictionary<uint, byte> mem; uint crc; uint crcAddr;
                    ComputeMemCrcAndAddr(rightPath, (uint)nudRightOffset.Value, out mem, out crc, out crcAddr);
                    txtRightCrc.Text = crc.ToString("X8");
                    txtRightCrcAddr.Text = "0x" + crcAddr.ToString("X8");
                }
                catch { }
            }
        }

        private void nudLeftOffset_ValueChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(leftPath))
            {
                try
                {
                    Dictionary<uint, byte> mem; uint crc; uint crcAddr;
                    ComputeMemCrcAndAddr(leftPath, (uint)nudLeftOffset.Value, out mem, out crc, out crcAddr);
                    txtLeftCrc.Text = crc.ToString("X8");
                    txtLeftCrcAddr.Text = "0x" + crcAddr.ToString("X8");
                }
                catch { }
            }
        }

        private void nudRightOffset_ValueChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(rightPath))
            {
                try
                {
                    Dictionary<uint, byte> mem; uint crc; uint crcAddr;
                    GetRightMemCrcAndAddr(rightPath, (uint)nudRightOffset.Value, out mem, out crc, out crcAddr);
                    txtRightCrc.Text = crc.ToString("X8");
                    txtRightCrcAddr.Text = "0x" + crcAddr.ToString("X8");
                }
                catch { }
            }
        }

        private void LoadLeftFile(string path)
        {
            leftPath = path;
            if (txtLeftPath != null) txtLeftPath.Text = path;
            else lblLeftPath.Text = path;
            // enable offset only for bin
            var ext = System.IO.Path.GetExtension(path).ToLowerInvariant();
            nudLeftOffset.Enabled = (ext == ".bin");
            // compute CRC and CRC address
            Dictionary<uint, byte> mem; uint crc; uint crcAddr;
            ComputeMemCrcAndAddr(leftPath, (uint)nudLeftOffset.Value, out mem, out crc, out crcAddr);
            txtLeftCrc.Text = crc.ToString("X8");
            txtLeftCrcAddr.Text = "0x" + crcAddr.ToString("X8");
            UpdateGenerateEnabled();
        }

        private void LoadRightFile(string path)
        {
            rightPath = path;
            if (txtRightPath != null) txtRightPath.Text = path;
            else lblRightPath.Text = path;
            var ext = System.IO.Path.GetExtension(path).ToLowerInvariant();
            nudRightOffset.Enabled = (ext == ".bin");
            Dictionary<uint, byte> mem; uint crc; uint crcAddr;
            ComputeMemCrcAndAddr(rightPath, (uint)nudRightOffset.Value, out mem, out crc, out crcAddr);
            txtRightCrc.Text = crc.ToString("X8");
            txtRightCrcAddr.Text = "0x" + crcAddr.ToString("X8");
            UpdateGenerateEnabled();
        }

        private void btnLeftClear_Click(object sender, EventArgs e)
        {
            leftPath = null; if (txtLeftPath != null) txtLeftPath.Text = string.Empty; else lblLeftPath.Text = "未加载文件"; txtLeftCrc.Text = string.Empty; txtLeftCrcAddr.Text = string.Empty; nudLeftOffset.Enabled = false; UpdateGenerateEnabled();
        }

        private void btnRightClear_Click(object sender, EventArgs e)
        {
            rightPath = null; if (txtRightPath != null) txtRightPath.Text = string.Empty; else lblRightPath.Text = "未加载文件"; txtRightCrc.Text = string.Empty; txtRightCrcAddr.Text = string.Empty; nudRightOffset.Enabled = false; UpdateGenerateEnabled();
        }

        private void UpdateGenerateEnabled()
        {
            btnGenerate.Enabled = !string.IsNullOrEmpty(leftPath) || !string.IsNullOrEmpty(rightPath);
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            try
            {
                // 优化：用局部变量保存IOT状态
                bool isIOT = checkBox_IOT != null && checkBox_IOT.Checked;

                // 统一获取左右文件内存、CRC、CRC地址
                Dictionary<uint, byte> leftMem = null, rightMem = null;
                uint leftCrc = 0, rightCrc = 0;
                uint leftCrcAddr = 0, rightCrcAddr = 0;
                if (!string.IsNullOrEmpty(leftPath))
                    ComputeMemCrcAndAddr(leftPath, (uint)nudLeftOffset.Value, out leftMem, out leftCrc, out leftCrcAddr);
                if (!string.IsNullOrEmpty(rightPath))
                    GetRightMemCrcAndAddr(rightPath, (uint)nudRightOffset.Value, out rightMem, out rightCrc, out rightCrcAddr);

                // 预计算右侧数据区信息
                uint rightDataLen = 0, rightPadNeeded = 0, rightStart = 0, rightLast = 0;
                if (rightMem != null && rightMem.Count > 0)
                {
                    var rkeys = rightMem.Keys.OrderBy(k => k).ToArray();
                    rightStart = rkeys.First();
                    rightLast = rkeys.Last();
                    rightDataLen = rightLast - rightStart + 1;
                    rightPadNeeded = (uint)((128 - (rightDataLen % 128)) % 128);
                }

                // 校验地址重叠
                if (leftMem != null && rightMem != null && leftMem.Count > 0 && rightMem.Count > 0)
                {
                    uint leftMin = leftMem.Keys.Min(), leftMax = leftMem.Keys.Max();
                    uint rightMin = rightMem.Keys.Min(), rightMax = rightMem.Keys.Max();
                    uint leftExtent = leftMax + 0x20;
                    uint rightExtent = isIOT ? (rightMax + rightPadNeeded + 8) : (rightMax + 0x20);
                    if (!(leftExtent < rightMin || rightExtent < leftMin))
                    {
                        MessageBox.Show("错误: 两个文件的数据地址有重叠，不能合并。请调整偏移。");
                        return;
                    }
                }

                // 生成IOT bin数据（如需）
                Dictionary<uint, byte> rightBinMem = null;
                List<byte> rightBinData = null;
                uint rightBinMinAddr = 0;
                if (isIOT && rightMem != null && rightMem.Count > 0)
                {
                    rightBinData = BuildIOTBinData(rightMem, rightCrc, out rightBinMem, out rightBinMinAddr);
                }

                // 生成左侧注入CRC的内存
                Dictionary<uint, byte> leftHexMem = new Dictionary<uint, byte>();
                if (leftMem != null)
                {
                    foreach (var kv in leftMem) leftHexMem[kv.Key] = kv.Value;
                    if (leftMem.Count >= 0)
                    {
                        leftHexMem[leftCrcAddr + 3] = (byte)((leftCrc >> 24));
                        leftHexMem[leftCrcAddr + 2] = (byte)((leftCrc >> 16));
                        leftHexMem[leftCrcAddr + 1] = (byte)((leftCrc >> 8));
                        leftHexMem[leftCrcAddr + 0] = (byte)(leftCrc);
                    }
                }

                // 合并L+R
                var merged = new Dictionary<uint, byte>();
                foreach (var kv in leftHexMem) merged[kv.Key] = kv.Value;
                if (isIOT && rightBinMem != null)
                {
                    foreach (var kv in rightBinMem) merged[kv.Key] = kv.Value;
                }
                else if (rightMem != null)
                {
                    foreach (var kv in rightMem) merged[kv.Key] = kv.Value;
                    merged[rightCrcAddr + 3] = (byte)((rightCrc >> 24));
                    merged[rightCrcAddr + 2] = (byte)((rightCrc >> 16));
                    merged[rightCrcAddr + 1] = (byte)((rightCrc >> 8));
                    merged[rightCrcAddr + 0] = (byte)(rightCrc);
                }

                // 构建默认文件名
                string project = (txtProject != null) ? txtProject.Text : string.Empty;
                string stage = (txtStage != null) ? txtStage.Text : string.Empty;
                string version = (txtVersion != null) ? txtVersion.Text : string.Empty;
                uint addrForName = rightMem != null ? rightCrcAddr : (leftMem != null ? leftCrcAddr : 0);
                string defaultName = isIOT
                    ? string.Format("{0}_{1}_{2}_addr_{3:X8}_crc_{4:X8}.hex", project, stage, version, addrForName, rightCrc)
                    : string.Format("{0}_{1}_{2}_addr_{3:X8}_crc_{4:X4}.hex", project, stage, version, addrForName, (ushort)rightCrc);
                saveFileDialog1.FileName = defaultName;
                if (saveFileDialog1.ShowDialog() != DialogResult.OK) return;

                // 保存hex
                using (var fs = new System.IO.FileStream(saveFileDialog1.FileName, System.IO.FileMode.Create, System.IO.FileAccess.Write))
                {
                    IntelHexUtils.MemoryToHex(merged, fs);
                }

                // 保存bin（IOT模式）
                if (isIOT && rightMem != null && rightMem.Count > 0 && rightBinData != null)
                {
                    string binPath = System.IO.Path.ChangeExtension(saveFileDialog1.FileName, ".bin");
                    System.IO.File.WriteAllBytes(binPath, rightBinData.ToArray());
                }

                MessageBox.Show("生成完成: " + saveFileDialog1.FileName);
            }
            catch (Exception ex)
            {
                MessageBox.Show("错误: " + ex.Message);
            }
        }

        private void ComputeMemCrcAndAddr(string path, uint offset, out Dictionary<uint, byte> mem, out uint crc, out uint crcAddr)
        {
            uint tmp;
            mem = LoadFileToMemory(path, offset);
            crc = Crc32Jflash.Compute(mem);
            uint maxAddr = (mem.Count == 0) ? offset : mem.Keys.Max();
            tmp = 0x20 - (maxAddr % 0x20);
            crcAddr = maxAddr + tmp; // inject CRC on its own line: previous line addr + 0x20
        }
        private void ComputeMemCrcAndAddrIOT_R(string path, uint offset, out Dictionary<uint, byte> mem, out uint crc, out uint crcAddr)
        {
            uint tmp;
            mem = LoadFileToMemory(path, offset);
            crc = Crc32normal.Compute(mem);
            uint maxAddr = (mem.Count == 0) ? offset : mem.Keys.Max();
            tmp = 128 - (maxAddr % 128);
            crcAddr = maxAddr + tmp + 4; //
        }
        
        private Dictionary<uint, byte> LoadFileToMemory(string path, uint offset)
        {
            var ext = System.IO.Path.GetExtension(path).ToLowerInvariant();
            using (var fs = System.IO.File.OpenRead(path))
            {
                if (ext == ".bin") return IntelHexUtils.BinToMemory(fs, offset);
                else if (ext == ".hex") return IntelHexUtils.HexToMemory(fs);
                else throw new InvalidOperationException("不支持的文件类型: " + ext);
            }
        }

        // Simple Intel HEX handling implemented here as nested helper
        private static class IntelHexUtils
        {
            public static Dictionary<uint, byte> HexToMemory(System.IO.Stream stream)
            {
                var mem = new Dictionary<uint, byte>();
                using (var sr = new System.IO.StreamReader(stream))
                {
                    uint baseAddr = 0;
                    string line;
                    while ((line = sr.ReadLine()) != null)
                    {
                        line = line.Trim();
                        if (string.IsNullOrEmpty(line) || !line.StartsWith(":")) continue;
                        var hex = line.Substring(1);
                        var bytes = Enumerable.Range(0, hex.Length / 2).Select(i => Convert.ToByte(hex.Substring(i * 2, 2), 16)).ToArray();
                        byte len = bytes[0];
                        ushort addr = (ushort)((bytes[1] << 8) | bytes[2]);
                        byte type = bytes[3];
                        var data = bytes.Skip(4).Take(len).ToArray();
                        if (type == 0x00)
                        {
                            uint a = baseAddr + addr;
                            for (int i = 0; i < data.Length; i++) mem[a + (uint)i] = data[i];
                        }
                        else if (type == 0x04)
                        {
                            if (data.Length >= 2) baseAddr = (uint)((data[0] << 8) | data[1]) << 16;
                        }
                        else if (type == 0x01) break;
                    }
                }
                return mem;
            }

            public static Dictionary<uint, byte> BinToMemory(System.IO.Stream stream, uint offset)
            {
                var mem = new Dictionary<uint, byte>();
                int b;
                uint addr = offset;
                while ((b = stream.ReadByte()) != -1) mem[addr++] = (byte)b;
                return mem;
            }

            public static void MemoryToHex(Dictionary<uint, byte> mem, System.IO.Stream outStream)
            {
                var addresses = mem.Keys.OrderBy(k => k).ToArray();
                using (var sw = new System.IO.StreamWriter(outStream))
                {
                    uint currentExt = 0xFFFFFFFF;
                    int idx = 0;
                    while (idx < addresses.Length)
                    {
                        uint addr = addresses[idx];
                        uint ext = addr >> 16;
                        if (ext != currentExt)
                        {
                            // write extended linear address record
                            var data = new byte[] { (byte)(ext >> 8), (byte)(ext) };
                            sw.WriteLine(FormatRecord(2, 0, 0x04, data));
                            currentExt = ext;
                        }
                        ushort recAddr = (ushort)(addr);
                        var dataList = new List<byte>();
                        uint cur = addr;
                        while (dataList.Count < 16 && mem.ContainsKey(cur))
                        {
                            dataList.Add(mem[cur]);
                            cur++;
                        }
                        if (dataList.Count == 0)
                        {
                            idx++; continue;
                        }
                        sw.WriteLine(FormatRecord((byte)dataList.Count, recAddr, 0x00, dataList.ToArray()));
                        while (idx < addresses.Length && addresses[idx] < cur) idx++;
                    }
                    sw.WriteLine(FormatRecord(0, 0, 0x01, new byte[0]));
                }
            }

            private static string FormatRecord(byte len, ushort addr, byte type, byte[] data)
            {
                var parts = new List<byte>();
                parts.Add(len);
                parts.Add((byte)(addr >> 8)); parts.Add((byte)(addr));
                parts.Add(type);
                if (data != null) parts.AddRange(data);
                byte cs = 0;
                foreach (var b in parts) cs += b;
                cs = (byte)((~cs + 1));
                var hex = ":" + BitConverter.ToString(parts.ToArray()).Replace("-", string.Empty) + cs.ToString("X2");
                return hex;
            }
        }

        private void checkBox_IOT_CheckedChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(rightPath))
            {
                try
                {
                    Dictionary<uint, byte> mem; uint crc; uint crcAddr;
                    GetRightMemCrcAndAddr(rightPath, (uint)nudRightOffset.Value, out mem, out crc, out crcAddr);
                    txtRightCrc.Text = crc.ToString("X8");
                    txtRightCrcAddr.Text = "0x" + crcAddr.ToString("X8");
                }
                catch { }
            }
        }

        // 统一右侧文件的内存、CRC、CRC地址获取（自动判断IOT模式）
        private void GetRightMemCrcAndAddr(string path, uint offset, out Dictionary<uint, byte> mem, out uint crc, out uint crcAddr)
        {
            if (checkBox_IOT != null && checkBox_IOT.Checked)
                ComputeMemCrcAndAddrIOT_R(path, offset, out mem, out crc, out crcAddr);
            else
                ComputeMemCrcAndAddr(path, offset, out mem, out crc, out crcAddr);
        }

        // 生成IOT bin数据并返回内存映射和起始地址
        private List<byte> BuildIOTBinData(Dictionary<uint, byte> rightMem, uint rightCrc, out Dictionary<uint, byte> rightBinMem, out uint rightBinMinAddr)
        {
            var keys = rightMem.Keys.OrderBy(k => k).ToArray();
            uint minAddr = keys.First();
            uint maxAddr = keys.Last();
            List<byte> binData = new List<byte>();
            for (uint a = minAddr; a <= maxAddr; a++)
                binData.Add(rightMem.ContainsKey(a) ? rightMem[a] : (byte)0xFF);
            uint dataLen = maxAddr - minAddr + 1;
            uint padNeeded = (uint)((128 - (dataLen % 128)) % 128);
            if (padNeeded > 0)
            {
                binData.Add(0x1A);
                for (uint i = 1; i < padNeeded; i++) binData.Add(0xFF);
            }
            binData.Add((byte)(dataLen));
            binData.Add((byte)((dataLen >> 8)));
            binData.Add((byte)((dataLen >> 16)));
            binData.Add((byte)((dataLen >> 24)));
            binData.Add((byte)(rightCrc));
            binData.Add((byte)((rightCrc >> 8)));
            binData.Add((byte)((rightCrc >> 16)));
            binData.Add((byte)((rightCrc >> 24)));
            rightBinMem = new Dictionary<uint, byte>();
            for (int i = 0; i < binData.Count; i++)
                rightBinMem[minAddr + (uint)i] = binData[i];
            rightBinMinAddr = minAddr;
            return binData;
        }
    }
}
