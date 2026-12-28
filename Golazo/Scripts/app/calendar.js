// Shows the bookings on the home page.
document.addEventListener('DOMContentLoaded', function () {
    var element = document.getElementById('calendar');
    var error = document.getElementById('calendar-error');

    var calendar = new FullCalendar.Calendar(element, {
        initialView: 'dayGridMonth',
        contentHeight: 600,
        headerToolbar: {
            left: 'prev,next today',
            center: 'title',
            right: 'dayGridMonth,dayGridWeek,dayGridDay'
        },
        dayMaxEvents: true,
        eventDisplay: 'block',
        eventBackgroundColor: '#9501fc',
        eventBorderColor: '#fc0101',
        eventTimeFormat: { hour: 'numeric', minute: '2-digit', meridiem: 'short' },
        events: {
            url: element.getAttribute('data-events-url'),
            success: function () { error.hidden = true; },
            failure: function () { error.hidden = false; }
        }
    });
    calendar.render();
});
