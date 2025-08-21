using System;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using MinTech.Device.ZIM.Interface;
using MinTech.Device.ZIM.Packets;
using MinTech.Device.ZIM.Utilities;

namespace MinTech.Device.ZIM
{
    public class CommObj : IDisposable
    {
        //StreamWriter wlog = null;

        public bool isConnected;
        public int  iEnableCommTimeout;
        public SIFCom mComm;
        public stConnTargetCfg mConnTargetCfg; // rename to NetworkEndPointmtGetFreqList
        public eDeviceType mDevType;
        public CommObj()
        {
            mConnTargetCfg = new stConnTargetCfg(0);
            mDevType = eDeviceType.NotAssigned;
            isConnected = false;
            iEnableCommTimeout = 0;
            this.disposed = false;
        }

        public byte[] HostNameToIP(string sHost)
        {
            IPAddress ip = IPAddress.Parse(sHost);
            return ip.GetAddressBytes();
        }

        public bool HostNameToIP(string sHost, ref byte[] Address)
        {
            IPAddress ip;
            if(IPAddress.TryParse(sHost, out ip) == false)
            {
                return false;
            }
            Address = ip.GetAddressBytes();

            return true;
        }

        public string GetHostName(byte bIp0, byte bIp1, byte bIp2, byte bIp3)
        {
            return string.Format("{0}.{1}.{2}.{3}", bIp0, bIp1, bIp2, bIp3);
        }
        public string GetHostName()
        {
            return string.Format("{0}.{1}.{2}.{3}", mConnTargetCfg.IpAddress[0],
                mConnTargetCfg.IpAddress[1], mConnTargetCfg.IpAddress[2], mConnTargetCfg.IpAddress[3]);
        }        
        private bool CheckMacAddress(PhysicalAddress mac)
        {
            Int64 physical = Int64.Parse(mac.ToString(), NumberStyles.HexNumber);

            if (physical >= DeviceConstants.MIN_MAC_ADDR && physical <= DeviceConstants.MAX_MAC_ADDR)
            {
                return true;
            }
            return false;
        }

        public byte[] localIPAddress()
        {
            IPHostEntry host;
            byte[] localIP = null;
            host = Dns.GetHostEntry(Dns.GetHostName());
            foreach (IPAddress ip in host.AddressList)
            {
                localIP = ip.GetAddressBytes();

                if (ip.AddressFamily == AddressFamily.InterNetwork && localIP[0] == 192)
                {
                    break;
                }
                else localIP = null;
            }
            return localIP;
        }

        void DisonnectProc(object sender, EventArgs e)
        {
            isConnected = false;
            iEnableCommTimeout = 0;
            mDevType = eDeviceType.NotAssigned;
            Console.WriteLine(" received this message: {0}", e.ToString());
        }

        // ------------------------------------
        // aakk,
        // ------------------------------------
        public void DisConnect()
        {
            if (mComm != null)
            {
                mComm.Disconnect();
            }
            mDevType = eDeviceType.NotAssigned;
            iEnableCommTimeout = 0;
            isConnected = false;
        }

        public bool Connect()
        {
            if (mComm != null)
            {
                
                mComm.Dispose();
            }
            isConnected = false;
            mDevType = eDeviceType.NotAssigned;
            string hn = GetHostName();

            mComm = new SIFCom(hn, mConnTargetCfg.Port);
            if (mComm.Connect() == false)
            {
                if (mComm.Connect() == false)
                {
                    return false;
                }
            }
/*
            if (CheckModelOfSif() == false)
            {
                return false;
            }

            if(mDevType != eDeviceType.ZIM)
            {
                return false;
            }
            */
            if (CmdEnableCommTimeOut(iEnableCommTimeout) == false)
            {
                return false;
            }

            mComm.DisconnectedDevice += DisonnectProc;
            isConnected = true;
            return true;
        }

        //public void WriteLog(int type, byte[] bData)
        //{
        //    if (bData.Length < 1) return;

