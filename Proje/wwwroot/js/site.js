
$(function () {

    $('.profile-trigger').on('click', function (event) {
        event.stopPropagation();
        $('.dropdown-content').slideToggle('fast');
    });

    $(document).on('click', function () {
        if ($('.dropdown-content').is(':visible')) {
            $('.dropdown-content').slideUp('fast');
        }
    });
    function updateCalendarView() {
        const allActivities = JSON.parse(localStorage.getItem('dentalActivities')) || {};

        $('.day-column').each(function () {
            const column = $(this);
            const date = column.data('date');
            const activitiesForDay = allActivities[date];

            if (activitiesForDay) {
                let completedTasks = 0;
                const totalTasks = 4;

                column.find('.task-box').each(function () {
                    const taskBox = $(this);
                    const taskName = taskBox.data('task');

                    if (activitiesForDay[taskName] === true) {
                        taskBox.addClass('completed');
                        completedTasks++;
                    } else {
                        taskBox.removeClass('completed');
                    }
                });

                if (completedTasks === totalTasks) {
                    column.addClass('all-tasks-complete');
                } else {
                    column.removeClass('all-tasks-complete');
                }
            }
        });
    }
    updateCalendarView();

});



