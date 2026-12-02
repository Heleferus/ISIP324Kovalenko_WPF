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
                    return $"Видеокарта | Реком. БП: {gpu_.recommendpower} Вт";

                if (motherboard_ != null)
                    return $"Мат. плата | Сокет: {motherboard_.socket_?.name} | Форм-фактор: {motherboard_.formfactor_?.name} | Память: {motherboard_.memorytype_?.name}";

                if (ram_ != null)
                    return $"ОЗУ | Тип памяти: {ram_.memorytype_?.name}";

                if (powersupply_ != null)
                    return $"БП | Мощность: {powersupply_.power} Вт";

                if (case_ != null)
                {
                    var formFactors = string.Join(", ", case_.boardformfactorcase_.Where(b => b.formfactor_ != null).Select(b => b.formfactor_.name));
                    return $"Корпус | Форм-факторы: {formFactors}";
                }

                if (processorcooler_ != null)
                {
                    var sockets = string.Join(", ", processorcooler_.socketprocessorcooler_.Where(s => s.socket_ != null).Select(s => s.socket_.name));
                    return $"Кулер | Сокеты: {sockets}";
                }

                if (storagedevice_ != null)
                    return $"Накопитель | Тип: {storagedevice_.storagedevicetype_?.name}";

                return string.Empty;
            }
        }

    }

    public partial class assembly_
    {
        public decimal TotalPrice
        {
           get
           {
               if (partassembly_ == null)
                  return 0;

               return partassembly_.Where(part => part.basepart_ != null).Sum(part => part.basepart_.price);
           }
        }

        public int PartsCount
        {
            get { return partassembly_ == null ? 0 : partassembly_.Count; }
        }
    }
}
