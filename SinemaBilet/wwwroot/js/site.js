// Menü: kaydırınca gölge ekle
(function () {
    const nav = document.getElementById("anaNav");
    if (!nav) return;
    const guncelle = () => nav.classList.toggle("kaydi", window.scrollY > 10);
    window.addEventListener("scroll", guncelle, { passive: true });
    guncelle();
})();

// Kaydırınca belirme animasyonu
(function () {
    const ogeler = document.querySelectorAll(".reveal");
    if (!("IntersectionObserver" in window)) {
        ogeler.forEach(o => o.classList.add("gorunur"));
        return;
    }
    const gozlemci = new IntersectionObserver((girdiler) => {
        girdiler.forEach((g) => {
            if (!g.isIntersecting) return;
            g.target.classList.add("gorunur");
            gozlemci.unobserve(g.target);
        });
    }, { threshold: 0, rootMargin: "0px 0px -40px 0px" });
    ogeler.forEach((o, i) => {
        o.style.transitionDelay = (i % 4) * 70 + "ms";
        gozlemci.observe(o);
    });
})();

// Bilet Al sayfası: adet arttır/azalt ve toplam tutarı anlık hesapla
(function () {
    const toplam = document.getElementById("toplam");
    const adet = document.getElementById("adet");
    if (!toplam || !adet) return;

    const birimFiyat = parseFloat(toplam.dataset.fiyat);
    const bicim = new Intl.NumberFormat("tr-TR", { minimumFractionDigits: 2, maximumFractionDigits: 2 });

    function hesapla() {
        const n = Math.max(0, parseInt(adet.value, 10) || 0);
        const secili = document.querySelector('input[name="BiletTuru"]:checked');
        const indirim = secili && secili.value === "Öğrenci" ? 0.75 : 1;
        toplam.textContent = bicim.format(birimFiyat * indirim * n) + " ₺";
    }

    document.querySelectorAll("[data-adet]").forEach((btn) => {
        btn.addEventListener("click", () => {
            const yeni = (parseInt(adet.value, 10) || 0) + parseInt(btn.dataset.adet, 10);
            adet.value = Math.min(10, Math.max(1, yeni));
            hesapla();
        });
    });

    adet.addEventListener("input", hesapla);
    document.querySelectorAll('input[name="BiletTuru"]').forEach(r => r.addEventListener("change", hesapla));
    hesapla();
})();

// data-otomatik-gonder: seçim değişince formu gönder (ör. Filmler sayfasındaki sıralama)
document.querySelectorAll("[data-otomatik-gonder]").forEach((alan) => {
    alan.addEventListener("change", () => alan.form.submit());
});