        //    string strdata = BitConverter.ToString(bData).Replace("-", " ");
        //    string dataTM = DateTime.Now.ToString("[yyyy-MM-dd HH:mm:ss (fff)] :");
        //    if (type == 0)
        //    {
        //        // --- raw data

        //        wlog.WriteLine("<-- READ " + dataTM + strdata + "\n\r");
        //    }
        //    else
        //    {
        //        // packet data
        //        wlog.WriteLine("WRITE--> " + dataTM + strdata);
        //    }
        //}

        public bool CheckModelOfSif()
        {
            int ipage = 17 * defWebSiteInfomation.PAGE_PER_BLOCK;
            byte[] tmpbuf;

            tmpbuf = mComm.ReadFromDevice(CommandSet.CMD_GET_RDNAND, (int)ipage);
            if (tmpbuf == null)
            {
                mDevType = eDeviceType.NotAssigned;
                return false;
            }
            mDevType = (eDeviceType)tmpbuf[1];


            return true;
        }

        public bool CmdStartToMeasureNoise(st_zim_eis_rms_Inf info)
        {
            if (mComm.WriteToDevice(CommandSet.CHK_NOISE, 0, 0, info.ToByteArray()) == false)
            {
                //Connect();
                return false;
            }
            return true;
        }

        public bool CmdEnableCommTimeOut(int iEnabled)
        {            
            if (mComm.WriteToDevice(CommandSet.ENABLE_COMM_TIMEOUT, iEnabled, null) == false)
            {
 //               Connect();
                return false;
            }
            iEnableCommTimeout = iEnabled;
            return true;
        }

        public bool CmdSetVdcAutoRange(int iAuto)
        {
            if (mComm.WriteToDevice(CommandSet.SET_VDC_RNG, iAuto, null) == false)
            {
                //Connect();
                return false;
            }
            return true;
        }

        
        public bool CmdStartToMeasureImpedance(bool bcalib = false)
        {
            try
            {
                var rtc = new st_rtc();
                rtc.tick = DateTime.Now.Ticks / TimeSpan.TicksPerMillisecond; //msec
                int iCalib = 0;

                if (bcalib == true) iCalib = 1;
                if (mComm.WriteToDevice(CommandSet.START_DEVICE, iCalib, rtc.ToByteArray()) == false)
                {
                    //Connect();
                    return false;
                }
                return true;
            }
            catch
            {

            }
            return false;
        }

        public bool CmdStopMeasurement()
        {
            try
            {
                if (mComm.WriteToDevice(CommandSet.STOP_DEVICE) == false)
                {
                    //Connect();
                    return false;
                }
                return true;
            }
            catch
            {

            }
            return false;
        }
        public bool CmdStoreRangesInfo()
        {
            return mComm.WriteToDevice(CommandSet.SAVE_RNGINFO);
        }

        public bool CmdStoreConnCfgInfo()
        {
            return mComm.WriteToDevice(CommandSet.SAVE_CONN_INFO);
        }

        public bool CmdInitRangesInfo()
        {
            return mComm.WriteToDevice(CommandSet.INIT_RNGINFO);
        }
        public bool CmdResetFPGA(bool rst)
        {
            byte cmd;

            if (rst) cmd = CommandSet.RESET_SET_FPGA_ICE;
            else cmd = CommandSet.RESET_CLR_FPGA_ICE;

            if (mComm.WriteToDevice(cmd) == false)
            {
                //Connect();
                return false;
            }
            return true;
        }

        public bool CmdConnectPromOfZIM()
        {
            if (mComm.WriteToDevice(CommandSet.CONN_FPGA_PROM) == false)
            {
                //Connect();
                return false;
            }
            return true;
        }
        public bool CmdEreasePromOfZIM()
        {
            if (mComm.WriteToDevice(CommandSet.EREASE_FPGA_PROM) == false)
            {
                //Connect();
                return false;
            }
            return true;
        }
        public bool CmdProgramPromOfZIM(int address, byte[] buffer)
        {
            if (mComm.WriteToDevice(CommandSet.PROG_FPGA_PROM, address, buffer) == false)
            {
                //Connect();
                return false;
            }
            return true;
        }
        public byte[] CmdReadPromOfZIM(int address)
        {
            return mComm.ReadFromDevice(CommandSet.READ_FPGA_PROM, address);
        }
        public bool CmdDisconnectPromOfZIM()
        {
            if (mComm.WriteToDevice(CommandSet.CLOSE_FPGA_PROM) == false)
            {
                //Connect();
                return false;
            }
            return true;
        }

