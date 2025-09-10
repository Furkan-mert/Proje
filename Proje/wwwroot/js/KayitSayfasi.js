$(function () {
    $('#register-form').on('submit', function (event) {
        
        event.preventDefault();


        if (!$(this).valid()) {
            return;
        }

        const form = $(this);
        const submitButton = form.find('button[type="submit"]');
        const originalButtonText = submitButton.text();

       
        submitButton.prop('disabled', true).html('<span class="spinner-border spinner-border-sm" aria-hidden="true"></span> Lütfen bekleyin...');

        
        $.ajax({
            type: 'POST',
            url: form.attr('action'), 
            data: form.serialize(),   

            
            success: function (response) {
                if (response.success) {  
                    window.location.href = response.redirectUrl;
                } else {                    
                    $('#validation-summary-errors').text(response.message).removeClass('d-none');
                    submitButton.prop('disabled', false).text(originalButtonText);
                }
            },
            error: function () {
                alert('Beklenmedik bir sunucu hatası oluştu. Lütfen tekrar deneyin.');
                submitButton.prop('disabled', false).text(originalButtonText);
            }
        });
    });
});