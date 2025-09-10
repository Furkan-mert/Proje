$(function () {


    const datePicker = $('#LogEntry_DateToLog'); // Tarih seçici input
    const noteDatePicker = $('#note-date'); // Not tarih seçici input

    // Tarih seçici her değiştiğinde bu fonksiyonu çağır
    function getLogsForSelectedDate() {
        var selectedDate = datePicker.val();

       
        if (selectedDate) {
            
            $.ajax({
                url: '/AgizVeDisSagligi/GetLogForDate', // Controller'daki metodun adresi ???
                type: 'GET',
                data: { date: selectedDate },
                success: function (response) {
                    if (response.success && response.found) {
                        // Cevap başarılı ve kayıt bulunduysa, checkbox'ları güncelle
                        $('input[name=LogEntry\\.Brushed]').prop('checked', response.brushed);
                        $('input[name=LogEntry\\.Flossed]').prop('checked', response.flossed);
                        $('input[name=LogEntry\\.Rinsed]').prop('checked', response.rinsed);
                    } else {
                        // Cevap başarılı ama kayıt bulunamadıysa, checkbox'ları temizle
                        $('input[name=LogEntry\\.Brushed]').prop('checked', false);
                        $('input[name=LogEntry\\.Flossed]').prop('checked', false);
                        $('input[name=LogEntry\\.Rinsed]').prop('checked', false);
                    }
                },
                error: function () {
                    alert("Veri çekilirken bir hata oluştu.");
                }
            });
        }
    }

    // Not tarih seçici değiştiğinde, o tarihe ait notu getiren fonksiyon
    function getNotesForSelectedDate()    {
        var selectedDate = noteDatePicker.val();    

        if (selectedDate) {
            $.ajax({
                url: '/AgizVeDisSagligi/GetNoteForDate',
                type: 'GET',
                data: { date: selectedDate },
                success: function (response) {
                    if (response.success && response.found) {
                        $('#note-content').val(response.content);
                    } else {
                        $('#note-content').val('');
                    }
                },
                error: function () {
                    alert("Not verisi çekilirken bir hata oluştu.");
                }
            });
        }

    }



    // Tarih seçici her değiştiğinde bu fonksiyonu çağır
    datePicker.on('change', getLogsForSelectedDate);
    noteDatePicker.on('change', getNotesForSelectedDate);

    // Sayfa ilk yüklendiğinde, bugünün verisini çekmek için fonksiyonu manuel olarak tetikle
    getLogsForSelectedDate();
    getNotesForSelectedDate();


    // Log formu submit edildiğinde
    $('#note-form').on('submit', function (event) {
        event.preventDefault();

        const form = $(this);
        const noteDate = $('#note-date').val();
        const noteContent = $('#note-content').val();

        if (!noteDate) {
            alert('Lütfen not tarihini seçin.');
            return;
        }

        const submitButton = form.find('button[type="submit"]');
        const originalButtonText = submitButton.text();
        submitButton.prop('disabled', true).text('Kaydediliyor...');

        $.ajax({
            type: 'POST',
            url: '/AgizVeDisSagligi/SaveNote',
            data: {
                'NoteEntry.NoteDate': noteDate,
                'NoteEntry.NoteText': noteContent
            },
            success: function (response) {
                if (response.success) {
                    alert('Not başarıyla kaydedildi.');
                    location.reload(); // Sayfayı yenile. takvimde not kutusu güncellenir
                } else {
                    alert(response.message || "Not kaydedilirken bir hata oluştu.");
                    submitButton.prop('disabled', false).text(originalButtonText);
                }
            },
            error: function () {
                alert("Sunucuya bağlanırken bir hata oluştu.");
                submitButton.prop('disabled', false).text(originalButtonText);
            }
        });
    });



    // Hedef ekleme formu submit edildiğinde
$('#yeni-hedef-form').on('submit', function (event) {
        event.preventDefault(); // Sayfanın yenilenmesini engelle



    if (!$(this).valid()) {
        return;
    }

        const form = $(this);
        const submitButton = form.find('button[type="submit"]');
        const originalButtonText = submitButton.text();
        submitButton.prop('disabled', true).text('Kaydediliyor...');

        $.ajax({
            type: 'POST',
            url: form.attr('action'), // /AgizVeDisSagligi/AddGoal
            data: form.serialize(),
            success: function (response) {
                if (response.success) {
                    location.reload(); // Başarılı olunca sayfayı yenile
                } else {
                    alert(response.message || "Hedef eklenirken bir hata oluştu.");
                    submitButton.prop('disabled', false).text(originalButtonText);
                }
            },
            error: function () {
                alert("Sunucuya bağlanırken bir hata oluştu.");
                submitButton.prop('disabled', false).text(originalButtonText);
            }
        });
    });


    //HEDEF SİLME MANTIĞI
    let goalIdToDelete = null;

    // Sil butonuna basıldığında (event delegation ile)
    $('#mevcut-hedefler-listesi').on('click', '.btn-delete-goal', function () {
        goalIdToDelete = $(this).data('id');

    });

    // Modal'daki "Evet, Sil" butonuna basıldığında
    $('#confirm-delete-button').on('click', function () {


        if (goalIdToDelete) {
            // AJAX isteği ile hedefi silmek için Controller'a istek gönder
            $.ajax({
                url: '/AgizVeDisSagligi/DeleteGoal', // Silme için yeni Action
                type: 'POST',
                data: { id: goalIdToDelete },
                success: function (response) {
                    if (response.success) {
                        // Başarılı olursa, sayfayı yeniden yükleyerek listeyi güncelle
                        location.reload();
                    } else {
                        alert(response.message || "Hedef silinirken bir hata oluştu.");
                    }
                },
                error: function () {
                    alert("Sunucuya bağlanırken bir hata oluştu.");
                }
            });
        }
    });




    // Not kutusuna tıklandığında modal'ı göster
    $(document).on('click', '.note-box', function () {
        const date = $(this).data('date');
        const noteContent = $(this).data('note-content');

        // Tarihi güzel formatlayalım
        const dateObj = new Date(date + 'T00:00:00');
        const formattedDate = dateObj.toLocaleDateString('tr-TR', {
            weekday: 'long',
            year: 'numeric',
            month: 'long',
            day: 'numeric'
        });

        // Modal içeriklerini doldur
        $('#modal-note-date').text(formattedDate);

        if (noteContent && noteContent.trim() !== '') {
            $('#modal-note-content').html(noteContent.replace(/\n/g, '<br>'));
        } else {
            $('#modal-note-content').html('<em class="text-muted">Bu tarih için henüz not eklenmemiş.</em>');
        }

        // Modal'ı göster
        $('#noteModal').modal('show');

        // Düzenle butonuna tarih bilgisini ekle
        $('#noteModal').data('edit-date', date);
    });

    // NOT DÜZENLEME BUTONU
    $(document).on('click', '#noteModal .btn-primary', function () {
        const editDate = $('#noteModal').data('edit-date');

        // Modal'ı kapat
        $('#noteModal').modal('hide');

        // Durum sekmesine geç
        $('#durum-tab').trigger('click');

        // Not tarih alanını seç ve ilgili notu yükle
        $('#note-date').val(editDate).trigger('change');

        // Not içerik alanına odaklan
        $('#note-content').trigger('focus');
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


