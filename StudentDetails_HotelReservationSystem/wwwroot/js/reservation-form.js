// AJAX availability check for the reservation form (SRS OPT-1) and room suggestion (OPT-2).
// It asks the server for the rooms that are free for the chosen dates and refreshes the
// room drop-down WITHOUT reloading the page.
(function () {
    var root = document.getElementById('reservationFields');
    if (!root) return;

    var button = document.getElementById('btnCheckAvailability');
    var roomSelect = document.getElementById('RoomId');
    var message = document.getElementById('availabilityMessage');

    button.addEventListener('click', function () {
        var checkIn = document.getElementById('CheckInDate').value;
        var checkOut = document.getElementById('CheckOutDate').value;
        var guests = document.getElementById('NumberOfGuests').value || 1;
        var budget = document.getElementById('Budget').value;

        if (!checkIn || !checkOut) {
            message.textContent = 'Please choose the check-in and check-out dates first.';
            return;
        }

        var url = root.dataset.url +
            '?checkIn=' + encodeURIComponent(checkIn) +
            '&checkOut=' + encodeURIComponent(checkOut) +
            '&numberOfGuests=' + encodeURIComponent(guests) +
            '&ignoreId=' + encodeURIComponent(root.dataset.ignore || 0);
        if (budget) { url += '&budget=' + encodeURIComponent(budget); }

        message.textContent = 'Checking...';

        fetch(url)
            .then(function (response) {
                if (!response.ok) {
                    return response.json().then(function (e) { throw new Error(e.message || 'Request failed.'); });
                }
                return response.json();
            })
            .then(function (rooms) {
                var selected = roomSelect.value;
                var suggestedId = null;
                roomSelect.innerHTML = '<option value="0">-- Select a room --</option>';

                rooms.forEach(function (room) {
                    var option = document.createElement('option');
                    option.value = room.roomId;
                    option.textContent = room.roomNumber + ' - ' + room.typeName +
                        ' (up to ' + room.capacity + ' guests) - PHP ' + Number(room.rate).toFixed(2) + ' per night' +
                        (room.suggested ? '  [Suggested]' : '');
                    if (String(room.roomId) === selected) { option.selected = true; }
                    if (room.suggested) { suggestedId = room.roomId; }
                    roomSelect.appendChild(option);
                });

                if (rooms.length === 0) {
                    message.textContent = 'No rooms are free for these dates.';
                } else if (suggestedId !== null) {
                    message.textContent = rooms.length + ' room(s) available. Suggested room is marked.';
                } else {
                    message.textContent = rooms.length + ' room(s) available. No room fits the guests/budget given.';
                }
            })
            .catch(function (error) {
                message.textContent = error.message;
            });
    });
})();
