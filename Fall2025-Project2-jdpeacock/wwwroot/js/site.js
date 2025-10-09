// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
const backgrounds = [
    'https://images.unsplash.com/photo-1506744038136-46273834b3fb',
    'https://images.unsplash.com/photo-1745730556671-e05fab3df4f1?auto=format&fit=crop&q=80&w=2070&ixlib=rb-4.1.0&ixid=M3wxMjA3fDB8MHxwaG90by1wYWdlfHx8fGVufDB8fHx8',
    'https://images.unsplash.com/photo-1517816743773-6e0fd518b4a6'
];
let bgIndex = 0;

$(document).ready(function () {
    $('#searchButton').click(function () {
        const query = $('#query').val();
        if (!query) return;

        fetch(`/search?q=${encodeURIComponent(query)}`)
            .then(res => res.json())
            .then(data => {
                $('#searchResults').empty();
                if (!data.items || data.items.length === 0) {
                    $('#searchResults').append('<p>No results found.</p>');
                } else {
                    data.items.forEach(item => {
                        $('#searchResults').append(`
                            <div class="result">
                                <h3><a href="${item.link}" target="_blank">${item.title}</a></h3>
                                <p>${item.snippet}</p>
                                <small>${item.displayLink}</small>
                            </div>
                            <hr/>
                        `);
                    });
                }
                $('#searchResults').fadeIn();
            })
            .catch(err => {
                console.error('Search error:', err);
                $('#searchResults').html('<p>Error retrieving results.</p>').fadeIn();
            });
    });

    $('#timeButton').click(function () {
        const now = new Date();
        const formatted = now.toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' });
        $('#time').text(`Current Time: ${formatted}`).dialog({
            modal: true,
            width: 300,
            buttons: {
                Close: function () {
                    $(this).dialog('close');
                }
            }
        });
    });

    $('#engineName').click(function () {
        bgIndex = (bgIndex + 1) % backgrounds.length;
        $('body').css('background-image', `url('${backgrounds[bgIndex]}')`);
    });
});
