
    //KAYIT FORMU/GİRİŞ FORMU/PAROLA HATIRLATMA FORMU JS KODLARI


    //TANIMLAMALAR
    const Password = $('#Password, #NewPassword');
    //HATA
    function showError(input, message) {
        input.addClass('is-invalid');
        input.removeClass('is-valid');
        input.next('.invalid-feedback').text(message); //
    }
    //GEÇERLİ
    function showSuccess(input) {
        input.addClass('is-valid');
        input.removeClass('is-invalid');
    }

    //Poralanın güçlülüğünü anlmak için
    function checkPasswordStrength() {
        const pass = Password.val();
        // Uzunluk 
        if (pass.length >= 8) {
            $('#length').removeClass('invalid').addClass('valid');
        } else {
            $('#length').removeClass('valid').addClass('invalid');
        }
        // Küçük harf 
        if (pass.match(/[a-z]/)) {
            $('#lowercase').removeClass('invalid').addClass('valid');
        } else {
            $('#lowercase').removeClass('valid').addClass('invalid');
        }
        // Büyük harf 
        if (pass.match(/[A-Z]/)) {
            $('#uppercase').removeClass('invalid').addClass('valid');
        } else {
            $('#uppercase').removeClass('valid').addClass('invalid');
        }
        // Rakam
        if (pass.match(/[0-9]/)) {
            $('#number').removeClass('invalid').addClass('valid');
        } else {
            $('#number').removeClass('valid').addClass('invalid');
        }
    }
    $(Password).on('keyup', checkPasswordStrength); //Her basıldığında kontrol et

$(function () {
    $('.toggle-password').on('click', function () {
        const icon = $(this);
        const input = icon.prev('input');
        if (input.attr('type') === 'password') {
            input.attr('type', 'text');
            icon.removeClass('bi-eye-slash').addClass('bi-eye');
        } else {
            input.attr('type', 'password');
            icon.removeClass('bi-eye').addClass('bi-eye-slash');
        }
    });


})