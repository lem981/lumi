using System.Configuration;
using FileOpen.WebPublisher3.Encryptor;


namespace Lumini_PDF_Encryptation
{
    public class Encrypted
    {
        string _documentId = string.Empty;
        string _ipClient = string.Empty;
        string TempFile { get { return string.Format("{0}\\{1}.pdf", GetConfigValue(ConfigKey.TEMP_FILE_PATH), _documentId); } }

        Engine Crypt
        {
            get
            {
                Engine _object = new Engine();

                _object.LicenseFile = GetConfigValue(ConfigKey.LICENSE_PATH);
                _object.LogUrl = GetConfigValue(ConfigKey.LOG_URL);
                _object.PermUrlScheme = GetConfigValue(ConfigKey.PERM_URL_SCHEME);
                _object.PermUrlHost = GetConfigValue(ConfigKey.PERM_URL_HOST);
                _object.PermUrlDocPerm = GetConfigValue(ConfigKey.PERM_URL_DOCPERM);
                _object.PermUrlFilePerm = GetConfigValue(ConfigKey.PERM_URL_FILEPERM);
                _object.AuthentMethod = AuthentTypes.Unp;
                _object.ServiceID = GetConfigValue(ConfigKey.SERVICID);
                _object.DocumentID = _documentId; //= IDDRM + | + IPAccesso
                _object.Key = "f8385a1a065cdb55bf2348d612999011";
                if (!GetConfigValue(ConfigKey.PERM_URL_PORT).Equals("0"))
                    _object.PermUrlPort = int.Parse(GetConfigValue(ConfigKey.PERM_URL_PORT));

                
                return _object;
            }
        }

        public byte[] EncryptationPDF(object document, string IpAccesso, string idDRM, bool addWaterMarck)
        {
            _documentId = idDRM;
            _ipClient = IpAccesso;

            byte[] _Result;
            //Agrego la marca de agua si el usuario o el tipo de usuario es excentoDoNotCopy
            if (addWaterMarck)
                _Result = encrypt((new Watermark()).AddWaterMark(document));
            else
                _Result = encrypt(document);
            
            
            return _Result;
        }


              

        public byte[] EncryptationPDF(object document, int idMaterial)
        {
            _documentId = "IAE_" + idMaterial.ToString();

            byte[] _Result;
            _Result = encrypt(document);
            return _Result;
        }

        byte[] encrypt(byte[] buffer)
        {
            return Crypt.EncryptToByteArray(ref buffer);
        }

        byte[] encrypt(object document)
        {
            //Creo el archivo temporal
            byte[] _buffer = new byte[((byte[])document).Length];
            _buffer = ((byte[])document);
            
            return Crypt.EncryptToByteArray(ref _buffer);
        }

        string GetConfigValue(ConfigKey key)
        {
            return ConfigurationSettings.AppSettings[key.ToString()].ToString();
        }

        enum ConfigKey
        {
            LICENSE_PATH,
            LOG_URL,
            PERM_URL_SCHEME,
            PERM_URL_HOST,
            PERM_URL_PORT,
            PERM_URL_DOCPERM,
            PERM_URL_FILEPERM,
            SERVICID,
            TEMP_FILE_PATH
        }
    }
}
