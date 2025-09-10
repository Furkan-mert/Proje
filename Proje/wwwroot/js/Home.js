$(function() {
    // NOT KUTUSUNA TIKLAMA
    $(document).on('click', '.note-box', function () {
        const date = $(this).data('date');
        const noteContent = $(this).data('note-content');

        const dateObj = new Date(date + 'T00:00:00');
        const formattedDate = dateObj.toLocaleDateString('tr-TR', {
            weekday: 'long',
            year: 'numeric',
            month: 'long',
            day: 'numeric'
        });

        $('#modal-note-date').text(formattedDate);

        if (noteContent && noteContent.trim() !== '') {
            $('#modal-note-content').html(noteContent.replace(/\n/g, '<br>'));
        } else {
            $('#modal-note-content').html('<em class="text-muted">Bu tarih için henüz not eklenmemiş.</em>');
        }

        $('#noteModal').data('edit-date', date);
        $('#noteModal').modal('show');

        // NOT DÜZENLEME BUTONUNA TIKLAMA
        $(document).on('click', '#edit-note-btn', function () {
            const editDate = $('#noteModal').data('edit-date');
            window.location.href = '/Home/EditNote?date=' + editDate;
        });
    });

    // SAĞLIK TAVSİYESİ KUTUSU
    const healthTips = [
        "Dişlerinizi fırçaladıktan sonra ağzınızı suyla çalkalamak, florürün etkisini azaltabilir. Sadece tükürmeniz yeterlidir.",
        "Şekerli bir yiyecek yedikten sonra dişlerinizi fırçalamak için en az 30 dakika bekleyin. Aksi halde asitleri diş minenize yayabilirsiniz.",
        "Dilinizi temizlemek, ağız kokusuna neden olan bakterileri %70 oranında azaltır.",
        "Diş fırçanızı her 3 ayda bir veya hastalıktan sonra mutlaka değiştirin.",
        "Sert kıllı fırçalar diş minenize ve diş etlerinize zarar verebilir. Her zaman yumuşak veya orta sertlikte fırçalar tercih edin.",
        "Kalsiyum açısından zengin peynir, süt ve yoğurt gibi gıdalar diş minesini güçlendirmeye yardımcı olur."
    ];
    function showRandomTip() {
        const randomIndex = Math.floor(Math.random() * healthTips.length);
        const randomTip = healthTips[randomIndex];

        $('#health-tip-text').fadeOut(200, function () {
            $(this).text(randomTip).fadeIn(200);
        });
    }
    showRandomTip();

    $('#new-tip-button').on('click', function (event) {
        event.preventDefault();
        showRandomTip();
    });
});