        #region Write

        public bool WriteConfigSignalDDS(st_zim_dds data)
        {
            if (mComm.WriteToDevice(CommandSet.SET_DDSSIG, 0, data.ToByteArray()) == false)
            {
                //Connect();
                return false;
            }
            return true;
        }

        public bool WriteConfigClockDDS(st_zim_dds data)
        {
            if (mComm.WriteToDevice(CommandSet.SET_DDSCLK, 0, data.ToByteArray()) == false)
            {
                //Connect();
                return false;
            }
            return true;
        }
        
        public byte[] CmdReadRtdOfZIM()
        {
            return mComm.ReadFromDevice(CommandSet.GET_RTD_DTA, 0);
        }

        public bool RefreshWebSite()
        {
            if (mComm.WriteToDevice(CommandSet.CMD_REFRESH_WEBSITE) == false)
            {
                //Connect();
                return false;
            }
            return true;
        }

        
        public bool WriteData(st_TestCmd data)
        {
            if (mComm.WriteToDevice(CommandSet.TEST_COMM, 0, data.ToByteArray()) == false)
            {
                //Connect();
                return false;
            }
            return true;
        }

        public bool WriteData(st_zim_rnginf data)
        {
            data.ID = DeviceConstants.ID_RANGEINFO;
            if (mComm.WriteToDevice(CommandSet.SET_RNGINFO, 0, data.ToByteArray()) == false)
            {
                //Connect();
                return false;
            }
            return true;
        }
        
        public bool WriteData(stUserEthernetCfg data)
        {
            if (mComm.WriteToDevice(CommandSet.SET_CONN_INFO, 0, data.ToByteArray()) == false)
            {
                //Connect();
                return false;
            }
            return true;
        }

        public bool WriteData(st_zim_rtd_cfg data)
        {
            if (mComm.WriteToDevice(CommandSet.SET_RTD_CFG, 0, data.ToByteArray()) == false)
            {
                //Connect();
                return false;
            }
            return true;
        }
        
        public bool WriteData(st_zim_do data)
        {
            if (mComm.WriteToDevice(CommandSet.SET_DEV_DO, 0, data.ToByteArray()) == false)
            {
                //Connect();
                return false;
            }
            return true;
        }

        public bool WriteData(st_zim_adc_ac_cfg data)
        {
            if (mComm.WriteToDevice(CommandSet.SET_AC_ADC_CFG, 0, data.ToByteArray()) == false)
            {
                //Connect();
                return false;
            }
            return true;
        }

        public bool WriteData(st_zim_eis_cond data)
        {
            try
            {
                if (mComm.WriteToDevice(CommandSet.SET_COND_EIS, 0, 0, data.ToByteArray()) == false)
                {
                    //Connect();
                    return false;
                }
                return true;
            }
            catch
            {
            }
            return false;
        }

        #endregion Write

        #region Read

        // Model 정보 읽기, 20200408
        public bool ReadData(ref st_mbt_inst_info data)
        {
            byte[] buf;

            buf = mComm.ReadFromDevice(CommandSet.MGET_SYSTEM_INFO, (int)1, (int)0);

            if (buf == null)
            {
                //Connect();
                return false;
            }

            data.ToWritePtr(buf);
            return true;
        }


        // 온도 읽기 추가, 20190813
        public bool ReadData(ref st_mbt_temp data)
        {
            byte[] buf;
            try
            {
                buf = mComm.ReadFromDevice(CommandSet.GET_TEMP, (int)1, (int)0); // !!중요!! (int)1셋팅

                if (buf == null)
                {
                    //Connect();
                    return false;
                }

                data.ToWritePtr(buf);
                return true;
            }
            catch { }
            return false;
        }

