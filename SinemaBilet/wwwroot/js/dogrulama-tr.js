// Tarayıcıdaki form doğrulaması (jQuery Validate) ondalık sayıyı yalnızca noktayla ("8.5") tanır.
// Türkçe'de virgül kullanıldığı için "8,5" de geçerli sayılsın.
// Sunucudaki karşılığı: ModelBinders/OndalikSayiBinder.cs
(function ($) {
    if (!$ || !$.validator) return;

    const sayiyaCevir = (deger) => parseFloat(String(deger).replace(",", "."));

    $.validator.methods.number = function (deger, eleman) {
        return this.optional(eleman) || /^-?\d+(?:[.,]\d+)?$/.test(String(deger).trim());
    };

    $.validator.methods.range = function (deger, eleman, sinir) {
        const sayi = sayiyaCevir(deger);
        return this.optional(eleman) || (sayi >= sinir[0] && sayi <= sinir[1]);
    };
})(window.jQuery);
