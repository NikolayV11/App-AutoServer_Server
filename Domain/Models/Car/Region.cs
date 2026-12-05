using System.ComponentModel.DataAnnotations;

namespace Domain.Models.Car;

public enum Region
{
    [Display(Name = "Не указан", ShortName = "UNK")]
    Unknown = 0,

    // Основные рынки дилерских авто в РФ до 2022 года
    [Display(Name = "Россия и СНГ (официальные поставки)", ShortName = "RUS")]
    RussiaAndCIS = 1,

    [Display(Name = "Европа (ECE)", ShortName = "EUR")]
    Europe = 2,

    // Главные направления параллельного импорта в РФ
    [Display(Name = "Китай (внутренний рынок / СП)", ShortName = "CHN")]
    China = 3,

    [Display(Name = "Южная Корея (KDM)", ShortName = "KOR")]
    SouthKorea = 4,

    [Display(Name = "ОАЭ и Ближний Восток (GCC)", ShortName = "GCC")]
    MiddleEast = 5,

    [Display(Name = "Япония (JDM, правый руль)", ShortName = "JDM")]
    Japan = 6,

    [Display(Name = "США и Канада (USDM / North America)", ShortName = "USA")]
    NorthAmerica = 7,

    // Дополнительные OEM-регионы в каталогах (Toyota, Mitsubishi, VAG)
    [Display(Name = "Азия и Океания (General / ASEAN)", ShortName = "GEN")]
    AsiaGeneral = 8,

    [Display(Name = "Латинская Америка (MERCOSUR)", ShortName = "LATAM")]
    LatinAmerica = 9
}
