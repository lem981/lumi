
function opnFile() {
    if (location.search != null) {
        var qs = unescape(location.search.substring(4, location.search.length));
        return "opn/" + qs + ".opn";
    }
    return "";
}

function GetURL() {
    var URL = "http://drm.iae.edu.ar/default.aspx?drmid=";
    if (location.search != null) {
        URL = URL + unescape(location.search.substring(4, location.search.length));
    }

    window.open(URL);
}

