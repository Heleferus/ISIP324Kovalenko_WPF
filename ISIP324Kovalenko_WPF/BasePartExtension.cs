using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ISIP324Kovalenko_WPF
{
    public partial class basepart_
    {
        public string Characteristics
        {
            get
            {
                if (cpu_ != null)
                    return $"Процессор | Сокет: {cpu_.socket_?.name}";
                if (gpu_ != null)
                    return $"Видеокарта | Интерфейс: {gpu_.gpuinterface_?.name}";
                if (motherboard_ != null)
                    return $"Мат. плата | Сокет: {motherboard_.socket_?.name}";
                if (ram_ != null)
                    return $"ОЗУ | Тип памяти: {ram_.memorytype_?.name}";
                if (powersupply_ != null)
                    return $"БП | Сертификат: {powersupply_.certificate_?.name}";
                if (case_ != null)
                    return $"Корпус | Размер: {case_.casesize_?.name}";
                if (processorcooler_ != null)
                    return $"Кулер | Вентилятор: {processorcooler_.fandimension_?.name}";
                if (storagedevice_ != null)
                    return $"Накопитель | Тип: {storagedevice_.storagedevicetype_?.name}";

                return string.Empty;
            }
        }
    }
}
