let marker, map;

function initMap(lat, lng) {
    const ambulanceLocation = { lat, lng };
    map = new google.maps.Map(document.getElementById('map'), {
        zoom: 15,
        center: ambulanceLocation
    });
    marker = new google.maps.Marker({ position: ambulanceLocation, map: map });
}

setInterval(async () => {
    const res = await fetch(`/Admin/GetLocation?requestId=${requestId}`);
    const data = await res.json();
    if (marker) marker.setPosition({ lat: data.latitude, lng: data.longitude });
}, 5000);


async function updateLocation(requestId, lat, lng) {
    await fetch('/Admin/UpdateLocation', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ requestId: requestId, latitude: lat, longitude: lng })
    });
}

// Example: every 5 seconds, get location from device
setInterval(() => {
    if (navigator.geolocation) {
        navigator.geolocation.getCurrentPosition(pos => {
            updateLocation(requestId, pos.coords.latitude, pos.coords.longitude);
        });
    }
}, 5000);