        public bool ReadData(ref st_zim_adc_ac_data data)
        {
            byte[] buf;

            buf = mComm.ReadFromDevice(CommandSet.GET_AC_ADC_DATA, (int)0);

            if (buf == null)
            {
                //Connect();
                return false;
            }

            data.ToWritePtr(buf);
            return true;
        }

        public bool ReadData(ref st_zim_eis_cond data)
        {
            byte[] buf;

            buf = mComm.ReadFromDevice(CommandSet.GET_COND_EIS, (int)0);

            if (buf == null)
            {
                //Connect();
                return false;
            }

            data.ToWritePtr(buf);
            return true;
        }
        
        public bool ReadData(ref st_zim_adc_vdc data)
        {
            byte[] buf;

            buf = mComm.ReadFromDevice(CommandSet.GET_VDC_ADC_DATA, (int)0);

            if (buf == null)
            {
                //Connect();
                return false;
            }

            data.ToWritePtr(buf);
            return true;
        }

        public bool ReadData(ref st_zim_rtd_data data)
        {
            byte[] buf;

            buf = mComm.ReadFromDevice(CommandSet.GET_RTD_DTA, (int)0);

            if (buf == null)
            {
                //Connect();
                return false;
            }

            data.ToWritePtr(buf);
            return true;
        }

        public bool ReadData(ref st_zim_eis_status data)
        {
            byte[] buf;
            try
            {
                buf = mComm.ReadFromDevice(CommandSet.GET_STAT_EIS, (int)0);

                if (buf == null)
                {
                    //Connect();
                    return false;
                }

                data.ToWritePtr(buf);
                return true;
            }
            catch { }
            return false;
        }

        public bool ReadData(ref st_zim_eis_raw_data data, int index)
        {
            byte[] buf;

            buf = mComm.ReadFromDevice(CommandSet.GET_RAWVAL_EIS, index);

            if (buf == null)
            {
                //Connect();
                return false;
            }

            data.ToWritePtr(buf);
            return true;
        }

        public bool ReadData(ref st_zim_eis_item data, int index)
        {
            byte[] buf;
            try
            {
                buf = mComm.ReadFromDevice(CommandSet.GET_DATA_EIS, index);

                if (buf == null)
                {
                    //Connect();
                    return false;
                }

                data.ToWritePtr(buf);
                return true;
            }
            catch { }
            return false;
        }

        public bool ReadData(ref stConnCfg data)
        {
            byte[] buf;

            buf = mComm.ReadFromDevice(CommandSet.GET_CONN_INFO, (int)0);

            if (buf == null)
            {
                //Connect();
                return false;
            }

            data.ToWritePtr(buf);
            return true;
        }

        public bool ReadConnectStatus(ref stEthernetCfg data)
        {
            byte[] buf;

            buf = mComm.ReadFromDevice(CommandSet.GET_CONN_STAT, (int)0);

            if (buf == null)
            {
                //Connect();
                return false;
            }

            data.ToWritePtr(buf);
            return true;
        }

        public bool ReadData(ref stWebSiteFATHeader data)
        {
            int ipage = defWebSiteInfomation.HEAD_BLOCK_BASE * defWebSiteInfomation.PAGE_PER_BLOCK;
            int length = Marshal.SizeOf(typeof(stWebSiteFATHeader));
            int len;
            int offset = 0;
            byte[] rbuf = new byte[length];
            byte[] tmpbuf;
            Array.Clear(rbuf, 0, length);

            while (length > 0)
            {
                len = length > defWebSiteInfomation.PAGE_SIZE ? defWebSiteInfomation.PAGE_SIZE : length;
                tmpbuf = mComm.ReadFromDevice(CommandSet.CMD_GET_RDNAND, (int)ipage);
                if(tmpbuf == null)
                {
                    return false;
                }
                Array.Copy(tmpbuf, 0, rbuf, offset, len);
                ipage++;
                offset += len;

                length -= len;
            }
            data.ToWritePtr(rbuf);
            return true;
        }

