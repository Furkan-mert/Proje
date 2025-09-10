$(function () {
    $('#login-form').on('submit', function (event) {
        // 1. AJAX kullanacağımız için formun normal gönderimini engelle
        event.preventDefault();

        // 2. Client-side doğrulamanın çalıştığından emin ol
        if (!$(this).valid()) {
            return;
        }

        const form = $(this);
        const submitButton = form.find('button[type="submit"]');
        const originalButtonText = submitButton.text();

        // 3. Butonu devre dışı bırak ve yükleniyor animasyonu ekle
        submitButton.prop('disabled', true).html('<span class="spinner-border spinner-border-sm" aria-hidden="true"></span> Giriş Yapılıyor...');

        // 4. AJAX isteğini backend'e gönder
        $.ajax({
            type: 'POST',
            url: form.attr('action'), // /Account/Login
            data: form.serialize(),   // Form verileri

            // 5. BAŞARILI CEVAP GELİRSE
            success: function (response) {
                if (response.success) {
                    // Backend "başarılı" derse, belirtilen adrese yönlendir
                    window.location.href = response.redirectUrl;
                } else {
                    // Backend "başarısız" derse (hatalı şifre vb.), hata mesajını göster
                    $('#login-error-message').text(response.message).removeClass('d-none');
                    submitButton.prop('disabled', false).text(originalButtonText);
                }
            },
            // 6. SUNUCU HATASI OLURSA
            error: function () {
                $('#login-error-message').text('Beklenmedik bir sunucu hatası oluştu.').removeClass('d-none');
                submitButton.prop('disabled', false).text(originalButtonText);
            }
        });
    });
});