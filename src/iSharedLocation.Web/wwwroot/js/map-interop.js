window.mapInterop = {
    map: null,
    markers: {},

    initialize: function(elementId) {
        if (this.map) {
            this.map.remove();
        }

        this.map = L.map(elementId).setView([14.5995, 120.9842], 13);

        L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
            attribution: '&copy; OpenStreetMap contributors',
            maxZoom: 19
        }).addTo(this.map);

        this.markers = {};
    },

    updateMarkers: function(locations) {
        if (!this.map) return;

        Object.values(this.markers).forEach(m => this.map.removeLayer(m));
        this.markers = {};

        if (!locations || locations.length === 0) return;

        var bounds = [];

        locations.forEach(function(loc) {
            var marker = L.marker([loc.latitude, loc.longitude])
                .addTo(this.map)
                .bindPopup('<strong>' + loc.userName + '</strong><br>' +
                    'Lat: ' + loc.latitude.toFixed(6) + '<br>' +
                    'Lng: ' + loc.longitude.toFixed(6) + '<br>' +
                    '<small>' + new Date(loc.timestamp).toLocaleTimeString() + '</small>');

            this.markers[loc.userName] = marker;
            bounds.push([loc.latitude, loc.longitude]);
        }.bind(this));

        if (bounds.length === 1) {
            this.map.setView(bounds[0], 15);
        } else if (bounds.length > 1) {
            this.map.fitBounds(bounds, { padding: [50, 50] });
        }
    },

    getCurrentPosition: function() {
        return new Promise(function(resolve, reject) {
            if (!navigator.geolocation) {
                reject('Geolocation is not supported by your browser.');
                return;
            }

            navigator.geolocation.getCurrentPosition(
                function(position) {
                    resolve({
                        latitude: position.coords.latitude,
                        longitude: position.coords.longitude,
                        accuracy: position.coords.accuracy
                    });
                },
                function(error) {
                    reject('Unable to get location: ' + error.message);
                },
                {
                    enableHighAccuracy: true,
                    timeout: 10000,
                    maximumAge: 30000
                }
            );
        });
    }
};