        private bool EreaseNandBlock(int iblock)
        {
            return mComm.WriteToDevice(CommandSet.CMD_ERASE_NAND,(int)iblock, null);
        }

        private bool ProgramNand(int ipage, byte[] buffer)
        {
            int length = buffer.Length;
            int offset = 0;
            int len;

            while (length > 0)
            {
                len = length > defWebSiteInfomation.PAGE_SIZE ? defWebSiteInfomation.PAGE_SIZE : length;
                byte[] temp = new byte[len];
                Array.Copy(buffer, offset, temp, 0, len);
                if (mComm.WriteToDevice(CommandSet.CMD_PROG_NAND, (int)ipage, temp) == false)
                {
                    return false;
                }
                ipage++;
                offset += len;
                length -= len;
            }
            return true;
        }

        public bool WriteData(stWebSiteFATHeader data, ref ProgressBar progbar)
        {
            string str;
            string sroot;
            byte[] buffer = data.ToByteArray();
            int page = defWebSiteInfomation.HEAD_BLOCK_BASE * defWebSiteInfomation.PAGE_PER_BLOCK;
            int block = defWebSiteInfomation.HEAD_BLOCK_BASE;

            if (EreaseNandBlock(block) == false) return false;

            if (ProgramNand(page, buffer) == false) return false;

            block = defWebSiteInfomation.FILE_BLOCK_BASE;

            progbar.Maximum = 5;
            progbar.Step = 1;
            progbar.Value = 0;

            for (int i = 0; i < 5; i++)
            {
                if(EreaseNandBlock(block + i) == false)
                {
                    return false;
                }
                progbar.PerformStep();
            }

            sroot = Encoding.Default.GetString(data.existroot).Trim('\0'); 

            for (int i = 0; i < data.FileCount; i++)
            {
                str = Encoding.Default.GetString(data.sFileHeaders[i].Name).Trim('\0');
               if(str.Length < 1)
                {
                    return false;
                }

                str = Path.Combine(sroot, str);

                FileStream fs = File.Open(str, FileMode.Open, FileAccess.Read, FileShare.Read);
                byte[] tdata = new byte[defWebSiteInfomation.PAGE_SIZE];
                int nRead = 0;
                int ipage = data.sFileHeaders[i].StartPageNum;

                progbar.Maximum = (int)fs.Length;
                progbar.Step = 1;
                progbar.Value = 0;
                do
                {
                    nRead = fs.Read(tdata, 0, tdata.Length);
                    if (nRead > 0)
                    {
                        byte[] trdata = new byte[nRead];
                        Array.Copy(tdata, trdata, nRead);

                        if (ProgramNand(ipage, trdata) == false) return false;
                        ipage++;
                        progbar.Value += nRead;
                    }

                } while (nRead > 0);
            }
            return true;
        }
        public bool ReadData(ref stSystemConfig data)
        {
            byte[] buf;

            buf = mComm.ReadFromDevice(CommandSet.GET_SYSTEM_INFO, (int)0);

            if (buf == null)
            {
                //Connect();
                return false;
            }

            data.ToWritePtr(buf);
            return true;
        }

        public bool ReadData(ref st_zim_rnginf data)
        {
            byte[] buf;

            buf = mComm.ReadFromDevice(CommandSet.GET_RNGINFO, (int)0);

            if (buf == null)
            {
                //Connect();
                return false;
            }

            data.ToWritePtr(buf);
            if (data.ID != DeviceConstants.ID_RANGEINFO)
            {
                // MessageBox.Show("No match ID of ranges information.");
            }
            return true;
        }
        private bool disposed;
        public void Dispose()
        {
            
            this.Dispose(true);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (this.disposed) return;
            if (disposing)
            {
                mComm.Dispose();
            }
            // .NET Framework에 의하여 관리되지 않는 외부 리소스들을 여기서 정리합니다.
            this.disposed = true;
        }

        #endregion Read
    }
}
