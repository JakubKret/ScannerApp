using System;
using System.Collections.Generic;
using System.Drawing; 
using System.IO;
using System.Linq; 
using System.Runtime.InteropServices;
using WiaDotNet; 

namespace ScannerApp
{
    public class ScannerInfo
    {
        public string DeviceID { get; set; }
        public string Name { get; set; }
    }

    public class ScannerEngine
    {
        
        const int WIA_IPS_CUR_INTENT = 6146;      
        const int WIA_IPA_DATATYPE = 4103;        
        
        const int WIA_IPS_X_RES = 6147;           
        const int WIA_IPS_Y_RES = 6148;           
        
        const int WIA_IPS_X_EXTENT = 6151;        
        const int WIA_IPS_Y_EXTENT = 6152;        

        public const int COLOR_MODE_COLOR = 1;
        public const int COLOR_MODE_GRAYSCALE = 2;
        public const int COLOR_MODE_BW = 4;

        private WiaManager _manager;

        public ScannerEngine()
        {
            _manager = new WiaManager();
        }

        public List<ScannerInfo> GetAvailableDevices()
        {
            List<ScannerInfo> list = new List<ScannerInfo>();
            dynamic devices = _manager.Devices; 
            HashSet<string> seenIds = new HashSet<string>();

            foreach (dynamic dev in devices)
            {
                string id = "unknown";
                string name = "Skaner";
                try { id = dev.Id; } catch { id = Guid.NewGuid().ToString(); }
                try { name = dev.Name; } catch { name = "Nieznane urządzenie"; }

                if (seenIds.Contains(id) || list.Any(x => x.Name == name)) continue;

                seenIds.Add(id);
                list.Add(new ScannerInfo { DeviceID = id, Name = name });
            }
            return list;
        }

        public Image ScanImage(ScannerInfo scannerInfo, int dpi = 300, int colorMode = 1)
        {
            dynamic device = null;
            
            try
            {
                Type dmType = Type.GetTypeFromProgID("WIA.DeviceManager");
                dynamic rawManager = Activator.CreateInstance(dmType);

                
                bool found = false;
                foreach (dynamic info in rawManager.DeviceInfos)
                {
                    string sysName = "";
                    try {
                        foreach (dynamic prop in info.Properties)
                            if (prop.Name == "Name") { sysName = prop.get_Value().ToString(); break; }
                    } catch { continue; }

                    if (!string.IsNullOrEmpty(sysName) && 
                        (sysName.Contains(scannerInfo.Name) || scannerInfo.Name.Contains(sysName)))
                    {
                        device = info.Connect();
                        found = true;
                        break;
                    }
                }

                if (!found && rawManager.DeviceInfos.Count > 0)
                {
                    device = rawManager.DeviceInfos[1].Connect();
                    found = true;
                }

                if (!found || device == null) throw new Exception("Nie połączono ze skanerem.");

                dynamic scannerItem = device.Items[1];
                dynamic props = scannerItem.Properties;
                /*foreach (dynamic prop in props)
                {
                    Console.WriteLine(prop.Name + ", " + prop.PropertyID + ":" + prop.Value);
                }*/
                SetWiaProperty(scannerItem.Properties, 3088, 0x2);
                SetWiaProperty(scannerItem.Properties, 3097, 0);
                SetWiaProperty(scannerItem.Properties, WIA_IPA_DATATYPE, COLOR_MODE_COLOR);
                int widthPixels = (int)(8.27 * dpi);
                int heightPixels = (int)(11.6 * dpi);
                
                

                SetWiaProperty(scannerItem.Properties, 6149, 0);
                SetWiaProperty(scannerItem.Properties, 6150, 0);

                SetWiaProperty(scannerItem.Properties, WIA_IPS_CUR_INTENT, 0);
                SetWiaProperty(scannerItem.Properties, WIA_IPS_X_RES, dpi);
                SetWiaProperty(scannerItem.Properties, WIA_IPS_Y_RES, dpi);
                SetWiaProperty(scannerItem.Properties, WIA_IPS_Y_EXTENT, heightPixels);
                SetWiaProperty(scannerItem.Properties, WIA_IPS_X_EXTENT, widthPixels);
                Console.WriteLine("Potwierdzam DPI" + dpi);
                

                
                Type dialogType = Type.GetTypeFromProgID("WIA.CommonDialog");
                dynamic wiaCommonDialog = Activator.CreateInstance(dialogType);
                string wiaFormatJPEG = "{B96B3CAB-0728-11D3-9D7B-0000F81EF32E}";
                
                dynamic imageFile = wiaCommonDialog.ShowTransfer(scannerItem, wiaFormatJPEG, false);

                if (imageFile != null)
                {
                    dynamic vector = imageFile.FileData;
                    var imageBytes = (byte[])vector.BinaryData;
                    
                    using (var ms = new MemoryStream(imageBytes))
                    {
                        return new Bitmap(ms);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Błąd WIA: " + ex.Message);
            }

            return null;
        }

        private bool SetWiaProperty(object properties, int propId, int value)
        {
            try
            {
                dynamic props = properties;
                foreach (dynamic prop in props)
                {
                    if (prop.PropertyID == propId)
                    {
                        prop.Value = value;
                        //prop.set_Value((object)value);
                        return true;
                    }
                }
            }
            catch (Exception ex){
                Console.WriteLine(propId +"(=" + value + ") - "+ ex.Message);
            }

            return false;
        }
    }
}