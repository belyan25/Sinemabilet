using System.Globalization;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace SinemaBilet.ModelBinders
{
    // Türkçe'de ondalık ayırıcı virgüldür ("8,5"); İngilizce klavye ve bazı tarayıcılar nokta yazar ("8.5").
    // Bu binder double alanlarda (ör. Film.Puan) ikisini de kabul eder. Program.cs'te MVC'ye eklenir.
    // (İstemci tarafındaki karşılığı: wwwroot/js/dogrulama-tr.js)
    public class OndalikSayiBinder : IModelBinder
    {
        public Task BindModelAsync(ModelBindingContext baglam)
        {
            var deger = baglam.ValueProvider.GetValue(baglam.ModelName);
            if (deger == ValueProviderResult.None) return Task.CompletedTask;

            baglam.ModelState.SetModelValue(baglam.ModelName, deger);
            var metin = deger.FirstValue?.Trim();
            var alanAdi = baglam.ModelMetadata.GetDisplayName();

            if (string.IsNullOrEmpty(metin))
            {
                if (!baglam.ModelMetadata.IsReferenceOrNullableType)
                    baglam.ModelState.TryAddModelError(baglam.ModelName, $"{alanAdi} boş bırakılamaz.");
                return Task.CompletedTask;
            }

            if (double.TryParse(metin.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out var sayi))
                baglam.Result = ModelBindingResult.Success(sayi);
            else
                baglam.ModelState.TryAddModelError(baglam.ModelName, $"{alanAdi} alanına bir sayı girin (ör. 8,5).");

            return Task.CompletedTask;
        }
    }

    public class OndalikSayiBinderProvider : IModelBinderProvider
    {
        public IModelBinder? GetBinder(ModelBinderProviderContext context) =>
            context.Metadata.UnderlyingOrModelType == typeof(double) ? new OndalikSayiBinder() : null;
    }
}
